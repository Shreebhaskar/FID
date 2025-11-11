using ApplicationEntity;
using CommonEntity;
using Galaxy.APIUtility;
using Google.Protobuf.WellKnownTypes;
using ITGCommonServiceContract;
using Microsoft.AspNetCore.Mvc;
using PermitApplicationEntityService;
using ResidencePermitEntityService;
using Swashbuckle.AspNetCore.Annotations;

namespace ExternalPortalAPI
{

    [ApiController]
    [Route("ExternalPortal/ResidentPermit")]
    public class ResidentPermitController : ControllerBase
    {
        private readonly IHttpContextAccessor _context;
        private readonly string Token;
        private gRPCMetadata gRPCMetadata;
        public const string ADMINSERVICE_ENDPOINT = "";
        public ResidentPermitController(IHttpContextAccessor context)
        {
            Token = context.HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            this.gRPCMetadata = new gRPCMetadata(Token);
        }

        #region GetResidentPermitApplicationInitialData

        [HttpGet]
        [Route("GetResidentPermitApplicationInitialData")]
        [SwaggerOperation(Tags = new[] { "ResidentPermit" }, Summary = "GetResidentPermitApplicationInitialData")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDDLData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> GetResidentPermitApplicationInitialData()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ResidentPermitApplicationService"))
                {
                    var client1 = new ResidentPermitApplicationService.ResidentPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entDDLData lentDDLData = new entDDLData();
                    lentDDLData = await client1.GetResidentPermitApplicationInitialDataAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentDDLData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region CreateNewResidentPermitApplicationSearch

        [HttpGet]
        [Route("CreateNewResidentPermitApplicationSearch")]
        [SwaggerOperation(Tags = new[] { "ResidentPermit" }, Summary = "CreateNewResidentPermitApplicationSearch")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entResidentPermitApplicationSearch))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewResidentPermitApplicationSearch()
        {
            try
            {      
                using (var channel1 = gRPCChannel.GetChannel("ResidentPermitApplicationService"))
                {
                    var client1 = new ResidentPermitApplicationService.ResidentPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entResidentPermitApplicationSearch lentPermitApplicationSearch = new entResidentPermitApplicationSearch();
                    lentPermitApplicationSearch = await client1.CreateNewResidentPermitApplicationSearchAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplicationSearch));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region SearchResidentPermitApplication

        [HttpPost]
        [Route("SearchResidentPermitApplication")]
        [SwaggerOperation(Tags = new[] { "ResidentPermit" }, Summary = "SearchResidentPermitApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entResidentPermitApplicationSearchResult))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SearchResidentPermitApplication(entResidentPermitApplicationSearch aentResidentPermitApplicationSearch)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ResidentPermitApplicationService"))
                {
                    var client1 = new ResidentPermitApplicationService.ResidentPermitApplicationServiceClient(channel1);
                    entResidentPermitApplicationSearchResult lentResidentPermitApplicationSearchResult = new entResidentPermitApplicationSearchResult();
                    lentResidentPermitApplicationSearchResult = await client1.SearchResidentPermitApplicationAsync(aentResidentPermitApplicationSearch, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentResidentPermitApplicationSearchResult));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region CreateNewResidentPermitApplication

        [HttpPost]
        [Route("CreateNewResidentPermitApplication")]
        [SwaggerOperation(Tags = new[] { "ResidentPermit" }, Summary = "CreateNewResidentPermitApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewResidentPermitApplication(entCreateApplicationBasedonQuestionaries aentPassingParam)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ResidentPermitApplicationService"))
                {
                    var client1 = new ResidentPermitApplicationService.ResidentPermitApplicationServiceClient(channel1);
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

        #region SaveResidentPermitApplicationBasedOnStepNumber

        [HttpPost]
        [Route("SaveResidentPermitApplicationBasedOnStepNumber")]
        [SwaggerOperation(Tags = new[] { "ResidentPermit" }, Summary = "SaveResidentPermitApplicationBasedOnStepNumber")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveResidentPermitApplicationBasedOnStepNumber(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ResidentPermitApplicationService"))
                {
                    var client1 = new ResidentPermitApplicationService.ResidentPermitApplicationServiceClient(channel1);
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

        #region OpenResidentPermitApplication

        [HttpPost]
        [Route("OpenResidentPermitApplication")]
        [SwaggerOperation(Tags = new[] { "ResidentPermit" }, Summary = "OpenResidentPermitApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenResidentPermitApplication(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ResidentPermitApplicationService"))
                {
                    var client1 = new ResidentPermitApplicationService.ResidentPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entPermitApplication lentPermitApplication = new entPermitApplication();
                   lentPermitApplication = await client1.OpenResidentPermitApplicationAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region SubmitResidentPermitApplication

        [HttpPost]
        [Route("SubmitResidentPermitApplication")]
        [SwaggerOperation(Tags = new[] { "ResidentPermit" }, Summary = "SubmitResidentPermitApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SubmitResidentPermitApplication(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ResidentPermitApplicationService"))
                {
                    var client1 = new ResidentPermitApplicationService.ResidentPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                  
                    entPermitApplication lentPermitApplication = await client1.SubmitResidentPermitApplicationAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region LoadResidentDiclaimerDocumentsList

        [HttpPost]
        [Route("LoadResidentDiclaimerDocumentsList")]
        [SwaggerOperation(Tags = new[] { "ResidentPermit" }, Summary = "LoadResidentDiclaimerDocumentsList")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDDLData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadDiclaimerDocumentsList(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ResidentPermitApplicationService"))
                {
                    var client1 = new ResidentPermitApplicationService.ResidentPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entDDLData lentDDLData = new entDDLData();
                    return await Task.FromResult(this.GetResponse(lentDDLData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region LoadResidentDocumentBasedonReferenceType
        [HttpPost]
        [Route("LoadResidentDocumentBasedonReferenceType")]
        [SwaggerOperation(Tags = new[] { "ResidentPermit" }, Summary = "LoadResidentDocumentBasedonReferenceType")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entResidentPermitApplicationDocumentsList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadDocumentBasedonReferenceType(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ResidentPermitApplicationService"))
                {
                    var client1 = new ResidentPermitApplicationService.ResidentPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                     entResidentPermitApplicationDocumentsList lentResidentPermitApplicationDocumentsList = await client1.LoadDocumentBasedonReferenceTypeAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentResidentPermitApplicationDocumentsList));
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
        [Route("ResidentUploadDocumentusingReferenceType")]
        [SwaggerOperation(Tags = new[] { "ResidentPermit" }, Summary = "ResidentUploadDocumentusingReferenceType")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entResidentPermitApplicationDocuments))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> UploadDocumentusingReferenceType(entResidentPermitApplicationDocuments aentResidentPermitApplicationDocuments)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ResidentPermitApplicationService"))
                {
                    var client1 = new ResidentPermitApplicationService.ResidentPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                     entResidentPermitApplicationDocuments lentResidentPermitApplicationDocuments = await client1.UploadDocumentusingReferenceTypeAsync(aentResidentPermitApplicationDocuments, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentResidentPermitApplicationDocuments));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }
        #endregion

        #region LoadResidentPermitCharactorDeclarationBasedonReferenceType
        [HttpPost]
        [Route("LoadResidentPermitCharactorDeclarationBasedonReferenceType")]
        [SwaggerOperation(Tags = new[] { "ResidentPermit" }, Summary = "LoadResidentPermitCharactorDeclarationBasedonReferenceType")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entResidentPermitApplicationCharactorDeclarationList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadResidentPermitCharactorDeclarationBasedonReferenceType(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ResidentPermitApplicationService"))
                {
                    var client1 = new ResidentPermitApplicationService.ResidentPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entResidentPermitApplicationCharactorDeclarationList lentResidentPermitApplicationCharactorDeclarationList = await client1.LoadCharactorDeclarationBasedonReferenceTypeAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentResidentPermitApplicationCharactorDeclarationList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }
        #endregion


        #region ResidentLoadCharactorDeclarationComments
        [HttpPost]
        [Route("ResidentLoadCharactorDeclarationComments")]
        [SwaggerOperation(Tags = new[] { "ResidentPermit" }, Summary = "ResidentLoadCharactorDeclarationComments")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ResidentLoadCharactorDeclarationComments(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ResidentPermitApplicationService"))
                {
                    var client1 = new ResidentPermitApplicationService.ResidentPermitApplicationServiceClient(channel1);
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

        #region ResidentLoadDocumentBasedonReferenceType
        [HttpPost]
        [Route("ResidentLoadDocumentBasedonReferenceType")]
        [SwaggerOperation(Tags = new[] { "ResidentPermit" }, Summary = "ResidentLoadDocumentBasedonReferenceType")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entResidentPermitApplicationDocuments))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ResidentLoadDocumentBasedonReferenceType(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ResidentPermitApplicationService"))
                {
                    var client1 = new ResidentPermitApplicationService.ResidentPermitApplicationServiceClient(channel1);
                  entResidentPermitApplicationDocumentsList lentResidentPermitApplicationDocumentsList = await client1.LoadDocumentBasedonReferenceTypeAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentResidentPermitApplicationDocumentsList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }
        #endregion

        #region ResidentLoadTermsAndConditionsBasedonReferenceType
        [HttpPost]
        [Route("ResidentLoadTermsAndConditionsBasedonReferenceType")]
        [SwaggerOperation(Tags = new[] { "ResidentPermit" }, Summary = "ResidentLoadTermsAndConditionsBasedonReferenceType")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entResidentPermitApplicationTermsAndConditionsList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ResidentLoadTermsAndConditionsBasedonReferenceType(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ResidentPermitApplicationService"))
                {
                    var client1 = new ResidentPermitApplicationService.ResidentPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entResidentPermitApplicationTermsAndConditionsList lentResidentPermitApplicationTermsAndConditionsList = await client1.LoadTermsAndConditionsBasedonReferenceTypeAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentResidentPermitApplicationTermsAndConditionsList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }
        #endregion

        #region ResidentLoadApplicationDeclarationBasedonReferenceType
        [HttpPost]
        [Route("ResidentLoadApplicationDeclarationBasedonReferenceType")]
        [SwaggerOperation(Tags = new[] { "ResidentPermit" }, Summary = "ResidentLoadApplicationDeclarationBasedonReferenceType")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entResidentPermitApplicationDeclarationList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ResidentLoadApplicationDeclarationBasedonReferenceType(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ResidentPermitApplicationService"))
                {
                    var client1 = new ResidentPermitApplicationService.ResidentPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entResidentPermitApplicationDeclarationList lentResidentPermitApplicationDeclarationList = await client1.LoadApplicationDeclarationBasedonReferenceTypeAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentResidentPermitApplicationDeclarationList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }
        #endregion

        #region SaveResidentPermitCharactorDeclarationWithComments
        [HttpPost]
        [Route("SaveResidentPermitCharactorDeclarationWithComments")]
        [SwaggerOperation(Tags = new[] { "ResidentPermit" }, Summary = "SaveResidentPermitCharactorDeclarationWithComments")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveResidentPermitCharactorDeclarationWithComments(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ResidentPermitApplicationService"))
                {
                    var client1 = new ResidentPermitApplicationService.ResidentPermitApplicationServiceClient(channel1);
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

        #region SaveResidentPermitApplicationDeclaration
        [HttpPost]
        [Route("SaveResidentPermitApplicationDeclaration")]
        [SwaggerOperation(Tags = new[] { "ResidentPermit" }, Summary = "SaveResidentPermitApplicationDeclaration")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entResidentPermitApplicationDeclarationList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveResidentPermitApplicationDeclaration(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ResidentPermitApplicationService"))
                {
                    var client1 = new ResidentPermitApplicationService.ResidentPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entPermitApplication lentPermitApplication = await client1.SaveApplicationDeclarationAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }
        #endregion

        #region SaveResidentPermitApplicationTermsAndConditions
        [HttpPost]
        [Route("SaveResidentPermitApplicationTermsAndConditions")]
        [SwaggerOperation(Tags = new[] { "ResidentPermit" }, Summary = "SaveResidentPermitApplicationTermsAndConditions")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveResidentPermitApplicationTermsAndConditions(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ResidentPermitApplicationService"))
                {
                    var client1 = new ResidentPermitApplicationService.ResidentPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entPermitApplication lentPermitApplication = await client1.SaveApplicationTermsAndConditionsAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }
        #endregion

        #region PrintResidentPermitApplication
        [HttpPost]
        [Route("PrintResidentPermitApplication")]
        [SwaggerOperation(Tags = new[] { "ResidentPermit" }, Summary = "PrintResidentPermitApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> PrintResidentPermitApplication(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ResidentPermitApplicationService"))
                {
                    var client1 = new ResidentPermitApplicationService.ResidentPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entByteData lentByteData = await client1.PrintResidentPermitApplicationAsync(aentLongData, gRPCMetadata.metadata);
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

        #region CreateResidentPrimaryApplicantPreviousVisitToFijiDetails
        [HttpGet]
        [Route("CreateResidentPrimaryApplicantPreviousVisitToFijiDetails")]
        [SwaggerOperation(Tags = new[] { "ResidentPermit" }, Summary = "CreateResidentPrimaryApplicantPreviousVisitToFijiDetails")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateResidentPrimaryApplicantPreviousVisitToFijiDetails()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ResidentPermitApplicationService"))
                {
                    var client1 = new ResidentPermitApplicationService.ResidentPermitApplicationServiceClient(channel1);
                    Empty lempty = new Empty();
                    entResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji lentResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji = await client1.CreatePrimaryApplicantPreviousVisitToFijiDetailsAsync(lempty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }
        #endregion

        #region SavePrimaryApplicantPreviousVisitToFijiDetails

        [HttpPost]
        [Route("SaveResidentPrimaryApplicantPreviousVisitToFijiDetails")]
        [SwaggerOperation(Tags = new[] { "ResidentPermit" }, Summary = "SaveResidentPrimaryApplicantPreviousVisitToFijiDetails")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entResidentPermitApplicationPrimaryApplicantPreviousVisitToFijiList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveResidentPrimaryApplicantPreviousVisitToFijiDetails(entResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji aentResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ResidentPermitApplicationService"))
                {
                    var client1 = new ResidentPermitApplicationService.ResidentPermitApplicationServiceClient(channel1);
                    Empty lempty = new Empty();
                    entResidentPermitApplicationPrimaryApplicantPreviousVisitToFijiList lentResidentPermitApplicationPrimaryApplicantPreviousVisitToFijiList = await client1.SavePrimaryApplicantPreviousVisitToFijiDetailsAsync(aentResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentResidentPermitApplicationPrimaryApplicantPreviousVisitToFijiList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }
        #endregion
        #region OpenResidentPrimaryApplicantPreviousVisitToFijiDetails
        [HttpPost]
        [Route("OpenResidentPrimaryApplicantPreviousVisitToFijiDetails")]
        [SwaggerOperation(Tags = new[] { "ResidentPermit" }, Summary = "OpenResidentPrimaryApplicantPreviousVisitToFijiDetails")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenResidentPrimaryApplicantPreviousVisitToFijiDetails(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("VisitorsVisaServiceEndPoint"))
                {
                    var client1 = new ResidentPermitApplicationService.ResidentPermitApplicationServiceClient(channel1);
                    Empty lempty = new Empty();
                    entResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji lentResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji = await client1.OpenPrimaryApplicantPreviousVisitToFijiDetailsAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }
        #endregion

        #region DeleteResidentPrimaryApplicantPreviousVisitToFijiDetails
        [HttpPost]
        [Route("DeleteResidentPrimaryApplicantPreviousVisitToFijiDetails")]
        [SwaggerOperation(Tags = new[] { "ResidentPermit" }, Summary = "DeleteResidentPrimaryApplicantPreviousVisitToFijiDetails")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entResidentPermitApplicationPrimaryApplicantPreviousVisitToFijiList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> DeleteResidentPrimaryApplicantPreviousVisitToFijiDetails(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ResidentPermitApplicationService"))
                {
                    var client1 = new ResidentPermitApplicationService.ResidentPermitApplicationServiceClient(channel1);
                    Empty lempty = new Empty();
                    entResidentPermitApplicationPrimaryApplicantPreviousVisitToFijiList lentResidentPermitApplicationPrimaryApplicantPreviousVisitToFijiList = await client1.DeletePrimaryApplicantPreviousVisitToFijiDetailsAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentResidentPermitApplicationPrimaryApplicantPreviousVisitToFijiList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }
        #endregion

        #region CreateResidentPrimaryApplicantResidentialAddressOfDecade
        [HttpGet]
        [Route("CreateResidentPrimaryApplicantResidentialAddressOfDecade")]
        [SwaggerOperation(Tags = new[] { "ResidentPermit" }, Summary = "CreateResidentPrimaryApplicantResidentialAddressOfDecade")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateResidentPrimaryApplicantResidentialAddressOfDecade()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ResidentPermitApplicationService"))
                {
                    var client1 = new ResidentPermitApplicationService.ResidentPermitApplicationServiceClient(channel1);
                    Empty lempty = new Empty();
                    entResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade lentResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade = await client1.CreatePrimaryApplicantResidentialAddressOfDecadeAsync(lempty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }
        #endregion

        #region SaveResidentPrimaryApplicantResidentialAddressOfDecade
        [HttpPost]
        [Route("SaveResidentPrimaryApplicantResidentialAddressOfDecade")]
        [SwaggerOperation(Tags = new[] { "ResidentPermit" }, Summary = "SaveResidentPrimaryApplicantResidentialAddressOfDecade")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecadelist))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveResidentPrimaryApplicantResidentialAddressOfDecade(entResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade aentResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ResidentPermitApplicationService"))
                {
                    var client1 = new ResidentPermitApplicationService.ResidentPermitApplicationServiceClient(channel1);
                    Empty lempty = new Empty();
                    entResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecadelist lentResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecadelist = await client1.SavePrimaryApplicantResidentialAddressOfDecadeAsync(aentResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecadelist));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }
        #endregion

        [HttpPost]
        [Route("OpenResidentPrimaryApplicantResidentialAddressOfDecade")]
        [SwaggerOperation(Tags = new[] { "ResidentPermit" }, Summary = "OpenResidentPrimaryApplicantResidentialAddressOfDecade")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenResidentPrimaryApplicantResidentialAddressOfDecade(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ResidentPermitApplicationService"))
                {
                    var client1 = new ResidentPermitApplicationService.ResidentPermitApplicationServiceClient(channel1);
                    Empty lempty = new Empty();
                    entResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade lentResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade = await client1.OpenPrimaryApplicantResidentialAddressOfDecadeAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("DeleteResidentPrimaryApplicantResidentialAddressOfDecade")]
        [SwaggerOperation(Tags = new[] { "ResidentPermit" }, Summary = "DeleteResidentPrimaryApplicantResidentialAddressOfDecade")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecadelist))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> DeleteResidentPrimaryApplicantResidentialAddressOfDecade(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ResidentPermitApplicationService"))
                {
                    var client1 = new ResidentPermitApplicationService.ResidentPermitApplicationServiceClient(channel1);
                    Empty lempty = new Empty();
                    entResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecadelist lentResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecadelist = await client1.DeletePrimaryApplicantResidentialAddressOfDecadeAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecadelist));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        #region ResidentPermitPrimaryApplicantContactDetailInFiji

        [HttpGet]
        [Route("CreateResidentPermitPrimaryApplicantContactDetailInFiji")]
        [SwaggerOperation(Tags = new[] { "ResidentPermit" }, Summary = "CreateResidentPermitPrimaryApplicantContactDetailInFiji")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entResidentPermitApplicationPrimaryApplicantContactDetailInFiji))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateResidentPermitPrimaryApplicantContactDetailInFiji()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ResidentPermitApplicationService"))
                {
                    var client1 = new ResidentPermitApplicationService.ResidentPermitApplicationServiceClient(channel1);
                    Empty lempty = new Empty();
                    entResidentPermitApplicationPrimaryApplicantContactDetailInFiji lentResidentPermitApplicationPrimaryApplicantContactDetailInFiji = await client1.CreatePrimaryApplicantContactDetailInFijiAsync(lempty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentResidentPermitApplicationPrimaryApplicantContactDetailInFiji));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }



        [HttpPost]
        [Route("SaveResidentPermitPrimaryApplicantContactDetailInFiji")]
        [SwaggerOperation(Tags = new[] { "ResidentPermit" }, Summary = "SaveResidentPermitPrimaryApplicantContactDetailInFiji")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entResidentPermitApplicationPrimaryApplicantContactDetailInFijiList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveResidentPermitPrimaryApplicantContactDetailInFiji(entResidentPermitApplicationPrimaryApplicantContactDetailInFiji aentResidentPermitApplicationPrimaryApplicantContactDetailInFiji)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ResidentPermitApplicationService"))
                {
                    var client1 = new ResidentPermitApplicationService.ResidentPermitApplicationServiceClient(channel1);
                    Empty lempty = new Empty();
                    entResidentPermitApplicationPrimaryApplicantContactDetailInFijiList lentResidentPermitApplicationPrimaryApplicantContactDetailInFijilist = await client1.SavePrimaryApplicantContactDetailInFijiAsync(aentResidentPermitApplicationPrimaryApplicantContactDetailInFiji, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentResidentPermitApplicationPrimaryApplicantContactDetailInFijilist));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        [HttpPost]
        [Route("OpenResidentPermitPrimaryApplicantContactDetailInFiji")]
        [SwaggerOperation(Tags = new[] { "ResidentPermit" }, Summary = "OpenResidentPermitPrimaryApplicantContactDetailInFiji")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entResidentPermitApplicationPrimaryApplicantContactDetailInFiji))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenResidentPermitPrimaryApplicantContactDetailInFiji(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ResidentPermitApplicationService"))
                {
                    var client1 = new ResidentPermitApplicationService.ResidentPermitApplicationServiceClient(channel1);
                    Empty lempty = new Empty();
                    entResidentPermitApplicationPrimaryApplicantContactDetailInFiji lentResidentPermitApplicationPrimaryApplicantContactDetailInFiji = await client1.OpenPrimaryApplicantContactDetailInFijiAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentResidentPermitApplicationPrimaryApplicantContactDetailInFiji));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("DeleteResidentPermitPrimaryApplicantContactDetailInFiji")]
        [SwaggerOperation(Tags = new[] { "ResidentPermit" }, Summary = "DeleteResidentPermitPrimaryApplicantContactDetailInFiji")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entResidentPermitApplicationPrimaryApplicantContactDetailInFijiList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> DeleteResidentPermitPrimaryApplicantContactDetailInFiji(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ResidentPermitApplicationService"))
                {
                    var client1 = new ResidentPermitApplicationService.ResidentPermitApplicationServiceClient(channel1);
                    Empty lempty = new Empty();
                    entResidentPermitApplicationPrimaryApplicantContactDetailInFijiList lentResidentPermitApplicationPrimaryApplicantContactDetailInFijilist = await client1.DeletePrimaryApplicantContactDetailInFijiAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentResidentPermitApplicationPrimaryApplicantContactDetailInFijilist));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region ResidentPermitPrimaryApplicantDetailsToCompleteApplication
        [HttpGet]
        [Route("CreateResidentPermitPrimaryApplicantDetailsToCompleteApplication")]
        [SwaggerOperation(Tags = new[] { "ResidentPermit" }, Summary = "CreateResidentPermitPrimaryApplicantDetailsToCompleteApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateResidentPermitPrimaryApplicantDetailsToCompleteApplication()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ResidentPermitApplicationService"))
                {
                    var client1 = new ResidentPermitApplicationService.ResidentPermitApplicationServiceClient(channel1);
                    Empty lempty = new Empty();
                    entResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication lentResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication = await client1.CreatePrimaryApplicantDetailsToCompleteApplicationAsync(lempty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }



        [HttpPost]
        [Route("SaveResidentPermitPrimaryApplicantDetailsToCompleteApplication")]
        [SwaggerOperation(Tags = new[] { "ResidentPermit" }, Summary = "SaveResidentPermitPrimaryApplicantDetailsToCompleteApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplicationList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveResidentPermitPrimaryApplicantDetailsToCompleteApplication(entResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication aentResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ResidentPermitApplicationService"))
                {
                    var client1 = new ResidentPermitApplicationService.ResidentPermitApplicationServiceClient(channel1);
                    Empty lempty = new Empty();
                    entResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplicationList lentResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplicationlist = await client1.SavePrimaryApplicantDetailsToCompleteApplicationAsync(aentResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplicationlist));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        [HttpPost]
        [Route("OpenResidentPermitPrimaryApplicantDetailsToCompleteApplication")]
        [SwaggerOperation(Tags = new[] { "ResidentPermit" }, Summary = "OpenResidentPermitPrimaryApplicantDetailsToCompleteApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenResidentPermitPrimaryApplicantDetailsToCompleteApplication(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ResidentPermitApplicationService"))
                {
                    var client1 = new ResidentPermitApplicationService.ResidentPermitApplicationServiceClient(channel1);
                    Empty lempty = new Empty();
                    entResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication lentResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication = await client1.OpenPrimaryApplicantDetailsToCompleteApplicationAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("DeleteResidentPermitPrimaryApplicantDetailsToCompleteApplication")]
        [SwaggerOperation(Tags = new[] { "ResidentPermit" }, Summary = "DeleteResidentPermitPrimaryApplicantDetailsToCompleteApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplicationList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> DeleteResidentPermitPrimaryApplicantDetailsToCompleteApplication(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ResidentPermitApplicationService"))
                {
                    var client1 = new ResidentPermitApplicationService.ResidentPermitApplicationServiceClient(channel1);
                    Empty lempty = new Empty();
                    entResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplicationList lentResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplicationlist = await client1.DeletePrimaryApplicantDetailsToCompleteApplicationAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentResidentPermitApplicationPrimaryApplicantDetailsToCompleteApplicationlist));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region ResidentPermitPrimaryApplicantDependentDetails

        [HttpGet]
        [Route("CreateResidentPermitPrimaryApplicantDependentDetails")]
        [SwaggerOperation(Tags = new[] { "ResidentPermit" }, Summary = "CreateResidentPermitPrimaryApplicantDependentDetails")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entResidentPermitApplicationPrimaryApplicantDependentDetails))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateResidentPermitPrimaryApplicantDependentDetails()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ResidentPermitApplicationService"))
                {
                    var client1 = new ResidentPermitApplicationService.ResidentPermitApplicationServiceClient(channel1);
                    Empty lempty = new Empty();
                    entResidentPermitApplicationPrimaryApplicantDependentDetails lentResidentPermitApplicationPrimaryApplicantDependentDetails = await client1.CreatePrimaryApplicantDependentDetailsAsync(lempty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentResidentPermitApplicationPrimaryApplicantDependentDetails));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }



        [HttpPost]
        [Route("SaveResidentPermitPrimaryApplicantDependentDetails")]
        [SwaggerOperation(Tags = new[] { "ResidentPermit" }, Summary = "SaveResidentPermitPrimaryApplicantDependentDetails")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entResidentPermitApplicationPrimaryApplicantDependentDetails))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveResidentPermitPrimaryApplicantDependentDetails(entResidentPermitApplicationPrimaryApplicantDependentDetails aentResidentPermitApplicationPrimaryApplicantDependentDetails)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ResidentPermitApplicationService"))
                {
                    var client1 = new ResidentPermitApplicationService.ResidentPermitApplicationServiceClient(channel1);
                    Empty lempty = new Empty();
                    entResidentPermitApplicationPrimaryApplicantDependentDetails lentResidentPermitApplicationPrimaryApplicantDependentDetailslist = await client1.SavePrimaryApplicantDependentDetailsAsync(aentResidentPermitApplicationPrimaryApplicantDependentDetails, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentResidentPermitApplicationPrimaryApplicantDependentDetailslist));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        [HttpPost]
        [Route("OpenResidentPermitPrimaryApplicantDependentDetails")]
        [SwaggerOperation(Tags = new[] { "ResidentPermit" }, Summary = "OpenResidentPermitPrimaryApplicantDependentDetails")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entResidentPermitApplicationPrimaryApplicantDependentDetails))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenResidentPermitPrimaryApplicantDependentDetails(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ResidentPermitApplicationService"))
                {
                    var client1 = new ResidentPermitApplicationService.ResidentPermitApplicationServiceClient(channel1);
                    Empty lempty = new Empty();
                    entResidentPermitApplicationPrimaryApplicantDependentDetails lentResidentPermitApplicationPrimaryApplicantDependentDetails = await client1.OpenPrimaryApplicantDependentDetailsAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentResidentPermitApplicationPrimaryApplicantDependentDetails));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("DeleteResidentPermitPrimaryApplicantDependentDetails")]
        [SwaggerOperation(Tags = new[] { "ResidentPermit" }, Summary = "DeleteResidentPermitPrimaryApplicantDependentDetails")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entResidentPermitApplicationPrimaryApplicantDependentDetailsList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> DeleteResidentPermitPrimaryApplicantDependentDetails(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ResidentPermitApplicationService"))
                {
                    var client1 = new ResidentPermitApplicationService.ResidentPermitApplicationServiceClient(channel1);
                    Empty lempty = new Empty();
                    entResidentPermitApplicationPrimaryApplicantDependentDetailsList lentResidentPermitApplicationPrimaryApplicantDependentDetailsList = await client1.DeletePrimaryApplicantDependentDetailsAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentResidentPermitApplicationPrimaryApplicantDependentDetailsList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("LoadResidentPermitPrimaryApplicantDependentDetails")]
        [SwaggerOperation(Tags = new[] { "ResidentPermit" }, Summary = "LoadResidentPermitPrimaryApplicantDependentDetails")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entResidentPermitApplicationPrimaryApplicantDependentDetailsList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadResidentPermitPrimaryApplicantDependentDetails(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ResidentPermitApplicationService"))
                {
                    var client1 = new ResidentPermitApplicationService.ResidentPermitApplicationServiceClient(channel1);
                    Empty lempty = new Empty();
                    entResidentPermitApplicationPrimaryApplicantDependentDetailsList lentResidentPermitApplicationPrimaryApplicantDependentDetailslist = await client1.LoadPrimaryApplicantDependentDetailsAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentResidentPermitApplicationPrimaryApplicantDependentDetailslist));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion




        [HttpPost]
        [Route("LoadResidentPermitDiclaimerEligibilityList")]
        [SwaggerOperation(Tags = new[] { "ResidentPermit" }, Summary = "LoadResidentPermitDiclaimerEligibilityList")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDDLData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadResidentPermitDiclaimerEligibilityList(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ResidentPermitApplicationService"))
                {
                    var client1 = new ResidentPermitApplicationService.ResidentPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entDDLData lentDDLData = await client1.LoadResidentPermitDiclaimerEligibilityListAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentDDLData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        [HttpPost]
        [Route("LoadResidentPermitDiclaimerDocumentList")]
        [SwaggerOperation(Tags = new[] { "ResidentPermit" }, Summary = "LoadResidentPermitDiclaimerDocumentList")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDDLData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadResidentPermitDiclaimerDocumentList(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ResidentPermitApplicationService"))
                {
                    var client1 = new ResidentPermitApplicationService.ResidentPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                   entDDLData lentDDLData = await client1.LoadResidentPermitDiclaimerDocumentListAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentDDLData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("DeleteResidentApplicationDocumentBasedOnParameter")]
        [SwaggerOperation(Tags = new[] { "ResidentPermit" }, Summary = "DeleteResidentApplicationDocumentBasedOnParameter")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entResidentPermitApplicationDocumentsList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> DeleteResidentApplicationDocumentBasedOnParameter(entResidentPermitDocumentDelete aentResidentPermitDocumentDelete)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ResidentPermitApplicationService"))
                {
                    var client1 = new ResidentPermitApplicationService.ResidentPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entResidentPermitApplicationDocumentsList lentResidentPermitApplicationDocumentsList = await client1.DeleteApplicationDocumentBasedOnParameterAsync(aentResidentPermitDocumentDelete, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentResidentPermitApplicationDocumentsList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("PrintResidentCharacterDeclarationPDF")]
        [SwaggerOperation(Tags = new[] { "ResidentPermit" }, Summary = "PrintResidentCharacterDeclarationPDF")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> PrintResidentCharacterDeclarationPDF(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ResidentPermitApplicationService"))
                {
                    var client1 = new ResidentPermitApplicationService.ResidentPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entByteData lentByteData = await client1.PrintCharacterDeclarationPDFAsync(aentPermitApplication, gRPCMetadata.metadata);
                    if (lentByteData.ByteData != null)
                    {
                        MemoryStream ms = new MemoryStream(lentByteData.ByteData.ToByteArray());
                        return await Task.FromResult(new FileStreamResult(ms, "application/pdf"));
                    }
                    return await Task.FromResult(this.GetResponse(new entByteData()));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        [HttpPost]
        [Route("deleteResidentPermitApplicationAdditonalInfoDocument")]
        [SwaggerOperation(Tags = new[] { "ResidentPermit" }, Summary = "deleteResidentPermitApplicationAdditonalInfoDocument")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entResidentPermitApplicationDocuments))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> deleteResidentPermitApplicationAdditonalInfoDocument(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ResidentPermitApplicationService"))
                {
                    var client1 = new ResidentPermitApplicationService.ResidentPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entResidentPermitApplicationDocuments lentResidentPermitApplicationDocuments = await client1.DeleteApplicationAdditonalInfoDocumentAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentResidentPermitApplicationDocuments));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        #region Appeal

        [HttpPost]
        [Route("ApplyResidentAppealApplication")]
        [SwaggerOperation(Tags = new[] { "ResidentPermit" }, Summary = "ApplyResidentAppealApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ApplyResidentAppealApplication(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ResidentPermitApplicationService"))
                {
                    var client1 = new ResidentPermitApplicationService.ResidentPermitApplicationServiceClient(channel1);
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

        [HttpPost]
        [Route("LoadResidentRejectionReason")]
        [SwaggerOperation(Tags = new[] { "ResidentPermit" }, Summary = "LoadResidentRejectionReason")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entListString))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadResidentRejectionReason(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ResidentPermitApplicationService"))
                {
                    var client1 = new ResidentPermitApplicationService.ResidentPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entListString lentListString = await client1.LoadRejectionReasonAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentListString));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }
        [HttpPost]
        [Route("LoadResidentAppealApplication")]
        [SwaggerOperation(Tags = new[] { "ResidentPermit" }, Summary = "LoadResidentAppealApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadResidentAppealApplication(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ResidentPermitApplicationService"))
                {
                    var client1 = new ResidentPermitApplicationService.ResidentPermitApplicationServiceClient(channel1);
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



        [HttpGet]
        [Route("CreateResidentPrimaryApplicantCriminalOffenceDetails")]
        [SwaggerOperation(Tags = new[] { "ResidentPermit" }, Summary = "CreateResidentPrimaryApplicantCriminalOffenceDetails")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateResidentPrimaryApplicantCriminalOffenceDetails()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ResidentPermitApplicationService"))
                {
                    var client1 = new ResidentPermitApplicationService.ResidentPermitApplicationServiceClient(channel1);
                    Empty lempty = new Empty();
                    entResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails lentResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails = await client1.CreatePrimaryApplicantCriminalOffenceDetailsAsync(lempty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        [HttpPost]
        [Route("OpenResidentPrimaryApplicantCriminalOffenceDetails")]
        [SwaggerOperation(Tags = new[] { "ResidentPermit" }, Summary = "OpenResidentPrimaryApplicantCriminalOffenceDetails")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenPrimaryApplicantCriminalOffenceDetails(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ResidentPermitApplicationService"))
                {
                    var client1 = new ResidentPermitApplicationService.ResidentPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails lentResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails = await client1.OpenPrimaryApplicantCriminalOffenceDetailsAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        [HttpPost]
        [Route("SaveResidentPrimaryApplicantCriminalOffenceDetails")]
        [SwaggerOperation(Tags = new[] { "ResidentPermit" }, Summary = "SaveResidentPrimaryApplicantCriminalOffenceDetails")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveResidentPrimaryApplicantCriminalOffenceDetails(entResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails aentResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ResidentPermitApplicationService"))
                {
                    var client1 = new ResidentPermitApplicationService.ResidentPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entResidentPermitApplicationPrimaryApplicantCriminalOffenceDetailslist lentResidentPermitApplicationPrimaryApplicantCriminalOffenceDetailslist = await client1.SavePrimaryApplicantCriminalOffenceDetailsAsync(aentResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentResidentPermitApplicationPrimaryApplicantCriminalOffenceDetailslist));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        [HttpPost]
        [Route("DeleteResidentPrimaryApplicantCriminalOffenceDetails")]
        [SwaggerOperation(Tags = new[] { "ResidentPermit" }, Summary = "DeleteResidentPrimaryApplicantCriminalOffenceDetails")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> DeleteResidentPrimaryApplicantCriminalOffenceDetails(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ResidentPermitApplicationService"))
                {
                    var client1 = new ResidentPermitApplicationService.ResidentPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entResidentPermitApplicationPrimaryApplicantCriminalOffenceDetailslist lentResidentPermitApplicationPrimaryApplicantCriminalOffenceDetailslist = await client1.DeletePrimaryApplicantCriminalOffenceDetailsAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentResidentPermitApplicationPrimaryApplicantCriminalOffenceDetailslist));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("ResidentDependentValidation")]
        [SwaggerOperation(Tags = new[] { "ResidentPermit" }, Summary = "ResidentDependentValidation")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entResidentPermitApplicationPrimaryApplicantDetail))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ResidentDependentValidation(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ResidentPermitApplicationService"))
                {
                    var client1 = new ResidentPermitApplicationService.ResidentPermitApplicationServiceClient(channel1);
                    Empty lempty = new Empty();
                    entResidentPermitApplicationPrimaryApplicantDetail lentResidentPermitApplicationPrimaryApplicantDetail = await client1.DependentValidationAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentResidentPermitApplicationPrimaryApplicantDetail));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpGet]
        [Route("CreateResidentPrimaryApplicantAssuredIncomeDetails")]
        [SwaggerOperation(Tags = new[] { "ResidentPermit" }, Summary = "CreateResidentPrimaryApplicantAssuredIncomeDetails")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateResidentPrimaryApplicantAssuredIncomeDetails()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ResidentPermitApplicationService"))
                {
                    var client1 = new ResidentPermitApplicationService.ResidentPermitApplicationServiceClient(channel1);
                    Empty lempty = new Empty();
                    entResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails lentResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails = await client1.CreatePrimaryApplicantAssuredIncomeDetailsAsync(lempty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        [HttpPost]
        [Route("OpenResidentPrimaryApplicantAssuredIncomeDetails")]
        [SwaggerOperation(Tags = new[] { "ResidentPermit" }, Summary = "OpenResidentPrimaryApplicantAssuredIncomeDetails")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenResidentPrimaryApplicantAssuredIncomeDetails(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ResidentPermitApplicationService"))
                {
                    var client1 = new ResidentPermitApplicationService.ResidentPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails lentResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails = await client1.OpenPrimaryApplicantAssuredIncomeDetailsAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        [HttpPost]
        [Route("SaveResidentPrimaryApplicantAssuredIncomeDetails")]
        [SwaggerOperation(Tags = new[] { "ResidentPermit" }, Summary = "SaveResidentPrimaryApplicantAssuredIncomeDetails")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entResidentPermitApplicationPrimaryApplicantAssuredIncomeDetailsList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveResidentPrimaryApplicantAssuredIncomeDetails(entResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails aentResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ResidentPermitApplicationService"))
                {
                    var client1 = new ResidentPermitApplicationService.ResidentPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entResidentPermitApplicationPrimaryApplicantAssuredIncomeDetailsList lentResidentPermitApplicationPrimaryApplicantAssuredIncomeDetailsList = await client1.SavePrimaryApplicantAssuredIncomeDetailsAsync(aentResidentPermitApplicationPrimaryApplicantAssuredIncomeDetails, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentResidentPermitApplicationPrimaryApplicantAssuredIncomeDetailsList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        [HttpPost]
        [Route("DeleteResidentPrimaryApplicantAssuredIncomeDetails")]
        [SwaggerOperation(Tags = new[] { "ResidentPermit" }, Summary = "DeleteResidentPrimaryApplicantAssuredIncomeDetails")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entResidentPermitApplicationPrimaryApplicantAssuredIncomeDetailsList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> DeleteResidentPrimaryApplicantAssuredIncomeDetails(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ResidentPermitApplicationService"))
                {
                    var client1 = new ResidentPermitApplicationService.ResidentPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entResidentPermitApplicationPrimaryApplicantAssuredIncomeDetailsList lentResidentPermitApplicationPrimaryApplicantAssuredIncomeDetailsList = await client1.DeletePrimaryApplicantAssuredIncomeDetailsAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentResidentPermitApplicationPrimaryApplicantAssuredIncomeDetailsList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        [HttpGet]
        [Route("CreateResidentPrimaryApplicantPurposeToResideInFijiDetails")]
        [SwaggerOperation(Tags = new[] { "ResidentPermit" }, Summary = "CreateResidentPrimaryApplicantPurposeToResideInFijiDetails")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateResidentPrimaryApplicantPurposeToResideInFijiDetails()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ResidentPermitApplicationService"))
                {
                    var client1 = new ResidentPermitApplicationService.ResidentPermitApplicationServiceClient(channel1);
                    Empty lempty = new Empty();
                    entResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji lentResidentPermitApplicationPrimaryApplicantPurposeToResideInFijiDetails = await client1.CreatePrimaryApplicantPurposeToResideInFijiDetailsAsync(lempty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentResidentPermitApplicationPrimaryApplicantPurposeToResideInFijiDetails));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        [HttpPost]
        [Route("OpenResidentPrimaryApplicantPurposeToResideInFijiDetails")]
        [SwaggerOperation(Tags = new[] { "ResidentPermit" }, Summary = "OpenResidentPrimaryApplicantPurposeToResideInFijiDetails")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenResidentPrimaryApplicantPurposeToResideInFijiDetails(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ResidentPermitApplicationService"))
                {
                    var client1 = new ResidentPermitApplicationService.ResidentPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji lentResidentPermitApplicationPrimaryApplicantPurposeToResideInFijiDetails = await client1.OpenPrimaryApplicantPurposeToResideInFijiDetailsAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentResidentPermitApplicationPrimaryApplicantPurposeToResideInFijiDetails));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        [HttpPost]
        [Route("SaveResidentPrimaryApplicantPurposeToResideInFijiDetails")]
        [SwaggerOperation(Tags = new[] { "ResidentPermit" }, Summary = "SaveResidentPrimaryApplicantPurposeToResideInFijiDetails")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entResidentPermitApplicationPrimaryApplicantPurposeToResideInFijiList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveResidentPrimaryApplicantPurposeToResideInFijiDetails(entResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji aentResidentPermitApplicationPrimaryApplicantPurposeToResideInFijiDetails)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ResidentPermitApplicationService"))
                {
                    var client1 = new ResidentPermitApplicationService.ResidentPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entResidentPermitApplicationPrimaryApplicantPurposeToResideInFijiList lentResidentPermitApplicationPrimaryApplicantPurposeToResideInFijiDetailsList = await client1.SavePrimaryApplicantPurposeToResideInFijiDetailsAsync(aentResidentPermitApplicationPrimaryApplicantPurposeToResideInFijiDetails, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentResidentPermitApplicationPrimaryApplicantPurposeToResideInFijiDetailsList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        [HttpPost]
        [Route("DeleteResidentPrimaryApplicantPurposeToResideInFijiDetails")]
        [SwaggerOperation(Tags = new[] { "ResidentPermit" }, Summary = "DeleteResidentPrimaryApplicantPurposeToResideInFijiDetails")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entResidentPermitApplicationPrimaryApplicantPurposeToResideInFijiList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> DeleteResidentPrimaryApplicantPurposeToResideInFijiDetails(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ResidentPermitApplicationService"))
                {
                    var client1 = new ResidentPermitApplicationService.ResidentPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entResidentPermitApplicationPrimaryApplicantPurposeToResideInFijiList lentResidentPermitApplicationPrimaryApplicantPurposeToResideInFijiDetailsList = await client1.DeletePrimaryApplicantPurposeToResideInFijiDetailsAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentResidentPermitApplicationPrimaryApplicantPurposeToResideInFijiDetailsList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        [HttpGet]
        [Route("CreateResidentPrimaryApplicantFamilyDetailsOutsideFiji")]
        [SwaggerOperation(Tags = new[] { "ResidentPermit" }, Summary = "CreateResidentPrimaryApplicantFamilyDetailsOutsideFiji")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateResidentPrimaryApplicantFamilyDetailsOutsideFiji()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ResidentPermitApplicationService"))
                {
                    var client1 = new ResidentPermitApplicationService.ResidentPermitApplicationServiceClient(channel1);
                    Empty lempty = new Empty();
                    entResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji lentResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji = await client1.CreatePrimaryApplicantFamilyDetailsOutsideFijiAsync(lempty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        [HttpPost]
        [Route("OpenResidentPrimaryApplicantFamilyDetailsOutsideFiji")]
        [SwaggerOperation(Tags = new[] { "ResidentPermit" }, Summary = "OpenResidentPrimaryApplicantFamilyDetailsOutsideFiji")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenResidentPrimaryApplicantFamilyDetailsOutsideFiji(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ResidentPermitApplicationService"))
                {
                    var client1 = new ResidentPermitApplicationService.ResidentPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji lentResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji = await client1.OpenPrimaryApplicantFamilyDetailsOutsideFijiAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        [HttpPost]
        [Route("SaveResidentPrimaryApplicantFamilyDetailsOutsideFiji")]
        [SwaggerOperation(Tags = new[] { "ResidentPermit" }, Summary = "SaveResidentPrimaryApplicantFamilyDetailsOutsideFiji")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFijiList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveResidentPrimaryApplicantFamilyDetailsOutsideFiji(entResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji aentResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ResidentPermitApplicationService"))
                {
                    var client1 = new ResidentPermitApplicationService.ResidentPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFijiList lentResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFijiList = await client1.SavePrimaryApplicantFamilyDetailsOutsideFijiAsync(aentResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFijiList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        [HttpPost]
        [Route("DeleteResidentPrimaryApplicantFamilyDetailsOutsideFiji")]
        [SwaggerOperation(Tags = new[] { "ResidentPermit" }, Summary = "DeleteResidentPrimaryApplicantFamilyDetailsOutsideFiji")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFijiList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> DeleteResidentPrimaryApplicantFamilyDetailsOutsideFiji(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ResidentPermitApplicationService"))
                {
                    var client1 = new ResidentPermitApplicationService.ResidentPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFijiList lentResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFijiList = await client1.DeletePrimaryApplicantFamilyDetailsOutsideFijiAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFijiList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }
    }
}
