//using ApplicationEntity;
//using Galaxy.APIUtility;
//using Google.Protobuf.WellKnownTypes;
//using ITGCommonServiceContract;
//using Microsoft.AspNetCore.Mvc;
//using Swashbuckle.AspNetCore.Annotations;
//using PermitApplicationEntityService;
//using CommonEntity;

//namespace ExternalPortalAPI
//{
//    [ApiController]
//    [Route("ExternalPortal/ImmigrationSearch")]
//    public class ImmigrationSearchController : ControllerBase
//    {
//        private readonly IHttpContextAccessor _context;
//        private readonly string Token;
//        private gRPCMetadata gRPCMetadata;
//        public const string ADMINSERVICE_ENDPOINT = "";
//        public ImmigrationSearchController(IHttpContextAccessor context)
//        {
//            Token = context.HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
//            this.gRPCMetadata = new gRPCMetadata(Token);
//        }

//        [HttpGet]
//        [Route("GetImmigrationSearchInitialData")]
//        [SwaggerOperation(Tags = new[] { "ImmigrationSearch" }, Summary = "GetImmigrationSearchInitialData")]
//        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDDLData))]
//        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
//        public async Task<IActionResult> GetImmigrationSearchInitialData()
//        {
//            try
//            {
//                using (var channel1 = gRPCChannel.GetChannel("ImmigrationSearchServiceEndPoint"))
//                {
//                    var client1 = new ImmigrationSearchEntityService.ImmigrationSearchExternalService.ImmigrationSearchExternalServiceClient(channel1);
//                    Empty empty = new Empty();
//                    entDDLData lentDDLData = new entDDLData();
//                    lentDDLData = await client1.GetImmigrationSearchInitialDataAsync(empty, gRPCMetadata.metadata);
//                    return await Task.FromResult(this.GetResponse(lentDDLData));
//                }
//            }
//            catch (Exception ex)
//            {
//                return await Task.FromResult(this.GetErrorMessage(ex));
//            }
//        }


//        [HttpGet]
//        [Route("CreateImmigrationSearch")]
//        [SwaggerOperation(Tags = new[] { "ImmigrationSearch" }, Summary = "CreateImmigrationSearch")]
//        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entImmigrationStatusApplicationSearch))]
//        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
//        public async Task<IActionResult> CreateImmigrationSearch()
//        {
//            try
//            {
//                using (var channel1 = gRPCChannel.GetChannel("ImmigrationSearchServiceEndPoint"))
//                {
//                    var client1 = new ImmigrationSearchEntityService.ImmigrationSearchExternalService.ImmigrationSearchExternalServiceClient(channel1);
//                    Empty empty = new Empty();
//                    entImmigrationStatusApplicationSearch lentImmigrationStatusApplicationSearch = new entImmigrationStatusApplicationSearch();
//                    lentImmigrationStatusApplicationSearch = await client1.CreateImmigrationSearchAsync(empty, gRPCMetadata.metadata);
//                    return await Task.FromResult(this.GetResponse(lentImmigrationStatusApplicationSearch));
//                }
//            }
//            catch (Exception ex)
//            {
//                return await Task.FromResult(this.GetErrorMessage(ex));
//            }
//        }



//        [HttpPost]
//        [Route("SearchImmigrationSearchApplication")]
//        [SwaggerOperation(Tags = new[] { "ImmigrationSearch" }, Summary = "SearchImmigrationSearchApplication")]
//        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entImmigrationStatusApplicationSearchResult))]
//        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
//        public async Task<IActionResult> SearchImmigrationSearchApplication(entImmigrationStatusApplicationSearch aentImmigrationStatusApplicationSearch)
//        {
//            try
//            {
//                using (var channel1 = gRPCChannel.GetChannel("ImmigrationSearchServiceEndPoint"))
//                {
//                    var client1 = new ImmigrationSearchEntityService.ImmigrationSearchExternalService.ImmigrationSearchExternalServiceClient(channel1);
//                    Empty empty = new Empty();
//                    entImmigrationStatusApplicationSearchResult lentImmigrationStatusApplicationSearchResult = new entImmigrationStatusApplicationSearchResult();
//                    lentImmigrationStatusApplicationSearchResult = await client1.SearchImmigrationSearchApplicationAsync(aentImmigrationStatusApplicationSearch, gRPCMetadata.metadata);
//                    return await Task.FromResult(this.GetResponse(lentImmigrationStatusApplicationSearchResult));
//                }
//            }
//            catch (Exception ex)
//            {
//                return await Task.FromResult(this.GetErrorMessage(ex));
//            }
//        }

