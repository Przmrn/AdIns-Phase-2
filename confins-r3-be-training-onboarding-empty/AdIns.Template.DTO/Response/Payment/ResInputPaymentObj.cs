using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.Payment
{
    public class ResInputPaymentObj : BaseResponseObj
    {
        public long AgrmntId { get; set; }
        public string AgrmntNo { get; set; }
        public int InstSeqNo { get; set; }
        public string ContractStat { get; set; }
    }
}
