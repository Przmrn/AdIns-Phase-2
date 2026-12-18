using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Collection
{
    public class ReqSubmitActivityObj : BaseRequestObj
    {
        [Required]
        public long? AgrmntId { get; set; }
        [Required]
        public DateTime? ActivityDt { get; set; }
        [Required]
        [StringLength(15)]
        public string ActivityResult { get; set; }
        [Required]
        [StringLength(200)]
        public string Notes { get; set; }
        public decimal? PaidAmt { get; set; }
    }
}