//        [HttpPost]
//        [Route("CreateNewImmigrationSearchApplication")]
//        [SwaggerOperation(Tags = new[] { "ImmigrationSearch" }, Summary = "CreateNewImmigrationSearchApplication")]
//        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
//        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
//        public async Task<IActionResult> CreateNewImmigrationSearchApplication(entCreateApplicationBasedonQuestionaries aentCreateApplicationBasedonQuestionaries)
//        {
//            try
//            {
//                using (var channel1 = gRPCChannel.GetChannel("ImmigrationSearchServiceEndPoint"))
//                {
//                    var client1 = new ImmigrationSearchEntityService.ImmigrationSearchExternalService.ImmigrationSearchExternalServiceClient(channel1);
//                    Empty empty = new Empty();
//                    entPermitApplication lentPermitApplication = new entPermitApplication();
//                    lentPermitApplication = await client1.CreateNewPermitApplicationAsync(aentCreateApplicationBasedonQuestionaries, gRPCMetadata.metadata);
//                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
//                }
//            }
//            catch (Exception ex)
//            {
//                return await Task.FromResult(this.GetErrorMessage(ex));
//            }
//        }

//        [HttpPost]
//        [Route("SaveImmigrationSearchApplicationBasedOnStepNumber")]
//        [SwaggerOperation(Tags = new[] { "ImmigrationSearch" }, Summary = "SaveImmigrationSearchApplicationBasedOnStepNumber")]
//        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
//        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
//        public async Task<IActionResult> SaveImmigrationSearchApplicationBasedOnStepNumber(entPermitApplication aentCreateApplicationBasedonQuestionaries)
//        {
//            try
//            {
//                using (var channel1 = gRPCChannel.GetChannel("ImmigrationSearchServiceEndPoint"))
//                {
//                    var client1 = new ImmigrationSearchEntityService.ImmigrationSearchExternalService.ImmigrationSearchExternalServiceClient(channel1);
//                    Empty empty = new Empty();
//                    entPermitApplication lentPermitApplication = new entPermitApplication();
//                    lentPermitApplication = await client1.SavePermitApplicationBasedOnStepNumberAsync(aentCreateApplicationBasedonQuestionaries, gRPCMetadata.metadata);
//                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
//                }
//            }
//            catch (Exception ex)
//            {
//                return await Task.FromResult(this.GetErrorMessage(ex));
//            }
//        }


//        [HttpPost]
//        [Route("OpenImmigrationSearchApplication")]
//        [SwaggerOperation(Tags = new[] { "ImmigrationSearch" }, Summary = "OpenImmigrationSearchApplication")]
//        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
//        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
//        public async Task<IActionResult> OpenImmigrationSearchApplication(entLongData aentLongData)
//        {
//            try
//            {
//                using (var channel1 = gRPCChannel.GetChannel("ImmigrationSearchServiceEndPoint"))
//                {
//                    var client1 = new ImmigrationSearchEntityService.ImmigrationSearchExternalService.ImmigrationSearchExternalServiceClient(channel1);
//                    Empty empty = new Empty();
//                    entPermitApplication lentPermitApplication = new entPermitApplication();
//                    lentPermitApplication = await client1.OpenPermitApplicationAsync(aentLongData, gRPCMetadata.metadata);
//                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
//                }
//            }
//            catch (Exception ex)
//            {
//                return await Task.FromResult(this.GetErrorMessage(ex));
//            }
//        }


