using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.Agrmnt
{
    public class ResInstSchdlItemObj
    {
        public int InstSeqNo { get; set; }
        public DateTime InstDueDt { get; set; }
        public decimal PrincipalAmt { get; set; }
        public decimal InterestAmt { get; set; }
        public decimal InstAmt { get; set; }
        public decimal InstPaidAmt { get; set; }
    }
}
