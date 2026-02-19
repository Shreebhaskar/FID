//using ApplicationEntity;
//using CommonEntity;
//using Galaxy.APIUtility;
//using Google.Protobuf.WellKnownTypes;
//using ITGCommonServiceContract;
//using Microsoft.AspNetCore.Mvc;
//using Swashbuckle.AspNetCore.Annotations;

//namespace InternalPortalAPI
//{
//    [ApiController]
//    [Route("InternalPortal/ImmigrationStatusApproval")]
//    public class ImmigrationStatusApprovalController : ControllerBase
//    {
//        private readonly IHttpContextAccessor _context;
//        private readonly string Token;
//        private gRPCMetadata gRPCMetadata;
//        private ImmigrationSearchEntityService.ImmigrationSearchApprovalService.ImmigrationSearchApprovalServiceClient? _PIUplifttInternalServiceClient = null;
//        public ImmigrationStatusApprovalController(IHttpContextAccessor context)
//        {
//            Token = context.HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
//            this.gRPCMetadata = new gRPCMetadata(Token);
//        }
//        [HttpGet]
//        [Route("GetImmigrationSearchInitialData")]
//        [SwaggerOperation(Tags = new[] { "ImmigrationStatusApproval" }, Summary = "GetImmigrationSearchInitialData")]
//        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDDLData))]
//        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
//        public async Task<IActionResult> GetImmigrationSearchInitialData()
//        {
//            try
//            {
//                using (var channel1 = gRPCChannel.GetChannel("ImmigrationStatusApprovalServiceEndPoint"))
//                {
//                    var client1 = new ImmigrationSearchEntityService.ImmigrationSearchApprovalService.ImmigrationSearchApprovalServiceClient(channel1);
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
//        [SwaggerOperation(Tags = new[] { "ImmigrationStatusApproval" }, Summary = "CreateImmigrationSearch")]
//        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entImmigrationStatusApplicationSearch))]
//        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
//        public async Task<IActionResult> CreateImmigrationSearchApplicationSearch()
//        {
//            try
//            {
//                using (var channel1 = gRPCChannel.GetChannel("ImmigrationStatusApprovalServiceEndPoint"))
//                {
//                    var client1 = new ImmigrationSearchEntityService.ImmigrationSearchApprovalService.ImmigrationSearchApprovalServiceClient(channel1);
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
//        [SwaggerOperation(Tags = new[] { "ImmigrationStatusApproval" }, Summary = "SearchImmigrationSearchApplication")]
//        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entImmigrationStatusApplicationSearchResult))]
//        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
//        public async Task<IActionResult> SearchImmigrationSearchApplication(entImmigrationStatusApplicationSearch aentImmigrationStatusApplicationSearch)
//        {
//            try
//            {
//                using (var channel1 = gRPCChannel.GetChannel("ImmigrationStatusApprovalServiceEndPoint"))
//                {
//                    var client1 = new ImmigrationSearchEntityService.ImmigrationSearchApprovalService.ImmigrationSearchApprovalServiceClient(channel1);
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
//        [SwaggerOperation(Tags = new[] { "ImmigrationStatusApproval" }, Summary = "CreateNewImmigrationSearchApplication")]
//        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
//        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
//        public async Task<IActionResult> CreateNewImmigrationSearchApplication(entCreateApplicationBasedonQuestionaries aentCreateApplicationBasedonQuestionaries)
//        {
//            try
//            {
//                using (var channel1 = gRPCChannel.GetChannel("ImmigrationStatusApprovalServiceEndPoint"))
//                {
//                    var client1 = new ImmigrationSearchEntityService.ImmigrationSearchApprovalService.ImmigrationSearchApprovalServiceClient(channel1);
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
//        [SwaggerOperation(Tags = new[] { "ImmigrationStatusApproval" }, Summary = "SaveImmigrationSearchApplicationBasedOnStepNumber")]
//        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
//        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
//        public async Task<IActionResult> SaveImmigrationSearchApplicationBasedOnStepNumber(entPermitApplication aentCreateApplicationBasedonQuestionaries)
//        {
//            try
//            {
//                using (var channel1 = gRPCChannel.GetChannel("ImmigrationStatusApprovalServiceEndPoint"))
//                {
//                    var client1 = new ImmigrationSearchEntityService.ImmigrationSearchApprovalService.ImmigrationSearchApprovalServiceClient(channel1);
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
//        [SwaggerOperation(Tags = new[] { "ImmigrationStatusApproval" }, Summary = "OpenImmigrationSearchApplication")]
//        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
//        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
//        public async Task<IActionResult> OpenImmigrationSearchApplication(entLongData aentLongData)
//        {
//            try
//            {
//                using (var channel1 = gRPCChannel.GetChannel("ImmigrationStatusApprovalServiceEndPoint"))
//                {
//                    var client1 = new ImmigrationSearchEntityService.ImmigrationSearchApprovalService.ImmigrationSearchApprovalServiceClient(channel1);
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
//        [Route("PrintImmigrationSearchApplication")]
//        [SwaggerOperation(Tags = new[] { "ImmigrationStatusApproval" }, Summary = "PrintImmigrationSearchApplication")]
//        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
//        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
//        public async Task<IActionResult> PrintImmigrationSearchApplication(entLongData aentLongData)
//        {
//            try
//            {
//                using (var channel1 = gRPCChannel.GetChannel("ImmigrationStatusApprovalServiceEndPoint"))
//                {
//                    var client1 = new ImmigrationSearchEntityService.ImmigrationSearchApprovalService.ImmigrationSearchApprovalServiceClient(channel1);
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
//        [Route("PrintImmigrationSearchApprovalLetter")]
//        [SwaggerOperation(Tags = new[] { "ImmigrationStatusApproval" }, Summary = "PrintImmigrationSearchApprovalLetter")]
//        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
//        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
//        public async Task<IActionResult> PrintImmigrationSearchApprovalLetter(entLongData aentLongData)
//        {
//            try
//            {
//                using (var channel1 = gRPCChannel.GetChannel("ImmigrationStatusApprovalServiceEndPoint"))
//                {
//                    var client1 = new ImmigrationSearchEntityService.ImmigrationSearchApprovalService.ImmigrationSearchApprovalServiceClient(channel1);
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

