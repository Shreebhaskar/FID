using ApplicationEntity;
using Galaxy.APIUtility;
using Google.Protobuf.WellKnownTypes;
using ITGCommonServiceContract;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using PermitApplicationEntityService;
using CommonEntity;

namespace ExternalPortalAPI
{
    [ApiController]
    [Route("ExternalPortal/InvestorPermit")]
    public class InvestorPermitController : ControllerBase
    {
        private readonly IHttpContextAccessor _context;
        private readonly string Token;
        private gRPCMetadata gRPCMetadata;
        public const string ADMINSERVICE_ENDPOINT = "";
        public InvestorPermitController(IHttpContextAccessor context)
        {
            Token = context.HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            this.gRPCMetadata = new gRPCMetadata(Token);
        }

        #region Permit Application

        #region Common

        #region GetPermitApplicationInitialData

        [HttpGet]
        [Route("GetInvestorPermitApplicationInitialData")]
        [SwaggerOperation(Tags = new[] { "InvestorPermit" }, Summary = "GetInvestorPermitApplicationInitialData")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDDLData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> GetInvestorPermitApplicationInitialData()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("IndividualApplicationServiceEndPoint"))
                {
                    var client1 = new InvestorPermitApplicationService.InvestorPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entDDLData lentDDLData = new entDDLData();
                    lentDDLData = await client1.GetInvestorPermitApplicationInitialDataAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentDDLData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region CreateNewPermitApplicationSearch

        [HttpGet]
        [Route("CreateNewInvestorPermitApplicationSearch")]
        [SwaggerOperation(Tags = new[] { "InvestorPermit" }, Summary = "CreateNewInvestorPermitApplicationSearch")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entExternalInvestorPermitApplicationSearch))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewInvestorPermitApplicationSearch()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("IndividualApplicationServiceEndPoint"))
                {
                    var client1 = new InvestorPermitApplicationService.InvestorPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entExternalInvestorPermitApplicationSearch lentExternalInvestorPermitApplicationSearch = new entExternalInvestorPermitApplicationSearch();
                    lentExternalInvestorPermitApplicationSearch = await client1.CreateNewInvestorPermitApplicationSearchAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentExternalInvestorPermitApplicationSearch));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region SearchPermitApplication

        [HttpPost]
        [Route("SearchInvestorPermitApplication")]
        [SwaggerOperation(Tags = new[] { "InvestorPermit" }, Summary = "SearchInvestorPermitApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entInvestorPermitApplicationSearchResult))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SearchInvestorPermitApplication(entExternalInvestorPermitApplicationSearch aentExternalInvestorPermitApplicationSearch)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("IndividualApplicationServiceEndPoint"))
                {
                    var client1 = new InvestorPermitApplicationService.InvestorPermitApplicationServiceClient(channel1);
                    entInvestorPermitApplicationSearchResult lentInvestorPermitApplicationSearchResult = new entInvestorPermitApplicationSearchResult();
                    lentInvestorPermitApplicationSearchResult = await client1.SearchInvestorPermitApplicationAsync(aentExternalInvestorPermitApplicationSearch, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentInvestorPermitApplicationSearchResult));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region CreateNewPermitApplication

        [HttpPost]
        [Route("CreateNewInvestorPermitApplication")]
        [SwaggerOperation(Tags = new[] { "InvestorPermit" }, Summary = "CreateNewInvestorPermitApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewInvestorPermitApplication(entCreateApplicationBasedonQuestionaries aentPassingParam)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("IndividualApplicationServiceEndPoint"))
                {
                    var client1 = new InvestorPermitApplicationService.InvestorPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entPermitApplication lentPermitApplication = new entPermitApplication();
                    lentPermitApplication = await client1.CreateNewPermitApplicationAsync(aentPassingParam, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region SavePermitApplicationBasedOnStepNumber

        [HttpPost]
        [Route("SaveInvestorPermitApplicationBasedOnStepNumber")]
        [SwaggerOperation(Tags = new[] { "InvestorPermit" }, Summary = "SaveInvestorPermitApplicationBasedOnStepNumber")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveInvestorPermitApplicationBasedOnStepNumber(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("IndividualApplicationServiceEndPoint"))
                {
                    var client1 = new InvestorPermitApplicationService.InvestorPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entPermitApplication lentPermitApplication = new entPermitApplication();
                    lentPermitApplication = await client1.SavePermitApplicationBasedOnStepNumberAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region OpenPermitApplication

        [HttpPost]
        [Route("OpenInvestorPermitApplication")]
        [SwaggerOperation(Tags = new[] { "InvestorPermit" }, Summary = "OpenInvestorPermitApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenInvestorPermitApplication(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("IndividualApplicationServiceEndPoint"))
                {
                    var client1 = new InvestorPermitApplicationService.InvestorPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entPermitApplication lentPermitApplication = new entPermitApplication();
                    lentPermitApplication = await client1.OpenPermitApplicationAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region SubmitPermitApplication

        [HttpPost]
        [Route("SubmitInvestorPermitApplication")]
        [SwaggerOperation(Tags = new[] { "InvestorPermit" }, Summary = "SubmitInvestorPermitApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SubmitInvestorPermitApplication(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("IndividualApplicationServiceEndPoint"))
                {
                    var client1 = new InvestorPermitApplicationService.InvestorPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entPermitApplication lentPermitApplication = await client1.SubmitPermitApplicationAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #endregion

        #endregion

        #region Investor Application

        #region InvestorPermitApplicationPrimaryApplicantOtherPassports

        #region CreateNewInvestorPermitApplicationPrimaryApplicantOtherPassports

        [HttpGet]
        [Route("CreateNewInvestorPermitApplicationPrimaryApplicantOtherPassports")]
        [SwaggerOperation(Tags = new[] { "PermitApplication/InvestorPermit" }, Summary = "CreateNewInvestorPermitApplicationPrimaryApplicantOtherPassports")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entInvestorPermitApplicationPrimaryApplicantOtherPassports))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewInvestorPermitApplicationPrimaryApplicantOtherPassports()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("IndividualApplicationServiceEndPoint"))
                {
                    var client1 = new InvestorPermitApplicationService.InvestorPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entInvestorPermitApplicationPrimaryApplicantOtherPassports lentInvestorPermitApplicationPrimaryApplicantOtherPassports = new entInvestorPermitApplicationPrimaryApplicantOtherPassports();
                    return await Task.FromResult(this.GetResponse(lentInvestorPermitApplicationPrimaryApplicantOtherPassports));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #endregion

        #region InvestorPermitApplicationPrimaryApplicantPreviousPassports

        #region CreateNewInvestorPermitApplicationPrimaryApplicantPreviousPassports

        [HttpGet]
        [Route("CreateNewInvestorPermitApplicationPrimaryApplicantPreviousPassports")]
        [SwaggerOperation(Tags = new[] { "PermitApplication/InvestorPermit" }, Summary = "CreateNewInvestorPermitApplicationPrimaryApplicantPreviousPassports")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entInvestorPermitApplicationPrimaryApplicantPreviousPassports))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewInvestorPermitApplicationPrimaryApplicantPreviousPassports()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("IndividualApplicationServiceEndPoint"))
                {
                    var client1 = new InvestorPermitApplicationService.InvestorPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entInvestorPermitApplicationPrimaryApplicantPreviousPassports lentInvestorPermitApplicationPrimaryApplicantPreviousPassports = new entInvestorPermitApplicationPrimaryApplicantPreviousPassports();
                    return await Task.FromResult(this.GetResponse(lentInvestorPermitApplicationPrimaryApplicantPreviousPassports));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #endregion

        #region InvestorPermitApplicationPrimaryApplicantDependentsDetail

        #region CreateNewInvestorPermitApplicationPrimaryApplicantDependentsDetail

        [HttpGet]
        [Route("CreateNewInvestorPermitApplicationPrimaryApplicantDependentsDetail")]
        [SwaggerOperation(Tags = new[] { "PermitApplication/InvestorPermit" }, Summary = "CreateNewInvestorPermitApplicationPrimaryApplicantDependentsDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entInvestorPermitApplicationPrimaryApplicantDependentsDetail))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewInvestorPermitApplicationPrimaryApplicantDependentsDetail()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("IndividualApplicationServiceEndPoint"))
                {
                    var client1 = new InvestorPermitApplicationService.InvestorPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entInvestorPermitApplicationPrimaryApplicantDependentsDetail lentInvestorPermitApplicationPrimaryApplicantDependentsDetail = await client1.CreateNewInvestorPermitApplicationPrimaryApplicantDependentsDetailAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentInvestorPermitApplicationPrimaryApplicantDependentsDetail));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region SaveInvestorPermitApplicationPrimaryApplicantDependentsDetail

        [HttpPost]
        [Route("SaveInvestorPermitApplicationPrimaryApplicantDependentsDetail")]
        [SwaggerOperation(Tags = new[] { "PermitApplication/InvestorPermit" }, Summary = "SaveInvestorPermitApplicationPrimaryApplicantDependentsDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entInvestorPermitApplicationPrimaryApplicantDetail))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveInvestorPermitApplicationPrimaryApplicantDependentsDetail(entInvestorPermitApplicationPrimaryApplicantDetail aentInvestorPermitApplicationPrimaryApplicantDetail)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("IndividualApplicationServiceEndPoint"))
                {
                    var client1 = new InvestorPermitApplicationService.InvestorPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entInvestorPermitApplicationPrimaryApplicantDetail lentInvestorPermitApplicationPrimaryApplicantDetail = new entInvestorPermitApplicationPrimaryApplicantDetail();
                    lentInvestorPermitApplicationPrimaryApplicantDetail = await client1.SaveInvestorPermitApplicationPrimaryApplicantDependentsDetailAsync(aentInvestorPermitApplicationPrimaryApplicantDetail, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentInvestorPermitApplicationPrimaryApplicantDetail));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("SaveInvestorPermitApplicationDependentsDetail")]
        [SwaggerOperation(Tags = new[] { "PermitApplication/InvestorPermit" }, Summary = "SaveInvestorPermitApplicationDependentsDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entInvestorPermitApplicationPrimaryApplicantDependentsDetail))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveInvestorPermitApplicationDependentsDetail(entInvestorPermitApplicationPrimaryApplicantDependentsDetail aentInvestorPermitApplicationPrimaryApplicantDependentsDetail)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("IndividualApplicationServiceEndPoint"))
                {
                    var client1 = new InvestorPermitApplicationService.InvestorPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    // entInvestorPermitApplicationPrimaryApplicantDetail lentInvestorPermitApplicationPrimaryApplicantDetail = new entInvestorPermitApplicationPrimaryApplicantDetail();
                    entInvestorPermitApplicationPrimaryApplicantDependentsDetail lentInvestorPermitApplicationPrimaryApplicantDependentsDetail = await client1.SaveInvestorPermitApplicationDependentsDetailAsync(aentInvestorPermitApplicationPrimaryApplicantDependentsDetail, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentInvestorPermitApplicationPrimaryApplicantDependentsDetail));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region DeleteInvestorPermitApplicationPrimaryApplicantDependentsDetail

        [HttpPost]
        [Route("DeleteInvestorPermitApplicationPrimaryApplicantDependentsDetail")]
        [SwaggerOperation(Tags = new[] { "PermitApplication/InvestorPermit" }, Summary = "DeleteInvestorPermitApplicationPrimaryApplicantDependentsDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entInvestorPermitApplicationPrimaryApplicantDependentsDetailList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> DeleteInvestorPermitApplicationPrimaryApplicantDependentsDetail(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("IndividualApplicationServiceEndPoint"))
                {
                    var client1 = new InvestorPermitApplicationService.InvestorPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entInvestorPermitApplicationPrimaryApplicantDependentsDetailList lentInvestorPermitApplicationPrimaryApplicantDependentsDetailList = await client1.DeleteInvestorPermitApplicationPrimaryApplicantDependentsDetailAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentInvestorPermitApplicationPrimaryApplicantDependentsDetailList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #endregion

        #region InvestorPermitApplicationLocalPersonAndPositionDetail

        #region CreateNewInvestorPermitApplicationLocalPersonAndPositionDetail

        [HttpGet]
        [Route("CreateNewInvestorPermitApplicationLocalPersonAndPositionDetail")]
        [SwaggerOperation(Tags = new[] { "PermitApplication/InvestorPermit" }, Summary = "CreateNewInvestorPermitApplicationLocalPersonAndPositionDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entInvestorPermitApplicationEmployedPersonDetail))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewInvestorPermitApplicationLocalPersonAndPositionDetail()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("IndividualApplicationServiceEndPoint"))
                {
                    var client1 = new InvestorPermitApplicationService.InvestorPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entInvestorPermitApplicationEmployedPersonDetail lentInvestorPermitApplicationEmployedPersonDetail =new entInvestorPermitApplicationEmployedPersonDetail();
                    return await Task.FromResult(this.GetResponse(lentInvestorPermitApplicationEmployedPersonDetail));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region DeleteInvestorPermitApplicationLocalPersonAndPositionDetail

        [HttpPost]
        [Route("DeleteInvestorPermitApplicationLocalPersonAndPositionDetail")]
        [SwaggerOperation(Tags = new[] { "PermitApplication/InvestorPermit" }, Summary = "DeleteInvestorPermitApplicationLocalPersonAndPositionDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entInvestorPermitApplicationEmployedPersonDetailList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> DeleteInvestorPermitApplicationLocalPersonAndPositionDetail(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("IndividualApplicationServiceEndPoint"))
                {
                    var client1 = new InvestorPermitApplicationService.InvestorPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entInvestorPermitApplicationEmployedPersonDetailList lentInvestorPermitApplicationEmployedPersonDetailList = await client1.DeleteCompanyPersonEmployedPositionDetailAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentInvestorPermitApplicationEmployedPersonDetailList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #endregion

        #region InvestorPermitApplicationThreshHoldDetail

        #region CreateNewInvestorPermitApplicationThreshHoldDetail

        [HttpGet]
        [Route("CreateNewInvestorPermitApplicationThreshHoldDetail")]
        [SwaggerOperation(Tags = new[] { "PermitApplication/InvestorPermit" }, Summary = "CreateNewInvestorPermitApplicationThreshHoldDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entInvestorPermitApplicationInvestmentThreshold))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewInvestorPermitApplicationThreshHoldDetail()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("IndividualApplicationServiceEndPoint"))
                {
                    var client1 = new InvestorPermitApplicationService.InvestorPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entInvestorPermitApplicationInvestmentThreshold lentInvestorPermitApplicationInvestmentThreshold = new entInvestorPermitApplicationInvestmentThreshold();
                    return await Task.FromResult(this.GetResponse(lentInvestorPermitApplicationInvestmentThreshold));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region DeleteCompanyThreshHoldDetail

        [HttpPost]
        [Route("DeleteCompanyThreshHoldDetail")]
        [SwaggerOperation(Tags = new[] { "PermitApplication/InvestorPermit" }, Summary = "DeleteCompanyThreshHoldDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entInvestorPermitApplicationInvestmentThresholdList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> DeleteCompanyThreshHoldDetail(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("IndividualApplicationServiceEndPoint"))
                {
                    var client1 = new InvestorPermitApplicationService.InvestorPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entInvestorPermitApplicationInvestmentThresholdList lentInvestorPermitApplicationInvestmentThresholdList = await client1.DeleteCompanyThreshHoldDetailAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentInvestorPermitApplicationInvestmentThresholdList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #endregion

        #region InvestorPermitApplicationShareHoldingDetail

        #region CreateNewInvestorPermitApplicationShareHoldingDetail

        [HttpGet]
        [Route("CreateNewInvestorPermitApplicationShareHoldingDetail")]
        [SwaggerOperation(Tags = new[] { "PermitApplication/InvestorPermit" }, Summary = "CreateNewInvestorPermitApplicationShareHoldingDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entInvestorPermitApplicationShareHoldingStructureDetail))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewInvestorPermitApplicationShareHoldingDetail()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("IndividualApplicationServiceEndPoint"))
                {
                    var client1 = new InvestorPermitApplicationService.InvestorPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entInvestorPermitApplicationShareHoldingStructureDetail lentInvestorPermitApplicationShareHoldingStructureDetail = new entInvestorPermitApplicationShareHoldingStructureDetail();
                    return await Task.FromResult(this.GetResponse(lentInvestorPermitApplicationShareHoldingStructureDetail));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region DeleteShareHoldingDetail

        [HttpPost]
        [Route("DeleteShareHoldingDetail")]
        [SwaggerOperation(Tags = new[] { "PermitApplication/InvestorPermit" }, Summary = "DeleteShareHoldingDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entInvestorPermitApplicationShareHoldingStructureDetailList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> DeleteShareHoldingDetail(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("IndividualApplicationServiceEndPoint"))
                {
                    var client1 = new InvestorPermitApplicationService.InvestorPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entInvestorPermitApplicationShareHoldingStructureDetailList lentInvestorPermitApplicationShareHoldingStructureDetailList = await client1.DeleteShareHoldingDetailAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentInvestorPermitApplicationShareHoldingStructureDetailList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #endregion


        #endregion

        #region LoadDiclaimerDocumentsList

        [HttpPost]
        [Route("LoadInvestorDiclaimerDocumentsList")]
        [SwaggerOperation(Tags = new[] { "InvestorPermit" }, Summary = "LoadInvestorDiclaimerDocumentsList")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDDLData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadDiclaimerDocumentsList(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("IndividualApplicationServiceEndPoint"))
                {
                    var client1 = new InvestorPermitApplicationService.InvestorPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entDDLData lentDDLData = await client1.LoadDiclaimerDocumentsListAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentDDLData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region LoadDocumentBasedonReferenceType

        [HttpPost]
        [Route("LoadInvestorDocumentBasedonReferenceType")]
        [SwaggerOperation(Tags = new[] { "InvestorPermit" }, Summary = "LoadInvestorDocumentBasedonReferenceType")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entInvestorPermitApplicationDocumentsList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadDocumentBasedonReferenceType(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("IndividualApplicationServiceEndPoint"))
                {
                    var client1 = new InvestorPermitApplicationService.InvestorPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entInvestorPermitApplicationDocumentsList lentInvestorPermitApplicationDocumentsList = await client1.LoadDocumentBasedonReferenceTypeAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentInvestorPermitApplicationDocumentsList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region UploadDocumentusingReferenceType

        [HttpPost]
        [Route("InvestorUploadDocumentusingReferenceType")]
        [SwaggerOperation(Tags = new[] { "InvestorPermit" }, Summary = "InvestorUploadDocumentusingReferenceType")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entInvestorPermitApplicationDocuments))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> UploadDocumentusingReferenceType(entInvestorPermitApplicationDocuments aentInvestorPermitApplicationDocuments)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("IndividualApplicationServiceEndPoint"))
                {
                    var client1 = new InvestorPermitApplicationService.InvestorPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entInvestorPermitApplicationDocuments lentInvestorPermitApplicationDocuments = await client1.UploadDocumentusingReferenceTypeAsync(aentInvestorPermitApplicationDocuments, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentInvestorPermitApplicationDocuments));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region DeleteApplicationDocumentBasedOnParameter       

        [HttpPost]
        [Route("DeleteInvestorApplicationDocumentBasedOnParameter")]
        [SwaggerOperation(Tags = new[] { "InvestorPermit" }, Summary = "DeleteInvestorApplicationDocumentBasedOnParameter")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entInvestorPermitApplicationDocumentsList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> DeleteApplicationDocumentBasedOnParameter(entInvestorDocumentDelete aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("IndividualApplicationServiceEndPoint"))
                {
                    var client1 = new InvestorPermitApplicationService.InvestorPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entInvestorPermitApplicationDocumentsList lentInvestorPermitApplicationDocumentsList = await client1.DeleteApplicationDocumentBasedOnParameterAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentInvestorPermitApplicationDocumentsList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion     

        #region LoadCharactorDeclarationBasedonReferenceType

        [HttpPost]
        [Route("LoadInvestorCharactorDeclarationBasedonReferenceType")]
        [SwaggerOperation(Tags = new[] { "InvestorPermit" }, Summary = "LoadInvestorCharactorDeclarationBasedonReferenceType")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entInvestorPermitApplicationCharacterDeclarationList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadCharactorDeclarationBasedonReferenceType(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("IndividualApplicationServiceEndPoint"))
                {
                    var client1 = new InvestorPermitApplicationService.InvestorPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entInvestorPermitApplicationCharacterDeclarationList lentInvestorPermitApplicationCharactorDeclarationList = await client1.LoadCharactorDeclarationBasedonReferenceTypeAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentInvestorPermitApplicationCharactorDeclarationList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region SaveCharactorDeclarationWithComments

        [HttpPost]
        [Route("SaveInvestorCharactorDeclarationWithComments")]
        [SwaggerOperation(Tags = new[] { "InvestorPermit" }, Summary = "SaveInvestorCharactorDeclarationWithComments")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveCharactorDeclarationWithComments(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("IndividualApplicationServiceEndPoint"))
                {
                    var client1 = new InvestorPermitApplicationService.InvestorPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entPermitApplication lentPermitApplication = await client1.SaveCharactorDeclarationWithCommentsAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region LoadApplicationDeclarationBasedonReferenceType

        [HttpPost]
        [Route("LoadInvestorApplicationDeclarationBasedonReferenceType")]
        [SwaggerOperation(Tags = new[] { "InvestorPermit" }, Summary = "LoadInvestorApplicationDeclarationBasedonReferenceType")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entInvestorPermitApplicationDeclarationList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadApplicationDeclarationBasedonReferenceType(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("IndividualApplicationServiceEndPoint"))
                {
                    var client1 = new InvestorPermitApplicationService.InvestorPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entInvestorPermitApplicationDeclarationList lentInvestorPermitApplicationDeclarationList = await client1.LoadApplicationDeclarationBasedonReferenceTypeAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentInvestorPermitApplicationDeclarationList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region SaveApplicationDeclarationWithComments

        [HttpPost]
        [Route("SaveInvestorApplicationDeclarationWithComments")]
        [SwaggerOperation(Tags = new[] { "InvestorPermit" }, Summary = "SaveInvestorApplicationDeclarationWithComments")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveApplicationDeclarationWithComments(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("IndividualApplicationServiceEndPoint"))
                {
                    var client1 = new InvestorPermitApplicationService.InvestorPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entPermitApplication lentPermitApplication = await client1.SaveApplicationDeclarationWithCommentsAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region Dependent and Information Load

        [HttpPost]
        [Route("LoadInvestorDependentInformation")]
        [SwaggerOperation(Tags = new[] { "InvestorPermit" }, Summary = "LoadInvestorDependentInformation")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entInvestorPermitApplicationPrimaryApplicantDependentsDetail))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadInvestorDependentInformation(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("IndividualApplicationServiceEndPoint"))
                {
                    var client1 = new InvestorPermitApplicationService.InvestorPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entInvestorPermitApplicationPrimaryApplicantDependentsDetail lentInvestorPermitApplicationPrimaryApplicantDependentsDetail = await client1.LoadDependentInformationAsync(aentPermitApplication, this.gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentInvestorPermitApplicationPrimaryApplicantDependentsDetail));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("LoadInvestorDependentListByApplicantID")]
        [SwaggerOperation(Tags = new[] { "InvestorPermit" }, Summary = "LoadInvestorDependentListByApplicantID")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entInvestorPermitApplicationPrimaryApplicantDependentsDetailList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadInvestorDependentListByApplicantID(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("IndividualApplicationServiceEndPoint"))
                {
                    var client1 = new InvestorPermitApplicationService.InvestorPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entInvestorPermitApplicationPrimaryApplicantDependentsDetailList lentInvestorPermitApplicationPrimaryApplicantDependentsDetailList = await client1.LoadDependentListByApplicantIDAsync(aentLongData, this.gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentInvestorPermitApplicationPrimaryApplicantDependentsDetailList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region Dependent Validation

        [HttpPost]
        [Route("DependentValidation")]
        [SwaggerOperation(Tags = new[] { "PermitApplication/Common" }, Summary = "DependentValidationInvestor")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entInvestorPermitApplicationPrimaryApplicantDetail))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> DependentValidation(entLongData3 aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("IndividualApplicationServiceEndPoint"))
                {
                    var client1 = new InvestorPermitApplicationService.InvestorPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entInvestorPermitApplicationPrimaryApplicantDetail lentInvestorPermitApplicationPrimaryApplicantDetail = await client1.DependentValidationAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentInvestorPermitApplicationPrimaryApplicantDetail));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region Save Additional Info and Document

        [HttpPost]
        [Route("SaveAdditionalInfoInvestorPermit")]
        [SwaggerOperation(Tags = new[] { "InvestorPermit" }, Summary = "SaveAdditionalInfoInvestorPermit")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveAdditionalInfo(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("IndividualApplicationServiceEndPoint"))
                {
                    var client1 = new InvestorPermitApplicationService.InvestorPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entPermitApplication lentPermitApplication = await client1.SaveAdditionalInfoandDocumentAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region DeleteWorkPermitApplicationLocalPersonAndPositionDetailDocmunet

        [HttpPost]
        [Route("DeleteInvestorApplicationAdditonalInfoDocument")]
        [SwaggerOperation(Tags = new[] { "InvestorPermit" }, Summary = "DeleteInvestorApplicationAdditonalInfoDocument")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entWorkPermitApplicationDocuments))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> DeleteInvestorApplicationAdditonalInfoDocument(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("IndividualApplicationServiceEndPoint"))
                {
                    var client1 = new InvestorPermitApplicationService.InvestorPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entInvestorPermitApplicationDocuments lentInvestorPermitApplicationDocuments = await client1.DeleteInvestorApplicationAdditonalInfoDocumentAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentInvestorPermitApplicationDocuments));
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
