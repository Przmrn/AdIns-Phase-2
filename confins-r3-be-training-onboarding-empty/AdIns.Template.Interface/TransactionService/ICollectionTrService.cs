using AdIns.Template.DTO.Request.Collection;
using AdIns.Template.DTO.Response.Collection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionService
{
    public interface ICollectionTrService
    {
        Task<ResCekTagihanObj> CekTagihan(ReqCekTagihanObj req);
        Task<ResSubmitActivityObj> SubmitActivity(ReqSubmitActivityObj req);
    }
}
