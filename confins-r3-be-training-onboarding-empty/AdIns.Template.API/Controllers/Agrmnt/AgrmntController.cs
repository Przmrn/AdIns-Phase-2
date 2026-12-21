using AdIns.Core.Filter;
using AdIns.DataModel.Base;
using AdIns.Template.DTO.Request.Agrmnt;
using AdIns.Template.DTO.Response.Agrmnt;
using AdIns.Template.Interface.TransactionService;
using DocumentFormat.OpenXml.Office2010.ExcelAc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AdIns.Template.API.Controllers.Agrmnt
{
    [ApiVersion("1")]
    [Route("v{X-Version:apiVersion}/[controller]")]
    [ApiController]
    [AllowAnonymous]
    [ValidateDTO]
    public class AgrmntController : ControllerBase
    {
        #region CONSTRUCTOR
        private readonly IAgrmntTrService iAgrmntTrService;

        public AgrmntController(IAgrmntTrService iAgrmntTrService)
        {
            this.iAgrmntTrService = iAgrmntTrService;
        }
        #endregion

        #region ADD AGRMNT
        [Route("AddAgrmnt")]
        [ProducesResponseType(200, Type = typeof(ResAddAgrmntObj))]
        [ProducesResponseType(500, Type = typeof(BaseResponseObj))]
        [HttpPost]
        [MapToApiVersion("1")]
        public async Task<JsonResult> AddAgrmnt(ReqAddAgrmntObj requestObj)
        {
            ResAddAgrmntObj result = await iAgrmntTrService.AddAgrmnt(requestObj);
            return new JsonResult(result);
        }
        #endregion

        #region ADD AGRMNT ASSET
        [Route("AddAgrmntAsset")]
        [ProducesResponseType(200, Type = typeof(ResAddAgrmntAssetObj))]
        [ProducesResponseType(500, Type = typeof(BaseResponseObj))]
        [HttpPost]
        [MapToApiVersion("1")]
        public async Task<JsonResult> AddAgrmntAsset(ReqAddAgrmntAssetObj requestObj)
        {
            ResAddAgrmntAssetObj result = await iAgrmntTrService.AddAgrmntAsset(requestObj);
            return new JsonResult(result);
        }
        #endregion

        #region SIMULASI ANGSURAN
        [Route("SimulasiAngsuran")]
        [ProducesResponseType(200, Type = typeof(ResSimulasiAngsuranObj))]
        [ProducesResponseType(500, Type = typeof(BaseResponseObj))]
        [HttpPost]
        [MapToApiVersion("1")]
        public async Task<JsonResult> SimulasiAngsuran(ReqSimulasiAngsuranObj requestObj)
        {
            ResSimulasiAngsuranObj result = await iAgrmntTrService.SimulasiAngsuran(requestObj);
            return new JsonResult(result);
        }
        #endregion

        #region COMPLETE AGRMNT
        [Route("CompleteAgrmnt")]
        [ProducesResponseType(200, Type = typeof(ResCompleteAgrmntObj))]
        [ProducesResponseType(500, Type = typeof(BaseResponseObj))]
        [HttpPost]
        [MapToApiVersion("1")]
        public async Task<JsonResult> CompleteAgrmnt(ReqCompleteAgrmntObj requestObj)
        {
            ResCompleteAgrmntObj result = await iAgrmntTrService.CompleteAgrmnt(requestObj);
            return new JsonResult(result);
        }
        #endregion

        #region GET AGRMNT HISTORY
        [Route("GetAgrmntHistory")]
        [ProducesResponseType(200, Type = typeof(ResGetAgrmntHistoryObj))]
        [ProducesResponseType(500, Type = typeof(BaseResponseObj))]
        [HttpPost]
        [MapToApiVersion("1")]
        public async Task<JsonResult> GetAgrmntHistory(ReqGetAgrmntHistoryObj requestObj)
        {
            ResGetAgrmntHistoryObj result = await iAgrmntTrService.GetAgrmntHistory(requestObj);
            return new JsonResult(result);
        }
        #endregion

        #region CREDIT APPROVAL
        [Route("CreditApproval")]
        [ProducesResponseType(200, Type = typeof(ResCreditApprovalObj))]
        [ProducesResponseType(500, Type = typeof(BaseResponseObj))]
        [HttpPost]
        [MapToApiVersion("1")]
        public async Task<JsonResult> CreditApproval(ReqCreditApprovalObj requestObj)
        {
            ResCreditApprovalObj result = await iAgrmntTrService.CreditApproval(requestObj);
            return new JsonResult(result);
        }
        #endregion

        #region GET INST SCHDL PREVIEW
        [Route("GetInstSchdlPreview")]
        [ProducesResponseType(200, Type = typeof(ResGetInstSchdlPreviewObj))]
        [ProducesResponseType(500, Type = typeof(BaseResponseObj))]
        [HttpPost]
        [MapToApiVersion("1")]
        public async Task<JsonResult> GetInstSchdlPreview(ReqGetInstSchdlPreviewObj requestObj)
        {
            ResGetInstSchdlPreviewObj result = await iAgrmntTrService.GetInstSchdlPreview(requestObj);
            return new JsonResult(result);
        }
        #endregion

        #region GET AGRMNT PAYMENT INFO
        [Route("GetAgrmntPaymentInfo")]
        [ProducesResponseType(200, Type = typeof(ResGetAgrmntPaymentInfoObj))]
        [ProducesResponseType(500, Type = typeof(BaseResponseObj))]
        [HttpPost]
        [MapToApiVersion("1")]
        public async Task<JsonResult> GetAgrmntPaymentInfo(ReqGetAgrmntPaymentInfoObj requestObj)
        {
            ResGetAgrmntPaymentInfoObj result = await iAgrmntTrService.GetAgrmntPaymentInfo(requestObj);
            return new JsonResult(result);
        }
        #endregion
    }
}
