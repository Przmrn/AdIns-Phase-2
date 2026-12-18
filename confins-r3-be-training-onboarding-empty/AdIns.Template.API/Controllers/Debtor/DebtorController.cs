using AdIns.Core.Filter;
using AdIns.DataModel.Base;
using AdIns.Template.DTO.Request.Debtor;
using AdIns.Template.DTO.Response.Debtor;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AdIns.Template.API.Controllers.Debtor
{
    [ApiVersion("1")]
    [Route("v{X-Version:apiVersion}/[controller]")]
    [ApiController]
    [AllowAnonymous]
    [ValidateDTO]
    public class DebtorController : ControllerBase
    {
        #region CONSTRUCTOR
        private readonly IDebtorTrService iDebtorTrService;

        public DebtorController(IDebtorTrService iDebtorTrService)
        {
            this.iDebtorTrService = iDebtorTrService;
        }
        #endregion

        #region ADD
        [Route("AddDebtorToAgrmnt")]
        [ProducesResponseType(200, Type = typeof(ResAddDebtorToAgrmntObj))]
        [ProducesResponseType(500, Type = typeof(BaseResponseObj))]
        [HttpPost]
        [MapToApiVersion("1")]
        public async Task<JsonResult> AddDebtorToAgrmnt(ReqAddDebtorToAgrmntObj requestObj)
        {
            ResAddDebtorToAgrmntObj result = await iDebtorTrService.AddDebtorToAgrmnt(requestObj);
            return new JsonResult(result);
        }
        #endregion
    }
}
