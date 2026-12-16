using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.Collection
{
    public class ResCekTagihanObj : BaseResponseObj
    {
        public long AgreementId { get; set; }
        public string AgreementNo { get; set; }
        public string DebtorName { get; set; }
        public int OverdueDay { get; set; }
        public decimal TotalInstallmentOverdue { get; set; }
        public decimal OsPrincipalAmt { get; set; }
        public decimal TotalLateChargeAmt { get; set; }
    }
}
