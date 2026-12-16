using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.Agreement
{
    public class ResSimulasiAngsuranObj : BaseResponseObj
    {
        public long AgreementId { get; set; }
        public decimal OtrAmt { get; set; }
        public decimal DownpaymentAmt { get; set; }
        public decimal NtfAmt { get; set; }
        public int Tenor { get; set; }
        public decimal InterestRate { get; set; }
        public decimal InstAmt { get; set; }
        public decimal OsPrincipalAmt { get; set; }
        public decimal OsInterestAmt { get; set; }

        public List<ResSimulasiAngsuranItemObj> InstallmentList { get; set; } = new List<ResSimulasiAngsuranItemObj>();
    }

    public class ResSimulasiAngsuranItemObj
    {
        public int InstSeqNo { get; set; }
        public decimal InstallmentAmount { get; set; }
        public decimal PrincipalAmount { get; set; }
        public decimal InterestAmount { get; set; }
        public decimal OSPrincipalAmount { get; set; }
        public decimal OSInterestAmount { get; set; }
    }
}
