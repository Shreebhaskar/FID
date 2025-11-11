using ApplicationEntity;
using Galaxy.APIUtility;
using Google.Protobuf.WellKnownTypes;
using ITGCommonServiceContract;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using PermitApplicationEntityService;
using CommonEntity;
using ResidencePermitEntityService;

namespace ExternalPortalAPI
{
    [ApiController]
    [Route("ExternalPortal/ExemptionPermit")]
    public class ExemptionApplicationController : ControllerBase
    {
        private readonly IHttpContextAccessor _context;
        private readonly string Token;
        private gRPCMetadata gRPCMetadata;
        public const string ADMINSERVICE_ENDPOINT = "";
        public ExemptionApplicationController(IHttpContextAccessor context)
        {
            Token = context.HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            this.gRPCMetadata = new gRPCMetadata(Token);
        }


        #region GetExemptionApplicationInitialData
        [HttpGet]
        [Route("GetExemptionApplicationInitialData")]
        [SwaggerOperation(Tags = new[] { "Exemption" }, Summary = "GetExemptionApplicationInitialData")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDDLData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> GetExemptionApplicationInitialData()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ExemptionApplicationServiceEndPoint"))
                {
                    var client1 = new ExemptionApplicationService.ExemptionApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entDDLData lentDDLData = new entDDLData();
                    lentDDLData = await client1.GetExemptionApplicationInitialDataAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentDDLData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }
        #endregion

        #region CreateNewExemptionApplicationSearch

        [HttpGet]
        [Route("CreateNewExemptionApplicationSearch")]
        [SwaggerOperation(Tags = new[] { "Exemption" }, Summary = "CreateNewExemptionApplicationSearch")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entExemptionApplicationSearch))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewExemptionApplicationSearch()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ExemptionApplicationServiceEndPoint"))
                {
                    var client1 = new ExemptionApplicationService.ExemptionApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entExemptionApplicationSearch lentPermitApplicationSearch = new entExemptionApplicationSearch();
                    lentPermitApplicationSearch = await client1.CreateNewExemptionApplicationSearchAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplicationSearch));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region SearchExemptionApplication

        [HttpPost]
        [Route("SearchExemptionApplication")]
        [SwaggerOperation(Tags = new[] { "Exemption" }, Summary = "SearchExemptionApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entExemptionApplicationSearchResult))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SearchExemptionApplication(entExemptionApplicationSearch aentExemptionApplicationSearch)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ExemptionApplicationServiceEndPoint"))
                {
                    var client1 = new ExemptionApplicationService.ExemptionApplicationServiceClient(channel1);
                    entExemptionApplicationSearchResult lentExemptionApplicationSearchResult = new entExemptionApplicationSearchResult();
                    lentExemptionApplicationSearchResult = await client1.SearchExemptionApplicationAsync(aentExemptionApplicationSearch, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentExemptionApplicationSearchResult));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region CreateNewExemptionApplication

