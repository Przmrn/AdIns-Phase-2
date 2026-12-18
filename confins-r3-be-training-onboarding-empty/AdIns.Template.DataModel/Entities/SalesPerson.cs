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
    [Table("SALES_PERSON")]
    public class SalesPerson : BaseEntity
    {
        [Key]
        [Column("SALES_PERSON_ID")]
        public long SalesPersonId { get; set; }

        [Required]
        [StringLength(100)]
        [Column("SALES_PERSON_NAME")]
        public string SalesPersonName { get; set; }

        [Required]
        [StringLength(10)]
        [Column("SALES_NIK")]
        public string SalesNik { get; set; }

        [InverseProperty("SalesPerson")]
        public virtual ICollection<Agrmnt> Agrmnts { get; set; } = new List<Agrmnt>();
    }
}
