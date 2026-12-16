using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.Agreement
{
    public class ResDpRuleAgrmntObj : BaseResponseObj
    {
        public decimal DpPrcnt { get; set; }
        public string Behaviour { get; set; }
    }
}
