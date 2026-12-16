using AdIns.DataModel.Base;
using AdIns.DataModel.Constanta;

namespace AdIns.Template.DTO.Response.Generic
{
    public class ResponseSuccessObj : BaseResponseObj
    {
        public ResponseSuccessObj()
        {
            StatusCode = ResponseConstant.SUCCESS;
            Message = ResponseConstant.SUCCESS_MESSAGE;
            ErrorMessages = null;
        }
    }
}
