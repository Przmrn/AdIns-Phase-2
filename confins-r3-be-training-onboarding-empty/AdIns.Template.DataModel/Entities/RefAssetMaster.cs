using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DataModel.Entities
{
    public class RefAssetMaster
    {
        [Key]
        public long RefAssetMasterId { get; set; }

        [Required]
        [StringLength(100)]
        [Column("asset_name", TypeName = "varchar(100)")]
        public string AssetName { get; set; } = null!;

        [Required]
        [StringLength(50)]
        public string AssetCategory { get; set; } = null!;
        public decimal AssetPrice { get; set; }
        public bool IsActive { get; set; }

        public virtual ICollection<AgreementAsset> AgreementAssetItems { get; set; } = new List<AgreementAsset>();
    }
}
