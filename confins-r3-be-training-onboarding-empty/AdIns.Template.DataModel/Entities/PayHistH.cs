using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DataModel.Entities
{
    [Table("pay_hist_h")]
    public class PayHistH
    {
        [Key]
        public long PayHistHId { get; set; }
        public long AgrmntId { get; set; }
        public DateTime PostDt { get; set; }
        public DateTime ValueDt { get; set; }
        public decimal TotalPaidAmt { get; set; }

        [ForeignKey(nameof(AgrmntId))]
        public virtual Agreement Agreement { get; set; } = null!;

        public virtual ICollection<PayHistD> PayHistDItems { get; set; } = new List<PayHistD>();
    }
}
