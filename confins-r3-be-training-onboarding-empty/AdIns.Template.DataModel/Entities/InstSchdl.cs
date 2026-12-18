using AdIns.DataModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DataModel.Entities
{
    [Table("INST_SCHDL")]
    public class InstSchdl : BaseEntity
    {
        [Key]
        [Column("INST_SCHDL_ID")]
        public long InstSchdlId { get; set; }

        [Required]
        [Column("AGRMNT_ID")]
        public long AgrmntId { get; set; }

        [Required]
        [Column("INST_SEQ_NO")]
        public int InstSeqNo { get; set; }

        [Required]
        [Column("PRINCIPAL_AMT", TypeName = "numeric(17,2)")]
        public decimal PrincipalAmt { get; set; }

        [Required]
        [Column("INTEREST_AMT", TypeName = "numeric(17,2)")]
        public decimal InterestAmt { get; set; }

        [Required]
        [Column("INST_AMT", TypeName = "numeric(17,2)")]
        public decimal InstAmt { get; set; }

        [Required]
        [Column("INST_PAID_AMT", TypeName = "numeric(17,2)")]
        public decimal InstPaidAmt { get; set; }

        [Required]
        [Column("LC_AMT", TypeName = "numeric(17,2)")]
        public decimal LcAmt { get; set; }

        [Required]
        [Column("INST_DUE_DT", TypeName = "date")]
        public DateTime InstDueDt { get; set; }

        [ForeignKey(nameof(AgrmntId))]
        [InverseProperty("InstSchdls")]
        public virtual Agrmnt Agrmnt { get; set; }
    }
}
