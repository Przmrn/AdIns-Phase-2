using AdIns.Template.DTO.Request.Payment;
using AdIns.Template.DTO.Response.Payment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionService
{
    public interface IPaymentTrService
    {
        Task<ResInputPaymentObj> InputPayment(ReqInputPaymentObj req);
    }
}
