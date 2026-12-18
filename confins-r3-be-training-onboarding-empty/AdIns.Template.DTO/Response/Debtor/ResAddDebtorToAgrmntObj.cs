using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.Debtor
{
    public class ResAddDebtorToAgrmntObj : BaseResponseObj
    {
        public long AgrmntId { get; set; }
        public long DebtorId { get; set; }
        public string DebtorNo { get; set; }
    }
}