//        [HttpPost]
//        [Route("SubmitImmigrationSearchApplication")]
//        [SwaggerOperation(Tags = new[] { "ImmigrationSearch" }, Summary = "SubmitImmigrationSearchApplication")]
//        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
//        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
//        public async Task<IActionResult> SubmitImmigrationSearchApplication(entPermitApplication aentPermitApplication)
//        {
//            try
//            {
//                using (var channel1 = gRPCChannel.GetChannel("ImmigrationSearchServiceEndPoint"))
//                {
//                    var client1 = new ImmigrationSearchEntityService.ImmigrationSearchExternalService.ImmigrationSearchExternalServiceClient(channel1);
//                    Empty empty = new Empty();
//                    entPermitApplication lentPermitApplication = new entPermitApplication();
//                    lentPermitApplication = await client1.SubmitImmigrationSearchApplicationAsync(aentPermitApplication, gRPCMetadata.metadata);
//                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
//                }
//            }
//            catch (Exception ex)
//            {
//                return await Task.FromResult(this.GetErrorMessage(ex));
//            }
//        }


//        [HttpPost]
//        [Route("PrintImmigrationSearchApplication")]
//        [SwaggerOperation(Tags = new[] { "ImmigrationSearch" }, Summary = "PrintImmigrationSearchApplication")]
//        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
//        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
//        public async Task<IActionResult> PrintImmigrationSearchApplication(entLongData aentLongData)
//        {
//            try
//            {
//                using (var channel1 = gRPCChannel.GetChannel("ImmigrationSearchServiceEndPoint"))
//                {
//                    var client1 = new ImmigrationSearchEntityService.ImmigrationSearchExternalService.ImmigrationSearchExternalServiceClient(channel1);
//                    Empty empty = new Empty();
//                    entByteData lentByteData = new entByteData();
//                    lentByteData = await client1.PrintImmigrationSearchApplicationAsync(aentLongData, gRPCMetadata.metadata);
//                    if (lentByteData.ByteData != null)
//                    {
//                        MemoryStream ms = new MemoryStream(lentByteData.ByteData.ToByteArray());
//                        return await Task.FromResult(new FileStreamResult(ms, "application/pdf"));
//                    }
//                    return await Task.FromResult(this.GetResponse(lentByteData));
//                }
//            }
//            catch (Exception ex)
//            {
//                return await Task.FromResult(this.GetErrorMessage(ex));
//            }
//        }


//        [HttpPost]
//        [Route("LoadImmigrationSearchDiclaimerDocumentList")]
//        [SwaggerOperation(Tags = new[] { "ImmigrationSearch" }, Summary = "LoadImmigrationSearchDiclaimerDocumentList")]
//        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDDLData))]
//        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
//        public async Task<IActionResult> LoadImmigrationSearchDiclaimerDocumentList(entPermitApplication aentPermitApplication)
//        {
//            try
//            {
//                using (var channel1 = gRPCChannel.GetChannel("ImmigrationSearchServiceEndPoint"))
//                {
//                    var client1 = new ImmigrationSearchEntityService.ImmigrationSearchExternalService.ImmigrationSearchExternalServiceClient(channel1);
//                    Empty empty = new Empty();
//                    entDDLData lentDDLData = new entDDLData();
//                    lentDDLData = await client1.LoadImmigrationSearchDiclaimerDocumentListAsync(aentPermitApplication, gRPCMetadata.metadata);
//                    return await Task.FromResult(this.GetResponse(lentDDLData));
//                }
//            }
//            catch (Exception ex)
//            {
//                return await Task.FromResult(this.GetErrorMessage(ex));
//            }
//        }