//        [HttpPost]
//        [Route("printImmigrationSearchRejectionLetter")]
//        [SwaggerOperation(Tags = new[] { "ImmigrationStatusApproval" }, Summary = "printImmigrationSearchRejectionLetter")]
//        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
//        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
//        public async Task<IActionResult> printImmigrationSearchRejectionLetter(entLongData aentLongData)
//        {
//            try
//            {
//                using (var channel1 = gRPCChannel.GetChannel("ImmigrationStatusApprovalServiceEndPoint"))
//                {
//                    var client1 = new ImmigrationSearchEntityService.ImmigrationSearchApprovalService.ImmigrationSearchApprovalServiceClient(channel1);
//                    Empty empty = new Empty();
//                    entByteData lentByteData = new entByteData();
//                    lentByteData = await client1.PrintImmigrationSearchRejectionLetterAsync(aentLongData, gRPCMetadata.metadata);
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
//        [Route("OpenImmigrationSearchApplicationDocumentsDetail")]
//        [SwaggerOperation(Tags = new[] { "ImmigrationStatusApproval" }, Summary = "OpenImmigrationSearchApplicationDocumentsDetail")]
//        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entImmigrationSearchApplicationDocumentDetail))]
//        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
//        public async Task<IActionResult> OpenImmigrationSearchApplicationDocumentsDetail(entLongData aentLongData)
//        {
//            try
//            {
//                using (var channel1 = gRPCChannel.GetChannel("ImmigrationStatusApprovalServiceEndPoint"))
//                {
//                    var client1 = new ImmigrationSearchEntityService.ImmigrationSearchApprovalService.ImmigrationSearchApprovalServiceClient(channel1);
//                    Empty empty = new Empty();
//                    entImmigrationSearchApplicationDocumentDetail lentImmigrationSearchApplicationDocumentDetail = new entImmigrationSearchApplicationDocumentDetail();
//                    lentImmigrationSearchApplicationDocumentDetail = await client1.OpenImmigrationSearchApplicationDocumentsDetailAsync(aentLongData, gRPCMetadata.metadata);
//                    return await Task.FromResult(this.GetResponse(lentImmigrationSearchApplicationDocumentDetail));
//                }
//            }
//            catch (Exception ex)
//            {
//                return await Task.FromResult(this.GetErrorMessage(ex));
//            }
//        }


