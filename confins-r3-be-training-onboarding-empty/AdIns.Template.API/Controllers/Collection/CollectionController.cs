using AdIns.Core.Filter;
using AdIns.DataModel.Base;
using AdIns.Template.DTO.Request.Collection;
using AdIns.Template.DTO.Response.Collection;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AdIns.Template.API.Controllers.Collection
{
    [ApiVersion("1")]
    [Route("v{X-Version:apiVersion}/[controller]")]
    [ApiController]
    [AllowAnonymous]
    [ValidateDTO]
    public class CollectionController : ControllerBase
    {
        #region CONSTRUCTOR
        private readonly ICollectionTrService iCollectionTrService;

        public CollectionController(ICollectionTrService iCollectionTrService)
        {
            this.iCollectionTrService = iCollectionTrService;
        }
        #endregion

        #region CEK TAGIHAN
        [Route("CekTagihan")]
        [ProducesResponseType(200, Type = typeof(ResCekTagihanObj))]
        [ProducesResponseType(500, Type = typeof(BaseResponseObj))]
        [HttpPost]
        [MapToApiVersion("1")]
        public async Task<JsonResult> CekTagihan(ReqCekTagihanObj requestObj)
        {
            ResCekTagihanObj result = await iCollectionTrService.CekTagihan(requestObj);
            return new JsonResult(result);
        }
        #endregion

        #region SUBMIT ACTIVITY
        [Route("SubmitActivity")]
        [ProducesResponseType(200, Type = typeof(ResSubmitActivityObj))]
        [ProducesResponseType(500, Type = typeof(BaseResponseObj))]
        [HttpPost]
        [MapToApiVersion("1")]
        public async Task<JsonResult> SubmitActivity(ReqSubmitActivityObj requestObj)
        {
            ResSubmitActivityObj result = await iCollectionTrService.SubmitActivity(requestObj);
            return new JsonResult(result);
        }
        #endregion
    }
}
