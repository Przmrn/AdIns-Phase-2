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
    [Table("PAY_HIST_H")]
    public class PayHistH : BaseEntity
    {
        [Key]
        [Column("PAY_HIST_H_ID")]
        public long PayHistHId { get; set; }

        [Required]
        [Column("AGRMNT_ID")]
        public long AgrmntId { get; set; }

        [Required]
        [Column("POST_DT", TypeName = "date")]
        public DateTime PostDt { get; set; }

        [Required]
        [Column("VALUE_DT", TypeName = "date")]
        public DateTime ValueDt { get; set; }

        [Required]
        [Column("TOTAL_PAID_AMT", TypeName = "numeric(17,2)")]
        public decimal TotalPaidAmt { get; set; }

        [ForeignKey(nameof(AgrmntId))]
        [InverseProperty("PayHistHs")]
        public virtual Agrmnt Agrmnt { get; set; }

        [InverseProperty("PayHistH")]
        public virtual ICollection<PayHistD> PayHistDs { get; set; } = new List<PayHistD>();
    }
}
