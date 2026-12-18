using AdIns.DataModel.Base;
using AdIns.Foundation.DTO.Response.DMS.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.Agrmnt
{
    public class ResCreditApprovalObj : BaseResponseObj
    {
        public long AgrmntId { get; set; }
        public string AgrmntNo { get; set; }
        public string ContractStat { get; set; }
        public int TotalInstSchdl { get; set; }
    }
}
