using AdIns.Core.Filter;
using AdIns.DataModel.Base;
using AdIns.Template.DTO.Request.Payment;
using AdIns.Template.DTO.Response.Payment;
using AdIns.Template.Interface.TransactionService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace AdIns.Template.API.Controllers.Payment
{
    [ApiVersion("1")]
    [Route("v{X-Version:apiVersion}/[controller]")]
    [ApiController]
    [AllowAnonymous]
    [ValidateDTO]
    public class PaymentController : ControllerBase
    {
        #region CONSTRUCTOR
        private readonly IPaymentTrService iPaymentTrService;

        public PaymentController(IPaymentTrService iPaymentTrService)
        {
            this.iPaymentTrService = iPaymentTrService;
        }
        #endregion

        #region INPUT PAYMENT
        [Route("InputPayment")]
        [ProducesResponseType(200, Type = typeof(ResInputPaymentObj))]
        [ProducesResponseType(500, Type = typeof(BaseResponseObj))]
        [HttpPost]
        [MapToApiVersion("1")]
        public async Task<JsonResult> InputPayment(ReqInputPaymentObj requestObj)
        {
            ResInputPaymentObj result = await iPaymentTrService.InputPayment(requestObj);
            return new JsonResult(result);
        }
        #endregion
    }
}
