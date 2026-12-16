using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DataModel.Entities
{
    [Table("debtor")]
    public class Debtor
    {
        [Key]
        public long DebtorId { get; set; }
        [StringLength(20)]
        public string DebtorNo { get; set; }
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;
        [StringLength(20)]
        public string IdNo { get; set; } = string.Empty;
        [StringLength(200)]
        public string Address { get; set; } = string.Empty;
        [StringLength(100)]
        public string City { get; set; } = string.Empty;
        [StringLength(10)]
        public string ZipCode { get; set; } = string.Empty;
        public decimal Income { get; set; }
        [StringLength(15)]
        public string PhoneNumber { get; set; } = string.Empty;
        [StringLength(100)]
        public string Email { get; set; } = string.Empty;
        public int Rt { get; set; }
        public int Rw { get; set; }
        [StringLength(100)]
        public string Kelurahan { get; set; } = string.Empty;
        [StringLength(100)]
        public string Kecamatan { get; set; } = string.Empty;
        public DateTime BirthDt { get; set; }
        public string Gender { get; set; } = string.Empty;
        [StringLength(50)]
        public string Occupation { get; set; } = string.Empty;

        public virtual ICollection<Agreement> Agreements { get; set; } = new List<Agreement>();
    }
}
