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
    [Table("COL_ACTIVITY")]
    public class ColActivity : BaseEntity
    {
        [Key]
        [Column("ACTIVITY_ID")]
        public long ActivityId { get; set; }

        [Required]
        [Column("AGRMNT_ID")]
        public long AgrmntId { get; set; }

        [Required]
        [Column("ACTIVITY_DT")]
        public DateTime ActivityDt { get; set; }

        [Required]
        [StringLength(15)]
        [Column("ACTIVITY_RESULT")]
        public string ActivityResult { get; set; }

        [Required]
        [StringLength(200)]
        [Column("NOTES")]
        public string Notes { get; set; }

        [Column("LC_AMT", TypeName = "numeric(17,2)")]
        public decimal? LcAmt { get; set; }

        [Column("TOTAL_PAID_AMT", TypeName = "numeric(17,2)")]
        public decimal? TotalPaidAmt { get; set; }

        [Column("INST_PAID_AMT", TypeName = "numeric(17,2)")]
        public decimal? InstPaidAmt { get; set; }

        [ForeignKey(nameof(AgrmntId))]
        [InverseProperty("ColActivities")]
        public virtual Agrmnt Agrmnt { get; set; }
    }
}
