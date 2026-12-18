using AdIns.DataModel;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AdIns.Template.DataModel.Entities
{
    [Table("REF_ASSET_MASTER")]
    public class RefAssetMaster : BaseEntity
    {
        [Key]
        [Column("REF_ASSET_MASTER_ID")]
        public long RefAssetMasterId { get; set; }

        [Required]
        [StringLength(100)]
        [Column("ASSET_NAME")]
        public string AssetName { get; set; }

        [Required]
        [StringLength(50)]
        [Column("ASSET_CATEGORY")]
        public string AssetCategory { get; set; }

        [Required]
        [Column("ASSET_PRICE", TypeName = "numeric(17,2)")]
        public decimal AssetPrice { get; set; }

        [Required]
        [Column("IS_ACTIVE")]
        public bool IsActive { get; set; }

        [InverseProperty("RefAssetMaster")]
        public virtual ICollection<AgrmntAsset> AgrmntAssets { get; set; } = new List<AgrmntAsset>();
    }
}