//        [HttpPost]
//        [Route("LoadImmigrationSearchDocumentBasedonReferenceType")]
//        [SwaggerOperation(Tags = new[] { "ImmigrationSearch" }, Summary = "LoadImmigrationSearchDocumentBasedonReferenceType")]
//        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entImmigrationSearchApplicationDocumentslist))]
//        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
//        public async Task<IActionResult> LoadImmigrationSearchDocumentBasedonReferenceType(entPermitApplication aentPermitApplication)
//        {
//            try
//            {
//                using (var channel1 = gRPCChannel.GetChannel("ImmigrationSearchServiceEndPoint"))
//                {
//                    var client1 = new ImmigrationSearchEntityService.ImmigrationSearchExternalService.ImmigrationSearchExternalServiceClient(channel1);
//                    Empty empty = new Empty();
//                    entImmigrationSearchApplicationDocumentslist lentImmigrationSearchApplicationDocumentslist = new entImmigrationSearchApplicationDocumentslist();
//                    lentImmigrationSearchApplicationDocumentslist = await client1.LoadDocumentBasedonReferenceTypeAsync(aentPermitApplication, gRPCMetadata.metadata);
//                    return await Task.FromResult(this.GetResponse(lentImmigrationSearchApplicationDocumentslist));
//                }
//            }
//            catch (Exception ex)
//            {
//                return await Task.FromResult(this.GetErrorMessage(ex));
//            }
//        }

//        [HttpPost]
//        [Route("LoadImmigrationSearchApplicationDeclarationBasedonReferenceType")]
//        [SwaggerOperation(Tags = new[] { "ImmigrationSearch" }, Summary = "LoadImmigrationSearchApplicationDeclarationBasedonReferenceType")]
//        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entImmigrationSearchApplicationDeclarationlist))]
//        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
//        public async Task<IActionResult> LoadImmigrationSearchApplicationDeclarationBasedonReferenceType(entPermitApplication aentPermitApplication)
//        {
//            try
//            {
//                using (var channel1 = gRPCChannel.GetChannel("ImmigrationSearchServiceEndPoint"))
//                {
//                    var client1 = new ImmigrationSearchEntityService.ImmigrationSearchExternalService.ImmigrationSearchExternalServiceClient(channel1);
//                    Empty empty = new Empty();
//                    entImmigrationSearchApplicationDeclarationlist lentImmigrationSearchApplicationDeclarationlist = new entImmigrationSearchApplicationDeclarationlist();
//                    lentImmigrationSearchApplicationDeclarationlist = await client1.LoadApplicationDeclarationBasedonReferenceTypeAsync(aentPermitApplication, gRPCMetadata.metadata);
//                    return await Task.FromResult(this.GetResponse(lentImmigrationSearchApplicationDeclarationlist));
//                }
//            }
//            catch (Exception ex)
//            {
//                return await Task.FromResult(this.GetErrorMessage(ex));
//            }
//        }

//        [HttpPost]
//        [Route("SaveImmigrationSearchApplicationDeclaration")]
//        [SwaggerOperation(Tags = new[] { "ImmigrationSearch" }, Summary = "SaveImmigrationSearchApplicationDeclaration")]
//        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
//        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
//        public async Task<IActionResult> SaveImmigrationSearchApplicationDeclaration(entPermitApplication aentPermitApplication)
//        {
//            try
//            {
//                using (var channel1 = gRPCChannel.GetChannel("ImmigrationSearchServiceEndPoint"))
//                {
//                    var client1 = new ImmigrationSearchEntityService.ImmigrationSearchExternalService.ImmigrationSearchExternalServiceClient(channel1);
//                    Empty empty = new Empty();
//                    entPermitApplication lentPermitApplication = new entPermitApplication();
//                    lentPermitApplication = await client1.SaveApplicationDeclarationAsync(aentPermitApplication, gRPCMetadata.metadata);
//                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
//                }
//            }
//            catch (Exception ex)
//            {
//                return await Task.FromResult(this.GetErrorMessage(ex));
//            }
//        }

