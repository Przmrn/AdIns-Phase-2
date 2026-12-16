using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DataModel.Entities
{
    [Table("agrmnt_asset")]
    public class AgreementAsset
    {
        [Key]
        public long AgreementAssetId { get; set; }
        public long AgreementId { get; set; }
        public long RefAssetMasterId { get; set; }
        [Required]
        [StringLength(100)]
        public string AssetDetailInfo { get; set; } = null!;

        [ForeignKey(nameof(AgreementId))]
        public virtual Agreement Agreement { get; set; } = null!;

        [ForeignKey(nameof(RefAssetMasterId))]
        public virtual RefAssetMaster RefAssetMaster { get; set; } = null!;
    }
}
