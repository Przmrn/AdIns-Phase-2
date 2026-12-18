using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Payment;
using AdIns.Template.DTO.Response.Payment;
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
    public class PaymentTrService : BaseService, IPaymentTrService
    {
        #region CONSTRUCTOR
        private readonly IRepository repository;
        private readonly IAgrmntTrObService iAgrmntTrObService;
        private readonly IBusinessDateTrObService iBusinessDateTrObService;

        public PaymentTrService(
            TemplateContext context,
            IHttpContextAccessor httpContextAccessor,
            Func<BaseDbContext, IRepository> repository,
            IAgrmntTrObService iAgrmntTrObService,
            IBusinessDateTrObService iBusinessDateTrObService) : base(httpContextAccessor)
        {
            this.repository = repository(context);
            this.iAgrmntTrObService = iAgrmntTrObService;
            this.iBusinessDateTrObService = iBusinessDateTrObService;
        }
        #endregion

        #region INPUT PAYMENT
        [Decorate(typeof(TransactionHandler))]
        public virtual async Task<ResInputPaymentObj> InputPayment(ReqInputPaymentObj req)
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

            InstSchdl instSchdl = await iAgrmntTrObService.GetNextUnpaidInstSchdlForUpdate(agrmnt.AgrmntId);
            if (req.PaymentAmt.Value != instSchdl.InstAmt)
            {
                string[] arr = { instSchdl.InstSeqNo.ToString(), instSchdl.InstAmt.ToString("N2") };
                throw new AdInsCustomException(ExceptionConstant.PAYMENT_AMT_INVALID, arr);
            }

            PayHistH payHistH = new PayHistH
            {
                AgrmntId = agrmnt.AgrmntId,
                PostDt = await iBusinessDateTrObService.GetBusinessDt(),
                ValueDt = req.ValueDt.Value.Date,
                TotalPaidAmt = req.PaymentAmt.Value
            };
            payHistH.PayHistDs.Add(new PayHistD
            {
                InstSeqNo = instSchdl.InstSeqNo,
                PaymentAllocation = CommonConstant.PAYMENT_ALLOCATION_INST_AMT,
                Amt = req.PaymentAmt.Value
            });
            repository.Add(payHistH);

            instSchdl.InstPaidAmt = instSchdl.InstAmt;
            agrmnt.OsPrincipalAmt -= instSchdl.PrincipalAmt;
            agrmnt.OsInterestAmt -= instSchdl.InterestAmt;

            if (instSchdl.InstSeqNo == agrmnt.Tenor)
            {
                agrmnt.ContractStat = CommonConstant.CONTRACT_STAT_RRD;
                agrmnt.OsPrincipalAmt = 0;
                agrmnt.OsInterestAmt = 0;
            }

            await repository.SaveChangesAsync();

            return new ResInputPaymentObj
            {
                AgrmntId = agrmnt.AgrmntId,
                AgrmntNo = agrmnt.AgrmntNo,
                InstSeqNo = instSchdl.InstSeqNo,
                ContractStat = agrmnt.ContractStat
            };
        }
        #endregion
    }
}