//        [HttpPost]
//        [Route("SaveImmigrationSearchApplicationDocumentsDetail")]
//        [SwaggerOperation(Tags = new[] { "ImmigrationStatusApproval" }, Summary = "SaveImmigrationSearchApplicationDocumentsDetail")]
//        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entImmigrationSearchApplicationDocumentDetaillist))]
//        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
//        public async Task<IActionResult> SaveImmigrationSearchApplicationDocumentsDetail(entImmigrationSearchApplicationDocumentDetail aentImmigrationSearchApplicationDocumentDetail)
//        {
//            try
//            {
//                using (var channel1 = gRPCChannel.GetChannel("ImmigrationStatusApprovalServiceEndPoint"))
//                {
//                    var client1 = new ImmigrationSearchEntityService.ImmigrationSearchApprovalService.ImmigrationSearchApprovalServiceClient(channel1);
//                    Empty empty = new Empty();
//                    entImmigrationSearchApplicationDocumentDetaillist lentImmigrationSearchApplicationDocumentDetaillist = new entImmigrationSearchApplicationDocumentDetaillist();
//                    lentImmigrationSearchApplicationDocumentDetaillist = await client1.SaveImmigrationSearchApplicationDocumentsDetailAsync(aentImmigrationSearchApplicationDocumentDetail, gRPCMetadata.metadata);
//                    return await Task.FromResult(this.GetResponse(lentImmigrationSearchApplicationDocumentDetaillist));
//                }
//            }
//            catch (Exception ex)
//            {
//                return await Task.FromResult(this.GetErrorMessage(ex));
//            }
//        }

//        [HttpPost]
//        [Route("LoadImmigrationSearchApplicantDocuments")]
//        [SwaggerOperation(Tags = new[] { "ImmigrationStatusApproval" }, Summary = "LoadImmigrationSearchApplicantDocuments")]
//        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
//        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
//        public async Task<IActionResult> LoadImmigrationSearchApplicantDocuments(entPermitApplication aentPermitApplication)
//        {
//            try
//            {
//                using (var channel1 = gRPCChannel.GetChannel("ImmigrationStatusApprovalServiceEndPoint"))
//                {
//                    var client1 = new ImmigrationSearchEntityService.ImmigrationSearchApprovalService.ImmigrationSearchApprovalServiceClient(channel1);
//                    Empty empty = new Empty();
//                    entPermitApplication lentPermitApplication = new entPermitApplication();
//                    lentPermitApplication = await client1.LoadImmigrationSearchApplicantDocumentsAsync(aentPermitApplication, gRPCMetadata.metadata);
//                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
//                }
//            }
//            catch (Exception ex)
//            {
//                return await Task.FromResult(this.GetErrorMessage(ex));
//            }
//        }


