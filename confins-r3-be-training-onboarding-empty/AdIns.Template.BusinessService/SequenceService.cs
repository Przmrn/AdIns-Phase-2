using AdIns.Core.Service;
using AdIns.DataAccess;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.Interface;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService
{
    public class SequenceService : BaseService, ISequenceService
    {
        private readonly TemplateContext context;
        private readonly IRepository repository;

        public SequenceService(
            TemplateContext context,
            IHttpContextAccessor httpContextAccessor,
            Func<BaseDbContext, IRepository> repositoryFactory) : base(httpContextAccessor)
        {
            this.context = context;
            this.repository = repositoryFactory(context);
        }

        public virtual async Task<string> GenerateNo(string seqCode, string prefix, DateTime? date, int padLength = 5)
        {
            string legacyCode = null;

            if (seqCode == CommonConstant.SEQUENCE_AGRMNT_NO)
            {
                legacyCode = CommonConstant.SEQUENCE_AGRMNT_NO_LEGACY;
            }
            else if (seqCode == CommonConstant.SEQUENCE_DEBTOR_NO)
            {
                legacyCode = CommonConstant.SEQUENCE_DEBTOR_NO_LEGACY;
            }

            MasterSequence sequence = await context.MasterSequenceRows
                .FirstOrDefaultAsync(x => x.MasterSeqCode == seqCode);

            if (sequence == null && !string.IsNullOrEmpty(legacyCode))
            {
                sequence = await context.MasterSequenceRows
                    .FirstOrDefaultAsync(x => x.MasterSeqCode == legacyCode);
            }

            if (sequence == null)
            {
                sequence = new MasterSequence
                {
                    MasterSeqCode = seqCode,
                    SeqNo = 0
                };

                await repository.AddAsync(sequence);
            }

            sequence.SeqNo = (sequence.SeqNo ?? 0) + 1;

            await repository.SaveChangesAsync();

            string datePart = date.HasValue ? date.Value.ToString("yyyyMMdd") : string.Empty;

            return prefix + datePart + sequence.SeqNo.Value.ToString("D" + padLength);
        }
    }
}
