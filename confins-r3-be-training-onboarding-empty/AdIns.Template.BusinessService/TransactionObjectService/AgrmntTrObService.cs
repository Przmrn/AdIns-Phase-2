using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Response.Agrmnt;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
    public class AgrmntTrObService : BaseService, IAgrmntTrObService
    {
        #region CONSTRUCTOR
        private readonly TemplateContext context;

        public AgrmntTrObService(
            TemplateContext context,
            IHttpContextAccessor httpContextAccessor) : base(httpContextAccessor)
        {
            this.context = context;
        }
        #endregion

        #region GET
        public virtual async Task<List<ResInstSchdlItemObj>> GetListInstSchdlByAgrmntId(long agrmntId)
        {
            return await context.InstSchdl
                .AsNoTracking()
                .Where(x => x.AgrmntId == agrmntId)
                .OrderBy(x => x.InstSeqNo)
                .Select(x => new ResInstSchdlItemObj
                {
                    InstSeqNo = x.InstSeqNo,
                    InstDueDt = x.InstDueDt,
                    PrincipalAmt = x.PrincipalAmt,
                    InterestAmt = x.InterestAmt,
                    InstAmt = x.InstAmt,
                    InstPaidAmt = x.InstPaidAmt
                })
                .ToListAsync();
        }

        public virtual async Task<List<ResColActivityItemObj>> GetListColActivityByAgrmntId(long agrmntId)
        {
            return await context.ColActivity
                .AsNoTracking()
                .Where(x => x.AgrmntId == agrmntId)
                .OrderByDescending(x => x.ActivityDt)
                .Select(x => new ResColActivityItemObj
                {
                    ActivityDt = x.ActivityDt,
                    ActivityResult = x.ActivityResult,
                    TotalPaidAmt = x.TotalPaidAmt,
                    Notes = x.Notes
                })
                .ToListAsync();
        }

        public virtual async Task<string> GetAssetCategoryForRule(long agrmntId)
        {
            return await context.AgrmntAsset
                .AsNoTracking()
                .Where(x => x.AgrmntId == agrmntId)
                .OrderByDescending(x => x.RefAssetMaster.AssetPrice)
                .ThenBy(x => x.AgrmntAssetId)
                .Select(x => x.RefAssetMaster.AssetCategory)
                .FirstOrDefaultAsync();
        }

        public virtual async Task<Debtor> GetDebtorById(long debtorId)
        {
            return await context.Debtor
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.DebtorId == debtorId);
        }

        public virtual async Task<List<string>> GetListAssetInfoByAgrmntId(long agrmntId)
        {
            return await context.AgrmntAsset
                .AsNoTracking()
                .Where(x => x.AgrmntId == agrmntId)
                .OrderBy(x => x.AgrmntAssetId)
                .Select(x => x.RefAssetMaster.AssetName + " - " + x.AssetDetailInfo)
                .ToListAsync();
        }
        #endregion

        #region GET FOR UPDATE
        public virtual async Task<Agrmnt> GetAgrmntForUpdate(long agrmntId)
        {
            return await context.Agrmnt
                .FirstOrDefaultAsync(x => x.AgrmntId == agrmntId);
        }

        public virtual async Task<Agrmnt> GetAgrmntByNoForUpdate(string agrmntNo)
        {
            return await context.Agrmnt
                .FirstOrDefaultAsync(x => x.AgrmntNo == agrmntNo);
        }

        public virtual async Task<InstSchdl> GetNextUnpaidInstSchdlForUpdate(long agrmntId)
        {
            return await context.InstSchdl
                .Where(x => x.AgrmntId == agrmntId && x.InstPaidAmt < x.InstAmt)
                .OrderBy(x => x.InstSeqNo)
                .FirstOrDefaultAsync();
        }

        public virtual async Task<List<InstSchdl>> GetListOverdueInstSchdlForUpdate(long agrmntId, DateTime businessDt)
        {
            return await context.InstSchdl
                .Where(x => x.AgrmntId == agrmntId && x.InstPaidAmt < x.InstAmt && x.InstDueDt <= businessDt)
                .OrderBy(x => x.InstSeqNo)
                .ToListAsync();
        }
        #endregion
    }
}
