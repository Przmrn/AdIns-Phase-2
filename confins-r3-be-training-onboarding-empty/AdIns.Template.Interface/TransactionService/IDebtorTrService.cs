using AdIns.Template.DTO.Request.Debtor;
using AdIns.Template.DTO.Response.Agreement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionService
{
    public interface IDebtorTrService
    {
        Task<ResAddDebtorToAgrmntObj> AddDebtorToAgrmnt(ReqAddDebtorToAgrmntObj reqObj);
    }
}
