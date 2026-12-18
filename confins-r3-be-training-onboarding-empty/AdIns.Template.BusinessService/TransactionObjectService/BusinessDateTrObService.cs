using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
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
    public class BusinessDateTrObService : BaseService, IBusinessDateTrObService
    {
        #region CONSTRUCTOR
        private readonly TemplateContext context;

        public BusinessDateTrObService(
            TemplateContext context,
            IHttpContextAccessor httpContextAccessor) : base(httpContextAccessor)
        {
            this.context = context;
        }
        #endregion

        #region GET BUSINESS DT
        public virtual async Task<DateTime> GetBusinessDt()
        {
            return await context.BusinessDate
                .AsNoTracking()
                .MaxAsync(x => x.BusinessDt);
        }
        #endregion
    }
}
