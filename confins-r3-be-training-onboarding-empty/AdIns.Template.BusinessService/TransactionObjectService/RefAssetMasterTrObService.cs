using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
    public class RefAssetMasterTrObService : BaseService, IRefAssetMasterTrObService
    {
        #region CONSTRUCTOR
        private readonly TemplateContext context;

        public RefAssetMasterTrObService(
            TemplateContext context,
            IHttpContextAccessor httpContextAccessor) : base(httpContextAccessor)
        {
            this.context = context;
        }
        #endregion

        #region GET
        public virtual async Task<RefAssetMaster> GetActiveRefAssetMasterById(long refAssetMasterId)
        {
            return await context.RefAssetMaster
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.RefAssetMasterId == refAssetMasterId && x.IsActive);
        }
        #endregion
    }
}
