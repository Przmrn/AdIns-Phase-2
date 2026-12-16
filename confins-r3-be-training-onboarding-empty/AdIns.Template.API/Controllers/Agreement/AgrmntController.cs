using AdIns.Core.Filter;
using AdIns.DataModel.Base;
using AdIns.Template.DTO.Request.Agreement;
using AdIns.Template.DTO.Response.Agreement;
using AdIns.Template.DTO.Response.Generic;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AdIns.Template.API.Controllers.Agreement
{
    [ApiVersion("1")]
    [Route("v{X-Version:apiVersion}/[controller]")]
    [ApiController]
    public class AgrmntController : ControllerBase
    {
        private readonly IAgrmntTrService iAgrmntTrService;
        private readonly IFinancialService iFinancialService;

        public AgrmntController(
            IAgrmntTrService iAgrmntTrService,
            IFinancialService iFinancialService)
        {
            this.iAgrmntTrService = iAgrmntTrService;
            this.iFinancialService = iFinancialService;
        }

        [HttpPost]
        [Route("AddAgrmnt")]
        [ProducesResponseType(200, Type = typeof(ResAgreementObj))]
        [ProducesResponseType(500, Type = typeof(BaseResponseObj))]
        [MapToApiVersion("1")]
        [ValidateDTO]
        public async Task<JsonResult> AddAgrmnt(ReqAddAgrmntObj requestObj)
        {
            ResAgreementObj response = await iAgrmntTrService.AddAgrmnt(requestObj);
            return new JsonResult(response);
        }

        [HttpPost]
        [Route("AddAgrmntAsset")]
        [ProducesResponseType(200, Type = typeof(ResponseSuccessObj))]
        [ProducesResponseType(500, Type = typeof(BaseResponseObj))]
        [MapToApiVersion("1")]
        [ValidateDTO]
        public async Task<JsonResult> AddAgrmntAsset(ReqAddAgrmntAssetObj requestObj)
        {
            ResponseSuccessObj response = await iAgrmntTrService.AddAgrmntAsset(requestObj);
            return new JsonResult(response);
        }

        [HttpPost]
        [Route("SimulasiAngsuran")]
        [ProducesResponseType(200, Type = typeof(ResSimulasiAngsuranObj))]
        [ProducesResponseType(500, Type = typeof(BaseResponseObj))]
        [MapToApiVersion("1")]
        [ValidateDTO]
        public async Task<JsonResult> SimulasiAngsuran(ReqSimulasiAngsuranObj requestObj)
        {
            ResSimulasiAngsuranObj response = await iFinancialService.SimulasiAngsuran(requestObj);
            return new JsonResult(response);
        }

        [HttpPost]
        [Route("CompleteAgrmnt")]
        [ProducesResponseType(200, Type = typeof(ResponseSuccessObj))]
        [ProducesResponseType(500, Type = typeof(BaseResponseObj))]
        [MapToApiVersion("1")]
        [ValidateDTO]
        public async Task<JsonResult> CompleteAgrmnt(ReqCompleteAgrmntObj requestObj)
        {
            ResponseSuccessObj response = await iAgrmntTrService.CompleteAgrmnt(requestObj);
            return new JsonResult(response);
        }
    }
}