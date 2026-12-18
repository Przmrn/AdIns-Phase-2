using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Agrmnt
{
    public class ReqAddAgrmntObj : BaseRequestObj
    {
        [Required]
        public DateTime? AgrmntDt { get; set; }

        [Required]
        [Range(1, 5)]
        public int? GracePeriod { get; set; }

        [Required]
        public long? SalesPersonId { get; set; }
    }
}