//        [HttpPost]
//        [Route("DownloadImmigrationSearchApplicationSearch")]
//        [SwaggerOperation(Tags = new[] { "ImmigrationStatusApproval" }, Summary = "DownloadImmigrationSearchApplicationSearch")]
//        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
//        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
//        public async Task<IActionResult> DownloadImmigrationSearchApplicationSearch(entImmigrationStatusApplicationSearch aentImmigrationStatusApplicationSearch)
//        {
//            try
//            {
//                using (var channel1 = gRPCChannel.GetChannel("ImmigrationStatusApprovalServiceEndPoint"))
//                {
//                    var client1 = new ImmigrationSearchEntityService.ImmigrationSearchApprovalService.ImmigrationSearchApprovalServiceClient(channel1);
//                    Empty empty = new Empty();
//                    entByteData lentByteData = new entByteData();
//                    lentByteData = await client1.DownloadImmigrationSearchApplicationSearchAsync(aentImmigrationStatusApplicationSearch, gRPCMetadata.metadata);
//                    if ((lentByteData?.Msg?.ErrorMessage == null || lentByteData?.Msg?.ErrorMessage?.Count == 0) && lentByteData.ByteData.Length > 0)
//                    {
//                        HttpContext.Response.Headers.Add("Content-Disposition", "attachment; filename=" + lentByteData.FileName);
//                        HttpContext.Response.Headers.Add("Access-Control-Expose-Headers", "Content-Disposition");
//                        return await Task.FromResult(File(lentByteData.ByteData.ToArray(), lentByteData.ContentType));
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
//        [Route("SaveImmigrationSearchApplicationPrimaryApplicantDetail")]
//        [SwaggerOperation(Tags = new[] { "ImmigrationStatusApproval" }, Summary = "SaveImmigrationSearchApplicationPrimaryApplicantDetail")]
//        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entImmigrationSearchApplicationPrimaryApplicantDetail))]
//        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
//        public async Task<IActionResult> SaveImmigrationSearchApplicationPrimaryApplicantDetail(entImmigrationSearchApplicationPrimaryApplicantDetail aentImmigrationSearchApplicationPrimaryApplicantDetail)
//        {
//            try
//            {
//                using (var channel1 = gRPCChannel.GetChannel("ImmigrationStatusApprovalServiceEndPoint"))
//                {
//                    var client1 = new ImmigrationSearchEntityService.ImmigrationSearchApprovalService.ImmigrationSearchApprovalServiceClient(channel1);
//                    Empty empty = new Empty();
//                    entImmigrationSearchApplicationPrimaryApplicantDetail lentImmigrationSearchApplicationPrimaryApplicantDetail = new entImmigrationSearchApplicationPrimaryApplicantDetail();
//                    lentImmigrationSearchApplicationPrimaryApplicantDetail = await client1.SaveImmigrationSearchApplicationPrimaryApplicantDetailAsync(aentImmigrationSearchApplicationPrimaryApplicantDetail, gRPCMetadata.metadata);
//                    return await Task.FromResult(this.GetResponse(lentImmigrationSearchApplicationPrimaryApplicantDetail));
//                }
//            }
//            catch (Exception ex)
//            {
//                return await Task.FromResult(this.GetErrorMessage(ex));
//            }
//        }


//        [HttpPost]
//        [Route("LoadImmigrationSearchApplicationRecommendationDetails")]
//        [SwaggerOperation(Tags = new[] { "ImmigrationStatusApproval" }, Summary = "LoadImmigrationSearchApplicationRecommendationDetails")]
//        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
//        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
//        public async Task<IActionResult> LoadImmigrationSearchApplicationRecommendationDetails(entPermitApplication aentPermitApplication)
//        {
//            try
//            {
//                using (var channel1 = gRPCChannel.GetChannel("ImmigrationStatusApprovalServiceEndPoint"))
//                {
//                    var client1 = new ImmigrationSearchEntityService.ImmigrationSearchApprovalService.ImmigrationSearchApprovalServiceClient(channel1);
//                    Empty empty = new Empty();
//                    entPermitApplication lentPermitApplication = new entPermitApplication();
//                    lentPermitApplication = await client1.LoadImmigrationSearchApplicationRecommendationDetailsAsync(aentPermitApplication, gRPCMetadata.metadata);
//                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
//                }
//            }
//            catch (Exception ex)
//            {
//                return await Task.FromResult(this.GetErrorMessage(ex));
//            }
//        }


