using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.Agrmnt
{
    public class ResGetAgrmntPaymentInfoObj : BaseResponseObj
    {
        public long AgrmntId { get; set; }
        public string AgrmntNo { get; set; }
        public string DebtorName { get; set; }
        public decimal InstAmt { get; set; }
        public int NextInstSeqNo { get; set; }
    }
}
