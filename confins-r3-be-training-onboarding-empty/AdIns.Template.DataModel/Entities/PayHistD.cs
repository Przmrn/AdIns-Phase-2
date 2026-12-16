using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DataModel.Entities
{
    [Table("pay_hist_d")]
    public class PayHistD
    {
        [Key]
        public long PayHistDId { get; set; }
        public long PayHistHId { get; set; }
        public int InstSeqNo { get; set; }
        [Required]
        [StringLength(20)]
        public string PaymentAllocation { get; set; } = null!;
        public decimal Amt { get; set; }

        [ForeignKey(nameof(PayHistHId))]
        public virtual PayHistH PayHistH { get; set; } = null!;
    }
}
