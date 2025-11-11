using Galaxy.APIUtility;
using Google.Protobuf.WellKnownTypes;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using ITGCommonServiceContract;
using ApplicationEntity;
using CommonEntity;
using ITGAdminServiceContract;
using PermitApplicationEntityService;
using EmployerEntityService;

namespace ExternalPortalAPI
{
    [ApiController]
    [Route("ExternalPortal/WorkPermitAppeal")]
    public class WorkPermitAppealController : ControllerBase
    {
        private readonly IHttpContextAccessor _context;
        private readonly string Token;
        private gRPCMetadata gRPCMetadata;
        public const string ADMINSERVICE_ENDPOINT = "";
        public WorkPermitAppealController(IHttpContextAccessor context)
        {
            Token = context.HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            this.gRPCMetadata = new gRPCMetadata(Token);
        }

        #region Get Token

        [HttpPost]
        [Route("getjwt")]
        [SwaggerOperation(Tags = new[] { "WorkPermit/AppealApplication" }, Summary = "GetJWTforUserAuthorizationEmployer")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> GetJwt(entCredential lentEmployerCredentials)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentAppealServiceEndPoint"))
                {
                    var client1 = new WorkPermitAppealService.WorkPermitAppealServiceClient(channel1);
                    Empty empty = new Empty();
                    entStringData token = await client1.GetJwtAsync(lentEmployerCredentials, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(token));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region  Appeal Application Search

        #region InitialData

        [HttpGet]
        [Route("GetInitialDataAppealApplication")]
        [SwaggerOperation(Tags = new[] { "WorkPermit/AppealApplication" }, Summary = "GetInitialDataAppealApplicationEmployer")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDDLData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> GetInitialDataAppealApplication()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentAppealServiceEndPoint"))
                {
                    var client1 = new WorkPermitAppealService.WorkPermitAppealServiceClient(channel1);
                    Empty empty = new Empty();
                    entDDLData lentDDLData = await client1.GetInitialDataAppealApplicationAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentDDLData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region CreateNewAppealApplicationSearch

        [HttpGet]
        [Route("CreateNewAppealApplicationSearch")]
        [SwaggerOperation(Tags = new[] { "WorkPermit/AppealApplication" }, Summary = "CreateNewAppealApplicationSearchEmployer")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entExternalPermitApplicationSearch))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewAppealApplicationSearch()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentAppealServiceEndPoint"))
                {
                    var client1 = new WorkPermitAppealService.WorkPermitAppealServiceClient(channel1);
                    Empty empty = new Empty();
                    entExternalPermitApplicationSearch lentPermitApplicationSearch = await client1.CreateNewAppealApplicationSearchAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplicationSearch));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region SearchAppealApplication

        [HttpPost]
        [Route("SearchAppealApplication")]
        [SwaggerOperation(Tags = new[] { "WorkPermit/AppealApplication" }, Summary = "SearchAppealApplicationEmployer")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplicationSearchResult))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SearchAppealApplication(entExternalPermitApplicationSearch aentPermitApplicationSearch)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentAppealServiceEndPoint"))
                {
                    var client1 = new WorkPermitAppealService.WorkPermitAppealServiceClient(channel1);
                    entPermitApplicationSearchResult lentPermitApplicationSearchResult = await client1.SearchAppealApplicationAsync(aentPermitApplicationSearch, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplicationSearchResult));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #endregion

        #region Appeal Application

        #region Create Appeal Application

        [HttpPost]
        [Route("CreateNewAppealApplication")]
        [SwaggerOperation(Tags = new[] { "WorkPermit/AppealApplication" }, Summary = "CreateNewAppealApplicationEmployer")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewAppealApplication(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentAppealServiceEndPoint"))
                {
                    var client1 = new WorkPermitAppealService.WorkPermitAppealServiceClient(channel1);
                    Empty empty = new Empty();
                    entPermitApplication lentPermitApplication = await client1.CreateNewAppealApplicationAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region Apply Appeal Application

        [HttpPost]
        [Route("ApplyAppealApplication")]
        [SwaggerOperation(Tags = new[] { "WorkPermit/AppealApplication" }, Summary = "ApplyAppealApplicationEmployer")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ApplyAppealApplication(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentAppealServiceEndPoint"))
                {
                    var client1 = new WorkPermitAppealService.WorkPermitAppealServiceClient(channel1);
                    Empty empty = new Empty();
                    entPermitApplication lentPermitApplication = await client1.ApplyAppealApplicationAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        #endregion

        #region Submit Appeal Application

        [HttpPost]
        [Route("SubmitAppealApplication")]
        [SwaggerOperation(Tags = new[] { "WorkPermit/AppealApplication" }, Summary = "SubmitAppealApplicationEmployer")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SubmitAppealApplication(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentAppealServiceEndPoint"))
                {
                    var client1 = new WorkPermitAppealService.WorkPermitAppealServiceClient(channel1);
                    Empty empty = new Empty();
                    entPermitApplication lentPermitApplication = await client1.SubmitAppealApplicationAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        #endregion

        #region Save Required Info Comments

        [HttpPost]
        [Route("SaveRequiredInfoComments")]
        [SwaggerOperation(Tags = new[] { "WorkPermit/AppealApplication" }, Summary = "SaveRequiredInfoComments")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveRequiredInfoComments(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentAppealServiceEndPoint"))
                {
                    var client1 = new WorkPermitAppealService.WorkPermitAppealServiceClient(channel1);
                    Empty empty = new Empty();
                    entPermitApplication lentPermitApplication = await client1.SaveRequiredInfoCommentsAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        #endregion

        #region Load Appeal Application

        [HttpPost]
        [Route("LoadAppealApplication")]
        [SwaggerOperation(Tags = new[] { "WorkPermit/AppealApplication" }, Summary = "LoadAppealApplicationEmployer")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadAppealApplication(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentAppealServiceEndPoint"))
                {
                    var client1 = new WorkPermitAppealService.WorkPermitAppealServiceClient(channel1);
                    Empty empty = new Empty();
                    entPermitApplication lentPermitApplication = await client1.LoadAppealApplicationAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        [HttpPost]
        [Route("LoadRejectionReason")]
        [SwaggerOperation(Tags = new[] { "WorkPermit/AppealApplication" }, Summary = "LoadRejectionReason")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entListString))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadRejectionReason(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentAppealServiceEndPoint"))
                {
                    var client1 = new WorkPermitAppealService.WorkPermitAppealServiceClient(channel1);
                    Empty empty = new Empty();
                    entListString lentStringData = await client1.LoadRejectionReasonAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStringData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

    }
}
