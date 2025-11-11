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
using IndividualEntityService;

namespace ExternalPortalAPI
{
    [ApiController]
    [Route("ExternalPortal/IndividualAppealApplication")]
    public class IndividualAppealApplicationController : ControllerBase
    {
        private readonly IHttpContextAccessor _context;
        private readonly string Token;
        private gRPCMetadata gRPCMetadata;
        public const string ADMINSERVICE_ENDPOINT = "";
        public IndividualAppealApplicationController(IHttpContextAccessor context)
        {
            Token = context.HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            this.gRPCMetadata = new gRPCMetadata(Token);
        }

        #region Get Token

        [HttpPost]
        [Route("getjwt")]
        [SwaggerOperation(Tags = new[] { "Individual/AppealApplication" }, Summary = "GetJWTforUserAuthorizationIndividual")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> GetJwt(entCredential lentEmployerCredentials)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("IndividualAppealServiceEndPoint"))
                {
                    var client1 = new IndividualAppealService.IndividualAppealServiceClient(channel1);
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
        [Route("GetInitialDataInvestorAppealApplication")]
        [SwaggerOperation(Tags = new[] { "Individual/AppealApplication" }, Summary = "GetInitialDataInvestorAppealApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDDLData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> GetInitialDataAppealApplication()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("IndividualAppealServiceEndPoint"))
                {
                    var client1 = new IndividualAppealService.IndividualAppealServiceClient(channel1);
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
        [Route("CreateNewInvestorAppealApplicationSearch")]
        [SwaggerOperation(Tags = new[] { "Individual/AppealApplication" }, Summary = "CreateNewInvestorAppealApplicationSearch")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entExternalPermitApplicationSearch))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewAppealApplicationSearch()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("IndividualAppealServiceEndPoint"))
                {
                    var client1 = new IndividualAppealService.IndividualAppealServiceClient(channel1);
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
        [Route("SearchInvestorAppealApplication")]
        [SwaggerOperation(Tags = new[] { "Individual/AppealApplication" }, Summary = "SearchInvestorAppealApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplicationSearchResult))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SearchAppealApplication(entExternalPermitApplicationSearch aentPermitApplicationSearch)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("IndividualAppealServiceEndPoint"))
                {
                    var client1 = new IndividualAppealService.IndividualAppealServiceClient(channel1);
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
        [Route("CreateNewInvestorAppealApplication")]
        [SwaggerOperation(Tags = new[] { "Individual/AppealApplication" }, Summary = "CreateNewInvestorAppealApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewAppealApplication(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("IndividualAppealServiceEndPoint"))
                {
                    var client1 = new IndividualAppealService.IndividualAppealServiceClient(channel1);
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
        [Route("ApplyInvestorAppealApplication")]
        [SwaggerOperation(Tags = new[] { "Individual/AppealApplication" }, Summary = "ApplyInvestorAppealApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ApplyAppealApplication(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("IndividualAppealServiceEndPoint"))
                {
                    var client1 = new IndividualAppealService.IndividualAppealServiceClient(channel1);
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
        [Route("SubmitInvestorAppealApplication")]
        [SwaggerOperation(Tags = new[] { "Individual/AppealApplication" }, Summary = "SubmitInvestorAppealApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SubmitAppealApplication(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("IndividualAppealServiceEndPoint"))
                {
                    var client1 = new IndividualAppealService.IndividualAppealServiceClient(channel1);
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

        #region Load Appeal Application

        [HttpPost]
        [Route("LoadInvestorAppealApplication")]
        [SwaggerOperation(Tags = new[] { "Individual/AppealApplication" }, Summary = "LoadInvestorAppealApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadAppealApplication(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("IndividualAppealServiceEndPoint"))
                {
                    var client1 = new IndividualAppealService.IndividualAppealServiceClient(channel1);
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

        #region Save Required Info Comments

        [HttpPost]
        [Route("SaveInvestorRequiredInfoComments")]
        [SwaggerOperation(Tags = new[] { "Individual/AppealApplication" }, Summary = "SaveInvestorRequiredInfoComments")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveRequiredInfoComments(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("IndividualAppealServiceEndPoint"))
                {
                    var client1 = new IndividualAppealService.IndividualAppealServiceClient(channel1);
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

        [HttpPost]
        [Route("InvestorLoadRejectionReason")]
        [SwaggerOperation(Tags = new[] {"Individual/AppealApplication" }, Summary = "InvestorLoadRejectionReason")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entListString))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadRejectionReason(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("IndividualAppealServiceEndPoint"))
                {
                    var client1 = new IndividualAppealService.IndividualAppealServiceClient(channel1);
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
