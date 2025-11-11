using ApplicationEntity;
using CommonEntity;
using Galaxy.APIUtility;
using Google.Protobuf.WellKnownTypes;
using ITGCommonServiceContract;
using Microsoft.AspNetCore.Mvc;
using PermitApplicationEntityService;
using Swashbuckle.AspNetCore.Annotations;


namespace InternalPortalAPI
{
    [ApiController]
    [Route("InternalPortal/PIUplift")]
    public class PIUpliftApprovalController : ControllerBase
    {
        private readonly IHttpContextAccessor _context;
        private readonly string Token;
        private gRPCMetadata gRPCMetadata;
        private PermitApplicationEntityService.PIUplifttInternalService.PIUplifttInternalServiceClient? _PIUplifttInternalServiceClient = null;
        public PIUpliftApprovalController(IHttpContextAccessor context)
        {
            Token = context.HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            this.gRPCMetadata = new gRPCMetadata(Token);
        }

        [HttpGet]
        [Route("GetPIUpliftInitialData")]
        [SwaggerOperation(Tags = new[] { "PIUplift" }, Summary = "GetPIUpliftInitialData")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDDLData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> GetPIUpliftInitialData()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("PIUpliftApprovalServiceEndPoint"))
                {
                    var client1 = new PermitApplicationEntityService.PIUplifttInternalService.PIUplifttInternalServiceClient(channel1);
                    Empty empty = new Empty();
                    entDDLData lentDDLData = new entDDLData();
                    lentDDLData = await client1.GetPIUpliftInitialDataAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentDDLData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        [HttpGet]
        [Route("CreatePIUpliftApplicationSearch")]
        [SwaggerOperation(Tags = new[] { "PIUplift" }, Summary = "CreatePIUpliftApplicationSearch")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPIUpliftApplicationSearch))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreatePIUpliftApplicationSearch()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("PIUpliftApprovalServiceEndPoint"))
                {
                    var client1 = new PermitApplicationEntityService.PIUplifttInternalService.PIUplifttInternalServiceClient(channel1);
                    Empty empty = new Empty();
                    entPIUpliftApplicationSearch lentPIUpliftApplicationSearch = new entPIUpliftApplicationSearch();
                    lentPIUpliftApplicationSearch = await client1.CreatePIUpliftApplicationSearchAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPIUpliftApplicationSearch));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }



        [HttpPost]
        [Route("SearchPIUpliftApplication")]
        [SwaggerOperation(Tags = new[] { "PIUplift" }, Summary = "SearchPIUpliftApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPIUpliftApplicationSearchResult))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SearchPIUpliftApplication(entPIUpliftApplicationSearch aentPIUpliftApplicationSearch)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("PIUpliftApprovalServiceEndPoint"))
                {
                    var client1 = new PermitApplicationEntityService.PIUplifttInternalService.PIUplifttInternalServiceClient(channel1);
                    Empty empty = new Empty();
                    entPIUpliftApplicationSearchResult lentPIUpliftApplicationSearchResult = new entPIUpliftApplicationSearchResult();
                    lentPIUpliftApplicationSearchResult = await client1.SearchPIUpliftApplicationAsync(aentPIUpliftApplicationSearch, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPIUpliftApplicationSearchResult));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("CreatePIUpliftNewPermitApplication")]
        [SwaggerOperation(Tags = new[] { "PIUplift" }, Summary = "CreatePIUpliftNewPermitApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreatePIUpliftNewPermitApplication(entCreateApplicationBasedonQuestionaries aentCreateApplicationBasedonQuestionaries)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("PIUpliftApprovalServiceEndPoint"))
                {
                    var client1 = new PermitApplicationEntityService.PIUplifttInternalService.PIUplifttInternalServiceClient(channel1);
                    Empty empty = new Empty();
                    entPermitApplication lentPermitApplication = new entPermitApplication();
                    lentPermitApplication = await client1.CreateNewPermitApplicationAsync(aentCreateApplicationBasedonQuestionaries, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("SavePIUpliftApplicationBasedOnStepNumber")]
        [SwaggerOperation(Tags = new[] { "PIUplift" }, Summary = "SavePIUpliftApplicationBasedOnStepNumber")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SavePIUpliftApplicationBasedOnStepNumber(entPermitApplication aentCreateApplicationBasedonQuestionaries)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("PIUpliftApprovalServiceEndPoint"))
                {
                    var client1 = new PermitApplicationEntityService.PIUplifttInternalService.PIUplifttInternalServiceClient(channel1);
                    Empty empty = new Empty();
                    entPermitApplication lentPermitApplication = new entPermitApplication();
                    lentPermitApplication = await client1.SavePermitApplicationBasedOnStepNumberAsync(aentCreateApplicationBasedonQuestionaries, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        [HttpPost]
        [Route("OpenPIUpliftApplication")]
        [SwaggerOperation(Tags = new[] { "PIUplift" }, Summary = "OpenPIUpliftApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenPIUpliftApplication(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("PIUpliftApprovalServiceEndPoint"))
                {
                    var client1 = new PermitApplicationEntityService.PIUplifttInternalService.PIUplifttInternalServiceClient(channel1);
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


       


        [HttpPost]
        [Route("PrintPIUpliftApplication")]
        [SwaggerOperation(Tags = new[] { "PIUplift" }, Summary = "PrintPIUpliftApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> PrintPIUpliftApplication(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("PIUpliftApprovalServiceEndPoint"))
                {
                    var client1 = new PermitApplicationEntityService.PIUplifttInternalService.PIUplifttInternalServiceClient(channel1);
                    Empty empty = new Empty();
                    entByteData lentByteData = new entByteData();
                    lentByteData = await client1.PrintPIUpliftApplicationAsync(aentLongData, gRPCMetadata.metadata);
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
        [Route("PrintPIUpliftRejectionLetter")]
        [SwaggerOperation(Tags = new[] { "PIUplift" }, Summary = "PrintPIUpliftRejectionLetter")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> PrintPIUpliftRejectionLetter(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("PIUpliftApprovalServiceEndPoint"))
                {
                    var client1 = new PermitApplicationEntityService.PIUplifttInternalService.PIUplifttInternalServiceClient(channel1);
                    Empty empty = new Empty();
                    entByteData lentByteData = new entByteData();
                    lentByteData = await client1.PrintPIUpliftRejectionLetterAsync(aentLongData, gRPCMetadata.metadata);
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
        [Route("PrintPIUpliftApprovalLetter")]
        [SwaggerOperation(Tags = new[] { "PIUplift" }, Summary = "PrintPIUpliftApprovalLetter")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> PrintPIUpliftApprovalLetter(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("PIUpliftApprovalServiceEndPoint"))
                {
                    var client1 = new PermitApplicationEntityService.PIUplifttInternalService.PIUplifttInternalServiceClient(channel1);
                    Empty empty = new Empty();
                    entByteData lentByteData = new entByteData();
                    lentByteData = await client1.PrintPIUpliftApprovalLetterAsync(aentLongData, gRPCMetadata.metadata);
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
        [Route("OpenPIUpliftApplicationDocumentsDetail")]
        [SwaggerOperation(Tags = new[] { "PIUplift" }, Summary = "OpenPIUpliftApplicationDocumentsDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPiUpliftApplicationDocumentDetail))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenPIUpliftApplicationDocumentsDetail(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("PIUpliftApprovalServiceEndPoint"))
                {
                    var client1 = new PermitApplicationEntityService.PIUplifttInternalService.PIUplifttInternalServiceClient(channel1);
                    Empty empty = new Empty();
                    entPiUpliftApplicationDocumentDetail lentPiUpliftApplicationDocumentDetail = new entPiUpliftApplicationDocumentDetail();
                    lentPiUpliftApplicationDocumentDetail = await client1.OpenPIUpliftApplicationDocumentsDetailAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPiUpliftApplicationDocumentDetail));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        [HttpPost]
        [Route("SavePIUpliftApplicationDocumentsDetail")]
        [SwaggerOperation(Tags = new[] { "PIUplift" }, Summary = "SavePIUpliftApplicationDocumentsDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPiUpliftApplicationDocumentDetailList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SavePIUpliftApplicationDocumentsDetail(entPiUpliftApplicationDocumentDetail aentPiUpliftApplicationDocumentDetail)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("PIUpliftApprovalServiceEndPoint"))
                {
                    var client1 = new PermitApplicationEntityService.PIUplifttInternalService.PIUplifttInternalServiceClient(channel1);
                    Empty empty = new Empty();
                    entPiUpliftApplicationDocumentDetailList lentPiUpliftApplicationDocumentDetailList = new entPiUpliftApplicationDocumentDetailList();
                    lentPiUpliftApplicationDocumentDetailList = await client1.SavePIUpliftApplicationDocumentsDetailAsync(aentPiUpliftApplicationDocumentDetail, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPiUpliftApplicationDocumentDetailList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("LoadPIUpliftApplicantDocuments")]
        [SwaggerOperation(Tags = new[] { "PIUplift" }, Summary = "LoadPIUpliftApplicantDocuments")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadPIUpliftApplicantDocuments(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("PIUpliftApprovalServiceEndPoint"))
                {
                    var client1 = new PermitApplicationEntityService.PIUplifttInternalService.PIUplifttInternalServiceClient(channel1);
                    Empty empty = new Empty();
                    entPermitApplication lentPermitApplication = new entPermitApplication();
                    lentPermitApplication = await client1.LoadPIUpliftApplicantDocumentsAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        [HttpPost]
        [Route("DownloadPIUpliftApplicationSearch")]
        [SwaggerOperation(Tags = new[] { "PIUplift" }, Summary = "DownloadPIUpliftApplicationSearch")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> DownloadPIUpliftApplicationSearch(entPIUpliftApplicationSearch aentPIUpliftApplicationSearch)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("PIUpliftApprovalServiceEndPoint"))
                {
                    var client1 = new PermitApplicationEntityService.PIUplifttInternalService.PIUplifttInternalServiceClient(channel1);
                    Empty empty = new Empty();
                    entByteData lentByteData = new entByteData();
                    lentByteData = await client1.DownloadPIUpliftApplicationSearchAsync(aentPIUpliftApplicationSearch, gRPCMetadata.metadata);
                    if ((lentByteData?.Msg?.ErrorMessage == null || lentByteData?.Msg?.ErrorMessage?.Count == 0) && lentByteData.ByteData.Length > 0)
                    {
                        HttpContext.Response.Headers.Add("Content-Disposition", "attachment; filename=" + lentByteData.FileName);
                        HttpContext.Response.Headers.Add("Access-Control-Expose-Headers", "Content-Disposition");
                        return await Task.FromResult(File(lentByteData.ByteData.ToArray(), lentByteData.ContentType));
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
        [Route("SavePIUpliftApplicationPrimaryApplicantDetail")]
        [SwaggerOperation(Tags = new[] { "PIUplift" }, Summary = "SavePIUpliftApplicationPrimaryApplicantDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPiUpliftApplicationPrimaryApplicantDetail))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SavePIUpliftApplicationPrimaryApplicantDetail(entPiUpliftApplicationPrimaryApplicantDetail aentPiUpliftApplicationPrimaryApplicantDetail)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("PIUpliftApprovalServiceEndPoint"))
                {
                    var client1 = new PermitApplicationEntityService.PIUplifttInternalService.PIUplifttInternalServiceClient(channel1);
                    Empty empty = new Empty();
                    entPiUpliftApplicationPrimaryApplicantDetail lentPiUpliftApplicationPrimaryApplicantDetail = new entPiUpliftApplicationPrimaryApplicantDetail();
                    lentPiUpliftApplicationPrimaryApplicantDetail = await client1.SavePIUpliftApplicationPrimaryApplicantDetailAsync(aentPiUpliftApplicationPrimaryApplicantDetail, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPiUpliftApplicationPrimaryApplicantDetail));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        [HttpPost]
        [Route("LoadPIUpliftApplicationRecommendationDetails")]
        [SwaggerOperation(Tags = new[] { "PIUplift" }, Summary = "LoadPIUpliftApplicationRecommendationDetails")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadPIUpliftApplicationRecommendationDetails(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("PIUpliftApprovalServiceEndPoint"))
                {
                    var client1 = new PermitApplicationEntityService.PIUplifttInternalService.PIUplifttInternalServiceClient(channel1);
                    Empty empty = new Empty();
                    entPermitApplication lentPermitApplication = new entPermitApplication();
                    lentPermitApplication = await client1.LoadPIUpliftApplicationRecommendationDetailsAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        [HttpPost]
        [Route("SavePIUpliftApplicationRecommendation")]
        [SwaggerOperation(Tags = new[] { "PIUplift" }, Summary = "SavePIUpliftApplicationRecommendation")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SavePIUpliftApplicationRecommendation(entPermitApplicationRecommendation aentPermitApplicationRecommendation)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("PIUpliftApprovalServiceEndPoint"))
                {
                    var client1 = new PermitApplicationEntityService.PIUplifttInternalService.PIUplifttInternalServiceClient(channel1);
                    Empty empty = new Empty();
                    entPermitApplication lentPermitApplication = new entPermitApplication();
                    lentPermitApplication = await client1.SavePIUpliftApplicationRecommendationAsync(aentPermitApplicationRecommendation, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("LoadPIUpliftNextActionAndOfficerByRecommendationValue")]
        [SwaggerOperation(Tags = new[] { "PIUplift" }, Summary = "LoadPIUpliftNextActionAndOfficerByRecommendationValue")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPassingParam))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadPIUpliftNextActionAndOfficerByRecommendationValue(entStringData aentStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("PIUpliftApprovalServiceEndPoint"))
                {
                    var client1 = new PermitApplicationEntityService.PIUplifttInternalService.PIUplifttInternalServiceClient(channel1);
                    Empty empty = new Empty();
                    entPassingParam lentPassingParam = new entPassingParam();
                    lentPassingParam = await client1.LoadPIUpliftNextActionAndOfficerByRecommendationValueAsync(aentStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPassingParam));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        [HttpGet]
        [Route("CreatePIUpliftPermitApplicationRecommendationOnhold")]
        [SwaggerOperation(Tags = new[] { "PIUplift" }, Summary = "CreatePIUpliftPermitApplicationRecommendationOnhold")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplicationRecommendationOnhold))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreatePIUpliftPermitApplicationRecommendationOnhold()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("PIUpliftApprovalServiceEndPoint"))
                {
                    var client1 = new PermitApplicationEntityService.PIUplifttInternalService.PIUplifttInternalServiceClient(channel1);
                    Empty lempty = new Empty();
                    entPermitApplicationRecommendationOnhold lentPermitApplicationRecommendationOnhold = new entPermitApplicationRecommendationOnhold();
                    lentPermitApplicationRecommendationOnhold = await client1.CreatePIUpliftPermitApplicationRecommendationOnholdAsync(lempty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplicationRecommendationOnhold));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("SavePIUpliftApplicationHigherOfficerManualAssign")]
        [SwaggerOperation(Tags = new[] { "PIUplift" }, Summary = "SavePIUpliftApplicationHigherOfficerManualAssign")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SavePIUpliftApplicationHigherOfficerManualAssign(entPermitApplicationAssignedOfficerHistory lentPermitApplicationAssignedOfficerHistory)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("PIUpliftApprovalServiceEndPoint"))
                {
                    var client1 = new PermitApplicationEntityService.PIUplifttInternalService.PIUplifttInternalServiceClient(channel1);
                    Empty lempty = new Empty();
                    entPermitApplication lentPermitApplication = new entPermitApplication();
                    lentPermitApplication = await client1.SavePIUpliftApplicationHigherOfficerManualAssignAsync(lentPermitApplicationAssignedOfficerHistory, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        [HttpPost]
        [Route("SavePIUpliftApplicationAssignedOfficerSelfAssign")]
        [SwaggerOperation(Tags = new[] { "PIUplift" }, Summary = "SavePIUpliftApplicationAssignedOfficerSelfAssign")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SavePIUpliftApplicationAssignedOfficerSelfAssign(entPermitApplicationAssignedOfficerHistory lentPermitApplicationAssignedOfficerHistory)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("PIUpliftApprovalServiceEndPoint"))
                {
                    var client1 = new PermitApplicationEntityService.PIUplifttInternalService.PIUplifttInternalServiceClient(channel1);
                    Empty lempty = new Empty();
                    entPermitApplication lentPermitApplication = new entPermitApplication();
                    lentPermitApplication = await client1.SavePIUpliftApplicationAssignedOfficerSelfAssignAsync(lentPermitApplicationAssignedOfficerHistory, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("CheckWhetherLoggedinUserisHigherOfficerforPIUplift")]
        [SwaggerOperation(Tags = new[] { "PIUplift" }, Summary = "CheckWhetherLoggedinUserisHigherOfficerforPIUplift")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CheckWhetherLoggedinUserisHigherOfficerforPIUplift(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("PIUpliftApprovalServiceEndPoint"))
                {
                    var client1 = new PermitApplicationEntityService.PIUplifttInternalService.PIUplifttInternalServiceClient(channel1);
                    Empty lempty = new Empty();
                    entPermitApplicationAssignedOfficerHistory lentPermitApplicationAssignedOfficerHistory = new entPermitApplicationAssignedOfficerHistory();
                    lentPermitApplicationAssignedOfficerHistory = await client1.CheckWhetherLoggedinUserisHigherOfficerforPIUpliftAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplicationAssignedOfficerHistory));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }



        [HttpPost]
        [Route("SavePIUpliftRecommendationCustomerResponseDocumentDetail")]
        [SwaggerOperation(Tags = new[] { "PIUplift" }, Summary = "SavePIUpliftRecommendationCustomerResponseDocumentDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplicationRecommendationCustomerResponseDocumentDetailList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SavePIUpliftRecommendationCustomerResponseDocumentDetail(entPermitApplicationRecommendationCustomerResponseDocumentDetail lentPermitApplicationRecommendationCustomerResponseDocumentDetail)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("PIUpliftApprovalServiceEndPoint"))
                {
                    var client1 = new PermitApplicationEntityService.PIUplifttInternalService.PIUplifttInternalServiceClient(channel1);
                    Empty lempty = new Empty();
                    entPermitApplicationRecommendationCustomerResponseDocumentDetailList lentPermitApplicationRecommendationCustomerResponseDocumentDetailList = new entPermitApplicationRecommendationCustomerResponseDocumentDetailList();
                    lentPermitApplicationRecommendationCustomerResponseDocumentDetailList = await client1.SavePIUpliftRecommendationCustomerResponseDocumentDetailAsync(lentPermitApplicationRecommendationCustomerResponseDocumentDetail, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplicationRecommendationCustomerResponseDocumentDetailList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("OpenPIUpliftRecommendationCustomerResponseDocumentDetail")]
        [SwaggerOperation(Tags = new[] { "PIUplift" }, Summary = "OpenPIUpliftRecommendationCustomerResponseDocumentDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplicationRecommendationCustomerResponseDocumentDetail))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenPIUpliftRecommendationCustomerResponseDocumentDetail(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("PIUpliftApprovalServiceEndPoint"))
                {
                    var client1 = new PermitApplicationEntityService.PIUplifttInternalService.PIUplifttInternalServiceClient(channel1);
                    Empty lempty = new Empty();
                    entPermitApplicationRecommendationCustomerResponseDocumentDetail lentPermitApplicationRecommendationCustomerResponseDocumentDetail = new entPermitApplicationRecommendationCustomerResponseDocumentDetail();
                    lentPermitApplicationRecommendationCustomerResponseDocumentDetail = await client1.OpenPIUpliftRecommendationCustomerResponseDocumentDetailAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplicationRecommendationCustomerResponseDocumentDetail));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }
    }
}