//        [HttpPost]
//        [Route("UploadImmigrationSearchDocumentusingReferenceType")]
//        [SwaggerOperation(Tags = new[] { "ImmigrationSearch" }, Summary = "UploadImmigrationSearchDocumentusingReferenceType")]
//        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entImmigrationSearchApplicationDocuments))]
//        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
//        public async Task<IActionResult> UploadImmigrationSearchDocumentusingReferenceType(entImmigrationSearchApplicationDocuments aentImmigrationSearchApplicationDocuments)
//        {
//            try
//            {
//                using (var channel1 = gRPCChannel.GetChannel("ImmigrationSearchServiceEndPoint"))
//                {
//                    var client1 = new ImmigrationSearchEntityService.ImmigrationSearchExternalService.ImmigrationSearchExternalServiceClient(channel1);
//                    Empty empty = new Empty();
//                    entImmigrationSearchApplicationDocuments lentImmigrationSearchApplicationDocuments = new entImmigrationSearchApplicationDocuments();
//                    lentImmigrationSearchApplicationDocuments = await client1.UploadDocumentusingReferenceTypeAsync(aentImmigrationSearchApplicationDocuments, gRPCMetadata.metadata);
//                    return await Task.FromResult(this.GetResponse(lentImmigrationSearchApplicationDocuments));
//                }
//            }
//            catch (Exception ex)
//            {
//                return await Task.FromResult(this.GetErrorMessage(ex));
//            }
//        }

//        [HttpPost]
//        [Route("DeleteImmigrationSearchApplicationDocumentBasedOnParameter")]
//        [SwaggerOperation(Tags = new[] { "ImmigrationSearch" }, Summary = "DeleteImmigrationSearchApplicationDocumentBasedOnParameter")]
//        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entImmigrationSearchApplicationDocumentslist))]
//        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
//        public async Task<IActionResult> DeleteImmigrationSearchApplicationDocumentBasedOnParameter(entImmigrationSearchDocumentDelete aentImmigrationSearchDocumentDelete)
//        {
//            try
//            {
//                using (var channel1 = gRPCChannel.GetChannel("ImmigrationSearchServiceEndPoint"))
//                {
//                    var client1 = new ImmigrationSearchEntityService.ImmigrationSearchExternalService.ImmigrationSearchExternalServiceClient(channel1);
//                    Empty empty = new Empty();
//                    entImmigrationSearchApplicationDocumentslist lentImmigrationSearchApplicationDocumentslist = new entImmigrationSearchApplicationDocumentslist();
//                    lentImmigrationSearchApplicationDocumentslist = await client1.DeleteApplicationDocumentBasedOnParameterAsync(aentImmigrationSearchDocumentDelete, gRPCMetadata.metadata);
//                    return await Task.FromResult(this.GetResponse(lentImmigrationSearchApplicationDocumentslist));
//                }
//            }
//            catch (Exception ex)
//            {
//                return await Task.FromResult(this.GetErrorMessage(ex));
//            }
//        }

//        [HttpPost]
//        [Route("DeleteImmigrationSearchApplicationAdditonalInfoDocument")]
//        [SwaggerOperation(Tags = new[] { "ImmigrationSearch" }, Summary = "DeleteImmigrationSearchApplicationAdditonalInfoDocument")]
//        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entImmigrationSearchApplicationDocuments))]
//        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
//        public async Task<IActionResult> DeleteImmigrationSearchApplicationAdditonalInfoDocument(entLongData aentLongData)
//        {
//            try
//            {
//                using (var channel1 = gRPCChannel.GetChannel("ImmigrationSearchServiceEndPoint"))
//                {
//                    var client1 = new ImmigrationSearchEntityService.ImmigrationSearchExternalService.ImmigrationSearchExternalServiceClient(channel1);
//                    Empty empty = new Empty();
//                    entImmigrationSearchApplicationDocuments lentImmigrationSearchApplicationDocuments = new entImmigrationSearchApplicationDocuments();
//                    lentImmigrationSearchApplicationDocuments = await client1.DeleteApplicationAdditonalInfoDocumentAsync(aentLongData, gRPCMetadata.metadata);
//                    return await Task.FromResult(this.GetResponse(lentImmigrationSearchApplicationDocuments));
//                }
//            }
//            catch (Exception ex)
//            {
//                return await Task.FromResult(this.GetErrorMessage(ex));
//            }
//        }

