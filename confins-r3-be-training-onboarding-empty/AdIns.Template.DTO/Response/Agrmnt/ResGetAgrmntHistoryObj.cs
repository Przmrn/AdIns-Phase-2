using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Response.Agrmnt
{
    public class ResGetAgrmntHistoryObj : BaseResponseObj
    {
        public long AgrmntId { get; set; }
        public List<ResInstSchdlItemObj> ListInstSchdl { get; set; }
        public List<ResColActivityItemObj> ListColActivity { get; set; }
    }
}
