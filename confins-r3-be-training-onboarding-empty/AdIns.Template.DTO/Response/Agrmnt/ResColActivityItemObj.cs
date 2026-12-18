using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.Agrmnt
{
    public class ResColActivityItemObj
    {
        public DateTime ActivityDt { get; set; }
        public string ActivityResult { get; set; }
        public decimal? TotalPaidAmt { get; set; }
        public string Notes { get; set; }
    }
}