//        [HttpGet]
//        [Route("CreateProofofCitizenshipDetails")]
//        [SwaggerOperation(Tags = new[] { "ImmigrationSearch" }, Summary = "CreateProofofCitizenshipDetails")]
//        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entImmigrationSearchApplicationProofOfCitizenshipDetails))]
//        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
//        public async Task<IActionResult> CreateProofofCitizenshipDetails()
//        {
//            try
//            {
//                using (var channel1 = gRPCChannel.GetChannel("ImmigrationSearchServiceEndPoint"))
//                {
//                    var client1 = new ImmigrationSearchEntityService.ImmigrationSearchExternalService.ImmigrationSearchExternalServiceClient(channel1);
//                    Empty empty = new Empty();
//                    entImmigrationSearchApplicationProofOfCitizenshipDetails lentImmigrationSearchApplicationProofOfCitizenshipDetails = new entImmigrationSearchApplicationProofOfCitizenshipDetails();
//                    lentImmigrationSearchApplicationProofOfCitizenshipDetails = await client1.CreateProofofCitizenshipDetailsAsync(empty, gRPCMetadata.metadata);
//                    return await Task.FromResult(this.GetResponse(lentImmigrationSearchApplicationProofOfCitizenshipDetails));
//                }
//            }
//            catch (Exception ex)
//            {
//                return await Task.FromResult(this.GetErrorMessage(ex));
//            }
//        }

//        [HttpPost]
//        [Route("SaveProofofCitizenshipDetails")]
//        [SwaggerOperation(Tags = new[] { "ImmigrationSearch" }, Summary = "SaveProofofCitizenshipDetails")]
//        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entImmigrationSearchApplicationProofOfCitizenshipDetailsList))]
//        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
//        public async Task<IActionResult> SaveProofofCitizenshipDetails(entImmigrationSearchApplicationProofOfCitizenshipDetails aentImmigrationSearchApplicationProofOfCitizenshipDetails)
//        {
//            try
//            {
//                using (var channel1 = gRPCChannel.GetChannel("ImmigrationSearchServiceEndPoint"))
//                {
//                    var client1 = new ImmigrationSearchEntityService.ImmigrationSearchExternalService.ImmigrationSearchExternalServiceClient(channel1);
//                    Empty empty = new Empty();
//                    entImmigrationSearchApplicationProofOfCitizenshipDetailsList lentImmigrationSearchApplicationProofOfCitizenshipDetails = new entImmigrationSearchApplicationProofOfCitizenshipDetailsList();
//                    lentImmigrationSearchApplicationProofOfCitizenshipDetails = await client1.SaveProofofCitizenshipDetailsAsync(aentImmigrationSearchApplicationProofOfCitizenshipDetails, gRPCMetadata.metadata);
//                    return await Task.FromResult(this.GetResponse(lentImmigrationSearchApplicationProofOfCitizenshipDetails));
//                }
//            }
//            catch (Exception ex)
//            {
//                return await Task.FromResult(this.GetErrorMessage(ex));
//            }
//        }

