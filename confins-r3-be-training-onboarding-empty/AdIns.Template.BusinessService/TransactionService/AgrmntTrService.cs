using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.DataModel.Rule;
using AdIns.DataModel.Workflow.NewModel;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Agrmnt;
using AdIns.Template.DTO.Request.Rule;
using AdIns.Template.DTO.RabbitMQ;
using AdIns.Template.DTO.Response.Agrmnt;
using AdIns.Template.DTO.Response.Rule;
using AdIns.Template.Interface;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using AdIns.Util.Rule;
using AdIns.Util.Setting;
using AdIns.Util.Workflow;
using Decor;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class AgrmntTrService : BaseService, IAgrmntTrService
    {
        #region CONSTRUCTOR
        private readonly IRepository repository;
        private readonly ISalesPersonTrObService iSalesPersonTrObService;
        private readonly IMasterSequenceTrObService iMasterSequenceTrObService;
        private readonly IAgrmntTrObService iAgrmntTrObService;
        private readonly IRefAssetMasterTrObService iRefAssetMasterTrObService;
        private readonly IIntegrationService iIntegrationService;
        private readonly NewWorkflowService newWorkflowService;

        public AgrmntTrService(
            TemplateContext context,
            IHttpContextAccessor httpContextAccessor,
            Func<BaseDbContext, IRepository> repository,
            ISalesPersonTrObService iSalesPersonTrObService,
            IMasterSequenceTrObService iMasterSequenceTrObService,
            IAgrmntTrObService iAgrmntTrObService,
            IRefAssetMasterTrObService iRefAssetMasterTrObService,
            IIntegrationService iIntegrationService,
            NewWorkflowService newWorkflowService) : base(httpContextAccessor)
        {
            this.repository = repository(context);
            this.iSalesPersonTrObService = iSalesPersonTrObService;
            this.iMasterSequenceTrObService = iMasterSequenceTrObService;
            this.iAgrmntTrObService = iAgrmntTrObService;
            this.iRefAssetMasterTrObService = iRefAssetMasterTrObService;
            this.iIntegrationService = iIntegrationService;
            this.newWorkflowService = newWorkflowService;
        }
        #endregion

        #region ADD AGRMNT
        [Decorate(typeof(TransactionHandler))]
        public virtual async Task<ResAddAgrmntObj> AddAgrmnt(ReqAddAgrmntObj req)
        {
            SalesPerson salesPerson = await iSalesPersonTrObService.GetSalesPersonById(req.SalesPersonId.Value);
            if (salesPerson == null)
            {
                string[] arr = { "Sales Person" };
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, arr);
            }

            DateTime agrmntDt = req.AgrmntDt.Value.Date;
            string agrmntNo = await GenerateAgrmntNo(agrmntDt);

            Agrmnt agrmnt = new Agrmnt
            {
                AgrmntNo = agrmntNo,
                AgrmntDt = agrmntDt,
                GracePeriod = req.GracePeriod.Value,
                SalesPersonId = salesPerson.SalesPersonId,
                ContractStat = CommonConstant.CONTRACT_STAT_NEW,
                OsPrincipalAmt = 0,
                OsInterestAmt = 0
            };

            repository.Add(agrmnt);
            await repository.SaveChangesAsync();

            return new ResAddAgrmntObj
            {
                AgrmntId = agrmnt.AgrmntId,
                AgrmntNo = agrmnt.AgrmntNo,
                ContractStat = agrmnt.ContractStat
            };
        }
        #endregion

        #region ADD AGRMNT ASSET
        [Decorate(typeof(TransactionHandler))]
        public virtual async Task<ResAddAgrmntAssetObj> AddAgrmntAsset(ReqAddAgrmntAssetObj req)
        {
            Agrmnt agrmnt = await iAgrmntTrObService.GetAgrmntForUpdate(req.AgrmntId.Value);
            if (agrmnt == null)
            {
                string[] arr = { "Agreement" };
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, arr);
            }

            if (agrmnt.ContractStat != CommonConstant.CONTRACT_STAT_NEW)
            {
                string[] arr = { agrmnt.AgrmntNo };
                throw new AdInsCustomException(ExceptionConstant.AGRMNT_NOT_NEW, arr);
            }

            decimal otrAmt = 0;
            foreach (ReqAddAgrmntAssetItemObj item in req.ListAsset)
            {
                RefAssetMaster refAssetMaster = await iRefAssetMasterTrObService.GetActiveRefAssetMasterById(item.RefAssetMasterId.Value);
                if (refAssetMaster == null)
                {
                    string[] arr = { "Asset " + item.RefAssetMasterId.Value };
                    throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, arr);
                }

                AgrmntAsset agrmntAsset = new AgrmntAsset
                {
                    AgrmntId = agrmnt.AgrmntId,
                    RefAssetMasterId = refAssetMaster.RefAssetMasterId,
                    AssetDetailInfo = item.AssetDetailInfo
                };
                repository.Add(agrmntAsset);

                otrAmt += refAssetMaster.AssetPrice;
            }

            agrmnt.OtrAmt = otrAmt;
            await repository.SaveChangesAsync();

            return new ResAddAgrmntAssetObj
            {
                AgrmntId = agrmnt.AgrmntId,
                OtrAmt = otrAmt,
                TotalAsset = req.ListAsset.Count
            };
        }
        #endregion

        #region SIMULASI ANGSURAN
        public virtual async Task<ResSimulasiAngsuranObj> SimulasiAngsuran(ReqSimulasiAngsuranObj req)
        {
            Agrmnt agrmnt = await GetValidAgrmntForFinancial(req.AgrmntId.Value, req.DownpaymentAmt.Value, req.Tenor.Value);

            ResSimulasiAngsuranObj result = CalculateSimulasiAngsuran(agrmnt.OtrAmt.Value, req.DownpaymentAmt.Value, req.Tenor.Value, req.InterestRate.Value);
            result.AgrmntId = agrmnt.AgrmntId;
            return result;
        }
        #endregion

        #region COMPLETE AGRMNT
        [Decorate(typeof(TransactionHandler))]
        public virtual async Task<ResCompleteAgrmntObj> CompleteAgrmnt(ReqCompleteAgrmntObj req)
        {
            Agrmnt agrmnt = await GetValidAgrmntForFinancial(req.AgrmntId.Value, req.DownpaymentAmt.Value, req.Tenor.Value);

            ResSimulasiAngsuranObj simulasi = CalculateSimulasiAngsuran(agrmnt.OtrAmt.Value, req.DownpaymentAmt.Value, req.Tenor.Value, req.InterestRate.Value);

            agrmnt.DownpaymentAmt = simulasi.DownpaymentAmt;
            agrmnt.NtfAmt = simulasi.NtfAmt;
            agrmnt.Tenor = simulasi.Tenor;
            agrmnt.InterestRate = simulasi.InterestRate;
            agrmnt.InstAmt = simulasi.InstAmt;
            agrmnt.OsPrincipalAmt = simulasi.NtfAmt;
            agrmnt.OsInterestAmt = simulasi.OsInterestAmt;
            agrmnt.ContractStat = CommonConstant.CONTRACT_STAT_PAP;

            await repository.SaveChangesAsync();

            return new ResCompleteAgrmntObj
            {
                AgrmntId = agrmnt.AgrmntId,
                AgrmntNo = agrmnt.AgrmntNo,
                ContractStat = agrmnt.ContractStat,
                InstAmt = agrmnt.InstAmt.Value
            };
        }
        #endregion

        #region GET AGRMNT HISTORY
        public virtual async Task<ResGetAgrmntHistoryObj> GetAgrmntHistory(ReqGetAgrmntHistoryObj req)
        {
            Agrmnt agrmnt = await iAgrmntTrObService.GetAgrmntForUpdate(req.AgrmntId.Value);
            if (agrmnt == null)
            {
                string[] arr = { "Agreement" };
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, arr);
            }

            List<ResInstSchdlItemObj> listInstSchdl = await iAgrmntTrObService.GetListInstSchdlByAgrmntId(agrmnt.AgrmntId);
            List<ResColActivityItemObj> listColActivity = await iAgrmntTrObService.GetListColActivityByAgrmntId(agrmnt.AgrmntId);

            return new ResGetAgrmntHistoryObj
            {
                AgrmntId = agrmnt.AgrmntId,
                ListInstSchdl = listInstSchdl,
                ListColActivity = listColActivity
            };
        }
        #endregion

        #region CREDIT APPROVAL
        [Decorate(typeof(TransactionHandler))]
        public virtual async Task<ResCreditApprovalObj> CreditApproval(ReqCreditApprovalObj req)
        {
            Agrmnt agrmnt = await iAgrmntTrObService.GetAgrmntByNoForUpdate(req.AgreementNo);
            if (agrmnt == null)
            {
                string[] arr = { "Agreement " + req.AgreementNo };
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, arr);
            }

            if (agrmnt.ContractStat != CommonConstant.CONTRACT_STAT_PAP)
            {
                string[] arr = { agrmnt.AgrmntNo };
                throw new AdInsCustomException(ExceptionConstant.AGRMNT_NOT_PAP, arr);
            }

            Debtor debtor = await iAgrmntTrObService.GetDebtorById(agrmnt.DebtorId.Value);

            int totalInstSchdl = 0;
            if (req.Status == CommonConstant.APPROVAL_STATUS_ACC)
            {
                agrmnt.ContractStat = CommonConstant.CONTRACT_STAT_LIVE;
                totalInstSchdl = GenerateInstSchdl(agrmnt);
            }
            else if (req.Status == CommonConstant.APPROVAL_STATUS_REJECT)
            {
                agrmnt.ContractStat = CommonConstant.CONTRACT_STAT_REJ;
            }
            else
            {
                string[] arr = { req.Status };
                throw new AdInsCustomException(ExceptionConstant.APPROVAL_STATUS_INVALID, arr);
            }

            await repository.SaveChangesAsync();

            if (agrmnt.ContractStat == CommonConstant.CONTRACT_STAT_LIVE)
            {
                await SendSlikData(agrmnt, debtor);
            }

            await StartApprovalWorkflow(agrmnt.AgrmntNo, debtor.Email, req.Status);

            return new ResCreditApprovalObj
            {
                AgrmntId = agrmnt.AgrmntId,
                AgrmntNo = agrmnt.AgrmntNo,
                ContractStat = agrmnt.ContractStat,
                TotalInstSchdl = totalInstSchdl
            };
        }
        #endregion

        #region GET INST SCHDL PREVIEW
        public virtual async Task<ResGetInstSchdlPreviewObj> GetInstSchdlPreview(ReqGetInstSchdlPreviewObj req)
        {
            Agrmnt agrmnt = await iAgrmntTrObService.GetAgrmntForUpdate(req.AgrmntId.Value);
            if (agrmnt == null)
            {
                string[] arr = { "Agreement" };
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, arr);
            }

            if (agrmnt.ContractStat != CommonConstant.CONTRACT_STAT_PAP)
            {
                string[] arr = { agrmnt.AgrmntNo };
                throw new AdInsCustomException(ExceptionConstant.AGRMNT_NOT_PAP, arr);
            }

            return new ResGetInstSchdlPreviewObj
            {
                AgrmntId = agrmnt.AgrmntId,
                ListInstSchdl = CalculateInstSchdl(agrmnt)
            };
        }
        #endregion

        #region GET AGRMNT PAYMENT INFO
        public virtual async Task<ResGetAgrmntPaymentInfoObj> GetAgrmntPaymentInfo(ReqGetAgrmntPaymentInfoObj req)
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

            Debtor debtor = await iAgrmntTrObService.GetDebtorById(agrmnt.DebtorId.Value);
            InstSchdl instSchdl = await iAgrmntTrObService.GetNextUnpaidInstSchdlForUpdate(agrmnt.AgrmntId);

            return new ResGetAgrmntPaymentInfoObj
            {
                AgrmntId = agrmnt.AgrmntId,
                AgrmntNo = agrmnt.AgrmntNo,
                DebtorName = debtor.FullName,
                InstAmt = instSchdl.InstAmt,
                NextInstSeqNo = instSchdl.InstSeqNo
            };
        }
        #endregion

        #region PRIVATE
        private async Task<string> GenerateAgrmntNo(DateTime agrmntDt)
        {
            MasterSequence masterSequence = await iMasterSequenceTrObService.GetMasterSequenceForUpdate(CommonConstant.MASTER_SEQ_CODE_AGRMNT_NO);
            masterSequence.SeqNo += 1;

            return CommonConstant.AGRMNT_NO_PREFIX
                + agrmntDt.ToString(CommonConstant.AGRMNT_NO_DATE_FORMAT)
                + masterSequence.SeqNo.ToString(CommonConstant.AGRMNT_NO_SEQ_FORMAT);
        }

        private async Task<Agrmnt> GetValidAgrmntForFinancial(long agrmntId, decimal downpaymentAmt, int tenor)
        {
            Agrmnt agrmnt = await iAgrmntTrObService.GetAgrmntForUpdate(agrmntId);
            if (agrmnt == null)
            {
                string[] arr = { "Agreement" };
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, arr);
            }

            if (agrmnt.ContractStat != CommonConstant.CONTRACT_STAT_NEW)
            {
                string[] arr = { agrmnt.AgrmntNo };
                throw new AdInsCustomException(ExceptionConstant.AGRMNT_NOT_NEW, arr);
            }

            decimal otrAmt = agrmnt.OtrAmt.Value;
            if (downpaymentAmt >= otrAmt)
            {
                string[] arr = { otrAmt.ToString("N0") };
                throw new AdInsCustomException(ExceptionConstant.DP_AMT_INVALID, arr);
            }

            await CheckDpByRule(agrmnt, downpaymentAmt, tenor);

            return agrmnt;
        }

        private async Task CheckDpByRule(Agrmnt agrmnt, decimal downpaymentAmt, int tenor)
        {
            string assetCategory = await iAgrmntTrObService.GetAssetCategoryForRule(agrmnt.AgrmntId);
            decimal otrAmt = agrmnt.OtrAmt.Value;

            ResDpRuleObj resultDp = await GetDpRule(assetCategory, tenor, otrAmt);

            decimal dpPrcnt = resultDp.DpPrcnt;
            string behaviour = resultDp.Behaviour;
            decimal batasDpAmt = otrAmt * dpPrcnt / 100;
            string[] arr = { dpPrcnt.ToString("0.##"), batasDpAmt.ToString("N0") };

            if (behaviour != CommonConstant.RULE_BEHAVIOUR_MIN && behaviour != CommonConstant.RULE_BEHAVIOUR_MAX)
            {
                throw new AdInsCustomException(ExceptionConstant.RULE_NOT_SET, new string[] { });
            }

            if (behaviour == CommonConstant.RULE_BEHAVIOUR_MIN && downpaymentAmt < batasDpAmt)
            {
                throw new AdInsCustomException(ExceptionConstant.DP_AMT_BELOW_MIN, arr);
            }

            if (behaviour == CommonConstant.RULE_BEHAVIOUR_MAX && downpaymentAmt > batasDpAmt)
            {
                throw new AdInsCustomException(ExceptionConstant.DP_AMT_ABOVE_MAX, arr);
            }
        }

        private async Task<ResDpRuleObj> GetDpRule(string assetCategory, int tenor, decimal otrAmt)
        {
            RuleObject ruleObject = new RuleObject();
            ruleObject.RuleSetName = CommonConstant.RULE_SET_DP;

            ruleObject.RuleDataObjects.Add(CommonConstant.RULE_DATA_OBJ_AGRMNT, new ReqDpRuleObj
            {
                AssetCategory = assetCategory,
                Tenor = tenor,
                OtrAmt = otrAmt
            });

            ruleObject.RuleDataObjects.Add(CommonConstant.RULE_DATA_OBJ_RESULT_DP, new ResDpRuleObj { Behaviour = "" });

            RequestRuleObject reqRule = new RequestRuleObject
            {
                RequestObject = ruleObject
            };

            ResponseRuleObject resRule = await RuleService.ExecuteRuleSet(reqRule, false);

            object resultObject = resRule.ReturnObject.RuleDataObjects[CommonConstant.RULE_DATA_OBJ_RESULT_DP];

            ResDpRuleObj result = resultObject.Convert<ResDpRuleObj>();

            return result;
        }

        private ResSimulasiAngsuranObj CalculateSimulasiAngsuran(decimal otrAmt, decimal downpaymentAmt, int tenor, decimal interestRate)
        {
            decimal ntfAmt = otrAmt - downpaymentAmt;
            decimal osInterestAmt = ntfAmt * interestRate / 100 * tenor / 12;
            decimal instAmt = (ntfAmt + osInterestAmt) / tenor;
            decimal principalPerMonth = ntfAmt / tenor;
            decimal interestPerMonth = osInterestAmt / tenor;

            ResSimulasiAngsuranObj result = new ResSimulasiAngsuranObj
            {
                OtrAmt = otrAmt,
                DownpaymentAmt = downpaymentAmt,
                NtfAmt = ntfAmt,
                Tenor = tenor,
                InterestRate = interestRate,
                OsInterestAmt = RoundAmt(osInterestAmt),
                InstAmt = RoundAmt(instAmt)
            };

            for (int i = 1; i <= tenor; i++)
            {
                result.ListInstSchdl.Add(new ResInstSchdlSimulasiItemObj
                {
                    InstSeqNo = i,
                    PrincipalAmount = RoundAmt(principalPerMonth),
                    InterestAmount = RoundAmt(interestPerMonth),
                    InstallmentAmount = RoundAmt(principalPerMonth + interestPerMonth),
                    OsPrincipalAmount = RoundAmt(ntfAmt - (i * principalPerMonth)),
                    OsInterestAmount = RoundAmt(osInterestAmt - (i * interestPerMonth))
                });
            }

            return result;
        }

        private List<ResInstSchdlItemObj> CalculateInstSchdl(Agrmnt agrmnt)
        {
            int tenor = agrmnt.Tenor.Value;
            decimal principalAmt = RoundAmt(agrmnt.NtfAmt.Value / tenor);
            decimal interestAmt = RoundAmt(agrmnt.OsInterestAmt / tenor);

            List<ResInstSchdlItemObj> listInstSchdl = new List<ResInstSchdlItemObj>();
            for (int i = 1; i <= tenor; i++)
            {
                listInstSchdl.Add(new ResInstSchdlItemObj
                {
                    InstSeqNo = i,
                    InstDueDt = agrmnt.AgrmntDt.AddMonths(i),
                    PrincipalAmt = principalAmt,
                    InterestAmt = interestAmt,
                    InstAmt = agrmnt.InstAmt.Value
                });
            }

            return listInstSchdl;
        }

        private int GenerateInstSchdl(Agrmnt agrmnt)
        {
            List<ResInstSchdlItemObj> listInstSchdl = CalculateInstSchdl(agrmnt);
            foreach (ResInstSchdlItemObj item in listInstSchdl)
            {
                InstSchdl instSchdl = new InstSchdl
                {
                    AgrmntId = agrmnt.AgrmntId,
                    InstSeqNo = item.InstSeqNo,
                    PrincipalAmt = item.PrincipalAmt,
                    InterestAmt = item.InterestAmt,
                    InstAmt = item.InstAmt,
                    InstPaidAmt = 0,
                    LcAmt = 0,
                    InstDueDt = item.InstDueDt
                };
                repository.Add(instSchdl);
            }

            return listInstSchdl.Count;
        }

        private async Task SendSlikData(Agrmnt agrmnt, Debtor debtor)
        {
            List<string> listAssetInfo = await iAgrmntTrObService.GetListAssetInfoByAgrmntId(agrmnt.AgrmntId);

            SlikDataObj slikData = new SlikDataObj
            {
                AgreementNumber = agrmnt.AgrmntNo,
                DebtorNumber = debtor.DebtorNo,
                NamaDebtor = debtor.FullName,
                NoKtp = debtor.IdNo,
                Alamat = debtor.Address + " RT " + debtor.Rt.ToString("D3") + "/RW " + debtor.Rw.ToString("D3")
                    + ", Kel. " + debtor.Kelurahan + ", Kec. " + debtor.Kecamatan + ", " + debtor.City + " " + debtor.ZipCode,
                BesarGaji = debtor.Income,
                NomorTelp = debtor.PhoneNumber,
                Email = debtor.Email,
                AssetInfo = string.Join(", ", listAssetInfo),
                AgreementDate = agrmnt.AgrmntDt.ToString("yyyy-MM-dd"),
                Tenor = agrmnt.Tenor.Value,
                InterestRate = agrmnt.InterestRate.Value,
                NtfAmt = agrmnt.NtfAmt.Value,
                InstAmt = agrmnt.InstAmt.Value,
                OsPrincipalAmt = agrmnt.OsPrincipalAmt,
                OsInterestAmt = agrmnt.OsInterestAmt,
                OsInstallmentAmt = agrmnt.OsPrincipalAmt + agrmnt.OsInterestAmt,
                ContractStat = agrmnt.ContractStat
            };

            JsonSerializerSettings jsonSetting = new JsonSerializerSettings
            {
                ContractResolver = new CamelCasePropertyNamesContractResolver()
            };

            IntegrationRabbitMqHandlerObj handlerObj = new IntegrationRabbitMqHandlerObj
            {
                Payload = JsonConvert.SerializeObject(slikData, jsonSetting),
                IntegrationMapCode = CommonConstant.INTEGRATION_MAPPING_CODE_SLIK_OJK,
                SystemFrom = CommonConstant.SYSTEM_FROM,
                TrxNo = agrmnt.AgrmntNo
            };

            await iIntegrationService.SendToRabbitMqDirectForTrxLogging(
                CommonConstant.INTEGRATION_MAPPING_CODE_SLIK_OJK,
                AppConfiguration.AppSetting[CommonConstant.SEND_SLIK_DATA_EXCHANGE_NAME],
                AppConfiguration.AppSetting[CommonConstant.SEND_SLIK_DATA_ROUTE_KEY],
                handlerObj);
        }

        private async Task StartApprovalWorkflow(string agrmntNo, string emailDebtor, string status)
        {
            Dictionary<string, object> workflowParameters = new Dictionary<string, object>();
            workflowParameters.Add(CommonConstant.WF_PARAM_EMAIL_DEBTOR, emailDebtor);
            workflowParameters.Add(CommonConstant.WF_PARAM_AGREEMENT_NO, agrmntNo);
            workflowParameters.Add(CommonConstant.WF_PARAM_STATUS, status);

            CreateInstanceModel model = new CreateInstanceModel
            {
                ProcessKey = CommonConstant.WF_PROCESS_KEY_AGRMNT_ORIGINATION,
                TransactionNo = agrmntNo,
                OfficeCode = CommonConstant.WF_OFFICE_CODE,
                RoleCode = CommonConstant.WF_ROLE_CODE,
                WorkflowParameters = workflowParameters
            };

            await newWorkflowService.CreateWorkflow(model);
        }

        private decimal RoundAmt(decimal amount)
        {
            return Math.Round(amount, 2, MidpointRounding.AwayFromZero);
        }
        #endregion
    }
}
