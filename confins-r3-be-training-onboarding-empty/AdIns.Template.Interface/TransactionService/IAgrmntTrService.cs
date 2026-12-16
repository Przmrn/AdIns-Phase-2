using AdIns.Template.DTO.Request.Agreement;
using AdIns.Template.DTO.Response.Agreement;
using AdIns.Template.DTO.Response.Generic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionService
{
    public interface IAgrmntTrService
    {
        Task<ResAgreementObj> AddAgrmnt(ReqAddAgrmntObj reqObj);
        Task<ResponseSuccessObj> AddAgrmntAsset(ReqAddAgrmntAssetObj reqObj);
        //Task<ResSimulasiAngsuranObj> SimulasiAngsuran(ReqSimulasiAngsuranObj reqObj);
        Task<ResponseSuccessObj> CompleteAgrmnt(ReqCompleteAgrmntObj reqObj);
        Task<ResponseSuccessObj> CreditApproval(ReqCreditApproval reqObj);
    }
}
