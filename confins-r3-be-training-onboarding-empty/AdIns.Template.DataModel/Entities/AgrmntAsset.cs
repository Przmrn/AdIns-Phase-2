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
    [Table("AGRMNT_ASSET")]
    public class AgrmntAsset : BaseEntity
    {
        [Key]
        [Column("AGRMNT_ASSET_ID")]
        public long AgrmntAssetId { get; set; }

        [Required]
        [Column("AGRMNT_ID")]
        public long AgrmntId { get; set; }

        [Required]
        [Column("REF_ASSET_MASTER_ID")]
        public long RefAssetMasterId { get; set; }

        [Required]
        [StringLength(100)]
        [Column("ASSET_DETAIL_INFO")]
        public string AssetDetailInfo { get; set; }

        [ForeignKey(nameof(AgrmntId))]
        [InverseProperty("AgrmntAssets")]
        public virtual Agrmnt Agrmnt { get; set; }

        [ForeignKey(nameof(RefAssetMasterId))]
        [InverseProperty("AgrmntAssets")]
        public virtual RefAssetMaster RefAssetMaster { get; set; }
    }
}
