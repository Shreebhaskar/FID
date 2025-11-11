using Galaxy.APIUtility;
using ITGAdminServiceContract;
using ITGCommonServiceContract;
using Microsoft.AspNetCore.Mvc;
using PaymentInterface.Entity;
using Swashbuckle.AspNetCore.Annotations;

namespace PaymentInterface.Api
{
    [ApiController]
    [Route("admin")]
    public class AdminController : ControllerBase
    {
        private gRPCMetadata _gRPCMetadata;
        public AdminController(IHttpContextAccessor context)
        {
            string token = context.HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            this._gRPCMetadata = new gRPCMetadata(token);
        }
        [HttpPost]
        [Route("getConfigValuesByConfigId")]
        [SwaggerOperation(Tags = new string[] { "AdminPaymentTransaction" }, Summary = "GetConfigValuesByConfigId")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entconfigValueList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> GetConfigValuesByConfigId(entLongData request)
        {
            try
            {
                using var channel = gRPCChannel.GetChannel();
                var client = new PaymentProviderService.PaymentProviderServiceClient(channel);
                entconfigValueList response = await client.GetConfigValuesByConfigIdAsync(request, _gRPCMetadata.metadata);
                return await Task.FromResult(this.GetResponse(response));
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }

        [HttpPost]
        [Route("getListOfConfigMetaDataByConfigIdAndConstant")]
        [SwaggerOperation(Tags = new string[] { "AdminPaymentTransaction" }, Summary = "GetListOfConfigMetaDataByConfigIdAndConstant")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entConfigMetaDataList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> GetListOfConfigMetaDataByConfigIdAndConstant(entIntStringData request)
        {
            try
            {
                using var channel = gRPCChannel.GetChannel();
                var client = new PaymentProviderService.PaymentProviderServiceClient(channel);
                entConfigMetaDataList response = await client.GetListOfConfigMetaDataByConfigIdAndConstantAsync(request, _gRPCMetadata.metadata);
                return await Task.FromResult(this.GetResponse(response));
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }
        [HttpPost]
        [Route("saveProcessLogForPaymentBatch")]
        [SwaggerOperation(Tags = new string[] { "AdminPaymentTransaction" }, Summary = "SaveProcessLogForPaymentBatch")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entConfigMetaDataList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveProcessLogForPaymentBatch(entStringData3 request)
        {
            try
            {
                using var channel = gRPCChannel.GetChannel();
                var client = new PaymentProviderService.PaymentProviderServiceClient(channel);
                entLongData response = await client.SaveProcessLogForPaymentBatchAsync(request, _gRPCMetadata.metadata);
                return await Task.FromResult(this.GetResponse(response));
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }
    }
}
