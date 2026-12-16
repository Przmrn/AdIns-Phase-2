using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Debtor;
using AdIns.Template.DTO.Response.Agreement;
using AdIns.Template.Interface;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class DebtorTrService : BaseService, IDebtorTrService
    {
        private readonly TemplateContext context;
        private readonly IRepository repository;
        private readonly ISequenceService iSequenceService;

        public DebtorTrService(
            TemplateContext context,
            IHttpContextAccessor httpContextAccessor,
            Func<BaseDbContext, IRepository> repository,
            ISequenceService iSequenceService) : base(httpContextAccessor)
        {
            this.context = context;
            this.repository = repository(context);
            this.iSequenceService = iSequenceService;
        }

        [Decorate(typeof(TransactionHandler))]
        public virtual async Task<ResAddDebtorToAgrmntObj> AddDebtorToAgrmnt(ReqAddDebtorToAgrmntObj request)
        {
            if (!request.AgreementId.HasValue ||
                !request.BirthDt.HasValue ||
                !request.Rt.HasValue ||
                !request.Rw.HasValue ||
                !request.Income.HasValue)
            {
                throw new ArgumentException(
                    "AgreementId, BirthDt, Rt, Rw, and Income are required.");
            }

            Agreement agreement = await context.AgreementRows
                .FirstOrDefaultAsync(
                    x => x.AgreementId == request.AgreementId.Value);

            if (agreement == null)
            {
                throw new AdInsCustomException(
                    ExceptionConstant.DATA_NOT_FOUND,
                    new string[] { "Agreement" });
            }

            if (agreement.ContractStat != CommonConstant.CONTRACT_STAT_NEW)
            {
                throw new AdInsCustomException(
                    ExceptionConstant.AGREEMENT_NOT_NEW,
                    new string[] { agreement.ContractStat });
            }

            string debtorNo = await iSequenceService.GenerateNo(
                CommonConstant.SEQUENCE_DEBTOR_NO,
                CommonConstant.PREFIX_DEBTOR_NO,
                null);

            Debtor debtor = new Debtor()
            {
                DebtorNo = debtorNo,
                FullName = request.FullName,
                IdNo = request.IdNo,
                BirthDt = request.BirthDt.Value,
                Gender = request.Gender,
                Email = request.Email,
                PhoneNumber = request.PhoneNumber,
                Address = request.Address,
                Rt = request.Rt.Value,
                Rw = request.Rw.Value,
                Kelurahan = request.Kelurahan,
                Kecamatan = request.Kecamatan,
                City = request.City,
                ZipCode = request.ZipCode,
                Occupation = request.Occupation,
                Income = request.Income.Value
            };

            await repository.AddAsync(debtor);

            agreement.Debtor = debtor;

            await repository.SaveChangesAsync();

            ResAddDebtorToAgrmntObj response = new ResAddDebtorToAgrmntObj()
            {
                AgreementId = agreement.AgreementId,
                DebtorId = debtor.DebtorId,
                DebtorNo = debtor.DebtorNo
            };
            return response;
        }
    }
}