//        [HttpPost]
//        [Route("DeleteProofofCitizenshipDetails")]
//        [SwaggerOperation(Tags = new[] { "ImmigrationSearch" }, Summary = "DeleteProofofCitizenshipDetails")]
//        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entImmigrationSearchApplicationProofOfCitizenshipDetailsList))]
//        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
//        public async Task<IActionResult> DeleteProofofCitizenshipDetails(entLongData aentLongData)
//        {
//            try
//            {
//                using (var channel1 = gRPCChannel.GetChannel("ImmigrationSearchServiceEndPoint"))
//                {
//                    var client1 = new ImmigrationSearchEntityService.ImmigrationSearchExternalService.ImmigrationSearchExternalServiceClient(channel1);
//                    Empty empty = new Empty();
//                    entImmigrationSearchApplicationProofOfCitizenshipDetailsList lentImmigrationSearchApplicationProofOfCitizenshipDetails = new entImmigrationSearchApplicationProofOfCitizenshipDetailsList();
//                    lentImmigrationSearchApplicationProofOfCitizenshipDetails = await client1.DeleteProofofCitizenshipDetailsAsync(aentLongData, gRPCMetadata.metadata);
//                    return await Task.FromResult(this.GetResponse(lentImmigrationSearchApplicationProofOfCitizenshipDetails));
//                }
//            }
//            catch (Exception ex)
//            {
//                return await Task.FromResult(this.GetErrorMessage(ex));
//            }
//        }

//        [HttpPost]
//        [Route("OpenProofofCitizenshipDetails")]
//        [SwaggerOperation(Tags = new[] { "ImmigrationSearch" }, Summary = "OpenProofofCitizenshipDetails")]
//        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entImmigrationSearchApplicationProofOfCitizenshipDetails))]
//        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
//        public async Task<IActionResult> OpenProofofCitizenshipDetails(entLongData aentLongData)
//        {
//            try
//            {
//                using (var channel1 = gRPCChannel.GetChannel("ImmigrationSearchServiceEndPoint"))
//                {
//                    var client1 = new ImmigrationSearchEntityService.ImmigrationSearchExternalService.ImmigrationSearchExternalServiceClient(channel1);
//                    Empty empty = new Empty();
//                    entImmigrationSearchApplicationProofOfCitizenshipDetails lentImmigrationSearchApplicationProofOfCitizenshipDetails = new entImmigrationSearchApplicationProofOfCitizenshipDetails();
//                    lentImmigrationSearchApplicationProofOfCitizenshipDetails = await client1.OpenProofofCitizenshipDetailsAsync(aentLongData, gRPCMetadata.metadata);
//                    return await Task.FromResult(this.GetResponse(lentImmigrationSearchApplicationProofOfCitizenshipDetails));
//                }
//            }
//            catch (Exception ex)
//            {
//                return await Task.FromResult(this.GetErrorMessage(ex));
//            }
//        }

//        [HttpPost]
//        [Route("PrintImmigrationSearchApprovalLetter")]
//        [SwaggerOperation(Tags = new[] { "ImmigrationSearch" }, Summary = "PrintImmigrationSearchApprovalLetter")]
//        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
//        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
//        public async Task<IActionResult> PrintImmigrationSearchApprovalLetter(entLongData aentLongData)
//        {
//            try
//            {
//                using (var channel1 = gRPCChannel.GetChannel("ImmigrationSearchServiceEndPoint"))
//                {
//                    var client1 = new ImmigrationSearchEntityService.ImmigrationSearchExternalService.ImmigrationSearchExternalServiceClient(channel1);
//                    Empty empty = new Empty();
//                    entByteData lentByteData = new entByteData();
//                    lentByteData = await client1.PrintImmigrationSearchApprovalLetterAsync(aentLongData, gRPCMetadata.metadata);
//                    if (lentByteData.ByteData != null)
//                    {
//                        MemoryStream ms = new MemoryStream(lentByteData.ByteData.ToByteArray());
//                        return await Task.FromResult(new FileStreamResult(ms, "application/pdf"));
//                    }
//                    return await Task.FromResult(this.GetResponse(lentByteData));
//                }
//            }
//            catch (Exception ex)
//            {
//                return await Task.FromResult(this.GetErrorMessage(ex));
//            }
//        }
//    }
//}

