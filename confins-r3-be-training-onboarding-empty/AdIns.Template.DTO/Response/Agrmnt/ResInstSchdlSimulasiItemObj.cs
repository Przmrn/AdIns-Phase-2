using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.Agrmnt
{
    public class ResInstSchdlSimulasiItemObj
    {
        public int InstSeqNo { get; set; }
        public decimal InstallmentAmount { get; set; }
        public decimal PrincipalAmount { get; set; }
        public decimal InterestAmount { get; set; }
        public decimal OsPrincipalAmount { get; set; }
        public decimal OsInterestAmount { get; set; }
    }
}
