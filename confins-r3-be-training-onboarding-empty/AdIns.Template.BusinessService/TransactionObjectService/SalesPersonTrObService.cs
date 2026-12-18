using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;


namespace AdIns.Template.BusinessService.TransactionObjectService
{
    public class SalesPersonTrObService : BaseService, ISalesPersonTrObService
    {
        #region CONSTRUCTOR
        private readonly TemplateContext context;

        public SalesPersonTrObService(
            TemplateContext context,
            IHttpContextAccessor httpContextAccessor) : base(httpContextAccessor)
        {
            this.context = context;
        }
        #endregion

        #region GET
        public virtual async Task<SalesPerson> GetSalesPersonById(long salesPersonId)
        {
            return await context.SalesPerson
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.SalesPersonId == salesPersonId);
        }
        #endregion
    }
}
