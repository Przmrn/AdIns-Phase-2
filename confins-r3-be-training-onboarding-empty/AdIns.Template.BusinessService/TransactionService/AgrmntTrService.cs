using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Agreement;
using AdIns.Template.DTO.Response.Agreement;
using AdIns.Template.DTO.Response.Generic;
using AdIns.Template.Interface;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class AgrmntTrService : BaseService, IAgrmntTrService
    {
        private readonly TemplateContext context;
        private readonly IRepository repository;
        private readonly ISequenceService iSequenceService;
        private readonly IFinancialService iFinancialService;

        public AgrmntTrService(
            TemplateContext context,
            IHttpContextAccessor httpContextAccessor,
            Func<BaseDbContext, IRepository> repository,
            ISequenceService iSequenceService,
            IFinancialService iFinancialService) : base(httpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iSequenceService = iSequenceService;
            this.iFinancialService = iFinancialService;
        }

        #region AddAgrmnt
        [Decorate(typeof(TransactionHandler))]
        public virtual async Task<ResAgreementObj> AddAgrmnt(ReqAddAgrmntObj reqObj)
        {
            if (!reqObj.AgreementDt.HasValue ||
                !reqObj.GracePeriod.HasValue ||
                !reqObj.SalesPersonId.HasValue)
            {
                throw new ArgumentException("Agreement date, grace peridom dan sales person harus diisi");
            }

            if (reqObj.GracePeriod.Value < 1 ||
                reqObj.GracePeriod.Value > 5)
            {
                throw new ArgumentException("Grace period harus diantara 1 sampai 5 hari.");
            }

            SalesPerson salesPerson = await context.SalesPersonRows
                .FirstOrDefaultAsync(x => x.SalesPersonId == reqObj.SalesPersonId.Value);

            if (salesPerson == null)
            {
                throw new AdInsCustomException(ExceptionConstant.SALES_PERSON_NOT_FOUND, new string[] { "SalesPerson" });
            }

            string agreementNo = await iSequenceService.GenerateNo(
                CommonConstant.SEQUENCE_AGRMNT_NO,
                CommonConstant.PREFIX_AGRMNT_NO,
                reqObj.AgreementDt.Value);

            Agreement agreement = new Agreement()
            {
                AgreementNo = agreementNo,
                AgreementDt = reqObj.AgreementDt.Value,
                GracePeriod = reqObj.GracePeriod.Value,
                SalesPersonId = salesPerson.SalesPersonId,
                ContractStat = CommonConstant.CONTRACT_STAT_NEW,
                OsPrincipalAmt = 0m,
                OsInterestAmt = 0m
            };

            await repository.AddAsync(agreement);
            await repository.SaveChangesAsync();

            ResAgreementObj response = new ResAgreementObj()
            {
                AgreementId = agreement.AgreementId,
                AgreementNo = agreement.AgreementNo
            };
            return response;
        }
        #endregion

        #region AddAgrmntAsset
        [Decorate(typeof(TransactionHandler))]
        public virtual async Task<ResponseSuccessObj> AddAgrmntAsset(ReqAddAgrmntAssetObj requestObj)
        {
            if (!requestObj.AgreementId.HasValue)
            {
                throw new NotImplementedException();
            }
            if (requestObj.AssetList == null || requestObj.AssetList.Count == 0)
            {
                throw new AdInsCustomException(ExceptionConstant.ASSET_REQUIRED);
            }

            Agreement agreement = await context.AgreementRows
                .Include(x => x.AgreementAssetItems)
                .FirstOrDefaultAsync(x => x.AgreementId == requestObj.AgreementId.Value);

            if (agreement == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new string[] { "Agreement" });
            }

            if (agreement.ContractStat != CommonConstant.CONTRACT_STAT_NEW)
            {
                throw new AdInsCustomException(ExceptionConstant.AGREEMENT_NOT_NEW, new string[] { agreement.ContractStat });
            }

            if (!agreement.DebtorId.HasValue)
            {
                throw new ArgumentException("Lengkapi debtor dulu");
            }

            decimal totalOtrAmt = 0m;
            List<Object> assets = new List<Object>();

            foreach(ReqAddAgrmntAssetItemObj item in requestObj.AssetList)
            {
                if (item == null || !item.RefAssetMasterId.HasValue || string.IsNullOrWhiteSpace(item.AssetDetailInfo))
                {
                    throw new ArgumentException("Jenis asset dan detail harus diisi");
                }

                RefAssetMaster master = await context.RefAssetMasterRows.FirstOrDefaultAsync(x => x.RefAssetMasterId == item.RefAssetMasterId.Value && x.IsActive);
                if (master == null)
                {
                    throw new AdInsCustomException(ExceptionConstant.ASSET_MASTER_NOT_FOUND, new string[] { "AssetMaster" });
                }

                AgreementAsset asset = new AgreementAsset()
                {
                    AgreementId = agreement.AgreementId,
                    RefAssetMasterId = master.RefAssetMasterId,
                    AssetDetailInfo = item.AssetDetailInfo
                };
                assets.Add(asset);
                totalOtrAmt += master.AssetPrice;
            }
            if (agreement.AgreementAssetItems.Count > 0)
            {
                repository.RemoveRange(agreement.AgreementAssetItems.ToList<object>());
            }
            await repository.AddRangeAsync(assets);
            agreement.OtrAmt = totalOtrAmt;
            await repository.SaveChangesAsync();
            return new ResponseSuccessObj();
        }
        #endregion

        #region CompleteAgrmnt
        [Decorate(typeof(TransactionHandler))]
        public virtual async Task<ResponseSuccessObj> CompleteAgrmnt(ReqCompleteAgrmntObj requestObj)
        {
            ReqSimulasiAngsuranObj simulasiAngsuran = new ReqSimulasiAngsuranObj()
            {
                AgreementId = requestObj.AgreementId,
                DownPaymentAmt = requestObj.DownpaymentAmt,
                Tenor = requestObj.Tenor,
                InterestRate = requestObj.InterestRate
            };

            ResSimulasiAngsuranObj result = await iFinancialService.SimulasiAngsuran(simulasiAngsuran);

            Agreement agreement = await context.AgreementRows
                .FirstOrDefaultAsync(x => x.AgreementId == result.AgreementId);

            if (agreement == null)
            {
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new string[] { "Agreement" });
            }

            agreement.OtrAmt = result.OtrAmt;
            agreement.DownPaymentAmt = result.DownpaymentAmt;
            agreement.NtfAmt = result.NtfAmt;
            agreement.Tenor = result.Tenor;
            agreement.InterestRate = result.InterestRate;
            agreement.InstallmentAmt = result.InstAmt;
            agreement.OsPrincipalAmt = result.OsPrincipalAmt;
            agreement.OsInterestAmt = result.OsInterestAmt;
            agreement.ContractStat = CommonConstant.CONTRACT_STAT_PAP;

            await repository.SaveChangesAsync();
            return new ResponseSuccessObj();
        }
        #endregion

        public virtual Task<ResponseSuccessObj> CreditApproval(ReqCreditApproval requestObj)
        {
            throw new NotImplementedException();
        }
    }
}
