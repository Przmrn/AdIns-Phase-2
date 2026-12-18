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
    [Table("BUSINESS_DT")]
    public class BusinessDate : BaseEntity
    {
        [Key]
        [Column("BUSINESS_DT_ID")]
        public long BusinessDtId { get; set; }

        [Required]
        [Column("BUSINESS_DT", TypeName = "date")]
        public DateTime BusinessDt { get; set; }
    }
}
