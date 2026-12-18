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
    [Table("MASTER_SEQUENCE")]
    public class MasterSequence : BaseEntity
    {
        [Key]
        [Column("MASTER_SEQUENCE_ID")]
        public long MasterSequenceId { get; set; }

        [Required]
        [StringLength(10)]
        [Column("MASTER_SEQ_CODE")]
        public string MasterSeqCode { get; set; }

        [Required]
        [Column("SEQ_NO")]
        public int SeqNo { get; set; }
    }
}
