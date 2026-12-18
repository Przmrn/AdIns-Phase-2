using AdIns.DataModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AdIns.Template.DataModel.Entities
{
    [Table("AGRMNT")]
    public class Agrmnt : BaseEntity
    {
        [Key]
        [Column("AGRMNT_ID")]
        public long AgrmntId { get; set; }

        [Column("DEBTOR_ID")]
        public long? DebtorId { get; set; }

        [Required]
        [Column("SALES_PERSON_ID")]
        public long SalesPersonId { get; set; }

        [Required]
        [StringLength(20)]
        [Column("AGRMNT_NO")]
        public string AgrmntNo { get; set; }

        [Column("NTF_AMT", TypeName = "numeric(17,2)")]
        public decimal? NtfAmt { get; set; }

        [Column("DOWNPAYMENT_AMT", TypeName = "numeric(17,2)")]
        public decimal? DownpaymentAmt { get; set; }

        [Column("TENOR")]
        public int? Tenor { get; set; }

        [Column("INTEREST_RATE", TypeName = "numeric(9,6)")]
        public decimal? InterestRate { get; set; }

        [Column("INST_AMT", TypeName = "numeric(17,2)")]
        public decimal? InstAmt { get; set; }

        [Required]
        [Column("AGRMNT_DT", TypeName = "date")]
        public DateTime AgrmntDt { get; set; }

        [Required]
        [StringLength(5)]
        [Column("CONTRACT_STAT")]
        public string ContractStat { get; set; }

        [Column("OTR_AMT", TypeName = "numeric(17,2)")]
        public decimal? OtrAmt { get; set; }

        [Required]
        [Column("OS_PRINCIPAL_AMT", TypeName = "numeric(17,2)")]
        public decimal OsPrincipalAmt { get; set; }

        [Required]
        [Column("OS_INTEREST_AMT", TypeName = "numeric(17,2)")]
        public decimal OsInterestAmt { get; set; }

        [Required]
        [Column("GRACE_PERIOD")]
        public int GracePeriod { get; set; }

        [ForeignKey(nameof(DebtorId))]
        [InverseProperty("Agrmnts")]
        public virtual Debtor Debtor { get; set; }

        [ForeignKey(nameof(SalesPersonId))]
        [InverseProperty("Agrmnts")]
        public virtual SalesPerson SalesPerson { get; set; }

        [InverseProperty("Agrmnt")]
        public virtual ICollection<AgrmntAsset> AgrmntAssets { get; set; } = new List<AgrmntAsset>();

        [InverseProperty("Agrmnt")]
        public virtual ICollection<InstSchdl> InstSchdls { get; set; } = new List<InstSchdl>();

        [InverseProperty("Agrmnt")]
        public virtual ICollection<PayHistH> PayHistHs { get; set; } = new List<PayHistH>();

        [InverseProperty("Agrmnt")]
        public virtual ICollection<ColActivity> ColActivities { get; set; } = new List<ColActivity>();
    }
}
