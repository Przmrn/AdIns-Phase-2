using AdIns.Template.DTO.Request.Payment;
using AdIns.Template.DTO.Response.Generic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionService
{
    public interface IPaymentTrService
    {
        Task<ResponseSuccessObj> InputPayment(ReqInputPaymentObj reqObj);
    }
}
