using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DataModel.Entities
{
    [Table("inst_schdl")]
    public class InstallmentSchedule
    {
        [Key]
        public long InstSchdlId { get; set; }
        public long AgrmntId { get; set; }
        public int InstSeqNo { get; set; }
        public decimal PrincipalAmt { get; set; }
        public decimal InterestAmt { get; set; }
        public decimal InstAmt { get; set; }
        public decimal InstPaidAmt { get; set; }
        public decimal LcAmt { get; set; }
        public DateTime InstDueDt { get; set; }

        [ForeignKey(nameof(AgrmntId))]
        public virtual Agreement Agreement { get; set; } = null!;
    }
}
