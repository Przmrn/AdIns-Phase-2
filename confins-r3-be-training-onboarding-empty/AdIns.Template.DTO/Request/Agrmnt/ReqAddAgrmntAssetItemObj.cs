using AdIns.DataModel.Base;
using NPOI.Util;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Agrmnt
{
    public class ReqAddAgrmntAssetItemObj : BaseRequestObj
    {
        [Required]
        public long? RefAssetMasterId { get; set; }

        [Required]
        [StringLength(100)]
        public string AssetDetailInfo { get; set; }
    }
}
