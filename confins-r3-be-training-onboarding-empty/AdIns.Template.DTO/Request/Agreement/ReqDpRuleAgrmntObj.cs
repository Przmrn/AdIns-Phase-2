using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Agreement
{
    public class ReqDpRuleAgrmntObj : BaseRequestObj
    {
        public string AssetCategory { get; set; }
        public int Tenor { get; set; }
        public decimal OtrAmt { get; set; }
    }
}
