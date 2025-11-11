using ApplicationEntity;
using Galaxy.APIUtility;
using Google.Protobuf.WellKnownTypes;
using ITGCommonServiceContract;
using Microsoft.AspNetCore.Mvc;
using PaymentEntityService;
using Swashbuckle.AspNetCore.Annotations;
using System.Net.NetworkInformation;

namespace ExternalPortalAPI.Controllers
{
    [ApiController]
    [Route("ExternalPortal/Payment")]
    public class PaymentController : Controller
    {
        private readonly string Token;
        private gRPCMetadata _gRPCMetadata;
        public PaymentController(IHttpContextAccessor context)
        {
            Token = context.HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            this._gRPCMetadata = new gRPCMetadata(Token);
        }
        [HttpPost]
        [Route("createImmiPaymentGatewayUrl")]
        [SwaggerOperation(Tags = new string[] { "Payment" }, Summary = "CreateImmiPaymentGatewayUrl")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateImmiPaymentGatewayUrl(entPaymentRequestData request)
        {
            try
            {
                using var channel = gRPCChannel.GetChannel("PaymentServiceEndPoint");
                var client = new PaymentService.PaymentServiceClient(channel);
                entStringData response = await client.CreateImmiPaymentGatewayUrlAsync(request, _gRPCMetadata.metadata);
                return await Task.FromResult(this.GetResponse(response));
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }


        [HttpGet]
        [Route("CreateOfflinePaymentTransaction")]
        [SwaggerOperation(Tags = new string[] { "OfflinePaymentTransaction" }, Summary = "CreateOfflinePaymentTransaction")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entOfflinePaymentTransaction))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateOfflinePaymentTransaction()
        {
            try
            {
                using var channel = gRPCChannel.GetChannel("PaymentServiceEndPoint");
                var client = new PaymentService.PaymentServiceClient(channel);
                Empty lempty = new Empty();
                entOfflinePaymentTransaction response = await client.CreateOfflinePaymentTransactionAsync(lempty, _gRPCMetadata.metadata);
                return await Task.FromResult(this.GetResponse(response));
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }

        [HttpPost]
        [Route("SaveOfflinePaymentTransaction")]
        [SwaggerOperation(Tags = new string[] { "OfflinePaymentTransaction" }, Summary = "SaveOfflinePaymentTransaction")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entOfflinePaymentTransaction))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveOfflinePaymentTransaction(entOfflinePaymentTransaction request)
        {
            try
            {
                using var channel = gRPCChannel.GetChannel("PaymentServiceEndPoint");
                var client = new PaymentService.PaymentServiceClient(channel);
                entOfflinePaymentTransaction response = await client.SaveOfflinePaymentTransactionAsync(request, _gRPCMetadata.metadata);
                return await Task.FromResult(this.GetResponse(response));
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }


        [HttpPost]
        [Route("OpenOfflinePaymentTransaction")]
        [SwaggerOperation(Tags = new string[] { "OfflinePaymentTransaction" }, Summary = "OpenOfflinePaymentTransaction")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entOfflinePaymentTransaction))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenOfflinePaymentTransaction(entLongData request)
        {
            try
            {
                using var channel = gRPCChannel.GetChannel("PaymentServiceEndPoint");
                var client = new PaymentService.PaymentServiceClient(channel);
                entOfflinePaymentTransaction response = await client.OpenOfflinePaymentTransactionAsync(request, _gRPCMetadata.metadata);
                return await Task.FromResult(this.GetResponse(response));
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }


        [HttpPost]
        [Route("GeneratePaymentTransactionReceipt")]
        [SwaggerOperation(Tags = new[] { "PaymentReceipt" }, Summary = "GeneratePaymentTransactionReceipt")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> GeneratePaymentTransactionReceipt(entLongStringData aentLongData)
        {
            try
            {
                using var channel = gRPCChannel.GetChannel("PaymentServiceEndPoint");
                var client = new PaymentService.PaymentServiceClient(channel);
                entByteData lentByteData = await client.GeneratePaymentTransactionReceiptAsync(aentLongData, _gRPCMetadata.metadata);
                if (lentByteData.ByteData != null)
                {
                    HttpContext.Response.Headers.Add("Content-Disposition", "attachment; filename=" + lentByteData.FileName);
                    HttpContext.Response.Headers.Add("Access-Control-Expose-Headers", "Content-Disposition");
                    MemoryStream ms = new MemoryStream(lentByteData.ByteData.ToByteArray());
                    return await Task.FromResult(new FileStreamResult(ms, "application/pdf"));
                }
                return null;
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("LoadOnlinePaymentResponseFromURL")]
        [SwaggerOperation(Tags = new string[] { "PaymentTransaction" }, Summary = "LoadOnlinePaymentResponseFromURL")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplicationPaymentDetails))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadOnlinePaymentResponseFromURL(entStringData request)
        {
            try
            {
                using var channel = gRPCChannel.GetChannel("PaymentServiceEndPoint");
                var client = new PaymentService.PaymentServiceClient(channel);
                entPermitApplicationPaymentDetails response = await client.LoadOnlinePaymentResponseFromURLAsync(request, _gRPCMetadata.metadata);
                return await Task.FromResult(this.GetResponse(response));
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }

        [HttpGet]
        [Route("GetPaymentInitialData")]
        [SwaggerOperation(Tags = new[] { "PaymentTransaction" }, Summary = "GetPaymentInitialData")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDDLData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> GetPaymentInitialData()
        {
            try
            {
                using var channel = gRPCChannel.GetChannel("PaymentServiceEndPoint");
                Empty empty = new Empty();
                var client = new PaymentEntityService.PaymentService.PaymentServiceClient(channel);
                entDDLData response = await client.GetPaymentInitialDataAsync(empty, _gRPCMetadata.metadata);
                return await Task.FromResult(this.GetResponse(response));
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }

        [HttpPost]
        [Route("LoadPermitApplicationPaymentDetails")]
        [SwaggerOperation(Tags = new[] { "PaymentTransaction" }, Summary = "LoadPermitApplicationPaymentDetails")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplicationPaymentDetails))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadPermitApplicationPaymentDetails(entLongData aentStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("PaymentServiceEndPoint"))
                {
                    var client1 = new PaymentEntityService.PaymentService.PaymentServiceClient(channel1);
                    Empty empty = new Empty();
                    entPermitApplicationPaymentDetails lentPermitApplicationPaymentDetails = new entPermitApplicationPaymentDetails();
                    lentPermitApplicationPaymentDetails = await client1.LoadPermitApplicationPaymentDetailsAsync(aentStringData, _gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplicationPaymentDetails));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }
    }
}
