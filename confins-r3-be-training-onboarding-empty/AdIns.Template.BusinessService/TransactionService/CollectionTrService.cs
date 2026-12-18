using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Collection;
using AdIns.Template.DTO.Response.Collection;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class CollectionTrService : BaseService, ICollectionTrService
    {
        #region CONSTRUCTOR
        private readonly IRepository repository;
        private readonly IAgrmntTrObService iAgrmntTrObService;
        private readonly IBusinessDateTrObService iBusinessDateTrObService;
        private readonly IGeneralSettingTrObService iGeneralSettingTrObService;

        public CollectionTrService(
            TemplateContext context,
            IHttpContextAccessor httpContextAccessor,
            Func<BaseDbContext, IRepository> repository,
            IAgrmntTrObService iAgrmntTrObService,
            IBusinessDateTrObService iBusinessDateTrObService,
            IGeneralSettingTrObService iGeneralSettingTrObService) : base(httpContextAccessor)
        {
            this.repository = repository(context);
            this.iAgrmntTrObService = iAgrmntTrObService;
            this.iBusinessDateTrObService = iBusinessDateTrObService;
            this.iGeneralSettingTrObService = iGeneralSettingTrObService;
        }
        #endregion

        #region CEK TAGIHAN
        public virtual async Task<ResCekTagihanObj> CekTagihan(ReqCekTagihanObj req)
        {
            Agrmnt agrmnt = await iAgrmntTrObService.GetAgrmntForUpdate(req.AgrmntId.Value);
            if (agrmnt == null)
            {
                string[] arr = { "Agreement" };
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, arr);
            }

            if (agrmnt.ContractStat != CommonConstant.CONTRACT_STAT_LIVE)
            {
                string[] arr = { agrmnt.AgrmntNo };
                throw new AdInsCustomException(ExceptionConstant.AGRMNT_NOT_LIVE, arr);
            }

            DateTime businessDt = await iBusinessDateTrObService.GetBusinessDt();
            List<InstSchdl> listInstSchdl = await iAgrmntTrObService.GetListOverdueInstSchdlForUpdate(agrmnt.AgrmntId, businessDt);
            if (listInstSchdl.Count == 0 || businessDt <= listInstSchdl[0].InstDueDt.AddDays(agrmnt.GracePeriod))
            {
                string[] arr = { agrmnt.AgrmntNo };
                throw new AdInsCustomException(ExceptionConstant.AGRMNT_NOT_OVERDUE, arr);
            }

            decimal lcRate = await iGeneralSettingTrObService.GetLcRate();
            Debtor debtor = await iAgrmntTrObService.GetDebtorById(agrmnt.DebtorId.Value);

            ResCekTagihanObj result = new ResCekTagihanObj
            {
                AgrmntId = agrmnt.AgrmntId,
                AgrmntNo = agrmnt.AgrmntNo,
                DebtorName = debtor.FullName,
                OverdueDay = (businessDt - listInstSchdl[0].InstDueDt).Days,
                OsPrincipalAmt = agrmnt.OsPrincipalAmt,
                ListInstOverdue = new List<ResInstOverdueItemObj>()
            };

            foreach (InstSchdl instSchdl in listInstSchdl)
            {
                int lateDay = (businessDt - instSchdl.InstDueDt).Days;
                decimal lcAmt = RoundAmt(lateDay * lcRate * instSchdl.InstAmt);

                result.ListInstOverdue.Add(new ResInstOverdueItemObj
                {
                    InstSeqNo = instSchdl.InstSeqNo,
                    InstDueDt = instSchdl.InstDueDt,
                    InstAmt = instSchdl.InstAmt,
                    LateDay = lateDay,
                    LcAmt = lcAmt
                });
                result.TotalInstOverdueAmt += instSchdl.InstAmt;
                result.TotalLcAmt += lcAmt;
            }

            return result;
        }
        #endregion

        #region SUBMIT ACTIVITY
        [Decorate(typeof(TransactionHandler))]
        public virtual async Task<ResSubmitActivityObj> SubmitActivity(ReqSubmitActivityObj req)
        {
            if (req.ActivityResult != CommonConstant.ACTIVITY_RESULT_SUCCESS && req.ActivityResult != CommonConstant.ACTIVITY_RESULT_FAILED)
            {
                string[] arr = { req.ActivityResult };
                throw new AdInsCustomException(ExceptionConstant.ACTIVITY_RESULT_INVALID, arr);
            }

            ResCekTagihanObj tagihan = await CekTagihan(new ReqCekTagihanObj { AgrmntId = req.AgrmntId });
            Agrmnt agrmnt = await iAgrmntTrObService.GetAgrmntForUpdate(tagihan.AgrmntId);

            ColActivity colActivity = new ColActivity
            {
                AgrmntId = agrmnt.AgrmntId,
                ActivityDt = req.ActivityDt.Value.Date,
                ActivityResult = req.ActivityResult,
                Notes = req.Notes
            };

            if (req.ActivityResult == CommonConstant.ACTIVITY_RESULT_SUCCESS)
            {
                decimal totalTagihanAmt = tagihan.TotalInstOverdueAmt + tagihan.TotalLcAmt;
                if (req.PaidAmt != totalTagihanAmt)
                {
                    string[] arr = { totalTagihanAmt.ToString("N2") };
                    throw new AdInsCustomException(ExceptionConstant.PAID_AMT_INVALID, arr);
                }

                DateTime businessDt = await iBusinessDateTrObService.GetBusinessDt();
                List<InstSchdl> listInstSchdl = await iAgrmntTrObService.GetListOverdueInstSchdlForUpdate(agrmnt.AgrmntId, businessDt);

                PayHistH payHistH = new PayHistH
                {
                    AgrmntId = agrmnt.AgrmntId,
                    PostDt = businessDt,
                    ValueDt = req.ActivityDt.Value.Date,
                    TotalPaidAmt = req.PaidAmt.Value
                };

                foreach (InstSchdl instSchdl in listInstSchdl)
                {
                    decimal lcAmt = tagihan.ListInstOverdue.First(x => x.InstSeqNo == instSchdl.InstSeqNo).LcAmt;

                    payHistH.PayHistDs.Add(new PayHistD
                    {
                        InstSeqNo = instSchdl.InstSeqNo,
                        PaymentAllocation = CommonConstant.PAYMENT_ALLOCATION_INST_AMT,
                        Amt = instSchdl.InstAmt
                    });
                    payHistH.PayHistDs.Add(new PayHistD
                    {
                        InstSeqNo = instSchdl.InstSeqNo,
                        PaymentAllocation = CommonConstant.PAYMENT_ALLOCATION_LC,
                        Amt = lcAmt
                    });

                    instSchdl.InstPaidAmt = instSchdl.InstAmt;
                    instSchdl.LcAmt = lcAmt;
                    agrmnt.OsPrincipalAmt -= instSchdl.PrincipalAmt;
                    agrmnt.OsInterestAmt -= instSchdl.InterestAmt;
                }
                repository.Add(payHistH);

                if (listInstSchdl.Last().InstSeqNo == agrmnt.Tenor)
                {
                    agrmnt.ContractStat = CommonConstant.CONTRACT_STAT_RRD;
                    agrmnt.OsPrincipalAmt = 0;
                    agrmnt.OsInterestAmt = 0;
                }

                colActivity.InstPaidAmt = tagihan.TotalInstOverdueAmt;
                colActivity.LcAmt = tagihan.TotalLcAmt;
                colActivity.TotalPaidAmt = req.PaidAmt.Value;
            }

            repository.Add(colActivity);
            await repository.SaveChangesAsync();

            return new ResSubmitActivityObj
            {
                AgrmntId = agrmnt.AgrmntId,
                AgrmntNo = agrmnt.AgrmntNo,
                ActivityResult = colActivity.ActivityResult,
                ContractStat = agrmnt.ContractStat
            };
        }
        #endregion

        #region PRIVATE
        private decimal RoundAmt(decimal amount)
        {
            return Math.Round(amount, 2, MidpointRounding.AwayFromZero);
        }
        #endregion
    }
}
