using AdIns.Core.Service;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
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
    public class MasterSequenceTrObService : BaseService, IMasterSequenceTrObService
    {
        #region CONSTRUCTOR
        private readonly TemplateContext context;

        public MasterSequenceTrObService(
            TemplateContext context,
            IHttpContextAccessor httpContextAccessor) : base(httpContextAccessor)
        {
            this.context = context;
        }
        #endregion

        #region GET MASTER SEQUENCE FOR UPDATE
        public virtual async Task<MasterSequence> GetMasterSequenceForUpdate(string masterSeqCode)
        {
            return await context.MasterSequence
                .FirstOrDefaultAsync(x => x.MasterSeqCode == masterSeqCode);
        }
        #endregion
    }
}
