using AdIns.Template.DTO.Request.Agreement;
using AdIns.Template.DTO.Response.Agreement;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionService
{
    public interface IFinancialService
    {
        Task<ResSimulasiAngsuranObj> SimulasiAngsuran(ReqSimulasiAngsuranObj requestObj);
    }
}