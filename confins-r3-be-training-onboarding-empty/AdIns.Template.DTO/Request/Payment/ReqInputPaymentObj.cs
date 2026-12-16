using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Payment
{
    public class ReqInputPaymentObj : BaseRequestObj
    {
        public long AgreementId { get; set; }
        public DateTime? ValueDt { get; set; }
        public decimal? PaymentAmt { get; set; }
        public string Notes { get; set; }
    }
}
