using AdIns.Core.Service;
using AdIns.DataModel.Rule;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Agreement;
using AdIns.Template.DTO.Response.Agreement;
using AdIns.Template.Interface.TransactionService;
using AdIns.Util.Rule;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class FinancialService : BaseService, IFinancialService
    {
        private readonly TemplateContext context;

        public FinancialService(
            TemplateContext context,
            IHttpContextAccessor httpContextAccessor)
            : base(httpContextAccessor)
        {
            this.context = context;
        }

        public virtual async Task<ResSimulasiAngsuranObj> SimulasiAngsuran(ReqSimulasiAngsuranObj requestObj)
        {
            if (!requestObj.AgreementId.HasValue 
                || !requestObj.DownPaymentAmt.HasValue 
                || !requestObj.Tenor.HasValue 
                || !requestObj.InterestRate.HasValue)
            {
                throw new ArgumentException("Agreement, uang muka, dan tenor harus diisi.");
            }

            int tenor = requestObj.Tenor.Value;
            decimal downPayment = requestObj.DownPaymentAmt.Value;
            decimal interestRate = requestObj.InterestRate.Value;

            if (tenor != 6 && tenor != 12 && tenor != 24 && tenor != 36)
            {
                throw new AdInsCustomException(ExceptionConstant.INVALID_TENOR);
            }

            Agreement agreement = await context.AgreementRows
                .Include(x => x.AgreementAssetItems)
                .ThenInclude(x => x.RefAssetMaster)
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

            if (!agreement.OtrAmt.HasValue || agreement.OtrAmt.Value <= 0m)
            {
                throw new AdInsCustomException(ExceptionConstant.ASSET_REQUIRED);
            }

            AgreementAsset asset = agreement.AgreementAssetItems
                .OrderByDescending(x => x.RefAssetMaster.AssetPrice)
                .ThenBy(x => x.AgreementAssetId)
                .FirstOrDefault();

            if (asset == null)
            {
                throw new AdInsCustomException(ExceptionConstant.ASSET_REQUIRED);
            }

            decimal otr = agreement.OtrAmt.Value;
            if (downPayment < 0m || downPayment >= otr)
            {
                throw new ArgumentException("Downpayment harus lebih kecil dari OTR.");
            }

            ReqDpRuleAgrmntObj ruleInput = new ReqDpRuleAgrmntObj()
            {
                AssetCategory = asset.RefAssetMaster.AssetCategory,
                Tenor = tenor,
                OtrAmt = otr
            };

            RuleObject rule = new RuleObject();
            rule.RuleSetName = CommonConstant.RULE_SET_DP;
            rule.RuleDataObjects.Add(CommonConstant.RULE_OBJ_AGRMNT, ruleInput);
            rule.RuleDataObjects.Add(CommonConstant.RULE_OBJ_RESULT_DP, new ResDpRuleAgrmntObj());

            RequestRuleObject ruleRequest = new RequestRuleObject()
            {
                RequestObject = rule
            };
            ResponseRuleObject ruleResponse = await RuleService.ExecuteRuleSet(ruleRequest);

            if (ruleResponse?.ReturnObject?.RuleDataObjects == null
                || !ruleResponse.ReturnObject.RuleDataObjects.ContainsKey(CommonConstant.RULE_OBJ_RESULT_DP))
            {
                throw new InvalidOperationException("RULE NOT SET");
            }

            object ruleValue = ruleResponse.ReturnObject
                .RuleDataObjects[CommonConstant.RULE_OBJ_RESULT_DP];
            ResDpRuleAgrmntObj resultDp = JsonConvert.DeserializeObject<ResDpRuleAgrmntObj>(JsonConvert.SerializeObject(ruleValue));

            if (resultDp == null || (resultDp.Behaviour != "MIN" && resultDp.Behaviour != "MAX"))
            {
                throw new InvalidOperationException("RULE NOT SET");
            }

            decimal batasDp = otr * resultDp.DpPrcnt / 100m;

            if (resultDp.Behaviour == "MIN" && downPayment < batasDp)
            {
                throw new ArgumentException(
                    $"Uang muka minimal {resultDp.DpPrcnt}% dari harga barang (Rp{batasDp:N0})");
            }

            if (resultDp.Behaviour == "MAX" && downPayment > batasDp)
            {
                throw new ArgumentException(
                    $"Uang muka maksimal {resultDp.DpPrcnt}% dari harga barang (Rp{batasDp:N0})");
            }

            decimal ntf = otr - downPayment;
            decimal totalInterest = ntf * (interestRate / 100m) * (tenor / 12m);
            decimal principalPerMonth = ntf / tenor;
            decimal interestPerMonth = totalInterest / tenor;
            decimal installment = principalPerMonth + interestPerMonth;

            ResSimulasiAngsuranObj response = new ResSimulasiAngsuranObj()
            {
                AgreementId = agreement.AgreementId,
                OtrAmt = otr,
                DownpaymentAmt = downPayment,
                NtfAmt = ntf,
                Tenor = tenor,
                InterestRate = interestRate,
                InstAmt = installment,
                OsPrincipalAmt = ntf,
                OsInterestAmt = totalInterest
            };

            for (int i = 1; i <= tenor; i++)
            {
                decimal remainingPrincipal = ntf - (i * principalPerMonth);
                decimal remainingInterest = totalInterest - (i * interestPerMonth);

                if (i == tenor)
                {
                    remainingPrincipal = 0m;
                    remainingInterest = 0m;
                }

                ResSimulasiAngsuranItemObj item = new ResSimulasiAngsuranItemObj()
                {
                    InstSeqNo = i,
                    InstallmentAmount = installment,
                    PrincipalAmount = principalPerMonth,
                    InterestAmount = interestPerMonth,
                    OSPrincipalAmount = remainingPrincipal,
                    OSInterestAmount = remainingInterest
                };
                response.InstallmentList.Add(item);
            }
            return response;
        }
    }
}
