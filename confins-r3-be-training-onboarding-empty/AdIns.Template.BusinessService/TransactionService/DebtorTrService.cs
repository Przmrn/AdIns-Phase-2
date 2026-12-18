using AdIns.Core.Service;
using AdIns.Core.Transaction;
using AdIns.DataAccess;
using AdIns.Exp.ExceptionCustomType;
using AdIns.Template.Common;
using AdIns.Template.DataAccess.Context;
using AdIns.Template.DataModel.Entities;
using AdIns.Template.DTO.Request.Debtor;
using AdIns.Template.DTO.Response.Debtor;
using AdIns.Template.Interface.TransactionObjectService;
using AdIns.Template.Interface.TransactionService;
using Decor;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.BusinessService.TransactionService
{
    public class DebtorTrService : BaseService, IDebtorTrService
    {
        #region CONSTRUCTOR
        private readonly IRepository repository;
        private readonly IAgrmntTrObService iAgrmntTrObService;
        private readonly IMasterSequenceTrObService iMasterSequenceTrObService;

        public DebtorTrService(
            TemplateContext context,
            IHttpContextAccessor httpContextAccessor,
            Func<BaseDbContext, IRepository> repository,
            IAgrmntTrObService iAgrmntTrObService,
            IMasterSequenceTrObService iMasterSequenceTrObService) : base(httpContextAccessor)
        {
            this.repository = repository(context);
            this.iAgrmntTrObService = iAgrmntTrObService;
            this.iMasterSequenceTrObService = iMasterSequenceTrObService;
        }
        #endregion

        #region ADD
        [Decorate(typeof(TransactionHandler))]
        public virtual async Task<ResAddDebtorToAgrmntObj> AddDebtorToAgrmnt(ReqAddDebtorToAgrmntObj req)
        {
            Agrmnt agrmnt = await iAgrmntTrObService.GetAgrmntForUpdate(req.AgrmntId.Value);
            if (agrmnt == null)
            {
                string[] arr = { "Agreement" };
                throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, arr);
            }

            if (agrmnt.ContractStat != CommonConstant.CONTRACT_STAT_NEW)
            {
                string[] arr = { agrmnt.AgrmntNo };
                throw new AdInsCustomException(ExceptionConstant.AGRMNT_NOT_NEW, arr);
            }

            string debtorNo = await GenerateDebtorNo();

            Debtor debtor = new Debtor
            {
                DebtorNo = debtorNo,
                FullName = req.FullName,
                IdNo = req.IdNo,
                BirthDt = req.BirthDt.Value.Date,
                Gender = req.Gender,
                Email = req.Email,
                PhoneNumber = req.PhoneNumber,
                Address = req.Address,
                Rt = req.Rt.Value,
                Rw = req.Rw.Value,
                Kelurahan = req.Kelurahan,
                Kecamatan = req.Kecamatan,
                City = req.City,
                ZipCode = req.ZipCode,
                Occupation = req.Occupation,
                Income = req.Income.Value
            };

            repository.Add(debtor);
            agrmnt.Debtor = debtor;
            await repository.SaveChangesAsync();

            return new ResAddDebtorToAgrmntObj
            {
                AgrmntId = agrmnt.AgrmntId,
                DebtorId = debtor.DebtorId,
                DebtorNo = debtor.DebtorNo
            };
        }
        #endregion

        #region PRIVATE
        private async Task<string> GenerateDebtorNo()
        {
            MasterSequence masterSequence = await iMasterSequenceTrObService.GetMasterSequenceForUpdate(CommonConstant.MASTER_SEQ_CODE_DEBTOR_NO);
            masterSequence.SeqNo += 1;

            return CommonConstant.DEBTOR_NO_PREFIX + masterSequence.SeqNo.ToString(CommonConstant.DEBTOR_NO_SEQ_FORMAT);
        }
        #endregion
    }
}
