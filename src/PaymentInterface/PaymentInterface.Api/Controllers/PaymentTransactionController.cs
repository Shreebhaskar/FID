using Galaxy.APIUtility;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using ITGCommonServiceContract;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using PaymentInterface.Entity;
using Swashbuckle.AspNetCore.Annotations;
using System.Security.Policy;
using System.Web;

namespace PaymentInterface.Api
{
    [ApiController]
    [Route("PaymentTransaction")]
    public class PaymentTransactionController : ControllerBase
    {
        private gRPCMetadata _gRPCMetadata;
        public PaymentTransactionController(IHttpContextAccessor context)
        {
            string token = context.HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            this._gRPCMetadata = new gRPCMetadata(token);
        }
        [HttpPost]
        [Route("createEncryptedPaymentTransactionRequest")]
        [SwaggerOperation(Tags = new string[] { "PaymentTransaction" }, Summary = "CreateEncryptedPaymentTransactionRequest")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateEncryptedPaymentTransactionRequest(entPaymentTransactionRequest request)
        {
            try
            {
                using var channel = gRPCChannel.GetChannel();
                var client = new PaymentTransactionService.PaymentTransactionServiceClient(channel);
                entStringData response = await client.CreateEncryptedPaymentTransactionRequestAsync(request, _gRPCMetadata.metadata);
                return await Task.FromResult(this.GetResponse(response));
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }

        [HttpPost]
        [Route("initiatePayment")]
        [SwaggerOperation(Tags = new string[] { "PaymentTransaction" }, Summary = "InitiatePayment")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entImmigrationPaymentTransactionForPayment))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> InitiatePayment(entStringData request)
        {
            try
            {
                using var channel = gRPCChannel.GetChannel();
                var client = new PaymentTransactionService.PaymentTransactionServiceClient(channel);
                entImmigrationPaymentTransactionForPayment response = await client.InitiatePaymentAsync(request, _gRPCMetadata.metadata);
                return await Task.FromResult(this.GetResponse(response));
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }

        [HttpPost]
        [Route("calculatePaymentTransactionFees")]
        [SwaggerOperation(Tags = new string[] { "PaymentTransaction" }, Summary = "CalculatePaymentTransactionFees")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entImmigrationPaymentTransactionForPayment))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CalculatePaymentTransactionFees(entImmigrationPaymentTransactionForPayment request)
        {
            try
            {
                using var channel = gRPCChannel.GetChannel();
                var client = new PaymentTransactionService.PaymentTransactionServiceClient(channel);
                entImmigrationPaymentTransactionForPayment response = await client.CalculatePaymentTransactionFeesAsync(request, _gRPCMetadata.metadata);
                return await Task.FromResult(this.GetResponse(response));
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }

        [HttpPost]
        [Route("createPaymentTransaction")]
        [SwaggerOperation(Tags = new string[] { "PaymentTransaction" }, Summary = "CreatePaymentTransaction")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entImmigrationPaymentTransactionForPayment))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreatePaymentTransaction(entImmigrationPaymentTransactionForPayment request)
        {
            try
            {
                using var channel = gRPCChannel.GetChannel();
                var client = new PaymentTransactionService.PaymentTransactionServiceClient(channel);
                entImmigrationPaymentTransactionForPayment response = await client.CreatePaymentTransactionAsync(request, _gRPCMetadata.metadata);
                response = await PaymentTransaction.CreatePaymentTransaction(client, response, _gRPCMetadata.metadata);
                return await Task.FromResult(this.GetResponse(response));
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }


        [HttpPost]
        [Route("checkProviderTransactionStatus")]
        [SwaggerOperation(Tags = new string[] { "PaymentTransaction" }, Summary = "CheckProviderTransactionStatus")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entImmigrationPaymentTransactionForPayment))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CheckProviderTransactionStatus(entImmigrationPaymentTransactionForPayment request)
        {
            try
            {
                using var channel = gRPCChannel.GetChannel();
                var client = new PaymentTransactionService.PaymentTransactionServiceClient(channel);
                entImmigrationPaymentTransactionForPayment response = await client.CheckProviderTransactionStatusAsync(request, _gRPCMetadata.metadata);
                response = await PaymentTransaction.CheckProviderTransactionStatus(client, response, _gRPCMetadata.metadata);
                return await Task.FromResult(this.GetResponse(response));
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }

        [HttpPost]
        [Route("cancelPaymentTransaction")]
        [SwaggerOperation(Tags = new string[] { "PaymentTransaction" }, Summary = "CancelPaymentTransaction")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entImmigrationPaymentTransactionForPayment))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CancelPaymentTransaction(entLongData request)
        {
            try
            {
                using var channel = gRPCChannel.GetChannel();
                var client = new PaymentTransactionService.PaymentTransactionServiceClient(channel);
                entImmigrationPaymentTransactionForPayment response = await client.CancelPaymentTransactionAsync(request, _gRPCMetadata.metadata);
                return await Task.FromResult(this.GetResponse(response));
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }

        [HttpPost]
        [Route("openPaymentTransactionByURL")]
        [SwaggerOperation(Tags = new string[] { "PaymentTransaction" }, Summary = "OpenPaymentTransactionByURL")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entImmigrationPaymentTransactionForPayment))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenPaymentTransactionByURL(entStringData request)
        {
            try
            {
                using var channel = gRPCChannel.GetChannel();
                var client = new PaymentTransactionService.PaymentTransactionServiceClient(channel);
                entImmigrationPaymentTransactionForPayment response = await client.OpenPaymentTransactionByURLAsync(request, _gRPCMetadata.metadata);
                return await Task.FromResult(this.GetResponse(response));
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }


        #region MPaisa Response 

        [HttpGet]
        [Route("getmpaisaresponse")]
        [SwaggerOperation(Tags = new[] { "paymenttransaction" }, Summary = "getmpaisaresponse")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entImmigrationPaymentTransactionForPayment))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> GetMapisaPaymentTransactionResponse([FromQuery] string tID = null, [FromQuery] string rID = null, [FromQuery] string rCode = null)
        {
            try
            {
                entImmigrationPaymentTransactionForPayment aentPaymentTransaction = new entImmigrationPaymentTransactionForPayment();
                aentPaymentTransaction.PaymentTransactionNo = tID;
                aentPaymentTransaction.RequestId = Convert.ToInt64(rID);
                aentPaymentTransaction.ResponseCode = rCode;
                Uri myUri = GetAbsoluteUri();
                aentPaymentTransaction.ProviderResponseData = myUri.AbsoluteUri;
                if (aentPaymentTransaction.ResponseCode == "101" || aentPaymentTransaction.ResponseCode == "112")
                {
                    aentPaymentTransaction.PayerMobileNo = HttpUtility.ParseQueryString(myUri.AbsoluteUri).Get("customerphonenumber")??"";
                }
                using var channel1 = gRPCChannel.GetChannel();
                var client = new PaymentTransactionService.PaymentTransactionServiceClient(channel1);
                entImmigrationPaymentTransactionForPayment response = await client.SavePaymentResponseAsync(aentPaymentTransaction, _gRPCMetadata.metadata);
                return await Task.FromResult(Redirect(response.ClientNavigationUrl));
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }
        private Uri GetAbsoluteUri()
        {
            var request = HttpContext.Request;
            UriBuilder uriBuilder = new UriBuilder();
            uriBuilder.Scheme = request.Scheme;
            uriBuilder.Host = request.Host.Host;
            uriBuilder.Path = request.Path.ToString();
            uriBuilder.Query = request.QueryString.ToString();
            return uriBuilder.Uri;
        }

        #endregion

        #region MyCash Response

        [HttpPost]
        [Route("getmycashreponse")]
        [SwaggerOperation(Tags = new[] { "paymenttransaction" }, Summary = "getmycashreponse")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entImmigrationPaymentTransactionForPayment))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> GetMyCashPaymentTransactionResponse(entImmigrationPaymentTransactionForPayment request)
        {
            try
            {
                using var channel1 = gRPCChannel.GetChannel();
                var client = new PaymentTransactionService.PaymentTransactionServiceClient(channel1);
                entImmigrationPaymentTransactionForPayment response = await client.ProcessMyCashPaymentApproveMethodAsync(request, _gRPCMetadata.metadata);
                response = await PaymentTransaction.SavePaymentResponse(client, response, _gRPCMetadata.metadata);
                return await Task.FromResult(this.GetResponse(response));
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region BSP Response

        [HttpPost]
        [Route("getbspresponse/{id}")]
        [SwaggerOperation(Tags = new[] { "paymenttransaction" }, Summary = "getbspreponse")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entImmigrationPaymentTransactionForPayment))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> GetBSPPaymentTransactionResponse([FromForm] BSPResponceMessage request, long id)
        {
            try
            {
                entImmigrationPaymentTransactionForPayment aentPaymentTransaction = new entImmigrationPaymentTransactionForPayment();
                aentPaymentTransaction.ProviderResponseData = JsonConvert.SerializeObject(request);
                aentPaymentTransaction.ProviderTypeValue = "BSPCR"; // This value commonly used for redirect to bsp bl.
                aentPaymentTransaction.PaymentImmigrationTransactionId = id;
                using var channel1 = gRPCChannel.GetChannel();
                var client = new PaymentTransactionService.PaymentTransactionServiceClient(channel1);
                entImmigrationPaymentTransactionForPayment response = await client.SavePaymentResponseAsync(aentPaymentTransaction, _gRPCMetadata.metadata);
                return await Task.FromResult(Redirect(response.ClientNavigationUrl));
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        #endregion

        #region Data For Batch

        [HttpGet]
        [Route("getInProgressPaymentTransaction")]
        [SwaggerOperation(Tags = new string[] { "PaymentTransaction" }, Summary = "GetInProgressPaymentTransaction")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entImmigrationPaymentTransactionForPaymentList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> GetInProgressPaymentTransaction()
        {
            try
            {
                using var channel = gRPCChannel.GetChannel();
                var client = new PaymentTransactionService.PaymentTransactionServiceClient(channel);
                entImmigrationPaymentTransactionForPaymentList response = await client.GetInProgressPaymentTransactionAsync(new Google.Protobuf.WellKnownTypes.Empty(), _gRPCMetadata.metadata);
                return await Task.FromResult(this.GetResponse(response));
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }

        #endregion

        #region Search

        [HttpGet]
        [Route("createImmiPaymentTransactionSearch")]
        [SwaggerOperation(Tags = new string[] {"PaymentTransactionSearch"},Summary = "CreateImmiPaymentTransactionSearch")]
        [ProducesResponseType(StatusCodes.Status200OK,Type = typeof(entImmigrationPaymentTransactionSearch))]
        [ProducesResponseType(StatusCodes.Status400BadRequest,Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateImmiPaymentTransactionSearch()
        {
            try
            {
                using var channel = gRPCChannel.GetChannel();
                var client = new PaymentTransactionService.PaymentTransactionServiceClient(channel);
                entImmigrationPaymentTransactionSearch response = await client.CreateImmiPaymentTransactionSearchAsync(new Google.Protobuf.WellKnownTypes.Empty(), _gRPCMetadata.metadata);
                return await Task.FromResult(this.GetResponse(response));

            }
            catch(Exception e)
            {
                return await Task.FromResult(this.GetResponse(e.Message));
            }
        }
        [HttpPost]
        [Route("searchImmiPaymentTransactionSearch")]
        [SwaggerOperation(Tags = new string[] { "PaymentTransactionSearch" }, Summary = "SearchImmiPaymentTransactionSearch")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entImmigrationPaymentTransactionSearchResult))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SearchImmiPaymentTransactionSearch(entImmigrationPaymentTransactionSearch request)
        {
            try
            {
                using var channel = gRPCChannel.GetChannel();
                var client = new PaymentTransactionService.PaymentTransactionServiceClient(channel);
                entImmigrationPaymentTransactionSearchResult response = await client.SearchImmiPaymentTransactionSearchAsync(request, _gRPCMetadata.metadata);
                return await Task.FromResult(this.GetResponse(response));

            }
            catch (Exception e)
            {
                return await Task.FromResult(this.GetResponse(e.Message));
            }
        }

        [HttpPost]
        [Route("checkImmiPaymentTransactionStatusByManual")]
        [SwaggerOperation(Tags = new string[] { "PaymentTransactionSearch" }, Summary = "CheckImmiPaymentTransactionStatus")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entImmigrationPaymentTransactionForPayment))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CheckImmiPaymentTransactionStatus(entLongData request)
        {
            try
            {
                using var channel = gRPCChannel.GetChannel();
                var client = new PaymentTransactionService.PaymentTransactionServiceClient(channel);
                entImmigrationPaymentTransactionForPayment response = await client.CheckImmiPaymentTransactionStatusAsync(request, _gRPCMetadata.metadata);
                return await Task.FromResult(this.GetResponse(response));

            }
            catch (Exception e)
            {
                return await Task.FromResult(this.GetResponse(e.Message));
            }
        }

        #endregion

        #region If Payment Success from provider but not in application

        [HttpPost]
        [Route("initiatePaymentReceiptIfPaymentSuccessFromProvider")]
        [SwaggerOperation(Tags = new string[] { "PaymentTransaction" }, Summary = "InitiatePaymentReceiptIfPaymentSuccessFromProvider")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entImmigrationPaymentTransactionForPayment))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> InitiatePaymentReceiptIfPaymentSuccessFromProvider(entLongStringData request)
        {
            try
            {
                using var channel = gRPCChannel.GetChannel();
                var client = new PaymentTransactionService.PaymentTransactionServiceClient(channel);
                entImmigrationPaymentTransaction response = await client.InitiatePaymentReceiptIfPaymentSuccessFromProviderAsync(request, _gRPCMetadata.metadata);
                if (response != null && (response.PaymentResponseCodeValue == PaymentTransactionConstant.PaymentResponseStatus.SUCCESS ||
                    response.PaymentResponseCodeValue == PaymentTransactionConstant.PaymentResponseStatus.IN_PROGRESS))
                {
                    await PaymentTransaction.SendResponseToPermitReceiptApi(response.ReceiptURL, response.ReceiptResponse);
                }
                return await Task.FromResult(this.GetResponse(response));
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }

        #endregion
    }
}