//        [HttpPost]
//        [Route("SaveImmigrationSearchApplicationRecommendation")]
//        [SwaggerOperation(Tags = new[] { "ImmigrationStatusApproval" }, Summary = "SaveImmigrationSearchApplicationRecommendation")]
//        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
//        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
//        public async Task<IActionResult> SaveImmigrationSearchApplicationRecommendation(entPermitApplication aentPermitApplication)
//        {
//            try
//            {
//                using (var channel1 = gRPCChannel.GetChannel("ImmigrationStatusApprovalServiceEndPoint"))
//                {
//                    var client1 = new ImmigrationSearchEntityService.ImmigrationSearchApprovalService.ImmigrationSearchApprovalServiceClient(channel1);
//                    Empty empty = new Empty();
//                    entPermitApplication lentPermitApplication = new entPermitApplication();
//                    lentPermitApplication = await client1.SaveImmigrationSearchApplicationRecommendationAsync(aentPermitApplication, gRPCMetadata.metadata);
//                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
//                }
//            }
//            catch (Exception ex)
//            {
//                return await Task.FromResult(this.GetErrorMessage(ex));
//            }
//        }

//        [HttpPost]
//        [Route("LoadImmigrationSearchNextActionAndOfficerByRecommendationValue")]
//        [SwaggerOperation(Tags = new[] { "ImmigrationStatusApproval" }, Summary = "LoadImmigrationSearchNextActionAndOfficerByRecommendationValue")]
//        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPassingParam))]
//        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
//        public async Task<IActionResult> LoadImmigrationSearchNextActionAndOfficerByRecommendationValue(entStringData aentStringData)
//        {
//            try
//            {
//                using (var channel1 = gRPCChannel.GetChannel("ImmigrationStatusApprovalServiceEndPoint"))
//                {
//                    var client1 = new ImmigrationSearchEntityService.ImmigrationSearchApprovalService.ImmigrationSearchApprovalServiceClient(channel1);
//                    Empty empty = new Empty();
//                    entPassingParam lentPassingParam = new entPassingParam();
//                    lentPassingParam = await client1.LoadImmigrationSearchNextActionAndOfficerByRecommendationValueAsync(aentStringData, gRPCMetadata.metadata);
//                    return await Task.FromResult(this.GetResponse(lentPassingParam));
//                }
//            }
//            catch (Exception ex)
//            {
//                return await Task.FromResult(this.GetErrorMessage(ex));
//            }
//        }


//        [HttpGet]
//        [Route("CreateImmigrationSearchPermitApplicationRecommendationOnhold")]
//        [SwaggerOperation(Tags = new[] { "ImmigrationStatusApproval" }, Summary = "CreateImmigrationSearchPermitApplicationRecommendationOnhold")]
//        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplicationRecommendationOnhold))]
//        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
//        public async Task<IActionResult> CreateImmigrationSearchPermitApplicationRecommendationOnhold()
//        {
//            try
//            {
//                using (var channel1 = gRPCChannel.GetChannel("ImmigrationStatusApprovalServiceEndPoint"))
//                {
//                    var client1 = new ImmigrationSearchEntityService.ImmigrationSearchApprovalService.ImmigrationSearchApprovalServiceClient(channel1);
//                    Empty lempty = new Empty();
//                    entPermitApplicationRecommendationOnhold lentPermitApplicationRecommendationOnhold = new entPermitApplicationRecommendationOnhold();
//                    lentPermitApplicationRecommendationOnhold = await client1.CreateImmigrationSearchPermitApplicationRecommendationOnholdAsync(lempty, gRPCMetadata.metadata);
//                    return await Task.FromResult(this.GetResponse(lentPermitApplicationRecommendationOnhold));
//                }
//            }
//            catch (Exception ex)
//            {
//                return await Task.FromResult(this.GetErrorMessage(ex));
//            }
//        }

