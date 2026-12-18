using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Agrmnt
{
    public class ReqSimulasiAngsuranObj : BaseRequestObj
    {
        [Required]
        public long? AgrmntId { get; set; }

        [Required]
        public decimal? DownpaymentAmt { get; set; }

        [Required]
        [Range(1, 36)]
        public int? Tenor { get; set; }

        [Required]
        [Range(0, 100)]
        public decimal? InterestRate { get; set; }
    }
}
