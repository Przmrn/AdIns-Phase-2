using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.Collection
{
    public class ResCekTagihanObj : BaseResponseObj
    {
        public long AgrmntId { get; set; }
        public string AgrmntNo { get; set; }
        public string DebtorName { get; set; }
        public int OverdueDay { get; set; }
        public decimal TotalInstOverdueAmt { get; set; }
        public decimal OsPrincipalAmt { get; set; }
        public decimal TotalLcAmt { get; set; }
        public List<ResInstOverdueItemObj> ListInstOverdue { get; set; }
    }
}
