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
    [Route("ExternalPortal/StudyPermit")]
    public class StudyPermitController : ControllerBase
    {
        private readonly IHttpContextAccessor _context;
        private readonly string Token;
        private gRPCMetadata gRPCMetadata;
        public const string ADMINSERVICE_ENDPOINT = "";
        public StudyPermitController(IHttpContextAccessor context)
        {
            Token = context.HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            this.gRPCMetadata = new gRPCMetadata(Token);
        }

        #region GetStudyPermitApplicationInitialData

        [HttpGet]
        [Route("GetStudyPermitApplicationInitialData")]
        [SwaggerOperation(Tags = new[] { "StudyPermit" }, Summary = "GetStudyPermitApplicationInitialData")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDDLData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> GetStudyPermitApplicationInitialData()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("StudyPermitServiceEndPoint"))
                {
                    var client1 = new StudyPermitApplicationService.StudyPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entDDLData lentDDLData = new entDDLData();
                    lentDDLData = await client1.GetStudyPermitApplicationInitialDataAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentDDLData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region CreateNewStudyPermitApplicationSearch

        [HttpGet]
        [Route("CreateNewStudyPermitApplicationSearch")]
        [SwaggerOperation(Tags = new[] { "StudyPermit" }, Summary = "CreateNewStudyPermitApplicationSearch")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStudyPermitApplicationSearch))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewStudyPermitApplicationSearch()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("StudyPermitServiceEndPoint"))
                {
                    var client1 = new StudyPermitApplicationService.StudyPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entStudyPermitApplicationSearch lentPermitApplicationSearch = new entStudyPermitApplicationSearch();
                    lentPermitApplicationSearch = await client1.CreateNewStudyPermitApplicationSearchAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplicationSearch));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region SearchStudyPermitApplication

        [HttpPost]
        [Route("SearchStudyPermitApplication")]
        [SwaggerOperation(Tags = new[] { "StudyPermit" }, Summary = "SearchStudyPermitApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStudyPermitApplicationSearchResult))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SearchStudyPermitApplication(entStudyPermitApplicationSearch aentStudyPermitApplicationSearch)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("StudyPermitServiceEndPoint"))
                {
                    var client1 = new StudyPermitApplicationService.StudyPermitApplicationServiceClient(channel1);
                    entStudyPermitApplicationSearchResult lentStudyPermitApplicationSearchResult = new entStudyPermitApplicationSearchResult();
                    lentStudyPermitApplicationSearchResult = await client1.SearchStudyPermitApplicationAsync(aentStudyPermitApplicationSearch, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStudyPermitApplicationSearchResult));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region CreateNewStudyPermitApplication

        [HttpPost]
        [Route("CreateNewStudyPermitApplication")]
        [SwaggerOperation(Tags = new[] { "StudyPermit" }, Summary = "CreateNewStudyPermitApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewStudyPermitApplication(entCreateApplicationBasedonQuestionaries aentPassingParam)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("StudyPermitServiceEndPoint"))
                {
                    var client1 = new StudyPermitApplicationService.StudyPermitApplicationServiceClient(channel1);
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

        #region SaveStudyPermitApplicationBasedOnStepNumber

        [HttpPost]
        [Route("SaveStudyPermitApplicationBasedOnStepNumber")]
        [SwaggerOperation(Tags = new[] { "StudyPermit" }, Summary = "SaveStudyPermitApplicationBasedOnStepNumber")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveStudyPermitApplicationBasedOnStepNumber(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("StudyPermitServiceEndPoint"))
                {
                    var client1 = new StudyPermitApplicationService.StudyPermitApplicationServiceClient(channel1);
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

        #region OpenStudyPermitApplication

        [HttpPost]
        [Route("OpenStudyPermitApplication")]
        [SwaggerOperation(Tags = new[] { "StudyPermit" }, Summary = "OpenStudyPermitApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenStudyPermitApplication(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("StudyPermitServiceEndPoint"))
                {
                    var client1 = new StudyPermitApplicationService.StudyPermitApplicationServiceClient(channel1);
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

        #region SubmitStudyPermitApplication

        [HttpPost]
        [Route("SubmitStudyPermitApplication")]
        [SwaggerOperation(Tags = new[] { "StudyPermit" }, Summary = "SubmitStudyPermitApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SubmitStudyPermitApplication(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("StudyPermitServiceEndPoint"))
                {
                    var client1 = new StudyPermitApplicationService.StudyPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entPermitApplication lentPermitApplication = await client1.SubmitStudyPermitApplicationAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region LoadStudyDiclaimerDocumentsList

        [HttpPost]
        [Route("LoadStudyDiclaimerDocumentsList")]
        [SwaggerOperation(Tags = new[] { "StudyPermit" }, Summary = "LoadStudyDiclaimerDocumentsList")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDDLData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadDiclaimerDocumentsList(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("StudyPermitServiceEndPoint"))
                {
                    var client1 = new StudyPermitApplicationService.StudyPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    //entDDLData lentDDLData = await client1.LoadDiclaimerDocumentsListAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(new entDDLData()));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion


        [HttpPost]
        [Route("LoadStudyDocumentBasedonReferenceType")]
        [SwaggerOperation(Tags = new[] { "StudyPermit" }, Summary = "LoadStudyDocumentBasedonReferenceType")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStudyPermitApplicationDocumentsList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadDocumentBasedonReferenceType(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("StudyPermitServiceEndPoint"))
                {
                    var client1 = new StudyPermitApplicationService.StudyPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entStudyPermitApplicationDocumentsList lentStudyPermitApplicationDocumentsList = await client1.LoadDocumentBasedonReferenceTypeAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStudyPermitApplicationDocumentsList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("StudyUploadDocumentusingReferenceType")]
        [SwaggerOperation(Tags = new[] { "StudyPermit" }, Summary = "StudyUploadDocumentusingReferenceType")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStudyPermitApplicationDocuments))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> UploadDocumentusingReferenceType(entStudyPermitApplicationDocuments aentStudyPermitApplicationDocuments)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("StudyPermitServiceEndPoint"))
                {
                    var client1 = new StudyPermitApplicationService.StudyPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entStudyPermitApplicationDocuments lentStudyPermitApplicationDocuments = await client1.UploadDocumentusingReferenceTypeAsync(aentStudyPermitApplicationDocuments, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStudyPermitApplicationDocuments));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        [HttpPost]
        [Route("LoadStudyPermitCharactorDeclarationBasedonReferenceType")]
        [SwaggerOperation(Tags = new[] { "StudyPermit" }, Summary = "LoadStudyPermitCharactorDeclarationBasedonReferenceType")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStudyPermitApplicationCharactorDeclarationList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadStudyPermitCharactorDeclarationBasedonReferenceType(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("StudyPermitServiceEndPoint"))
                {
                    var client1 = new StudyPermitApplicationService.StudyPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entStudyPermitApplicationCharactorDeclarationList lentStudyPermitApplicationCharactorDeclarationList = await client1.LoadCharactorDeclarationBasedonReferenceTypeAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStudyPermitApplicationCharactorDeclarationList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        [HttpPost]
        [Route("StudyLoadCharactorDeclarationComments")]
        [SwaggerOperation(Tags = new[] { "StudyPermit" }, Summary = "StudyLoadCharactorDeclarationComments")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> StudyLoadCharactorDeclarationComments(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("StudyPermitServiceEndPoint"))
                {
                    var client1 = new StudyPermitApplicationService.StudyPermitApplicationServiceClient(channel1);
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


        [HttpPost]
        [Route("StudyLoadDocumentBasedonReferenceType")]
        [SwaggerOperation(Tags = new[] { "StudyPermit" }, Summary = "StudyLoadDocumentBasedonReferenceType")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStudyPermitApplicationDocuments))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> StudyLoadDocumentBasedonReferenceType(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("StudyPermitServiceEndPoint"))
                {
                    var client1 = new StudyPermitApplicationService.StudyPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entStudyPermitApplicationDocumentsList lentStudyPermitApplicationDocumentsList = await client1.LoadDocumentBasedonReferenceTypeAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStudyPermitApplicationDocumentsList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        [HttpPost]
        [Route("StudyLoadTermsAndConditionsBasedonReferenceType")]
        [SwaggerOperation(Tags = new[] { "StudyPermit" }, Summary = "StudyLoadTermsAndConditionsBasedonReferenceType")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStudyPermitApplicationTermsAndConditionsList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> StudyLoadTermsAndConditionsBasedonReferenceType(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("StudyPermitServiceEndPoint"))
                {
                    var client1 = new StudyPermitApplicationService.StudyPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entStudyPermitApplicationTermsAndConditionsList lentStudyPermitApplicationTermsAndConditionsList = await client1.LoadTermsAndConditionsBasedonReferenceTypeAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStudyPermitApplicationTermsAndConditionsList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("StudyLoadApplicationDeclarationBasedonReferenceType")]
        [SwaggerOperation(Tags = new[] { "StudyPermit" }, Summary = "StudyLoadApplicationDeclarationBasedonReferenceType")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStudyPermitApplicationDeclarationList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> StudyLoadApplicationDeclarationBasedonReferenceType(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("StudyPermitServiceEndPoint"))
                {
                    var client1 = new StudyPermitApplicationService.StudyPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entStudyPermitApplicationDeclarationList lentStudyPermitApplicationDeclarationList = await client1.LoadApplicationDeclarationBasedonReferenceTypeAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStudyPermitApplicationDeclarationList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("SaveStudyPermitCharactorDeclarationWithComments")]
        [SwaggerOperation(Tags = new[] { "StudyPermit" }, Summary = "SaveStudyPermitCharactorDeclarationWithComments")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveStudyPermitCharactorDeclarationWithComments(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("StudyPermitServiceEndPoint"))
                {
                    var client1 = new StudyPermitApplicationService.StudyPermitApplicationServiceClient(channel1);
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


        [HttpPost]
        [Route("SaveStudyPermitApplicationDeclaration")]
        [SwaggerOperation(Tags = new[] { "StudyPermit" }, Summary = "SaveStudyPermitApplicationDeclaration")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStudyPermitApplicationDeclarationList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveStudyPermitApplicationDeclaration(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("StudyPermitServiceEndPoint"))
                {
                    var client1 = new StudyPermitApplicationService.StudyPermitApplicationServiceClient(channel1);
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


        [HttpPost]
        [Route("SaveStudyPermitApplicationTermsAndConditions")]
        [SwaggerOperation(Tags = new[] { "StudyPermit" }, Summary = "SaveStudyPermitApplicationTermsAndConditions")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveStudyPermitApplicationTermsAndConditions(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("StudyPermitServiceEndPoint"))
                {
                    var client1 = new StudyPermitApplicationService.StudyPermitApplicationServiceClient(channel1);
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

        [HttpPost]
        [Route("PrintStudyPermitApplication")]
        [SwaggerOperation(Tags = new[] { "StudyPermit" }, Summary = "PrintStudyPermitApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> PrintStudyPermitApplication(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("StudyPermitServiceEndPoint"))
                {
                    var client1 = new StudyPermitApplicationService.StudyPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entByteData lentByteData = await client1.PrintStudyPermitApplicationAsync(aentLongData, gRPCMetadata.metadata);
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

        #region DeleteApplicationDocumentBasedOnParameter       

        //[HttpPost]
        //[Route("DeleteStudyApplicationDocumentBasedOnParameter")]
        //[SwaggerOperation(Tags = new[] { "StudyPermit" }, Summary = "DeleteStudyApplicationDocumentBasedOnParameter")]
        //[ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStudyPermitApplicationDocumentsList))]
        //[ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        //public async Task<IActionResult> DeleteApplicationDocumentBasedOnParameter(entStudyDocumentDelete aentLongData)
        //{
        //    try
        //    {
        //        using (var channel1 = gRPCChannel.GetChannel("StudyPermitServiceEndPoint"))
        //        {
        //            //var client1 = new StudyPermitApplicationService.StudyPermitApplicationServiceClient(channel1);
        //            Empty empty = new Empty();
        //            //entStudyPermitApplicationDocumentsList lentStudyPermitApplicationDocumentsList = await client1.DeleteApplicationDocumentBasedOnParameterAsync(aentLongData, gRPCMetadata.metadata);
        //            return await Task.FromResult(this.GetResponse(lentStudyPermitApplicationDocumentsList));
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return await Task.FromResult(this.GetErrorMessage(ex));
        //    }
        //}

        #endregion

        #region PrimaryApplicantPreviousVisitToFijiDetails
        [HttpGet]
        [Route("CreatePrimaryApplicantPreviousVisitToFijiDetails")]
        [SwaggerOperation(Tags = new[] { "StudyPermit" }, Summary = "CreatePrimaryApplicantPreviousVisitToFijiDetails")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreatePrimaryApplicantPreviousVisitToFijiDetails()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("StudyPermitServiceEndPoint"))
                {
                    var client1 = new StudyPermitApplicationService.StudyPermitApplicationServiceClient(channel1);
                    Empty lempty = new Empty();
                    entStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji lentStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji = await client1.CreatePrimaryApplicantPreviousVisitToFijiDetailsAsync(lempty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("SavePrimaryApplicantPreviousVisitToFijiDetails")]
        [SwaggerOperation(Tags = new[] { "StudyPermit" }, Summary = "SavePrimaryApplicantPreviousVisitToFijiDetails")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStudyPermitApplicationPrimaryApplicantPreviousVisitToFijiList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SavePrimaryApplicantPreviousVisitToFijiDetails(entStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji aentStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("StudyPermitServiceEndPoint"))
                {
                    var client1 = new StudyPermitApplicationService.StudyPermitApplicationServiceClient(channel1);
                    Empty lempty = new Empty();
                    entStudyPermitApplicationPrimaryApplicantPreviousVisitToFijiList lentStudyPermitApplicationPrimaryApplicantPreviousVisitToFijiList = await client1.SavePrimaryApplicantPreviousVisitToFijiDetailsAsync(aentStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStudyPermitApplicationPrimaryApplicantPreviousVisitToFijiList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("OpenPrimaryApplicantPreviousVisitToFijiDetails")]
        [SwaggerOperation(Tags = new[] { "StudyPermit" }, Summary = "OpenPrimaryApplicantPreviousVisitToFijiDetails")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenPrimaryApplicantPreviousVisitToFijiDetails(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("VisitorsVisaServiceEndPoint"))
                {
                    var client1 = new StudyPermitApplicationService.StudyPermitApplicationServiceClient(channel1);
                    Empty lempty = new Empty();
                    entStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji lentStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji = await client1.OpenPrimaryApplicantPreviousVisitToFijiDetailsAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("DeletePrimaryApplicantPreviousVisitToFijiDetails")]
        [SwaggerOperation(Tags = new[] { "StudyPermit" }, Summary = "DeletePrimaryApplicantPreviousVisitToFijiDetails")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStudyPermitApplicationPrimaryApplicantPreviousVisitToFijiList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> DeletePrimaryApplicantPreviousVisitToFijiDetails(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("StudyPermitServiceEndPoint"))
                {
                    var client1 = new StudyPermitApplicationService.StudyPermitApplicationServiceClient(channel1);
                    Empty lempty = new Empty();
                    entStudyPermitApplicationPrimaryApplicantPreviousVisitToFijiList lentStudyPermitApplicationPrimaryApplicantPreviousVisitToFijiList = await client1.DeletePrimaryApplicantPreviousVisitToFijiDetailsAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStudyPermitApplicationPrimaryApplicantPreviousVisitToFijiList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }
        #endregion

        # region PrimaryApplicantResidentialAddressOfDecade
        [HttpGet]
        [Route("CreatePrimaryApplicantResidentialAddressOfDecade")]
        [SwaggerOperation(Tags = new[] { "StudyPermit" }, Summary = "CreatePrimaryApplicantResidentialAddressOfDecade")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreatePrimaryApplicantResidentialAddressOfDecade()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("StudyPermitServiceEndPoint"))
                {
                    var client1 = new StudyPermitApplicationService.StudyPermitApplicationServiceClient(channel1);
                    Empty lempty = new Empty();
                    entStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade lentStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade = await client1.CreatePrimaryApplicantResidentialAddressOfDecadeAsync(lempty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }
       


        [HttpPost]
        [Route("SavePrimaryApplicantResidentialAddressOfDecade")]
        [SwaggerOperation(Tags = new[] { "StudyPermit" }, Summary = "SavePrimaryApplicantResidentialAddressOfDecade")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecadelist))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SavePrimaryApplicantResidentialAddressOfDecade(entStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade aentStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("StudyPermitServiceEndPoint"))
                {
                    var client1 = new StudyPermitApplicationService.StudyPermitApplicationServiceClient(channel1);
                    Empty lempty = new Empty();
                    entStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecadelist lentStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecadelist = await client1.SavePrimaryApplicantResidentialAddressOfDecadeAsync(aentStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecadelist));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        [HttpPost]
        [Route("OpenPrimaryApplicantResidentialAddressOfDecade")]
        [SwaggerOperation(Tags = new[] { "StudyPermit" }, Summary = "OpenPrimaryApplicantResidentialAddressOfDecade")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenPrimaryApplicantResidentialAddressOfDecade(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("StudyPermitServiceEndPoint"))
                {
                    var client1 = new StudyPermitApplicationService.StudyPermitApplicationServiceClient(channel1);
                    Empty lempty = new Empty();
                    entStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade lentStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade = await client1.OpenPrimaryApplicantResidentialAddressOfDecadeAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("DeletePrimaryApplicantResidentialAddressOfDecade")]
        [SwaggerOperation(Tags = new[] { "StudyPermit" }, Summary = "DeletePrimaryApplicantResidentialAddressOfDecade")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecadelist))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> DeletePrimaryApplicantResidentialAddressOfDecade(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("StudyPermitServiceEndPoint"))
                {
                    var client1 = new StudyPermitApplicationService.StudyPermitApplicationServiceClient(channel1);
                    Empty lempty = new Empty();
                    entStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecadelist lentStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecadelist = await client1.DeletePrimaryApplicantResidentialAddressOfDecadeAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecadelist));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }
        #endregion

        #region StudyPermitPrimaryApplicantContactDetailInFiji

        [HttpGet]
        [Route("CreateStudyPermitPrimaryApplicantContactDetailInFiji")]
        [SwaggerOperation(Tags = new[] { "StudyPermit" }, Summary = "CreateStudyPermitPrimaryApplicantContactDetailInFiji")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStudyPermitApplicationPrimaryApplicantContactDetailInFiji))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateStudyPermitPrimaryApplicantContactDetailInFiji()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("StudyPermitServiceEndPoint"))
                {
                    var client1 = new StudyPermitApplicationService.StudyPermitApplicationServiceClient(channel1);
                    Empty lempty = new Empty();
                    entStudyPermitApplicationPrimaryApplicantContactDetailInFiji lentStudyPermitApplicationPrimaryApplicantContactDetailInFiji = await client1.CreatePrimaryApplicantContactDetailInFijiAsync(lempty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStudyPermitApplicationPrimaryApplicantContactDetailInFiji));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }



        [HttpPost]
        [Route("SaveStudyPermitPrimaryApplicantContactDetailInFiji")]
        [SwaggerOperation(Tags = new[] { "StudyPermit" }, Summary = "SaveStudyPermitPrimaryApplicantContactDetailInFiji")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStudyPermitApplicationPrimaryApplicantContactDetailInFijiList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveStudyPermitPrimaryApplicantContactDetailInFiji(entStudyPermitApplicationPrimaryApplicantContactDetailInFiji aentStudyPermitApplicationPrimaryApplicantContactDetailInFiji)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("StudyPermitServiceEndPoint"))
                {
                    var client1 = new StudyPermitApplicationService.StudyPermitApplicationServiceClient(channel1);
                    Empty lempty = new Empty();
                    entStudyPermitApplicationPrimaryApplicantContactDetailInFijiList lentStudyPermitApplicationPrimaryApplicantContactDetailInFijilist = await client1.SavePrimaryApplicantContactDetailInFijiAsync(aentStudyPermitApplicationPrimaryApplicantContactDetailInFiji, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStudyPermitApplicationPrimaryApplicantContactDetailInFijilist));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        [HttpPost]
        [Route("OpenStudyPermitPrimaryApplicantContactDetailInFiji")]
        [SwaggerOperation(Tags = new[] { "StudyPermit" }, Summary = "OpenStudyPermitPrimaryApplicantContactDetailInFiji")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStudyPermitApplicationPrimaryApplicantContactDetailInFiji))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenStudyPermitPrimaryApplicantContactDetailInFiji(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("StudyPermitServiceEndPoint"))
                {
                    var client1 = new StudyPermitApplicationService.StudyPermitApplicationServiceClient(channel1);
                    Empty lempty = new Empty();
                    entStudyPermitApplicationPrimaryApplicantContactDetailInFiji lentStudyPermitApplicationPrimaryApplicantContactDetailInFiji = await client1.OpenPrimaryApplicantContactDetailInFijiAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStudyPermitApplicationPrimaryApplicantContactDetailInFiji));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("DeleteStudyPermitPrimaryApplicantContactDetailInFiji")]
        [SwaggerOperation(Tags = new[] { "StudyPermit" }, Summary = "DeleteStudyPermitPrimaryApplicantContactDetailInFiji")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStudyPermitApplicationPrimaryApplicantContactDetailInFijiList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> DeleteStudyPermitPrimaryApplicantContactDetailInFiji(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("StudyPermitServiceEndPoint"))
                {
                    var client1 = new StudyPermitApplicationService.StudyPermitApplicationServiceClient(channel1);
                    Empty lempty = new Empty();
                    entStudyPermitApplicationPrimaryApplicantContactDetailInFijiList lentStudyPermitApplicationPrimaryApplicantContactDetailInFijilist = await client1.DeletePrimaryApplicantContactDetailInFijiAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStudyPermitApplicationPrimaryApplicantContactDetailInFijilist));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region StudyPermitPrimaryApplicantDetailsToCompleteApplication
        [HttpGet]
        [Route("CreateStudyPermitPrimaryApplicantDetailsToCompleteApplication")]
        [SwaggerOperation(Tags = new[] { "StudyPermit" }, Summary = "CreateStudyPermitPrimaryApplicantDetailsToCompleteApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateStudyPermitPrimaryApplicantDetailsToCompleteApplication()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("StudyPermitServiceEndPoint"))
                {
                    var client1 = new StudyPermitApplicationService.StudyPermitApplicationServiceClient(channel1);
                    Empty lempty = new Empty();
                    entStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication lentStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication = await client1.CreatePrimaryApplicantDetailsToCompleteApplicationAsync(lempty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }



        [HttpPost]
        [Route("SaveStudyPermitPrimaryApplicantDetailsToCompleteApplication")]
        [SwaggerOperation(Tags = new[] { "StudyPermit" }, Summary = "SaveStudyPermitPrimaryApplicantDetailsToCompleteApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplicationList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveStudyPermitPrimaryApplicantDetailsToCompleteApplication(entStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication aentStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("StudyPermitServiceEndPoint"))
                {
                    var client1 = new StudyPermitApplicationService.StudyPermitApplicationServiceClient(channel1);
                    Empty lempty = new Empty();
                    entStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplicationList lentStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplicationlist = await client1.SavePrimaryApplicantDetailsToCompleteApplicationAsync(aentStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplicationlist));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        [HttpPost]
        [Route("OpenStudyPermitPrimaryApplicantDetailsToCompleteApplication")]
        [SwaggerOperation(Tags = new[] { "StudyPermit" }, Summary = "OpenStudyPermitPrimaryApplicantDetailsToCompleteApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenStudyPermitPrimaryApplicantDetailsToCompleteApplication(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("StudyPermitServiceEndPoint"))
                {
                    var client1 = new StudyPermitApplicationService.StudyPermitApplicationServiceClient(channel1);
                    Empty lempty = new Empty();
                    entStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication lentStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication = await client1.OpenPrimaryApplicantDetailsToCompleteApplicationAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("DeleteStudyPermitPrimaryApplicantDetailsToCompleteApplication")]
        [SwaggerOperation(Tags = new[] { "StudyPermit" }, Summary = "DeleteStudyPermitPrimaryApplicantDetailsToCompleteApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplicationList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> DeleteStudyPermitPrimaryApplicantDetailsToCompleteApplication(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("StudyPermitServiceEndPoint"))
                {
                    var client1 = new StudyPermitApplicationService.StudyPermitApplicationServiceClient(channel1);
                    Empty lempty = new Empty();
                    entStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplicationList lentStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplicationlist = await client1.DeletePrimaryApplicantDetailsToCompleteApplicationAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplicationlist));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region StudyPermitPrimaryApplicantDependentDetails

        [HttpGet]
        [Route("CreateStudyPermitPrimaryApplicantDependentDetails")]
        [SwaggerOperation(Tags = new[] { "StudyPermit" }, Summary = "CreateStudyPermitPrimaryApplicantDependentDetails")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStudyPermitApplicationPrimaryApplicantDependentDetails))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateStudyPermitPrimaryApplicantDependentDetails()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("StudyPermitServiceEndPoint"))
                {
                    var client1 = new StudyPermitApplicationService.StudyPermitApplicationServiceClient(channel1);
                    Empty lempty = new Empty();
                    entStudyPermitApplicationPrimaryApplicantDependentDetails lentStudyPermitApplicationPrimaryApplicantDependentDetails = await client1.CreatePrimaryApplicantDependentDetailsAsync(lempty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStudyPermitApplicationPrimaryApplicantDependentDetails));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }



        [HttpPost]
        [Route("SaveStudyPermitPrimaryApplicantDependentDetails")]
        [SwaggerOperation(Tags = new[] { "StudyPermit" }, Summary = "SaveStudyPermitPrimaryApplicantDependentDetails")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStudyPermitApplicationPrimaryApplicantDependentDetailsList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveStudyPermitPrimaryApplicantDependentDetails(entStudyPermitApplicationPrimaryApplicantDependentDetails aentStudyPermitApplicationPrimaryApplicantDependentDetails)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("StudyPermitServiceEndPoint"))
                {
                    var client1 = new StudyPermitApplicationService.StudyPermitApplicationServiceClient(channel1);
                    Empty lempty = new Empty();
                    entStudyPermitApplicationPrimaryApplicantDependentDetailsList lentStudyPermitApplicationPrimaryApplicantDependentDetailslist = await client1.SavePrimaryApplicantDependentDetailsAsync(aentStudyPermitApplicationPrimaryApplicantDependentDetails, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStudyPermitApplicationPrimaryApplicantDependentDetailslist));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        [HttpPost]
        [Route("OpenStudyPermitPrimaryApplicantDependentDetails")]
        [SwaggerOperation(Tags = new[] { "StudyPermit" }, Summary = "OpenStudyPermitPrimaryApplicantDependentDetails")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStudyPermitApplicationPrimaryApplicantDependentDetails))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenStudyPermitPrimaryApplicantDependentDetails(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("StudyPermitServiceEndPoint"))
                {
                    var client1 = new StudyPermitApplicationService.StudyPermitApplicationServiceClient(channel1);
                    Empty lempty = new Empty();
                    entStudyPermitApplicationPrimaryApplicantDependentDetails lentStudyPermitApplicationPrimaryApplicantDependentDetails = await client1.OpenPrimaryApplicantDependentDetailsAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStudyPermitApplicationPrimaryApplicantDependentDetails));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("DeleteStudyPermitPrimaryApplicantDependentDetails")]
        [SwaggerOperation(Tags = new[] { "StudyPermit" }, Summary = "DeleteStudyPermitPrimaryApplicantDependentDetails")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStudyPermitApplicationPrimaryApplicantDependentDetailsList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> DeleteStudyPermitPrimaryApplicantDependentDetails(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("StudyPermitServiceEndPoint"))
                {
                    var client1 = new StudyPermitApplicationService.StudyPermitApplicationServiceClient(channel1);
                    Empty lempty = new Empty();
                    entStudyPermitApplicationPrimaryApplicantDependentDetailsList lentStudyPermitApplicationPrimaryApplicantDependentDetailslist = await client1.DeletePrimaryApplicantDependentDetailsAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStudyPermitApplicationPrimaryApplicantDependentDetailslist));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("LoadStudyPermitPrimaryApplicantDependentDetails")]
        [SwaggerOperation(Tags = new[] { "StudyPermit" }, Summary = "LoadStudyPermitPrimaryApplicantDependentDetails")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStudyPermitApplicationPrimaryApplicantDependentDetailsList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadStudyPermitPrimaryApplicantDependentDetails(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("StudyPermitServiceEndPoint"))
                {
                    var client1 = new StudyPermitApplicationService.StudyPermitApplicationServiceClient(channel1);
                    Empty lempty = new Empty();
                    entStudyPermitApplicationPrimaryApplicantDependentDetailsList lentStudyPermitApplicationPrimaryApplicantDependentDetailslist = await client1.LoadPrimaryApplicantDependentDetailsAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStudyPermitApplicationPrimaryApplicantDependentDetailslist));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region StudyPermitPrimaryApplicantCriminalOffenceDetails

        [HttpGet]
        [Route("CreateStudyPermitPrimaryApplicantCriminalOffenceDetails")]
        [SwaggerOperation(Tags = new[] { "StudyPermit" }, Summary = "CreateStudyPermitPrimaryApplicantCriminalOffenceDetails")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateStudyPermitPrimaryApplicantCriminalOffenceDetails()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("StudyPermitServiceEndPoint"))
                {
                    var client1 = new StudyPermitApplicationService.StudyPermitApplicationServiceClient(channel1);
                    Empty lempty = new Empty();
                    entStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails lentStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails = await client1.CreatePrimaryApplicantCriminalOffenceDetailsAsync(lempty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }



        [HttpPost]
        [Route("SaveStudyPermitPrimaryApplicantCriminalOffenceDetails")]
        [SwaggerOperation(Tags = new[] { "StudyPermit" }, Summary = "SaveStudyPermitPrimaryApplicantCriminalOffenceDetails")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStudyPermitApplicationPrimaryApplicantCriminalOffenceDetailsList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveStudyPermitPrimaryApplicantCriminalOffenceDetails(entStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails aentStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("StudyPermitServiceEndPoint"))
                {
                    var client1 = new StudyPermitApplicationService.StudyPermitApplicationServiceClient(channel1);
                    Empty lempty = new Empty();
                    entStudyPermitApplicationPrimaryApplicantCriminalOffenceDetailsList lentStudyPermitApplicationPrimaryApplicantCriminalOffenceDetailslist = await client1.SavePrimaryApplicantCriminalOffenceDetailsAsync(aentStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStudyPermitApplicationPrimaryApplicantCriminalOffenceDetailslist));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        [HttpPost]
        [Route("OpenStudyPermitPrimaryApplicantCriminalOffenceDetails")]
        [SwaggerOperation(Tags = new[] { "StudyPermit" }, Summary = "OpenStudyPermitPrimaryApplicantCriminalOffenceDetails")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenStudyPermitPrimaryApplicantCriminalOffenceDetails(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("StudyPermitServiceEndPoint"))
                {
                    var client1 = new StudyPermitApplicationService.StudyPermitApplicationServiceClient(channel1);
                    Empty lempty = new Empty();
                    entStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails lentStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails = await client1.OpenPrimaryApplicantCriminalOffenceDetailsAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("DeleteStudyPermitPrimaryApplicantCriminalOffenceDetails")]
        [SwaggerOperation(Tags = new[] { "StudyPermit" }, Summary = "DeleteStudyPermitPrimaryApplicantCriminalOffenceDetails")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStudyPermitApplicationPrimaryApplicantCriminalOffenceDetailsList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> DeleteStudyPermitPrimaryApplicantCriminalOffenceDetails(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("StudyPermitServiceEndPoint"))
                {
                    var client1 = new StudyPermitApplicationService.StudyPermitApplicationServiceClient(channel1);
                    Empty lempty = new Empty();
                    entStudyPermitApplicationPrimaryApplicantCriminalOffenceDetailsList lentStudyPermitApplicationPrimaryApplicantCriminalOffenceDetailslist = await client1.DeletePrimaryApplicantCriminalOffenceDetailsAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStudyPermitApplicationPrimaryApplicantCriminalOffenceDetailslist));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion


        [HttpPost]
        [Route("LoadstudyPermitDiclaimerEligibilityList")]
        [SwaggerOperation(Tags = new[] { "StudyPermit" }, Summary = "LoadstudyPermitDiclaimerEligibilityList")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDDLData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadstudyPermitDiclaimerEligibilityList(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("StudyPermitServiceEndPoint"))
                {
                    var client1 = new StudyPermitApplicationService.StudyPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entDDLData lentDDLData = await client1.LoadstudyPermitDiclaimerEligibilityListAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentDDLData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        [HttpPost]
        [Route("LoadstudyPermitDiclaimerDocumentList")]
        [SwaggerOperation(Tags = new[] { "StudyPermit" }, Summary = "LoadstudyPermitDiclaimerDocumentList")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDDLData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadstudyPermitDiclaimerDocumentList(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("StudyPermitServiceEndPoint"))
                {
                    var client1 = new StudyPermitApplicationService.StudyPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entDDLData lentDDLData = await client1.LoadstudyPermitDiclaimerDocumentListAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentDDLData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("DeleteStudyApplicationDocumentBasedOnParameter")]
        [SwaggerOperation(Tags = new[] { "StudyPermit" }, Summary = "DeleteStudyApplicationDocumentBasedOnParameter")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStudyPermitApplicationDocumentsList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> DeleteStudyApplicationDocumentBasedOnParameter(entStudyPermitDocumentDelete aentStudyPermitDocumentDelete)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("StudyPermitServiceEndPoint"))
                {
                    var client1 = new StudyPermitApplicationService.StudyPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entStudyPermitApplicationDocumentsList lentStudyPermitApplicationDocumentsList = await client1.DeleteApplicationDocumentBasedOnParameterAsync(aentStudyPermitDocumentDelete, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStudyPermitApplicationDocumentsList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("PrintCharacterDeclarationPDF")]
        [SwaggerOperation(Tags = new[] { "StudyPermit" }, Summary = "PrintCharacterDeclarationPDF")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> PrintCharacterDeclarationPDF(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("StudyPermitServiceEndPoint"))
                {
                    var client1 = new StudyPermitApplicationService.StudyPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entByteData lentByteData = await client1.PrintCharacterDeclarationPDFAsync(aentPermitApplication, gRPCMetadata.metadata);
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


        [HttpPost]
        [Route("deleteStudyPermitApplicationAdditonalInfoDocument")]
        [SwaggerOperation(Tags = new[] { "StudyPermit" }, Summary = "deleteStudyPermitApplicationAdditonalInfoDocument")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStudyPermitApplicationDocuments))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> deleteStudyPermitApplicationAdditonalInfoDocument(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("StudyPermitServiceEndPoint"))
                {
                    var client1 = new StudyPermitApplicationService.StudyPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entStudyPermitApplicationDocuments lentStudyPermitApplicationDocuments = await client1.DeleteApplicationAdditonalInfoDocumentAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStudyPermitApplicationDocuments));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("PrintPermitLetterForStudyPermit")]
        [SwaggerOperation(Tags = new[] { "StudyPermit" }, Summary = "PrintPermitLetterForStudyPermit")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> PrintPermitLetterForStudyPermit(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("StudyPermitServiceEndPoint"))
                {
                    var client1 = new StudyPermitApplicationService.StudyPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entByteData lentByteData = await client1.PrintPermitLetterForStudyPermitAsync(aentLongData, this.gRPCMetadata.metadata);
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
        [Route("LoadStudyRejectionReason")]
        [SwaggerOperation(Tags = new[] { "StudyPermit" }, Summary = "LoadStudyRejectionReason")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entListString))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadStudyRejectionReason(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("StudyPermitServiceEndPoint"))
                {
                    var client1 = new StudyPermitApplicationService.StudyPermitApplicationServiceClient(channel1);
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
        [Route("ApplyStudyAppealApplication")]
        [SwaggerOperation(Tags = new[] { "StudyPermit" }, Summary = "ApplyStudyAppealApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ApplyStudyAppealApplication(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("StudyPermitServiceEndPoint"))
                {
                    var client1 = new StudyPermitApplicationService.StudyPermitApplicationServiceClient(channel1);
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
        [Route("LoadStudyAppealApplication")]
        [SwaggerOperation(Tags = new[] { "StudyPermit" }, Summary = "LoadStudyAppealApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadStudyAppealApplication(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("StudyPermitServiceEndPoint"))
                {
                    var client1 = new StudyPermitApplicationService.StudyPermitApplicationServiceClient(channel1);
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


        [HttpPost]
        [Route("GetEmailIdfromMetadataBasedOnConfiguration")]
        [SwaggerOperation(Tags = new[] { "StudyPermit" }, Summary = "GetEmailIdfromMetadataBasedOnConfiguration")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> GetEmailIdfromMetadataBasedOnConfiguration(entString2Int1 aentString2Int1)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("StudyPermitServiceEndPoint"))
                {
                    var client1 = new StudyPermitApplicationService.StudyPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entStringData lentStringData = await client1.GetEmailIdfromMetadataBasedOnConfigurationAsync(aentString2Int1, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStringData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


    }
}
