using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.Agreement
{
    public class ResAgrmntPaymentInfoObj : BaseResponseObj
    {
        public long AgreementId { get; set; }
        public string AgreementNo { get; set; }
        public string DebtorName { get; set; }
        public decimal MonthlyInstallmentAmount { get; set; }
        public int NextInstallmentSequence { get; set; }
    }
}
