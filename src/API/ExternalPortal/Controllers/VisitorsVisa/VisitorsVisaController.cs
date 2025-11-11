using ApplicationEntity;
using CommonEntity;
using Galaxy.APIUtility;
using Google.Protobuf.WellKnownTypes;
using ITGCommonServiceContract;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace ExternalPortalAPI
{
    [ApiController]
    [Route("ExternalPortal/VisitorsVisa")]
    public class VisitorsVisaController  : ControllerBase
    {
        private readonly IHttpContextAccessor _context;
        private readonly string Token;
        private gRPCMetadata gRPCMetadata;
        public const string ADMINSERVICE_ENDPOINT = "";
        public VisitorsVisaController(IHttpContextAccessor context)
        {
            Token = context.HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            this.gRPCMetadata = new gRPCMetadata(Token);
        }


        [HttpPost]
        [Route("GetVisitorVisaApplicationInitialData")]
        [SwaggerOperation(Tags = new[] { "VisitorsVisa" }, Summary = "GetVisitorVisaApplicationInitialData")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDDLData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> GetVisitorVisaApplicationInitialData()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("VisitorsVisaServiceEndPoint"))
                {
                    var client1 = new VisitorsVisaEntityService.VisitorsVisaService.VisitorsVisaServiceClient(channel1);
                    Empty lempty = new Empty();
                    entDDLData lentDDLData = await client1.GetVisitorVisaApplicationInitialDataAsync(lempty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentDDLData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }



        [HttpPost]
        [Route("CreateNewVisitorVisaApplication")]
        [SwaggerOperation(Tags = new[] { "VisitorsVisa" }, Summary = "CreateNewVisitorVisaApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewVisitorVisaApplication(entCreateApplicationBasedonQuestionaries aentCreateApplicationBasedonQuestionaries)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("VisitorsVisaServiceEndPoint"))
                {
                    var client1 = new VisitorsVisaEntityService.VisitorsVisaService.VisitorsVisaServiceClient(channel1);
                    Empty empty = new Empty();
                    entPermitApplication lentPermitApplication = await client1.CreateNewVisitorVisaApplicationAsync(aentCreateApplicationBasedonQuestionaries, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        [HttpPost]
        [Route("SaveVisitorVisaApplicationBasedOnStepNumber")]
        [SwaggerOperation(Tags = new[] { "VisitorsVisa" }, Summary = "SaveVisitorVisaApplicationBasedOnStepNumber")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveVisitorVisaApplicationBasedOnStepNumber(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("VisitorsVisaServiceEndPoint"))
                {
                    var client1 = new VisitorsVisaEntityService.VisitorsVisaService.VisitorsVisaServiceClient(channel1);
                    Empty empty = new Empty();
                    entPermitApplication lentPermitApplication = await client1.SaveVisitorVisaApplicationBasedOnStepNumberAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("OpenVisitorVisaApplication")]
        [SwaggerOperation(Tags = new[] { "VisitorsVisa" }, Summary = "OpenVisitorVisaApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenVisitorVisaApplication(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("VisitorsVisaServiceEndPoint"))
                {
                    var client1 = new VisitorsVisaEntityService.VisitorsVisaService.VisitorsVisaServiceClient(channel1);
                    Empty empty = new Empty();
                    entPermitApplication lentPermitApplication = await client1.OpenVisitorVisaApplicationAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("LoadVisitorVisaDiclaimerDocumentsList")]
        [SwaggerOperation(Tags = new[] { "VisitorsVisa" }, Summary = "LoadVisitorVisaDiclaimerDocumentsList")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDDLData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadVisitorVisaDiclaimerDocumentsList(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("VisitorsVisaServiceEndPoint"))
                {
                    var client1 = new VisitorsVisaEntityService.VisitorsVisaService.VisitorsVisaServiceClient(channel1);
                    Empty empty = new Empty();
                    entDDLData lentDDLData = await client1.LoadVisitorVisaDiclaimerDocumentsListAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentDDLData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        [HttpPost]
        [Route("LoadVisitorVisaCharactorDeclarationBasedonReferenceType")]
        [SwaggerOperation(Tags = new[] { "VisitorsVisa" }, Summary = "LoadVisitorVisaCharactorDeclarationBasedonReferenceType")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entVisitorsVisaApplicationCharactorDeclarationList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadVisitorVisaCharactorDeclarationBasedonReferenceType(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("VisitorsVisaServiceEndPoint"))
                {
                    var client1 = new VisitorsVisaEntityService.VisitorsVisaService.VisitorsVisaServiceClient(channel1);
                    Empty empty = new Empty();
                    entVisitorsVisaApplicationCharactorDeclarationList lentVisitorsVisaApplicationCharactorDeclarationList = await client1.LoadCharactorDeclarationBasedonReferenceTypeAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentVisitorsVisaApplicationCharactorDeclarationList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        [HttpPost]
        [Route("checktheNationalityIsExemptedforVisitorsVisa")]
        [SwaggerOperation(Tags = new[] { "VisitorsVisa" }, Summary = "checktheNationalityIsExemptedforVisitorsVisa")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> checktheNationalityIsExemptedforVisitorsVisa(entStringData aentStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("VisitorsVisaServiceEndPoint"))
                {
                    var client1 = new VisitorsVisaEntityService.VisitorsVisaService.VisitorsVisaServiceClient(channel1);
                    Empty empty = new Empty();
                    entStringData lentStringData = await client1.checktheNationalityIsExemptedforVisitorsVisaAsync(aentStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStringData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        [HttpGet]
        [Route("CreateNewVisitorVisaApplicationSearch")]
        [SwaggerOperation(Tags = new[] { "VisitorsVisa" }, Summary = "CreateNewVisitorVisaApplicationSearch")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entVisitorsVisaApplicationSearch))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewVisitorVisaApplicationSearch()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("VisitorsVisaServiceEndPoint"))
                {
                    var client = new VisitorsVisaEntityService.VisitorsVisaService.VisitorsVisaServiceClient(channel1);
                    Empty lempty = new Empty();
                    entVisitorsVisaApplicationSearch lentVisitorsVisaApplicationSearch = await client.CreateNewVisitorVisaApplicationSearchAsync(lempty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentVisitorsVisaApplicationSearch));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        [HttpPost]
        [Route("SearchVisitorVisaApplication")]
        [SwaggerOperation(Tags = new[] { "VisitorsVisa" }, Summary = "SearchVisitorVisaApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entVisitorsVisaApplicationSearchResult))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SearchVisitorVisaApplication(entVisitorsVisaApplicationSearch aentVisitorsVisaApplicationSearch)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("VisitorsVisaServiceEndPoint"))
                {
                    var client = new VisitorsVisaEntityService.VisitorsVisaService.VisitorsVisaServiceClient(channel1);
                    Empty lempty = new Empty();
                    entVisitorsVisaApplicationSearchResult lentVisitorsVisaApplicationSearchResult = await client.SearchVisitorVisaApplicationAsync(aentVisitorsVisaApplicationSearch, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentVisitorsVisaApplicationSearchResult));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }





        [HttpPost]
        [Route("SaveVisitorsVisaCharactorDeclarationWithComments")]
        [SwaggerOperation(Tags = new[] { "VisitorsVisa" }, Summary = "SaveVisitorsVisaCharactorDeclarationWithComments")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveVisitorsVisaCharactorDeclarationWithComments(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("VisitorsVisaServiceEndPoint"))
                {
                    var client1 = new VisitorsVisaEntityService.VisitorsVisaService.VisitorsVisaServiceClient(channel1);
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
        [Route("LoadVisitorsVisaApplicationDeclarationBasedonReferenceType")]
        [SwaggerOperation(Tags = new[] { "VisitorsVisa" }, Summary = "LoadVisitorsVisaApplicationDeclarationBasedonReferenceType")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entVisitorsVisaApplicationDeclarationList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadVisitorsVisaApplicationDeclarationBasedonReferenceType(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("VisitorsVisaServiceEndPoint"))
                {
                    var client1 = new VisitorsVisaEntityService.VisitorsVisaService.VisitorsVisaServiceClient(channel1);
                    Empty empty = new Empty();
                    entVisitorsVisaApplicationDeclarationList lentVisitorsVisaApplicationDeclarationList = await client1.LoadApplicationDeclarationBasedonReferenceTypeAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentVisitorsVisaApplicationDeclarationList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("UploadVisitorsVisaDocumentusingReferenceType")]
        [SwaggerOperation(Tags = new[] { "VisitorsVisa" }, Summary = "UploadVisitorsVisaDocumentusingReferenceType")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entVisitorsVisaApplicationDocuments))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> UploadVisitorsVisaDocumentusingReferenceType(entVisitorsVisaApplicationDocuments aentVisitorsVisaApplicationDocuments)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("VisitorsVisaServiceEndPoint"))
                {
                    var client1 = new VisitorsVisaEntityService.VisitorsVisaService.VisitorsVisaServiceClient(channel1);
                    Empty empty = new Empty();
                    entVisitorsVisaApplicationDocuments lentVisitorsVisaApplicationDocuments = await client1.UploadDocumentusingReferenceTypeAsync(aentVisitorsVisaApplicationDocuments, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentVisitorsVisaApplicationDocuments));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        [HttpPost]
        [Route("SaveVisitorsVisaApplicationDeclaration")]
        [SwaggerOperation(Tags = new[] { "VisitorsVisa" }, Summary = "SaveVisitorsVisaApplicationDeclaration")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveVisitorsVisaApplicationDeclaration(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("VisitorsVisaServiceEndPoint"))
                {
                    var client1 = new VisitorsVisaEntityService.VisitorsVisaService.VisitorsVisaServiceClient(channel1);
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
        [Route("LoadCharactorDeclarationComments")]
        [SwaggerOperation(Tags = new[] { "VisitorsVisa" }, Summary = "LoadCharactorDeclarationComments")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadCharactorDeclarationComments(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("VisitorsVisaServiceEndPoint"))
                {
                    var client1 = new VisitorsVisaEntityService.VisitorsVisaService.VisitorsVisaServiceClient(channel1);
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
        [Route("LoadVisitorsVisaDocumentBasedonReferenceType")]
        [SwaggerOperation(Tags = new[] { "VisitorsVisa" }, Summary = "LoadVisitorsVisaDocumentBasedonReferenceType")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entVisitorsVisaApplicationDocumentsList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadVisitorsVisaDocumentBasedonReferenceType(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("VisitorsVisaServiceEndPoint"))
                {
                    var client1 = new VisitorsVisaEntityService.VisitorsVisaService.VisitorsVisaServiceClient(channel1);
                    Empty empty = new Empty();
                    entVisitorsVisaApplicationDocumentsList lentVisitorsVisaApplicationDocumentsList = await client1.LoadDocumentBasedonReferenceTypeAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentVisitorsVisaApplicationDocumentsList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        [HttpGet]
        [Route("CreateVisitorsVisaApplicationPrimaryApplicantDependentsDetail")]
        [SwaggerOperation(Tags = new[] { "VisitorsVisa" }, Summary = "CreateVisitorsVisaApplicationPrimaryApplicantDependentsDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entVisitorsVisaApplicationPrimaryApplicantDependentsDetail))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateVisitorsVisaApplicationPrimaryApplicantDependentsDetail( )
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("VisitorsVisaServiceEndPoint"))
                {
                    var client1 = new VisitorsVisaEntityService.VisitorsVisaService.VisitorsVisaServiceClient(channel1);
                    Empty lempty = new Empty();
                    entVisitorsVisaApplicationPrimaryApplicantDependentsDetail lentVisitorsVisaApplicationPrimaryApplicantDependentsDetail = await client1.CreateVisitorsVisaApplicationPrimaryApplicantDependentsDetailAsync(lempty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentVisitorsVisaApplicationPrimaryApplicantDependentsDetail));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("SaveVisitorsVisaApplicationPrimaryApplicantDependentsDetail")]
        [SwaggerOperation(Tags = new[] { "VisitorsVisa" }, Summary = "SaveVisitorsVisaApplicationPrimaryApplicantDependentsDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entVisitorsVisaApplicationPrimaryApplicantDependentsDetailList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveVisitorsVisaApplicationPrimaryApplicantDependentsDetail(entVisitorsVisaApplicationPrimaryApplicantDependentsDetail aentVisitorsVisaApplicationPrimaryApplicantDependentsDetail)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("VisitorsVisaServiceEndPoint"))
                {
                    var client1 = new VisitorsVisaEntityService.VisitorsVisaService.VisitorsVisaServiceClient(channel1);
                    Empty lempty = new Empty();
                    entVisitorsVisaApplicationPrimaryApplicantDependentsDetailList lentVisitorsVisaApplicationPrimaryApplicantDependentsDetailList = await client1.SaveVisitorsVisaApplicationPrimaryApplicantDependentsDetailAsync(aentVisitorsVisaApplicationPrimaryApplicantDependentsDetail, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentVisitorsVisaApplicationPrimaryApplicantDependentsDetailList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        [HttpPost]
        [Route("LoadVisitorsVisaApplicationPrimaryApplicantDependentsDetail")]
        [SwaggerOperation(Tags = new[] { "VisitorsVisa" }, Summary = "LoadVisitorsVisaApplicationPrimaryApplicantDependentsDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entVisitorsVisaApplicationPrimaryApplicantDependentsDetailList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadVisitorsVisaApplicationPrimaryApplicantDependentsDetail(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("VisitorsVisaServiceEndPoint"))
                {
                    var client1 = new VisitorsVisaEntityService.VisitorsVisaService.VisitorsVisaServiceClient(channel1);
                    Empty lempty = new Empty();
                    entVisitorsVisaApplicationPrimaryApplicantDependentsDetailList lentVisitorsVisaApplicationPrimaryApplicantDependentsDetailList = await client1.LoadVisitorsVisaApplicationPrimaryApplicantDependentsDetailAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentVisitorsVisaApplicationPrimaryApplicantDependentsDetailList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("OpenVisitorsVisaApplicationPrimaryApplicantDependentsDetail")]
        [SwaggerOperation(Tags = new[] { "VisitorsVisa" }, Summary = "OpenVisitorsVisaApplicationPrimaryApplicantDependentsDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entVisitorsVisaApplicationPrimaryApplicantDependentsDetail))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenVisitorsVisaApplicationPrimaryApplicantDependentsDetail(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("VisitorsVisaServiceEndPoint"))
                {
                    var client1 = new VisitorsVisaEntityService.VisitorsVisaService.VisitorsVisaServiceClient(channel1);
                    Empty lempty = new Empty();
                    entVisitorsVisaApplicationPrimaryApplicantDependentsDetail lentVisitorsVisaApplicationPrimaryApplicantDependentsDetail = await client1.OpenVisitorsVisaApplicationPrimaryApplicantDependentsDetailAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentVisitorsVisaApplicationPrimaryApplicantDependentsDetail));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("DeleteVisitorsVisaApplicationPrimaryApplicantDependentsDetail")]
        [SwaggerOperation(Tags = new[] { "VisitorsVisa" }, Summary = "DeleteVisitorsVisaApplicationPrimaryApplicantDependentsDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entVisitorsVisaApplicationPrimaryApplicantDependentsDetailList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> DeleteVisitorsVisaApplicationPrimaryApplicantDependentsDetail(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("VisitorsVisaServiceEndPoint"))
                {
                    var client1 = new VisitorsVisaEntityService.VisitorsVisaService.VisitorsVisaServiceClient(channel1);
                    Empty lempty = new Empty();
                    entVisitorsVisaApplicationPrimaryApplicantDependentsDetailList lentVisitorsVisaApplicationPrimaryApplicantDependentsDetailList = await client1.DeleteVisitorsVisaApplicationPrimaryApplicantDependentsDetailAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentVisitorsVisaApplicationPrimaryApplicantDependentsDetailList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        [HttpGet]
        [Route("CreateVisitorsVisaGroup")]
        [SwaggerOperation(Tags = new[] { "VisitorsVisa" }, Summary = "CreateVisitorsVisaGroup")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entVisitorsVisaApplicationGroup))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateVisitorsVisaGroup()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("VisitorsVisaServiceEndPoint"))
                {
                    var client1 = new VisitorsVisaEntityService.VisitorsVisaService.VisitorsVisaServiceClient(channel1);
                    Empty lempty = new Empty();
                    entVisitorsVisaApplicationGroup lentVisitorsVisaApplicationGroup = await client1.CreateVisitorsVisaGroupAsync(lempty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentVisitorsVisaApplicationGroup));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("OpenVisitorsVisaGroup")]
        [SwaggerOperation(Tags = new[] { "VisitorsVisa" }, Summary = "OpenVisitorsVisaGroup")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entVisitorsVisaApplicationGroup))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenVisitorsVisaGroup(entStringData aentStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("VisitorsVisaServiceEndPoint"))
                {
                    var client1 = new VisitorsVisaEntityService.VisitorsVisaService.VisitorsVisaServiceClient(channel1);
                    Empty lempty = new Empty();
                    entVisitorsVisaApplicationGroup lentVisitorsVisaApplicationGroup = await client1.OpenVisitorsVisaGroupAsync(aentStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentVisitorsVisaApplicationGroup));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("SaveVisitorsVisaGroup")]
        [SwaggerOperation(Tags = new[] { "VisitorsVisa" }, Summary = "SaveVisitorsVisaGroup")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entVisitorsVisaApplicationGroup))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveVisitorsVisaGroup(entVisitorsVisaApplicationGroup aentVisitorsVisaApplicationGroup)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("VisitorsVisaServiceEndPoint"))
                {
                    var client1 = new VisitorsVisaEntityService.VisitorsVisaService.VisitorsVisaServiceClient(channel1);
                    Empty lempty = new Empty();
                    entVisitorsVisaApplicationGroup lentVisitorsVisaApplicationGroup = await client1.SaveVisitorsVisaGroupAsync(aentVisitorsVisaApplicationGroup, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentVisitorsVisaApplicationGroup));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        [HttpGet]
        [Route("CreateVisitorsVisaApplicantContactPersonDetailsInFiji")]
        [SwaggerOperation(Tags = new[] { "VisitorsVisa" }, Summary = "CreateVisitorsVisaApplicantContactPersonDetailsInFiji")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateVisitorsVisaApplicantContactPersonDetailsInFiji()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("VisitorsVisaServiceEndPoint"))
                {
                    var client1 = new VisitorsVisaEntityService.VisitorsVisaService.VisitorsVisaServiceClient(channel1);
                    Empty lempty = new Empty();
                    entVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji lentVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji = await client1.CreateVisitorsVisaApplicantContactPersonDetailsInFijiAsync(lempty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("SaveVisitorsVisaApplicantContactPersonDetailsInFiji")]
        [SwaggerOperation(Tags = new[] { "VisitorsVisa" }, Summary = "SaveVisitorsVisaApplicantContactPersonDetailsInFiji")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entVisitorsVisaApplicationPrimaryApplicantContactDetailInFijiList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveVisitorsVisaApplicantContactPersonDetailsInFiji(entVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji aentVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("VisitorsVisaServiceEndPoint"))
                {
                    var client1 = new VisitorsVisaEntityService.VisitorsVisaService.VisitorsVisaServiceClient(channel1);
                    Empty lempty = new Empty();
                    entVisitorsVisaApplicationPrimaryApplicantContactDetailInFijiList lentVisitorsVisaApplicationPrimaryApplicantContactDetailInFijiList = await client1.SaveVisitorsVisaApplicantContactPersonDetailsInFijiAsync(aentVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentVisitorsVisaApplicationPrimaryApplicantContactDetailInFijiList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("LoadVisitorsVisaApplicantContactPersonDetailsInFiji")]
        [SwaggerOperation(Tags = new[] { "VisitorsVisa" }, Summary = "LoadVisitorsVisaApplicantContactPersonDetailsInFiji")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entVisitorsVisaApplicationPrimaryApplicantContactDetailInFijiList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadVisitorsVisaApplicantContactPersonDetailsInFiji(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("VisitorsVisaServiceEndPoint"))
                {
                    var client1 = new VisitorsVisaEntityService.VisitorsVisaService.VisitorsVisaServiceClient(channel1);
                    Empty lempty = new Empty();
                    entVisitorsVisaApplicationPrimaryApplicantContactDetailInFijiList lentVisitorsVisaApplicationPrimaryApplicantContactDetailInFijiList = await client1.LoadVisitorsVisaApplicantContactPersonDetailsInFijiAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentVisitorsVisaApplicationPrimaryApplicantContactDetailInFijiList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("DeleteVisitorsVisaApplicantContactPersonDetailsInFiji")]
        [SwaggerOperation(Tags = new[] { "VisitorsVisa" }, Summary = "DeleteVisitorsVisaApplicantContactPersonDetailsInFiji")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entVisitorsVisaApplicationPrimaryApplicantContactDetailInFijiList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> DeleteVisitorsVisaApplicantContactPersonDetailsInFiji(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("VisitorsVisaServiceEndPoint"))
                {
                    var client1 = new VisitorsVisaEntityService.VisitorsVisaService.VisitorsVisaServiceClient(channel1);
                    Empty lempty = new Empty();
                    entVisitorsVisaApplicationPrimaryApplicantContactDetailInFijiList lentVisitorsVisaApplicationPrimaryApplicantContactDetailInFijiList = await client1.DeleteVisitorsVisaApplicantContactPersonDetailsInFijiAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentVisitorsVisaApplicationPrimaryApplicantContactDetailInFijiList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("OpenVisitorsVisaApplicantContactPersonDetailsInFiji")]
        [SwaggerOperation(Tags = new[] { "VisitorsVisa" }, Summary = "OpenVisitorsVisaApplicantContactPersonDetailsInFiji")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenVisitorsVisaApplicantContactPersonDetailsInFiji(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("VisitorsVisaServiceEndPoint"))
                {
                    var client1 = new VisitorsVisaEntityService.VisitorsVisaService.VisitorsVisaServiceClient(channel1);
                    Empty lempty = new Empty();
                    entVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji lentVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji = await client1.OpenVisitorsVisaApplicantContactPersonDetailsInFijiAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("SubmitVisitorsVisaPermitApplication")]
        [SwaggerOperation(Tags = new[] { "VisitorsVisa" }, Summary = "SubmitVisitorsVisaPermitApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SubmitVisitorsVisaPermitApplication(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("VisitorsVisaServiceEndPoint"))
                {
                    var client1 = new VisitorsVisaEntityService.VisitorsVisaService.VisitorsVisaServiceClient(channel1);
                    Empty lempty = new Empty();
                    entPermitApplication lentPermitApplication = await client1.SubmitVisitorsVisaPermitApplicationAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("DeleteVisitorsVisaApplicationDocumentBasedOnParameter")]
        [SwaggerOperation(Tags = new[] { "VisitorsVisa" }, Summary = "DeleteVisitorsVisaApplicationDocumentBasedOnParameter")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entVisitorsVisaApplicationDocumentsList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> DeleteVisitorsVisaApplicationDocumentBasedOnParameter(entVisitorsVisaDocumentDelete aentVisitorsVisaDocumentDelete)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("VisitorsVisaServiceEndPoint"))
                {
                    var client1 = new VisitorsVisaEntityService.VisitorsVisaService.VisitorsVisaServiceClient(channel1);
                    Empty lempty = new Empty();
                    entVisitorsVisaApplicationDocumentsList lentVisitorsVisaApplicationDocumentsList = await client1.DeleteApplicationDocumentBasedOnParameterAsync(aentVisitorsVisaDocumentDelete, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentVisitorsVisaApplicationDocumentsList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("PrintCharacterDeclarationPDFVisitorVisa")]
        [SwaggerOperation(Tags = new[] { "VisitorsVisa" }, Summary = "PrintCharacterDeclarationPDFVisitorVisa")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> PrintCharacterDeclarationPDFVisitorVisa(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("VisitorsVisaServiceEndPoint"))
                {
                    var client1 = new VisitorsVisaEntityService.VisitorsVisaService.VisitorsVisaServiceClient(channel1);
                    Empty lempty = new Empty();
                    entByteData lentByteData = await client1.PrintCharacterDeclarationPDFAsync(aentPermitApplication, gRPCMetadata.metadata);

                    if (lentByteData.ByteData != null)
                    {
                        byte[] ViewResult = lentByteData.ByteData.ToByteArray();
                        MemoryStream ms = new MemoryStream(ViewResult);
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
        [Route("LoadVisitorVisaDiclaimerEligibilityList")]
        [SwaggerOperation(Tags = new[] { "VisitorsVisa" }, Summary = "LoadVisitorVisaDiclaimerEligibilityList")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDDLData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadVisitorVisaDiclaimerEligibilityList(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("VisitorsVisaServiceEndPoint"))
                {
                    var client1 = new VisitorsVisaEntityService.VisitorsVisaService.VisitorsVisaServiceClient(channel1);
                    Empty lempty = new Empty();
                    entDDLData lentDDLData = await client1.LoadVisitorVisaDiclaimerEligibilityListAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentDDLData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        [HttpGet]
        [Route("CreateVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail")]
        [SwaggerOperation(Tags = new[] { "VisitorsVisa" }, Summary = "CreateVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("VisitorsVisaServiceEndPoint"))
                {
                    var client1 = new VisitorsVisaEntityService.VisitorsVisaService.VisitorsVisaServiceClient(channel1);
                    Empty lempty = new Empty();
                    entVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail lentVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail = await client1.CreateVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetailAsync(lempty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("SaveVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail")]
        [SwaggerOperation(Tags = new[] { "VisitorsVisa" }, Summary = "SaveVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetailList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail(entVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail aentVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("VisitorsVisaServiceEndPoint"))
                {
                    var client1 = new VisitorsVisaEntityService.VisitorsVisaService.VisitorsVisaServiceClient(channel1);
                    Empty lempty = new Empty();
                    entVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetailList lentVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetailList = await client1.SaveVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetailAsync(aentVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetailList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        [HttpPost]
        [Route("LoadVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail")]
        [SwaggerOperation(Tags = new[] { "VisitorsVisa" }, Summary = "LoadVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetailList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("VisitorsVisaServiceEndPoint"))
                {
                    var client1 = new VisitorsVisaEntityService.VisitorsVisaService.VisitorsVisaServiceClient(channel1);
                    Empty lempty = new Empty();
                    entVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetailList lentVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetailList = await client1.LoadVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetailAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetailList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("DeleteVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail")]
        [SwaggerOperation(Tags = new[] { "VisitorsVisa" }, Summary = "DeleteVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetailList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> DeleteVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("VisitorsVisaServiceEndPoint"))
                {
                    var client1 = new VisitorsVisaEntityService.VisitorsVisaService.VisitorsVisaServiceClient(channel1);
                    Empty lempty = new Empty();
                    entVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetailList lentVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetailList = await client1.DeleteVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetailAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetailList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("OpenVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail")]
        [SwaggerOperation(Tags = new[] { "VisitorsVisa" }, Summary = "OpenVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("VisitorsVisaServiceEndPoint"))
                {
                    var client1 = new VisitorsVisaEntityService.VisitorsVisaService.VisitorsVisaServiceClient(channel1);
                    Empty lempty = new Empty();
                    entVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail lentVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail = await client1.OpenVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetailAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("LoadDDLNameOfApplicantNameAndDependentName")]
        [SwaggerOperation(Tags = new[] { "VisitorsVisa" }, Summary = "LoadDDLNameOfApplicantNameAndDependentName")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDDLData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadDDLNameOfApplicantNameAndDependentName(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("VisitorsVisaServiceEndPoint"))
                {
                    var client1 = new VisitorsVisaEntityService.VisitorsVisaService.VisitorsVisaServiceClient(channel1);
                    Empty lempty = new Empty();
                    entDDLData lentDDLData = await client1.LoadDDLNameOfApplicantNameAndDependentNameAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentDDLData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("CheckPermitNoForVisitorsVisaExtension")]
        [SwaggerOperation(Tags = new[] { "VisitorsVisa" }, Summary = "CheckPermitNoForVisitorsVisaExtension")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CheckPermitNoForVisitorsVisaExtension(entStringData aentStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("VisitorsVisaServiceEndPoint"))
                {
                    var client1 = new VisitorsVisaEntityService.VisitorsVisaService.VisitorsVisaServiceClient(channel1);
                    Empty lempty = new Empty();
                    entStringData lentStringData = await client1.CheckPermitNoForVisitorsVisaExtensionAsync(aentStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStringData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("PrintAppliedVisitorsVisaPermitApplication")]
        [SwaggerOperation(Tags = new[] { "VisitorsVisa" }, Summary = "PrintAppliedVisitorsVisaPermitApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> PrintAppliedVisitorsVisaPermitApplication(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("VisitorsVisaServiceEndPoint"))
                {
                    var client1 = new VisitorsVisaEntityService.VisitorsVisaService.VisitorsVisaServiceClient(channel1);
                    Empty lempty = new Empty();
                    entByteData lentByteData = await client1.PrintAppliedPermitApplicationAsync(aentLongData, gRPCMetadata.metadata);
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
        [Route("GetConfiguredVisitorsVisaFeesAmount")]
        [SwaggerOperation(Tags = new[] { "VisitorsVisa" }, Summary = "GetConfiguredVisitorsVisaFeesAmount")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDDLData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> GetConfiguredVisitorsVisaFeesAmount(entCreateApplicationBasedonQuestionaries aentCreateApplicationBasedonQuestionaries)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("VisitorsVisaServiceEndPoint"))
                {
                    var client1 = new VisitorsVisaEntityService.VisitorsVisaService.VisitorsVisaServiceClient(channel1);
                    Empty lempty = new Empty();
                    entDDLData lentDDLData = await client1.GetConfiguredVisitorsVisaFeesAmountAsync(aentCreateApplicationBasedonQuestionaries, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentDDLData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("PrintPermitLetterForVisitorsVisa")]
        [SwaggerOperation(Tags = new[] { "VisitorsVisa" }, Summary = "PrintPermitLetterForVisitorsVisa")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> PrintPermitLetterForVisitorsVisa(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("VisitorsVisaServiceEndPoint"))
                {
                    var client1 = new VisitorsVisaEntityService.VisitorsVisaService.VisitorsVisaServiceClient(channel1);
                    Empty empty = new Empty();
                    entByteData lentByteData = await client1.PrintPermitLetterForVisitorsVisaAsync(aentLongData, this.gRPCMetadata.metadata);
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
        [Route("PrintRejectionVisitorsVisa")]
        [SwaggerOperation(Tags = new[] { "VisitorsVisa" }, Summary = "PrintRejectionVisitorsVisa")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> PrintRejectionVisitorsVisa(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("VisitorsVisaServiceEndPoint"))
                {
                    var client1 = new VisitorsVisaEntityService.VisitorsVisaService.VisitorsVisaServiceClient(channel1);
                    Empty empty = new Empty();
                    entByteData lentByteData = await client1.PrintRejectionVisitorsVisaAsync(aentLongData, this.gRPCMetadata.metadata);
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
        [Route("DeleteVisitorsApplicationAdditonalInfoDocument")]
        [SwaggerOperation(Tags = new[] { "VisitorsVisa" }, Summary = "DeleteVisitorsApplicationAdditonalInfoDocument")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entVisitorsVisaApplicationDocuments))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> DeleteVisitorsApplicationAdditonalInfoDocument(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("VisitorsVisaServiceEndPoint"))
                {
                    var client1 = new VisitorsVisaEntityService.VisitorsVisaService.VisitorsVisaServiceClient(channel1);
                    Empty lempty = new Empty();
                    entVisitorsVisaApplicationDocuments lentVisitorsVisaApplicationDocuments = await client1.DeleteApplicationAdditonalInfoDocumentAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentVisitorsVisaApplicationDocuments));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("LoadSponsershipBasedOnPurpose")]
        [SwaggerOperation(Tags = new[] { "VisitorsVisa" }, Summary = "LoadSponsershipBasedOnPurpose")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDDLData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadSponsershipBasedOnPurpose(entStringData aentStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("VisitorsVisaServiceEndPoint"))
                {
                    var client1 = new VisitorsVisaEntityService.VisitorsVisaService.VisitorsVisaServiceClient(channel1);
                    Empty lempty = new Empty();
                    entDDLData lentDDLData = await client1.LoadSponsershipBasedOnPurposeAsync(aentStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentDDLData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        [HttpPost]
        [Route("ApplyVisitorsAppealApplication")]
        [SwaggerOperation(Tags = new[] { "VisitorsVisa" }, Summary = "ApplyVisitorsAppealApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDDLData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ApplyVisitorsAppealApplication(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("VisitorsVisaServiceEndPoint"))
                {
                    var client1 = new VisitorsVisaEntityService.VisitorsVisaService.VisitorsVisaServiceClient(channel1);
                    Empty lempty = new Empty();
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
        [Route("LoadVisitorVisaAppealApplication")]
        [SwaggerOperation(Tags = new[] { "VisitorsVisa" }, Summary = "LoadVisitorVisaAppealApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDDLData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadVisitorVisaAppealApplication(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("VisitorsVisaServiceEndPoint"))
                {
                    var client1 = new VisitorsVisaEntityService.VisitorsVisaService.VisitorsVisaServiceClient(channel1);
                    Empty lempty = new Empty();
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
        [Route("LoadVisitorsVisaRejectionReason")]
        [SwaggerOperation(Tags = new[] { "VisitorsVisa" }, Summary = "LoadVisitorsVisaRejectionReason")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entListString))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadVisitorsVisaRejectionReason(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("VisitorsVisaServiceEndPoint"))
                {
                    var client1 = new VisitorsVisaEntityService.VisitorsVisaService.VisitorsVisaServiceClient(channel1);
                    Empty lempty = new Empty();
                    entListString lentListString = await client1.LoadRejectionReasonAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentListString));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }
    }
}