//        [HttpPost]
//        [Route("SaveImmigrationSearchApplicationHigherOfficerManualAssign")]
//        [SwaggerOperation(Tags = new[] { "ImmigrationStatusApproval" }, Summary = "SaveImmigrationSearchApplicationHigherOfficerManualAssign")]
//        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
//        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
//        public async Task<IActionResult> SaveImmigrationSearchApplicationHigherOfficerManualAssign(entPermitApplicationAssignedOfficerHistory lentPermitApplicationAssignedOfficerHistory)
//        {
//            try
//            {
//                using (var channel1 = gRPCChannel.GetChannel("ImmigrationStatusApprovalServiceEndPoint"))
//                {
//                    var client1 = new ImmigrationSearchEntityService.ImmigrationSearchApprovalService.ImmigrationSearchApprovalServiceClient(channel1);
//                    Empty lempty = new Empty();
//                    entPermitApplication lentPermitApplication = new entPermitApplication();
//                    lentPermitApplication = await client1.SaveImmigrationSearchApplicationHigherOfficerManualAssignAsync(lentPermitApplicationAssignedOfficerHistory, gRPCMetadata.metadata);
//                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
//                }
//            }
//            catch (Exception ex)
//            {
//                return await Task.FromResult(this.GetErrorMessage(ex));
//            }
//        }


//        [HttpPost]
//        [Route("SaveImmigrationSearchApplicationAssignedOfficerSelfAssign")]
//        [SwaggerOperation(Tags = new[] { "ImmigrationStatusApproval" }, Summary = "SaveImmigrationSearchApplicationAssignedOfficerSelfAssign")]
//        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
//        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
//        public async Task<IActionResult> SaveImmigrationSearchApplicationAssignedOfficerSelfAssign(entPermitApplicationAssignedOfficerHistory lentPermitApplicationAssignedOfficerHistory)
//        {
//            try
//            {
//                using (var channel1 = gRPCChannel.GetChannel("ImmigrationStatusApprovalServiceEndPoint"))
//                {
//                    var client1 = new ImmigrationSearchEntityService.ImmigrationSearchApprovalService.ImmigrationSearchApprovalServiceClient(channel1);
//                    Empty lempty = new Empty();
//                    entPermitApplication lentPermitApplication = new entPermitApplication();
//                    lentPermitApplication = await client1.SaveImmigrationSearchApplicationAssignedOfficerSelfAssignAsync(lentPermitApplicationAssignedOfficerHistory, gRPCMetadata.metadata);
//                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
//                }
//            }
//            catch (Exception ex)
//            {
//                return await Task.FromResult(this.GetErrorMessage(ex));
//            }
//        }

//        [HttpPost]
//        [Route("CheckWhetherLoggedinUserisHigherOfficerforImmigrationSearch")]
//        [SwaggerOperation(Tags = new[] { "ImmigrationStatusApproval" }, Summary = "CheckWhetherLoggedinUserisHigherOfficerforImmigrationSearch")]
//        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
//        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
//        public async Task<IActionResult> CheckWhetherLoggedinUserisHigherOfficerforImmigrationSearch(entLongData aentLongData)
//        {
//            try
//            {
//                using (var channel1 = gRPCChannel.GetChannel("ImmigrationStatusApprovalServiceEndPoint"))
//                {
//                    var client1 = new ImmigrationSearchEntityService.ImmigrationSearchApprovalService.ImmigrationSearchApprovalServiceClient(channel1);
//                    Empty lempty = new Empty();
//                    entPermitApplicationAssignedOfficerHistory lentPermitApplicationAssignedOfficerHistory = new entPermitApplicationAssignedOfficerHistory();
//                    lentPermitApplicationAssignedOfficerHistory = await client1.CheckWhetherLoggedinUserisHigherOfficerforImmigrationSearchAsync(aentLongData, gRPCMetadata.metadata);
//                    return await Task.FromResult(this.GetResponse(lentPermitApplicationAssignedOfficerHistory));
//                }
//            }
//            catch (Exception ex)
//            {
//                return await Task.FromResult(this.GetErrorMessage(ex));
//            }
//        }



