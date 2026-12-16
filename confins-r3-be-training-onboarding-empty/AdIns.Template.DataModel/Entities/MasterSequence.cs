using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DataModel.Entities
{
    public class MasterSequence
    {
        [Key]
        public long MasterSequenceId { get; set; }

        [StringLength(10)]
        public string? MasterSeqCode { get; set; }
        public int? SeqNo { get; set; }
    }
}
