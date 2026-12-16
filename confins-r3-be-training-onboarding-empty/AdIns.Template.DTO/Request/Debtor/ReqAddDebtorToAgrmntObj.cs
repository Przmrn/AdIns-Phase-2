using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Debtor
{
    public class ReqAddDebtorToAgrmntObj : BaseRequestObj
    {
        [Required]
        public long? AgreementId { get; set; }

        [Required]
        [StringLength(100)]
        public string FullName { get; set; }

        [Required]
        [StringLength(20)]
        [RegularExpression(@"^[0-9]+$", ErrorMessage = "IdNo must be numeric.")]
        public string IdNo { get; set; }

        [Required]
        public DateTime? BirthDt { get; set; }

        [Required]
        [RegularExpression("^(Male|Female)$", ErrorMessage = "Gender must be Male or Female.")]
        public string Gender { get; set; }

        [Required]
        [StringLength(100)]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [StringLength(15)]
        public string PhoneNumber { get; set; }

        [Required]
        [StringLength(200)]
        public string Address { get; set; }

        [Required]
        public int? Rt { get; set; }

        [Required]
        public int? Rw { get; set; }

        [Required]
        [StringLength(100)]
        public string Kelurahan { get; set; }

        [Required]
        [StringLength(100)]
        public string Kecamatan { get; set; }

        [Required]
        [StringLength(100)]
        public string City { get; set; }

        [Required]
        [StringLength(10)]
        public string ZipCode { get; set; }

        [Required]
        [StringLength(50)]
        public string Occupation { get; set; }

        [Required]
        public decimal? Income { get; set; }
    }
}
