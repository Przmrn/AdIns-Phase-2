using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.Agrmnt
{
    public class ResCompleteAgrmntObj : BaseResponseObj
    {
        public long AgrmntId { get; set; }
        public string AgrmntNo { get; set; }
        public string ContractStat { get; set; }
        public decimal InstAmt { get; set; }
    }
}
