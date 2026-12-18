using AdIns.DataModel;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DataModel.Entities
{
    [Table("DEBTOR")]
    public class Debtor : BaseEntity
    {
        [Key]
        [Column("DEBTOR_ID")]
        public long DebtorId { get; set; }

        [Required]
        [StringLength(20)]
        [Column("DEBTOR_NO")]
        public string DebtorNo { get; set; }

        [Required]
        [StringLength(100)]
        [Column("FULL_NAME")]
        public string FullName { get; set; }

        [Required]
        [StringLength(20)]
        [Column("ID_NO")]
        public string IdNo { get; set; }

        [Required]
        [StringLength(200)]
        [Column("ADDRESS")]
        public string Address { get; set; }

        [Required]
        [StringLength(100)]
        [Column("CITY")]
        public string City { get; set; }

        [Required]
        [StringLength(10)]
        [Column("ZIP_CODE")]
        public string ZipCode { get; set; }

        [Required]
        [Column("INCOME", TypeName = "numeric(17,2)")]
        public decimal Income { get; set; }

        [Required]
        [StringLength(15)]
        [Column("PHONE_NUMBER")]
        public string PhoneNumber { get; set; }

        [Required]
        [StringLength(100)]
        [Column("EMAIL")]
        public string Email { get; set; }

        [Required]
        [Column("RT")]
        public int Rt { get; set; }

        [Required]
        [Column("RW")]
        public int Rw { get; set; }

        [Required]
        [StringLength(100)]
        [Column("KELURAHAN")]
        public string Kelurahan { get; set; }

        [Required]
        [StringLength(100)]
        [Column("KECAMATAN")]
        public string Kecamatan { get; set; }

        [Required]
        [Column("BIRTH_DT", TypeName = "date")]
        public DateTime BirthDt { get; set; }

        [Required]
        [StringLength(1)]
        [Column("GENDER", TypeName = "char(1)")]
        public string Gender { get; set; }

        [Required]
        [StringLength(50)]
        [Column("OCCUPATION")]
        public string Occupation { get; set; }

        [InverseProperty("Debtor")]
        public virtual ICollection<Agrmnt> Agrmnts { get; set; } = new List<Agrmnt>();
    }
}
