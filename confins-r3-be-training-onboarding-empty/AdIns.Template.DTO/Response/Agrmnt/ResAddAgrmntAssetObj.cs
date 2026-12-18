using AdIns.DataModel.Base;
using AdIns.Foundation.DTO.Response.DMS.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.Agrmnt
{
    public class ResAddAgrmntAssetObj : BaseResponseObj
    {
        public long AgrmntId { get; set; }
        public decimal OtrAmt { get; set; }
        public int TotalAsset { get; set; }
    }
}
