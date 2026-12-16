using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Agreement
{
    public class ReqSimulasiAngsuranObj : BaseRequestObj
    {
        [Required]
        public long? AgreementId { get; set; }
        [Required]
        public decimal? DownPaymentAmt { get; set; }
        [Required]
        public int? Tenor { get; set; }
        [Required]
        public decimal? InterestRate { get; set; }
    }
}
