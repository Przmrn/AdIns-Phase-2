using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.Collection
{
    public class ResInstOverdueItemObj
    {
        public int InstSeqNo { get; set; }
        public DateTime InstDueDt { get; set; }
        public decimal InstAmt { get; set; }
        public int LateDay { get; set; }
        public decimal LcAmt { get; set; }
    }
}
