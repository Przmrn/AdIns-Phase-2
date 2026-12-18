using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Response.Agrmnt;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.Interface.TransactionObjectService
{
    public interface IAgrmntTrObService
    {
        Task<Agrmnt> GetAgrmntForUpdate(long agrmntId);
        Task<Agrmnt> GetAgrmntByNoForUpdate(string agrmntNo);
        Task<List<ResInstSchdlItemObj>> GetListInstSchdlByAgrmntId(long agrmntId);
        Task<List<ResColActivityItemObj>> GetListColActivityByAgrmntId(long agrmntId);
        Task<string> GetAssetCategoryForRule(long agrmntId);
        Task<Debtor> GetDebtorById(long debtorId);
        Task<List<string>> GetListAssetInfoByAgrmntId(long agrmntId);
        Task<InstSchdl> GetNextUnpaidInstSchdlForUpdate(long agrmntId);
        Task<List<InstSchdl>> GetListOverdueInstSchdlForUpdate(long agrmntId, DateTime businessDt);
    }
}