        [HttpPost]
        [Route("CreateNewExemptionApplication")]
        [SwaggerOperation(Tags = new[] { "Exemption" }, Summary = "CreateNewExemptionApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewExemptionApplication(entCreateApplicationBasedonQuestionaries aentPassingParam)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ExemptionApplicationServiceEndPoint"))
                {
                    var client1 = new ExemptionApplicationService.ExemptionApplicationServiceClient(channel1);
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

        #region LoadExemptionDiclaimerDocumentsList

        [HttpPost]
        [Route("LoadExemptionDiclaimerDocumentsList")]
        [SwaggerOperation(Tags = new[] { "ExemptionApplication" }, Summary = "LoadExemptionDiclaimerDocumentsList")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDDLData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadExemptionDiclaimerDocumentsList(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ExemptionApplicationServiceEndPoint"))
                {
                    var client1 = new ExemptionApplicationService.ExemptionApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    // entDDLData lentDDLData=new entDDLData();
                    entDDLData lentDDLData = await client1.LoadExemptionDiclaimerDocumentListAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentDDLData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region LoadExemptionDocumentBasedonReferenceType

        [HttpPost]
        [Route("LoadExemptionDocumentBasedonReferenceType")]
        [SwaggerOperation(Tags = new[] { "ExemptionApplication" }, Summary = "LoadExemptionDocumentBasedonReferenceType")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entExemptionApplicationDocumentsList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadExemptionDocumentBasedonReferenceType(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ExemptionApplicationServiceEndPoint"))
                {
                    var client1 = new ExemptionApplicationService.ExemptionApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    //  entExemptionApplicationDocumentsList lentExemptionApplicationDocumentsList = new entExemptionApplicationDocumentsList();
                    entExemptionApplicationDocumentsList lentExemptionApplicationDocumentsList = await client1.LoadDocumentBasedonReferenceTypeAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentExemptionApplicationDocumentsList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region UploadExemptionDocumentusingReferenceType

        [HttpPost]
        [Route("UploadExemptionDocumentusingReferenceType")]
        [SwaggerOperation(Tags = new[] { "ExemptionApplication" }, Summary = "UploadExemptionDocumentusingReferenceType")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entExemptionApplicationDocuments))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> UploadExemptionDocumentusingReferenceType(entExemptionApplicationDocuments aentExemptionApplicationDocuments)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ExemptionApplicationServiceEndPoint"))
                {
                    var client1 = new ExemptionApplicationService.ExemptionApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    // entExemptionApplicationDocuments lentExemptionApplicationDocuments = new entExemptionApplicationDocuments()
                    ; entExemptionApplicationDocuments lentExemptionApplicationDocuments = await client1.UploadDocumentusingReferenceTypeAsync(aentExemptionApplicationDocuments, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentExemptionApplicationDocuments));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region SaveExemptionApplicationBasedOnStepNumber

        [HttpPost]
        [Route("SaveExemptionApplicationBasedOnStepNumber")]
        [SwaggerOperation(Tags = new[] { "Exemption" }, Summary = "SaveExemptionApplicationBasedOnStepNumber")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveExemptionApplicationBasedOnStepNumber(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ExemptionApplicationServiceEndPoint"))
                {
                    var client1 = new ExemptionApplicationService.ExemptionApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entPermitApplication lentPermitApplication = new entPermitApplication();
                    lentPermitApplication = await client1.SaveExemptionApplicationBasedOnStepNumberAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region ExemptionPrimaryApplicantDependentDetails

        [HttpGet]
        [Route("CreateExemptionPrimaryApplicantDependentDetails")]
        [SwaggerOperation(Tags = new[] { "Exemption" }, Summary = "CreateExemptionPrimaryApplicantDependentDetails")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entExemptionApplicationPrimaryApplicantDependentsDetail))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateExemptionPrimaryApplicantDependentDetails()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ExemptionApplicationServiceEndPoint"))
                {
                    var client1 = new ExemptionApplicationService.ExemptionApplicationServiceClient(channel1);
                    Empty lempty = new Empty();
                    // entExemptionApplicationPrimaryApplicantDependentsDetail lentExemptionApplicationPrimaryApplicantDependentsDetail = new entExemptionApplicationPrimaryApplicantDependentsDetail();
                    entExemptionApplicationPrimaryApplicantDependentsDetail lentExemptionApplicationPrimaryApplicantDependentsDetail = await client1.CreatePrimaryApplicantDependentDetailsAsync(lempty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentExemptionApplicationPrimaryApplicantDependentsDetail));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }



        [HttpPost]
        [Route("SaveExemptionPrimaryApplicantDependentDetails")]
        [SwaggerOperation(Tags = new[] { "Exemption" }, Summary = "SaveExemptionPrimaryApplicantDependentDetails")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entExemptionApplicationPrimaryApplicantDependentsDetail))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveExemptionPrimaryApplicantDependentDetails(entExemptionApplicationPrimaryApplicantDependentsDetail aentExemptionApplicationPrimaryApplicantDependentDetails)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ExemptionApplicationServiceEndPoint"))
                {
                    var client1 = new ExemptionApplicationService.ExemptionApplicationServiceClient(channel1);
                    Empty lempty = new Empty();
                    // entExemptionApplicationPrimaryApplicantDependentsDetail lentExemptionApplicationPrimaryApplicantDependentsDetail = new entExemptionApplicationPrimaryApplicantDependentsDetail();
                    entExemptionApplicationPrimaryApplicantDependentsDetail lentExemptionApplicationPrimaryApplicantDependentsDetail = await client1.SavePrimaryApplicantDependentDetailsAsync(aentExemptionApplicationPrimaryApplicantDependentDetails, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentExemptionApplicationPrimaryApplicantDependentsDetail));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        [HttpPost]
        [Route("OpenExemptionPrimaryApplicantDependentDetails")]
        [SwaggerOperation(Tags = new[] { "Exemption" }, Summary = "OpenExemptionPrimaryApplicantDependentDetails")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entExemptionApplicationPrimaryApplicantDependentsDetail))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenExemptionPrimaryApplicantDependentDetails(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ExemptionApplicationServiceEndPoint"))
                {
                    var client1 = new ExemptionApplicationService.ExemptionApplicationServiceClient(channel1);
                    Empty lempty = new Empty();
                    // entExemptionApplicationPrimaryApplicantDependentsDetail lentExemptionApplicationPrimaryApplicantDependentsDetail = new entExemptionApplicationPrimaryApplicantDependentsDetail();
                    entExemptionApplicationPrimaryApplicantDependentsDetail lentExemptionApplicationPrimaryApplicantDependentDetails = await client1.OpenPrimaryApplicantDependentDetailsAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentExemptionApplicationPrimaryApplicantDependentDetails));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("DeleteExemptionPrimaryApplicantDependentDetails")]
        [SwaggerOperation(Tags = new[] { "Exemption" }, Summary = "DeleteExemptionPrimaryApplicantDependentDetails")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entExemptionApplicationPrimaryApplicantDependentsDetailList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> DeleteExemptionPrimaryApplicantDependentDetails(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ExemptionApplicationServiceEndPoint"))
                {
                    var client1 = new ExemptionApplicationService.ExemptionApplicationServiceClient(channel1);
                    Empty lempty = new Empty();
                    //  entExemptionApplicationPrimaryApplicantDependentsDetailList lentExemptionApplicationPrimaryApplicantDependentsDetailList = new entExemptionApplicationPrimaryApplicantDependentsDetailList();
                    entExemptionApplicationPrimaryApplicantDependentsDetailList lentExemptionApplicationPrimaryApplicantDependentsDetailList = await client1.DeletePrimaryApplicantDependentDetailsAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentExemptionApplicationPrimaryApplicantDependentsDetailList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("LoadExemptionPrimaryApplicantDependentDetails")]
        [SwaggerOperation(Tags = new[] { "Exemption" }, Summary = "LoadExemptionPrimaryApplicantDependentDetails")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entExemptionApplicationPrimaryApplicantDependentsDetailList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadExemptionPrimaryApplicantDependentDetails(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ExemptionApplicationServiceEndPoint"))
                {
                    var client1 = new ExemptionApplicationService.ExemptionApplicationServiceClient(channel1);
                    Empty lempty = new Empty();
                    //  entExemptionApplicationPrimaryApplicantDependentsDetailList lentExemptionApplicationPrimaryApplicantDependentsDetailList = new entExemptionApplicationPrimaryApplicantDependentsDetailList();
                    entExemptionApplicationPrimaryApplicantDependentsDetailList lentExemptionApplicationPrimaryApplicantDependentDetailslist = await client1.LoadPrimaryApplicantDependentDetailsAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentExemptionApplicationPrimaryApplicantDependentDetailslist));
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
        [Route("OpenExemptionApplication")]
        [SwaggerOperation(Tags = new[] { "Exemption" }, Summary = "OpenExemptionApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenExemptionApplication(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ExemptionApplicationServiceEndPoint"))
                {
                    var client1 = new ExemptionApplicationService.ExemptionApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entPermitApplication lentPermitApplication = new entPermitApplication();
                   lentPermitApplication = await client1.OpenExemptionApplicationAsync(aentLongData, gRPCMetadata.metadata);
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
        [Route("SubmitExemptionApplication")]
        [SwaggerOperation(Tags = new[] { "Exemption" }, Summary = "SubmitExemptionApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SubmitExemptionApplication(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ExemptionApplicationServiceEndPoint"))
                {
                    var client1 = new ExemptionApplicationService.ExemptionApplicationServiceClient(channel1);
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

        #region ExemptionApplicationPrimaryApplicantOtherPassports

        #region CreateNewExemptionApplicationPrimaryApplicantOtherPassports

        [HttpGet]
        [Route("CreateNewExemptionApplicationPrimaryApplicantOtherPassports")]
        [SwaggerOperation(Tags = new[] { "ExemptionApplication" }, Summary = "CreateNewExemptionApplicationPrimaryApplicantOtherPassports")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entExemptionApplicationPrimaryApplicantOtherPassports))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewExemptionApplicationPrimaryApplicantOtherPassports()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ExemptionApplicationServiceEndPoint"))
                {
                    var client1 = new ExemptionApplicationService.ExemptionApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entExemptionApplicationPrimaryApplicantOtherPassports lentExemptionApplicationPrimaryApplicantOtherPassports = new entExemptionApplicationPrimaryApplicantOtherPassports();                  
                    return await Task.FromResult(this.GetResponse(lentExemptionApplicationPrimaryApplicantOtherPassports));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #endregion

        #region ExemptionApplicationPrimaryApplicantPreviousPassports

        #region CreateNewExemptionApplicationPrimaryApplicantPreviousPassports

        [HttpGet]
        [Route("CreateNewExemptionApplicationPrimaryApplicantPreviousPassports")]
        [SwaggerOperation(Tags = new[] { "ExemptionApplication" }, Summary = "CreateNewExemptionApplicationPrimaryApplicantPreviousPassports")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entExemptionApplicationPrimaryApplicantPreviousPassports))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewExemptionApplicationPrimaryApplicantPreviousPassports()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ExemptionApplicationServiceEndPoint"))
                {
                    var client1 = new ExemptionApplicationService.ExemptionApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entExemptionApplicationPrimaryApplicantPreviousPassports lentExemptionApplicationPrimaryApplicantPreviousPassports = new entExemptionApplicationPrimaryApplicantPreviousPassports();                    
                    return await Task.FromResult(this.GetResponse(lentExemptionApplicationPrimaryApplicantPreviousPassports));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #endregion

        #region ExemptionApplicationPrimaryApplicantSpouseResidentialDetail

        #region CreateNewExemptionApplicationPrimaryApplicantSpouseResidentialDetail

        [HttpGet]
        [Route("CreateNewExemptionApplicationPrimaryApplicantSpouseResidentialDetail")]
        [SwaggerOperation(Tags = new[] { "ExemptionApplication" }, Summary = "CreateNewExemptionApplicationPrimaryApplicantSpouseResidentialDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entExemptionApplicationPrimaryApplicantSpouseResidentialDetail))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewExemptionApplicationPrimaryApplicantSpouseResidentialDetail()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ExemptionApplicationServiceEndPoint"))
                {
                    var client1 = new ExemptionApplicationService.ExemptionApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                  //  entExemptionApplicationPrimaryApplicantSpouseResidentialDetail lentExemptionApplicationPrimaryApplicantSpouseResidentialDetail = new entExemptionApplicationPrimaryApplicantSpouseResidentialDetail();
                   entExemptionApplicationPrimaryApplicantSpouseResidentialDetail lentExemptionApplicationPrimaryApplicantSpouseResidentialDetail = await client1.CreateNewExemptionApplicationPrimaryApplicantSpouseResidentialDetailAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentExemptionApplicationPrimaryApplicantSpouseResidentialDetail));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region SaveExemptionApplicationPrimaryApplicantSpouseResidentialDetail

        [HttpPost]
        [Route("SaveExemptionApplicationPrimaryApplicantSpouseResidentialDetail")]
        [SwaggerOperation(Tags = new[] { "PermitApplication/Exemption" }, Summary = "SaveExemptionApplicationPrimaryApplicantSpouseResidentialDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entExemptionApplicationPrimaryApplicantSpouseResidentialDetail))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveExemptionApplicationPrimaryApplicantSpouseResidentialDetail(entExemptionApplicationPrimaryApplicantSpouseResidentialDetail aentExemptionApplicationPrimaryApplicantSpouseResidentialDetail)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ExemptionApplicationServiceEndPoint"))
                {
                    var client1 = new ExemptionApplicationService.ExemptionApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                  //  entExemptionApplicationPrimaryApplicantSpouseResidentialDetail lentExemptionApplicationPrimaryApplicantSpouseResidentialDetail = new entExemptionApplicationPrimaryApplicantSpouseResidentialDetail();
                    entExemptionApplicationPrimaryApplicantSpouseResidentialDetail lentExemptionApplicationPrimaryApplicantSpouseResidentialDetail = await client1.SaveExemptionApplicationPrimaryApplicantSpouseResidentialDetailAsync(aentExemptionApplicationPrimaryApplicantSpouseResidentialDetail, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentExemptionApplicationPrimaryApplicantSpouseResidentialDetail));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region DeleteExemptionApplicationPrimaryApplicantSpouseResidentialDetail

        [HttpPost]
        [Route("DeleteExemptionApplicationPrimaryApplicantSpouseResidentialDetail")]
        [SwaggerOperation(Tags = new[] { "PermitApplication/Exemption" }, Summary = "DeleteExemptionApplicationPrimaryApplicantSpouseResidentialDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entExemptionApplicationPrimaryApplicantSpouseResidentialDetailList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> DeleteExemptionApplicationPrimaryApplicantSpouseResidentialDetail(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ExemptionApplicationServiceEndPoint"))
                {
                    var client1 = new ExemptionApplicationService.ExemptionApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                   // entExemptionApplicationPrimaryApplicantSpouseResidentialDetailList lentExemptionApplicationPrimaryApplicantSpouseResidentialDetailList = new entExemptionApplicationPrimaryApplicantSpouseResidentialDetailList();
                    entExemptionApplicationPrimaryApplicantSpouseResidentialDetailList lentExemptionApplicationPrimaryApplicantSpouseResidentialDetailList = await client1.DeleteExemptionApplicationPrimaryApplicantSpouseResidentialDetailAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentExemptionApplicationPrimaryApplicantSpouseResidentialDetailList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #endregion

        #region DeleteExemptionApplicationDocumentBasedOnParameter


        [HttpPost]
        [Route("DeleteExemptionApplicationDocumentBasedOnParameter")]
        [SwaggerOperation(Tags = new[] { "ExemptionApplication" }, Summary = "DeleteExemptionApplicationDocumentBasedOnParameter")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entExemptionApplicationDocumentsList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> DeleteExemptionApplicationDocumentBasedOnParameter(entExemptionDocumentDelete aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ExemptionApplicationServiceEndPoint"))
                {
                    var client1 = new ExemptionApplicationService.ExemptionApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                  //  entExemptionApplicationDocumentsList lentExemptionApplicationDocumentsList = new entExemptionApplicationDocumentsList()
;                    entExemptionApplicationDocumentsList lentExemptionApplicationDocumentsList = await client1.DeleteApplicationDocumentBasedOnParameterAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentExemptionApplicationDocumentsList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region LoadCharactorDeclarationCommentsforExemption

        [HttpPost]
        [Route("LoadCharactorDeclarationCommentsforExemption")]
        [SwaggerOperation(Tags = new[] { "Exemption" }, Summary = "LoadCharactorDeclarationCommentsforExemption")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadCharactorDeclarationCommentsforExemption(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ExemptionApplicationServiceEndPoint"))
                {
                    var client1 = new ExemptionApplicationService.ExemptionApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entPermitApplication lentPermitApplication = await client1.LoadCharactorDeclarationCommentsAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }
        #endregion

        #region LoadExemptionCharactorDeclarationBasedonReferenceType

        [HttpPost]
        [Route("LoadExemptionCharactorDeclarationBasedonReferenceType")]
        [SwaggerOperation(Tags = new[] { "ExemptionApplication" }, Summary = "LoadExemptionCharactorDeclarationBasedonReferenceType")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entExemptionApplicationCharactorDeclarationList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadExemptionCharactorDeclarationBasedonReferenceType(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ExemptionApplicationServiceEndPoint"))
                {
                    var client1 = new ExemptionApplicationService.ExemptionApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                   // entExemptionApplicationCharactorDeclarationList lentExemptionApplicationCharactorDeclarationList = new entExemptionApplicationCharactorDeclarationList();
                    entExemptionApplicationCharactorDeclarationList lentExemptionApplicationCharactorDeclarationList = await client1.LoadCharactorDeclarationBasedonReferenceTypeAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentExemptionApplicationCharactorDeclarationList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region SaveExemptionCharactorDeclarationWithComments

        [HttpPost]
        [Route("SaveExemptionCharactorDeclarationWithComments")]
        [SwaggerOperation(Tags = new[] { "ExemptionApplication" }, Summary = "SaveExemptionCharactorDeclarationWithComments")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveExemptionCharactorDeclarationWithComments(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ExemptionApplicationServiceEndPoint"))
                {
                    var client1 = new ExemptionApplicationService.ExemptionApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                   // entPermitApplication lentPermitApplication=new entPermitApplication();  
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

        #region LoadExemptionApplicationDeclarationBasedonReferenceType

        [HttpPost]
        [Route("LoadExemptionApplicationDeclarationBasedonReferenceType")]
        [SwaggerOperation(Tags = new[] { "ExemptionApplication" }, Summary = "LoadExemptionApplicationDeclarationBasedonReferenceType")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entExemptionApplicationDeclarationList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadExemptionApplicationDeclarationBasedonReferenceType(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ExemptionApplicationServiceEndPoint"))
                {
                    var client1 = new ExemptionApplicationService.ExemptionApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                 //  entExemptionApplicationDeclarationList lentExemptionApplicationDeclarationList=new entExemptionApplicationDeclarationList();    
                   entExemptionApplicationDeclarationList lentExemptionApplicationDeclarationList = await client1.LoadApplicationDeclarationBasedonReferenceTypeAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentExemptionApplicationDeclarationList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region SaveExemptionApplicationDeclarationWithComments

        [HttpPost]
        [Route("SaveExemptionApplicationDeclarationWithComments")]
        [SwaggerOperation(Tags = new[] { "ExemptionApplication" }, Summary = "SaveExemptionApplicationDeclarationWithComments")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveExemptionApplicationDeclarationWithComments(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ExemptionApplicationServiceEndPoint"))
                {
                    var client1 = new ExemptionApplicationService.ExemptionApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                  //  entPermitApplication lentPermitApplication = new entPermitApplication();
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

        #region LoadExemptionPermitApplicationforReview

        [HttpPost]
        [Route("LoadExemptionPermitApplicationforReview")]
        [SwaggerOperation(Tags = new[] { "ExemptionApplication" }, Summary = "LoadExemptionPermitApplicationforReview")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadExemptionPermitApplicationforReview(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ExemptionApplicationServiceEndPoint"))
                {
                    var client1 = new ExemptionApplicationService.ExemptionApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    //entPermitApplication lentPermitApplication = await client1.LoadPermitApplicationforReviewAsync(aentLongData, gRPCMetadata.metadata);
                 entPermitApplication lentPermitApplication=new entPermitApplication();
                 //entPermitApplication lentPermitApplication = await client1.LoadPermitApplicationforPreviewAsync(aentLongData, this.gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        # region ExemptionApplicationImmediateFamilyMembrdetail

        #region CreateExemptionPrimaryApplicantImmediateFamilyMember
        [HttpGet]
        [Route("CreateExemptionPrimaryApplicantImmediateFamilyMember")]
        [SwaggerOperation(Tags = new[] { "Exemption" }, Summary = "createExemptionPrimaryApplicantImmediateFamilyMember")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entExemptionApplicationParentsDetailsInFiji))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateExemptionPrimaryApplicantImmediateFamilyMember()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ExemptionApplicationServiceEndPoint"))
                {
                    var client1 = new ExemptionApplicationService.ExemptionApplicationServiceClient(channel1);
                    Empty lempty = new Empty();
                   //entExemptionApplicationParentsDetailsInFiji lentExemptionApplicationParentsDetailsInFiji = new entExemptionApplicationParentsDetailsInFiji();
                   entExemptionApplicationParentsDetailsInFiji lentExemptionApplicationParentsDetailsInFiji = await client1.CreateExemptionApplicationParentsDetailsInFijiAsync(lempty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentExemptionApplicationParentsDetailsInFiji));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }
        #endregion

        #region SaveExemptionPrimaryApplicantImmediateFamilyMember
        [HttpPost]
        [Route("SaveExemptionPrimaryApplicantImmediateFamilyMember")]
        [SwaggerOperation(Tags = new[] { "Exemption" }, Summary = "SaveExemptionPrimaryApplicantImmediateFamilyMember")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entExemptionApplicationParentsDetailsInFijiList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveExemptionPrimaryApplicantImmediateFamilyMember(entExemptionApplicationParentsDetailsInFiji aentExemptionApplicationParentsDetailsInFiji)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ExemptionApplicationServiceEndPoint"))
                {
                    var client1 = new ExemptionApplicationService.ExemptionApplicationServiceClient(channel1);
                    Empty lempty = new Empty();
                   // entExemptionApplicationParentsDetailsInFijiList lentExemptionApplicationParentsDetailsInFijiList = new entExemptionApplicationParentsDetailsInFijiList();
                    entExemptionApplicationParentsDetailsInFijiList lentExemptionApplicationParentsDetailsInFijiList = await client1.SaveExemptionApplicationParentsDetailsInFijiAsync(aentExemptionApplicationParentsDetailsInFiji, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentExemptionApplicationParentsDetailsInFijiList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }
        #endregion

        #region OpenExemptionPrimaryApplicantImmediateFamilyMember

        [HttpPost]
        [Route("OpenExemptionPrimaryApplicantImmediateFamilyMember")]
        [SwaggerOperation(Tags = new[] { "Exemption" }, Summary = "OpenExemptionPrimaryApplicantImmediateFamilyMember")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entExemptionApplicationParentsDetailsInFiji))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenExemptionPrimaryApplicantImmediateFamilyMember(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ExemptionApplicationServiceEndPoint"))
                {
                    var client1 = new ExemptionApplicationService.ExemptionApplicationServiceClient(channel1);
                    Empty lempty = new Empty();
                  //  entExemptionApplicationParentsDetailsInFiji lentExemptionApplicationParentsDetailsInFiji = new entExemptionApplicationParentsDetailsInFiji();
                    entExemptionApplicationParentsDetailsInFiji lentExemptionApplicationParentsDetailsInFiji = await client1.OpenExemptionApplicationParentsDetailsInFijiAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentExemptionApplicationParentsDetailsInFiji));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }
        #endregion

        #region DeleteExemptionPrimaryApplicantImmediateFamilyMember
        [HttpPost]
        [Route("DeleteExemptionPrimaryApplicantImmediateFamilyMember")]
        [SwaggerOperation(Tags = new[] { "Exemption" }, Summary = "DeleteExemptionPrimaryApplicantImmediateFamilyMember")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entExemptionApplicationParentsDetailsInFijiList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> DeleteExemptionPrimaryApplicantImmediateFamilyMember(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ExemptionApplicationServiceEndPoint"))
                {
                    var client1 = new ExemptionApplicationService.ExemptionApplicationServiceClient(channel1);
                    Empty lempty = new Empty();
                   // entExemptionApplicationParentsDetailsInFijiList lentExemptionApplicationParentsDetailsInFijiList = new entExemptionApplicationParentsDetailsInFijiList();
                    entExemptionApplicationParentsDetailsInFijiList lentExemptionApplicationParentsDetailsInFijiList = await client1.DeleteExemptionApplicationParentsDetailsInFijiAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentExemptionApplicationParentsDetailsInFijiList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }
        #endregion

        #endregion

        #region ExemptionApplicationGuardianDetails

        #region CreateExemptionPrimaryApplicantGuardianDetails
        [HttpGet]
        [Route("CreateExemptionPrimaryApplicantGuardianDetails")]
        [SwaggerOperation(Tags = new[] { "Exemption" }, Summary = "CreateExemptionPrimaryApplicantGuardianDetails")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entExemptionApplicationGuardianDetailsInFiji))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateExemptionPrimaryApplicantGuardianDetails()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ExemptionApplicationServiceEndPoint"))
                {
                    var client1 = new ExemptionApplicationService.ExemptionApplicationServiceClient(channel1);
                    Empty lempty = new Empty();
                    //  entExemptionApplicationGuardianDetailsInFiji lentExemptionApplicationGuardianDetailsInFiji = new entExemptionApplicationGuardianDetailsInFiji();
                    entExemptionApplicationGuardianDetailsInFiji lentExemptionApplicationGuardianDetailsInFiji = await client1.CreateExemptionApplicationGuardianDetailsInFijiAsync(lempty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentExemptionApplicationGuardianDetailsInFiji));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }
        #endregion


        #region SaveExemptionPrimaryApplicantGuardianDetails
        [HttpPost]
        [Route("SaveExemptionPrimaryApplicantGuardianDetails")]
        [SwaggerOperation(Tags = new[] { "Exemption" }, Summary = "SaveExemptionPrimaryApplicantGuardianDetails")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entExemptionApplicationGuardianDetailsInFiji))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveExemptionPrimaryApplicantGuardianDetails(entExemptionApplicationGuardianDetailsInFiji aentExemptionApplicationGuardianDetailsInFiji)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ExemptionApplicationServiceEndPoint"))
                {
                    var client1 = new ExemptionApplicationService.ExemptionApplicationServiceClient(channel1);
                    Empty lempty = new Empty();
                    //  entExemptionApplicationParentsDetailsInFiji lentExemptionApplicationParentsDetailsInFiji = new entExemptionApplicationParentsDetailsInFiji();
                    entExemptionApplicationGuardianDetailsInFiji lentExemptionApplicationGuardianDetailsInFiji = await client1.SaveExemptionApplicationGuardianDetailsInFijiAsync(aentExemptionApplicationGuardianDetailsInFiji, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentExemptionApplicationGuardianDetailsInFiji));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }
        #endregion

        #region OpenExemptionPrimaryApplicantGuardianDetails

        [HttpPost]
        [Route("OpenExemptionPrimaryApplicantGuardianDetails")]
        [SwaggerOperation(Tags = new[] { "Exemption" }, Summary = "OpenExemptionPrimaryApplicantGuardianDetails")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entExemptionApplicationGuardianDetailsInFiji))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenExemptionPrimaryApplicantGuardianDetails(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ExemptionApplicationServiceEndPoint"))
                {
                    var client1 = new ExemptionApplicationService.ExemptionApplicationServiceClient(channel1);
                    Empty lempty = new Empty();
                   // entExemptionApplicationGuardianDetailsInFiji lentExemptionApplicationGuardianDetailsInFiji = new entExemptionApplicationGuardianDetailsInFiji();
                     entExemptionApplicationGuardianDetailsInFiji lentExemptionApplicationGuardianDetailsInFiji = await client1.OpenExemptionApplicationGuardianDetailsInFijiAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentExemptionApplicationGuardianDetailsInFiji));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }
        #endregion


        #region DeleteExemptionPrimaryApplicantGuardianDetails
        [HttpPost]
        [Route("DeleteExemptionPrimaryApplicantGuardianDetails")]
        [SwaggerOperation(Tags = new[] { "Exemption" }, Summary = "DeleteExemptionPrimaryApplicantGuardianDetails")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entExemptionApplicationGuardianDetailsInFijiList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> DeleteExemptionPrimaryApplicantGuardianDetails(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ExemptionApplicationServiceEndPoint"))
                {
                    var client1 = new ExemptionApplicationService.ExemptionApplicationServiceClient(channel1);
                    Empty lempty = new Empty();
                   // entExemptionApplicationParentsDetailsInFijiList lentExemptionApplicationParentsDetailsInFijiList = new entExemptionApplicationParentsDetailsInFijiList();
                    entExemptionApplicationGuardianDetailsInFijiList lentExemptionApplicationGuardianDetailsInFijiList = await client1.DeleteExemptionApplicationGuardianDetailsInFijiAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentExemptionApplicationGuardianDetailsInFijiList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }
        #endregion

    


        #region  LoadExemptionPrimaryApplicantGuardianDetails

        [HttpPost]
        [Route("LoadExemptionPrimaryApplicantGuardianDetails")]
        [SwaggerOperation(Tags = new[] { "Exemption" }, Summary = "LoadExemptionPrimaryApplicantGuardianDetails")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entExemptionApplicationGuardianDetailsInFijiList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadExemptionPrimaryApplicantGuardianDetails(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ExemptionApplicationServiceEndPoint"))
                {
                    var client1 = new ExemptionApplicationService.ExemptionApplicationServiceClient(channel1);
                    Empty lempty = new Empty();
                  //  entExemptionApplicationGuardianDetailsInFijiList lentExemptionApplicationGuardianDetailsInFijiList = new entExemptionApplicationGuardianDetailsInFijiList();
                    entExemptionApplicationGuardianDetailsInFijiList LentExemptionApplicationGuardianDetailsInFijiList = await client1.LoadPrimaryApplicantGuardianDetailsAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(LentExemptionApplicationGuardianDetailsInFijiList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }
        #endregion
        #region DependentValidationForGuardian

        [HttpPost]
        [Route("DependentValidationForGuardian")]
        [SwaggerOperation(Tags = new[] { "Exemption" }, Summary = "DependentValidationForGuardian")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entExemptionApplicationPrimaryApplicantDetail))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> DependentValidationForGuardian(entLongData3 aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ExemptionApplicationServiceEndPoint"))
                {
                    var client1 = new ExemptionApplicationService.ExemptionApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entExemptionApplicationPrimaryApplicantDetail lentExemptionApplicationPrimaryApplicantDetail = await client1.DependentValidationForGuardianAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentExemptionApplicationPrimaryApplicantDetail));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion
        #region DependentValidationForEmployerlogin

        [HttpPost]
        [Route("DependentValidationForEmployerlogin")]
        [SwaggerOperation(Tags = new[] { "Exemption" }, Summary = "DependentValidationForEmployerlogin")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entExemptionApplicationPrimaryApplicantDetail))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> DependentValidationForEmployerlogin(entLongData3 aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ExemptionApplicationServiceEndPoint"))
                {
                    var client1 = new ExemptionApplicationService.ExemptionApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entExemptionApplicationPrimaryApplicantDetail lentExemptionApplicationPrimaryApplicantDetail = await client1.DependentValidationForEmployerloginAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentExemptionApplicationPrimaryApplicantDetail));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion
        [HttpPost]
        [Route("PrintExemptionApplication")]
        [SwaggerOperation(Tags = new[] { "Exemption" }, Summary = "PrintExemptionApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> PrintExemptionApplication(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ExemptionApplicationServiceEndPoint"))
                {
                    var client1 = new ExemptionApplicationService.ExemptionApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entByteData lentByteData = await client1.PrintExemptionApplicationAsync(aentLongData, gRPCMetadata.metadata);
                    if (lentByteData.ByteData != null)
                    {
                        MemoryStream ms = new MemoryStream(lentByteData.ByteData.ToByteArray());
                        return await Task.FromResult(new FileStreamResult(ms, "application/pdf"));
                    }
                    return await Task.FromResult(this.GetResponse(lentByteData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region CreateExemptionFamilyLineageForPrincipalCitizenFamilyMember
        [HttpGet]
        [Route("CreateExemptionFamilyLineageForPrincipalCitizenFamilyMember")]
        [SwaggerOperation(Tags = new[] { "Exemption" }, Summary = "CreateExemptionFamilyLineageForPrincipalCitizenFamilyMember")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entExemptionFamilyLineageForPrincipalCitizenFamilyMember))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateExemptionFamilyLineageForPrincipalCitizenFamilyMember()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ExemptionApplicationServiceEndPoint"))
                {
                    var client1 = new ExemptionApplicationService.ExemptionApplicationServiceClient(channel1);
                    Empty lempty = new Empty();
                    //  entExemptionApplicationGuardianDetailsInFiji lentExemptionApplicationGuardianDetailsInFiji = new entExemptionApplicationGuardianDetailsInFiji();
                    entExemptionFamilyLineageForPrincipalCitizenFamilyMember lentExemptionFamilyLineageForPrincipalCitizenFamilyMember = await client1.CreateExemptionFamilyLineageForPrincipalCitizenFamilyMemberAsync(lempty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentExemptionFamilyLineageForPrincipalCitizenFamilyMember));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }
        #endregion

        #region DeleteExemptionFamilyLineageForPrincipalCitizenFamilyMember
        [HttpPost]
        [Route("DeleteExemptionFamilyLineageForPrincipalCitizenFamilyMember")]
        [SwaggerOperation(Tags = new[] { "Exemption" }, Summary = "DeleteExemptionFamilyLineageForPrincipalCitizenFamilyMember")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entExemptionFamilyLineageForPrincipalCitizenFamilyMemberList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> DeleteExemptionFamilyLineageForPrincipalCitizenFamilyMember(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ExemptionApplicationServiceEndPoint"))
                {
                    var client1 = new ExemptionApplicationService.ExemptionApplicationServiceClient(channel1);
                    Empty lempty = new Empty();
                    // entExemptionFamilyLineageForPrincipalCitizenFamilyMemberList lentExemptionFamilyLineageForPrincipalCitizenFamilyMemberList = new entExemptionFamilyLineageForPrincipalCitizenFamilyMemberList();
                    entExemptionFamilyLineageForPrincipalCitizenFamilyMemberList lentExemptionFamilyLineageForPrincipalCitizenFamilyMemberList = await client1.DeleteExemptionFamilyLineageForPrincipalCitizenFamilyMemberAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentExemptionFamilyLineageForPrincipalCitizenFamilyMemberList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }
        #endregion

        #region CreateExemptionApplicationPrimaryApplicantOtherPassports
        [HttpGet]
        [Route("createExemptionApplicationPrimaryApplicantOtherPassports")]
        [SwaggerOperation(Tags = new[] { "Exemption" }, Summary = "createExemptionApplicationPrimaryApplicantOtherPassports")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entExemptionApplicationPrimaryApplicantOtherPassports))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> createExemptionApplicationPrimaryApplicantOtherPassports()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ExemptionApplicationServiceEndPoint"))
                {
                    var client1 = new ExemptionApplicationService.ExemptionApplicationServiceClient(channel1);
                    Empty lempty = new Empty();
                   // entExemptionApplicationPrimaryApplicantOtherPassports lentExemptionApplicationPrimaryApplicantOtherPassports = new entExemptionApplicationPrimaryApplicantOtherPassports();
                    entExemptionApplicationPrimaryApplicantOtherPassports lentExemptionApplicationPrimaryApplicantOtherPassports = await client1.createExemptionApplicationPrimaryApplicantOtherPassportsAsync(lempty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentExemptionApplicationPrimaryApplicantOtherPassports));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }
        #endregion

        #region DeleteExemptionApplicationPrimaryApplicantOtherPassports
        [HttpPost]
        [Route("DeleteExemptionApplicationPrimaryApplicantOtherPassports")]
        [SwaggerOperation(Tags = new[] { "Exemption" }, Summary = "DeleteExemptionApplicationPrimaryApplicantOtherPassports")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entExemptionApplicationPrimaryApplicantOtherPassportsList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> DeleteExemptionApplicationPrimaryApplicantOtherPassports(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ExemptionApplicationServiceEndPoint"))
                {
                    var client1 = new ExemptionApplicationService.ExemptionApplicationServiceClient(channel1);
                    Empty lempty = new Empty();
                    //entExemptionApplicationPrimaryApplicantOtherPassportsList lentExemptionApplicationPrimaryApplicantOtherPassportsList = new entExemptionApplicationPrimaryApplicantOtherPassportsList();
                    entExemptionApplicationPrimaryApplicantOtherPassportsList lentExemptionApplicationPrimaryApplicantOtherPassportsList = await client1.DeleteExemptionApplicationPrimaryApplicantOtherPassportsAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentExemptionApplicationPrimaryApplicantOtherPassportsList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }
        #endregion

        #region Exemption

        #region LoadExemptionInitialData
        [HttpGet]
        [Route("LoadExemptionInitialData")]
        [SwaggerOperation(Tags = new[] { "Exemption" }, Summary = "LoadExemptionInitialData")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDDLData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadExemptionInitialData()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ExemptionApplicationServiceEndPoint"))
                {
                    var client1 = new ExemptionApplicationService.ExemptionApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entDDLData lentDDLData = new entDDLData();
                    lentDDLData = await client1.LoadExemptionInitialDataAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentDDLData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }
        #endregion

        #region CreateNewExemptionSearch

        [HttpGet]
        [Route("CreateNewExemptionSearch")]
        [SwaggerOperation(Tags = new[] { "Exemption" }, Summary = "CreateNewExemptionSearch")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entExemptionSearch))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewExemptionSearch()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ExemptionApplicationServiceEndPoint"))
                {
                    var client1 = new ExemptionApplicationService.ExemptionApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entExemptionSearch lentExemptionSearch = new entExemptionSearch();
                    lentExemptionSearch = await client1.CreateNewExemptionSearchAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentExemptionSearch));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region SearchExemption

        [HttpPost]
        [Route("SearchExemption")]
        [SwaggerOperation(Tags = new[] { "Exemption" }, Summary = "SearchExemption")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entExemptionSearchResult))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SearchExemption(entExemptionSearch aentExemptionSearch)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ExemptionApplicationServiceEndPoint"))
                {
                    var client1 = new ExemptionApplicationService.ExemptionApplicationServiceClient(channel1);
                    entExemptionSearchResult lentExemptionSearchResult = new entExemptionSearchResult();
                    lentExemptionSearchResult = await client1.SearchExemptionAsync(aentExemptionSearch, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentExemptionSearchResult));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #endregion


        [HttpPost]
        [Route("deleteExemptionApplicationAdditonalInfoDocument")]
        [SwaggerOperation(Tags = new[] { "Exemption" }, Summary = "deleteExemptionApplicationAdditonalInfoDocument")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entExemptionApplicationDocuments))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> deleteExemptionApplicationAdditonalInfoDocument(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ExemptionApplicationServiceEndPoint"))
                {
                    var client1 = new ExemptionApplicationService.ExemptionApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entExemptionApplicationDocuments lentExemptionApplicationDocuments = await client1.DeleteApplicationAdditonalInfoDocumentAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentExemptionApplicationDocuments));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        [HttpPost]
        [Route("PrintExemptionLetterForExemption")]
        [SwaggerOperation(Tags = new[] { "Exemption" }, Summary = "PrintExemptionLetterForExemption")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> PrintExemptionLetterForExemption(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ExemptionApplicationServiceEndPoint"))
                {
                    var client1 = new ExemptionApplicationService.ExemptionApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entByteData lentByteData = await client1.PrintExemptionLetterForExemptionAsync(aentLongData, this.gRPCMetadata.metadata);
                    if (lentByteData.ByteData != null)
                    {
                        MemoryStream ms = new MemoryStream(lentByteData.ByteData.ToByteArray());
                        return await Task.FromResult(new FileStreamResult(ms, "application/pdf"));
                    }
                    return null;
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("PrintRejectionExemption")]
        [SwaggerOperation(Tags = new[] { "Exemption" }, Summary = "PrintRejectionExemption")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> PrintRejectionExemption(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ExemptionApplicationServiceEndPoint"))
                {
                    var client1 = new ExemptionApplicationService.ExemptionApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entByteData lentByteData = await client1.PrintRejectionExemptionAsync(aentLongData, this.gRPCMetadata.metadata);
                    if (lentByteData.ByteData != null)
                    {
                        MemoryStream ms = new MemoryStream(lentByteData.ByteData.ToByteArray());
                        return await Task.FromResult(new FileStreamResult(ms, "application/pdf"));
                    }
                    return null;
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


    }
}
