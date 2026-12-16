using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DataModel.Entities
{
    public class SalesPerson
    {
        [Key]
        public long SalesPersonId { get; set; }

        [Required]
        [StringLength(100)]
        public string SalesPersonName { get; set; } = null!;

        [Required]
        [StringLength(10)]
        public string SalesNik { get; set; } = null!;

        public virtual ICollection<Agreement> Agreements { get; set; } = new List<Agreement>();
    }
}
