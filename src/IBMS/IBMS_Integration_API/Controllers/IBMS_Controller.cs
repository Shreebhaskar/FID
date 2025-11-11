
using Galaxy.APIUtility;
using Google.Protobuf.WellKnownTypes;
using ITGCommonServiceContract;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Swashbuckle.AspNetCore.Annotations;
using System.Text;
using System.Net.Http.Headers;
using IBMSIntegrationEntity;
using System;
using ITGAdminServiceContract;

namespace IBMS_API
{
    [ApiController]
    public class IBMS_Controller : ControllerBase
    {

        private readonly IHttpContextAccessor _context;
        private readonly string Token;
        private gRPCMetadata gRPCMetadata;
        public const string ADMINSERVICE_ENDPOINT = "";
        public IBMS_Controller(IHttpContextAccessor context)
        {
            Token = context.HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            this.gRPCMetadata = new gRPCMetadata(Token);
        }

        [HttpPost]
        [Route("IBMSIntegrationPost")]
        [SwaggerOperation(Tags = new[] { "IBMS_Integration" }, Summary = "IBMSIntegrationPost")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(string))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> IBMSIntegrationPost(entIDMSAPIInput aentIDMSAPIInput)
        {
            try
            {
                string response = string.Empty;
                response=Common.GetToken(aentIDMSAPIInput);

                var result = JsonConvert.DeserializeObject<AuthenticationResponse>(response);

                HttpHelper.Post(aentIDMSAPIInput.Url, aentIDMSAPIInput.RoutePath, result.Token,aentIDMSAPIInput.Data, ref response);


                return await Task.FromResult(this.GetResponse(response));
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
           
        }

        public class AuthenticationResponse
        {
            public string Token { get; set; }
        }



        [HttpPost]
        [Route("IBMSIntegrationGet")]
        [SwaggerOperation(Tags = new[] { "IBMS_Integration" }, Summary = "IBMSIntegrationGet")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> IBMSIntegrationGet(entIDMSAPIInput aentIDMSAPIInput)
        {
            try
            {
                string response = string.Empty;
                response = Common.GetToken(aentIDMSAPIInput);

                HttpHelper.Post(aentIDMSAPIInput.Url, aentIDMSAPIInput.RoutePath, response,"", ref response);

                entStringData lentStringData = new entStringData();
                lentStringData.Data = response;

                return await Task.FromResult(this.GetResponse(lentStringData));
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }

        }

        [HttpPost]
        [Route("IBMSIntegrationPostTest")]
        [SwaggerOperation(Tags = new[] { "IBMS_Integration_Test" }, Summary = "IBMSIntegrationPostTest")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> AuthenticateIBMSUser(entStringData1 aentStringData1)
        {
            try
            {
                using var Channel = gRPCChannel.GetChannel("IBMSServiceEndPoint");
                var Client = new IBMSIntegrationService.IBMSIntegrationServiceClient(Channel);
                entStringData lentStringData = await Client.AuthenticateIBMSUserAsync(aentStringData1, gRPCMetadata.metadata);
                return await Task.FromResult(this.GetResponse(lentStringData));
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("GetPermitDetails")]
        [SwaggerOperation(Tags = new[] { "IBMS_Integration_Test" }, Summary = "GetPermitDetails")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> GetPermitDetails(entPermitInfoInput aentStringData1)
        {
            try
            {
                using var Channel = gRPCChannel.GetChannel("IBMSServiceEndPoint");
                var Client = new IBMSIntegrationService.IBMSIntegrationServiceClient(Channel);
                entPermitInfo lentStringData = await Client.GetPermitDetailsAsync(aentStringData1, gRPCMetadata.metadata);
                return await Task.FromResult(this.GetResponse(lentStringData));
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }
        [HttpPost]
        [Route("GetPassportList")]
        [SwaggerOperation(Tags = new[] { "IBMS_Integration_Test" }, Summary = "GetPassportList")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entGetListOfPassportInfo))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> GetPassportList(entGetListOfPassportInfoInput aentGetListOfPassportInfoInput)
        {
            try
            {
                using var Channel = gRPCChannel.GetChannel("IBMSServiceEndPoint");
                var Client = new IBMSIntegrationService.IBMSIntegrationServiceClient(Channel);
                entGetListOfPassportInfo lentGetListOfPassportInfo = await Client.GetPassportListAsync(aentGetListOfPassportInfoInput, gRPCMetadata.metadata);
                return await Task.FromResult(this.GetResponse(lentGetListOfPassportInfo));
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        [HttpPost]
        [Route("GetControversialList")]
        [SwaggerOperation(Tags = new[] { "IBMS_Integration_Test" }, Summary = "GetControversialList")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> GetControversialList(entGetActiveControversiallistInput aentGetActiveControversiallistInput)
        {
            try
            {
                using var Channel = gRPCChannel.GetChannel("IBMSServiceEndPoint");
                var Client = new IBMSIntegrationService.IBMSIntegrationServiceClient(Channel);
                entGetActiveControversiallist lentGetActiveControversiallist = await Client.GetControversialListAsync(aentGetActiveControversiallistInput, gRPCMetadata.metadata);
                return await Task.FromResult(this.GetResponse(lentGetActiveControversiallist));
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        [HttpPost]
        [Route("GetTravelHistory")]
        [SwaggerOperation(Tags = new[] { "IBMS_Integration_Test" }, Summary = "GetTravelHistory")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> GetTravelHistory(entTravelhistoryInput aentTravelhistoryInput)
        {
            try
            {
                using var Channel = gRPCChannel.GetChannel("IBMSServiceEndPoint");
                var Client = new IBMSIntegrationService.IBMSIntegrationServiceClient(Channel);
                entTravelhistory lentTravelhistory = await Client.GetTravelHistoryAsync(aentTravelhistoryInput, gRPCMetadata.metadata);
                return await Task.FromResult(this.GetResponse(lentTravelhistory));
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        [HttpPost]
        [Route("CreatePermit")]
        [SwaggerOperation(Tags = new[] { "IBMS_Integration_Test" }, Summary = "CreatePermit")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entCreatePermitApplicationResponse))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreatePermit(entCreatePermitApplicationRequest aentCreatePermitInput)
        {
            try
            {
                using var Channel = gRPCChannel.GetChannel("IBMSServiceEndPoint");
                var Client = new IBMSIntegrationService.IBMSIntegrationServiceClient(Channel);
                entCreatePermitApplicationResponse lentCreatePermit = await Client.CreatePermitApplicationAsync(aentCreatePermitInput, gRPCMetadata.metadata);
                return await Task.FromResult(this.GetResponse(lentCreatePermit));
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        [HttpPost]
        [Route("CheckifPersonLeftCountry")]
        [SwaggerOperation(Tags = new[] { "IBMS_Integration_Test" }, Summary = "CheckifPersonLeftCountry")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CheckifPersonLeftCountry(entLastTravelRecordInput aentLastTravelRecordInput)
        {
            try
            {
                using var Channel = gRPCChannel.GetChannel("IBMSServiceEndPoint");
                var Client = new IBMSIntegrationService.IBMSIntegrationServiceClient(Channel);
                entLastTravelRecord lentLastTravelRecord = await Client.CheckifPersonLeftCountryAsync(aentLastTravelRecordInput, gRPCMetadata.metadata);
                return await Task.FromResult(this.GetResponse(lentLastTravelRecord));
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        [HttpPost]
        [Route("updatePermit")]
        [SwaggerOperation(Tags = new[] { "IBMS_Integration_Test" }, Summary = "updatePermit")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entCreateOrUpdatePermitResponse))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> updatePermit(entCreateOrUpdatePermitRequest aentUpdatePermit)
        {
            try
            {
                using var Channel = gRPCChannel.GetChannel("IBMSServiceEndPoint");
                var Client = new IBMSIntegrationService.IBMSIntegrationServiceClient(Channel);
                entCreateOrUpdatePermitResponse lentCreatePermit = await Client.updatePermitAsync(aentUpdatePermit, gRPCMetadata.metadata);
                return await Task.FromResult(this.GetResponse(lentCreatePermit));
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

    }
}
