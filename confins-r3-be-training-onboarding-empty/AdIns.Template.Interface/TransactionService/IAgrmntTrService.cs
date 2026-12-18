using AdIns.Template.DTO.Request.Agrmnt;
using AdIns.Template.DTO.Response.Agrmnt;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionService
{
    public interface IAgrmntTrService
    {
        Task<ResAddAgrmntObj> AddAgrmnt(ReqAddAgrmntObj req);
        Task<ResAddAgrmntAssetObj> AddAgrmntAsset(ReqAddAgrmntAssetObj req);
        Task<ResSimulasiAngsuranObj> SimulasiAngsuran(ReqSimulasiAngsuranObj req);
        Task<ResGetAgrmntHistoryObj> GetAgrmntHistory(ReqGetAgrmntHistoryObj req);
        Task<ResCompleteAgrmntObj> CompleteAgrmnt(ReqCompleteAgrmntObj req);
        Task<ResCreditApprovalObj> CreditApproval(ReqCreditApprovalObj req);
        Task<ResGetInstSchdlPreviewObj> GetInstSchdlPreview(ReqGetInstSchdlPreviewObj req);
        Task<ResGetAgrmntPaymentInfoObj> GetAgrmntPaymentInfo(ReqGetAgrmntPaymentInfoObj req);
    }
}
