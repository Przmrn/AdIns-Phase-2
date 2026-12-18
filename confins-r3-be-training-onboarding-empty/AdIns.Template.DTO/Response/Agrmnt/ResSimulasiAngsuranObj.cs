using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.Agrmnt
{
    public class ResSimulasiAngsuranObj : BaseResponseObj
    {
        public long AgrmntId { get; set; }
        public decimal OtrAmt { get; set; }
        public decimal DownpaymentAmt { get; set; }
        public decimal NtfAmt { get; set; }
        public int Tenor { get; set; }
        public decimal InterestRate { get; set; }
        public decimal OsInterestAmt { get; set; }
        public decimal InstAmt { get; set; }
        public List<ResInstSchdlSimulasiItemObj> ListInstSchdl { get; set; } = new List<ResInstSchdlSimulasiItemObj>();
    }
}
