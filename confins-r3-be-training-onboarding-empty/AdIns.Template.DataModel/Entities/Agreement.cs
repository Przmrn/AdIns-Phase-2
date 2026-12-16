using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DataModel.Entities
{
    [Table("agrmnt")]
    public class Agreement
    {
        [Key]
        public long AgreementId { get; set; }
        public long? DebtorId { get; set; }
        public long SalesPersonId { get; set; }
        [StringLength(20)]
        public string AgreementNo { get; set; } = string.Empty;
        public decimal? NtfAmt { get; set; }
        public decimal? DownPaymentAmt { get; set; }
        public int? Tenor { get; set; }
        public decimal? InterestRate { get; set; }
        public decimal? InstallmentAmt { get; set; }
        public DateTime AgreementDt { get; set; }
        [StringLength(5)]
        public string ContractStat { get; set; } = string.Empty;
        public decimal? OtrAmt { get; set; }
        public decimal OsPrincipalAmt { get; set; }
        public decimal OsInterestAmt { get; set; }
        public int GracePeriod { get; set; }

        [ForeignKey(nameof(DebtorId))]
        public virtual Debtor Debtor { get; set; } = null;

        [ForeignKey(nameof(SalesPersonId))]
        public virtual SalesPerson SalesPerson { get; set; } = null;

        public virtual ICollection<AgreementAsset> AgreementAssetItems { get; set; } = new List<AgreementAsset>();

        public virtual ICollection<InstallmentSchedule> InstSchdlItems { get; set; } = new List<InstallmentSchedule>();

        public virtual ICollection<PayHistH> PayHistHItems { get; set; } = new List<PayHistH>();

        public virtual ICollection<ColActivity> ColActivityItems { get; set; } = new List<ColActivity>();
    }
}