//        [HttpPost]
//        [Route("SaveImmigrationSearchRecommendationCustomerResponseDocumentDetail")]
//        [SwaggerOperation(Tags = new[] { "ImmigrationStatusApproval" }, Summary = "SaveImmigrationSearchRecommendationCustomerResponseDocumentDetail")]
//        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplicationRecommendationCustomerResponseDocumentDetailList))]
//        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
//        public async Task<IActionResult> SaveImmigrationSearchRecommendationCustomerResponseDocumentDetail(entPermitApplicationRecommendationCustomerResponseDocumentDetail lentPermitApplicationRecommendationCustomerResponseDocumentDetail)
//        {
//            try
//            {
//                using (var channel1 = gRPCChannel.GetChannel("ImmigrationStatusApprovalServiceEndPoint"))
//                {
//                    var client1 = new ImmigrationSearchEntityService.ImmigrationSearchApprovalService.ImmigrationSearchApprovalServiceClient(channel1);
//                    Empty lempty = new Empty();
//                    entPermitApplicationRecommendationCustomerResponseDocumentDetailList lentPermitApplicationRecommendationCustomerResponseDocumentDetailList = new entPermitApplicationRecommendationCustomerResponseDocumentDetailList();
//                    lentPermitApplicationRecommendationCustomerResponseDocumentDetailList = await client1.SaveImmigrationSearchRecommendationCustomerResponseDocumentDetailAsync(lentPermitApplicationRecommendationCustomerResponseDocumentDetail, gRPCMetadata.metadata);
//                    return await Task.FromResult(this.GetResponse(lentPermitApplicationRecommendationCustomerResponseDocumentDetailList));
//                }
//            }
//            catch (Exception ex)
//            {
//                return await Task.FromResult(this.GetErrorMessage(ex));
//            }
//        }

//        [HttpPost]
//        [Route("OpenImmigrationSearchRecommendationCustomerResponseDocumentDetail")]
//        [SwaggerOperation(Tags = new[] { "ImmigrationStatusApproval" }, Summary = "OpenImmigrationSearchRecommendationCustomerResponseDocumentDetail")]
//        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplicationRecommendationCustomerResponseDocumentDetail))]
//        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
//        public async Task<IActionResult> OpenImmigrationSearchRecommendationCustomerResponseDocumentDetail(entLongData aentLongData)
//        {
//            try
//            {
//                using (var channel1 = gRPCChannel.GetChannel("ImmigrationStatusApprovalServiceEndPoint"))
//                {
//                    var client1 = new ImmigrationSearchEntityService.ImmigrationSearchApprovalService.ImmigrationSearchApprovalServiceClient(channel1);
//                    Empty lempty = new Empty();
//                    entPermitApplicationRecommendationCustomerResponseDocumentDetail lentPermitApplicationRecommendationCustomerResponseDocumentDetail = new entPermitApplicationRecommendationCustomerResponseDocumentDetail();
//                    lentPermitApplicationRecommendationCustomerResponseDocumentDetail = await client1.OpenImmigrationSearchRecommendationCustomerResponseDocumentDetailAsync(aentLongData, gRPCMetadata.metadata);
//                    return await Task.FromResult(this.GetResponse(lentPermitApplicationRecommendationCustomerResponseDocumentDetail));
//                }
//            }
//            catch (Exception ex)
//            {
//                return await Task.FromResult(this.GetErrorMessage(ex));
//            }
//        }
//    }
//}

