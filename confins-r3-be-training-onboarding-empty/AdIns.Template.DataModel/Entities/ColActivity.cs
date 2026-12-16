using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DataModel.Entities
{
    [Table("col_activity")]
    public class ColActivity
    {
        [Key]
        public long ActivityId { get; set; }
        public long AgrmntId { get; set; }
        public DateTime ActivityDt { get; set; }
        [Required]
        [StringLength(15)]
        public string ActivityResult { get; set; } = null!;

        [StringLength(200)]
        public string? Notes { get; set; }
        public decimal? LcAmt { get; set; }
        public decimal? TotalPaidAmt { get; set; }
        public decimal? InstPaidAmt { get; set; }

        [ForeignKey(nameof(AgrmntId))]
        public virtual Agreement Agreement { get; set; } = null!;
    }
}
