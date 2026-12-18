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
    [Table("PAY_HIST_D")]
    public class PayHistD : BaseEntity
    {
        [Key]
        [Column("PAY_HIST_D_ID")]
        public long PayHistDId { get; set; }

        [Required]
        [Column("PAY_HIST_H_ID")]
        public long PayHistHId { get; set; }

        [Required]
        [Column("INST_SEQ_NO")]
        public int InstSeqNo { get; set; }

        [Required]
        [StringLength(20)]
        [Column("PAYMENT_ALLOCATION")]
        public string PaymentAllocation { get; set; }

        [Required]
        [Column("AMT", TypeName = "numeric(17,2)")]
        public decimal Amt { get; set; }

        [ForeignKey(nameof(PayHistHId))]
        [InverseProperty("PayHistDs")]
        public virtual PayHistH PayHistH { get; set; }
    }
}
