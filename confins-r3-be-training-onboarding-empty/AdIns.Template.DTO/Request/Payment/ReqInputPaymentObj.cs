using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Payment
{
    public class ReqInputPaymentObj : BaseRequestObj
    {
        [Required]
        public long? AgrmntId { get; set; }
        [Required]
        public DateTime? ValueDt { get; set; }
        [Required]
        public decimal? PaymentAmt { get; set; }
    }
}
