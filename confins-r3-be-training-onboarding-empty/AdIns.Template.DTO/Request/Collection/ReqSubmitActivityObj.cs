using AdIns.DataModel.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DTO.Request.Collection
{
    public class ReqSubmitActivityObj : BaseRequestObj
    {
        public long AgreementId { get; set; }
        public DateTime? ActivityDt { get; set; }
        public string ActivityResult { get; set; }
        public string Notes { get; set; }
        public decimal? PaidAmt { get; set; }
    }
}
