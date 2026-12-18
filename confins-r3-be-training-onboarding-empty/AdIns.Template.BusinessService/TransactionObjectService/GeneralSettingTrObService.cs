using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.Interface.TransactionObjectService;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionObjectService
{
    public class GeneralSettingTrObService : BaseService, IGeneralSettingTrObService
    {
        #region CONSTRUCTOR
        private readonly TemplateContext context;

        public GeneralSettingTrObService(
            TemplateContext context,
            IHttpContextAccessor httpContextAccessor) : base(httpContextAccessor)
        {
            this.context = context;
        }
        #endregion

        #region GET LC RATE
        public virtual async Task<decimal> GetLcRate()
        {
            GeneralSetting generalSetting = await context.GeneralSetting
                .AsNoTracking()
                .FirstOrDefaultAsync();
            return decimal.Parse(generalSetting.LcRate, CultureInfo.InvariantCulture);
        }
        #endregion
    }
}
