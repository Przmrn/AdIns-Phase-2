using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Agreement
{
    public class ReqAddAgrmntAssetObj : BaseRequestObj
    {
        [Required]
        public long? AgreementId { get; set; }

        [Required]
        [MinLength(1)]
        public List<ReqAddAgrmntAssetItemObj> AssetList { get; set; }
    }

    public class ReqAddAgrmntAssetItemObj
    {
        [Required]
        public long? RefAssetMasterId { get; set; }

        [Required]
        [StringLength(100)]
        public string AssetDetailInfo { get; set; }
    }
}
