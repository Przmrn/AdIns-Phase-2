using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DataModel.Entities
{
    [Table("business_dt")]
    public class BussinessDt
    {
        [Key]
        public long BusinessDtId { get; set; }
        public DateTime BusinessDt { get; set; }
    }
}
