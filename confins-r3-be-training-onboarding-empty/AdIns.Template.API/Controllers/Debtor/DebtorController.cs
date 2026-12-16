using AdIns.Core.Filter;
using AdIns.DataModel.Base;
using AdIns.Template.DTO.Request.Debtor;
using AdIns.Template.DTO.Response.Agreement;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AdIns.Template.API.Controllers.Debtor
{
    [ApiVersion("1")]
    [Route("v{X-Version:apiVersion}/[controller]")]
    [ApiController]
    public class DebtorController : ControllerBase
    {
        private readonly IDebtorTrService iDebtorTrService;

        public DebtorController(IDebtorTrService iDebtorTrService)
        {
            this.iDebtorTrService = iDebtorTrService;
        }

        [HttpPost]
        [Route("AddDebtorToAgrmnt")]
        [ProducesResponseType(200, Type = typeof(ResAddDebtorToAgrmntObj))]
        [ProducesResponseType(500, Type = typeof(BaseResponseObj))]
        [MapToApiVersion("1")]
        [ValidateDTO]
        public async Task<JsonResult> AddDebtorToAgrmnt(ReqAddDebtorToAgrmntObj requestObj)
        {
            ResAddDebtorToAgrmntObj response = await iDebtorTrService.AddDebtorToAgrmnt(requestObj);
            return new JsonResult(response);
        }
    }
}