using ApplicationEntity;
using CitizenshipApplicationEntityService;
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
    [Route("InternalPortal/CitizenshipApproval")]
    public class CitizenshipApprovalController : ControllerBase
    {
        private readonly IHttpContextAccessor _context;
        private readonly string Token;
        private gRPCMetadata gRPCMetadata;
        private CitizenshipApprovalService.CitizenshipApprovalServiceClient? _CitizenshipApprovalServiceClient = null;
        public CitizenshipApprovalController(IHttpContextAccessor context)
        {
            Token = context.HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            this.gRPCMetadata = new gRPCMetadata(Token);
        }



        [HttpGet]
        [Route("GetCitizenshipApplicationInitialData")]
        [SwaggerOperation(Tags = new[] { "Citizenship" }, Summary = "GetCitizenshipApplicationInitialData")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDDLData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> GetCitizenshipApplicationInitialData()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("CitizenshipApprovalEndPoint"))
                {
                    var client1 = new CitizenshipApprovalService.CitizenshipApprovalServiceClient(channel1);
                    Empty empty = new Empty();
                    entDDLData lentDDLData = new entDDLData();
                    lentDDLData = await client1.GetCitizenshipApplicationInitialDataAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentDDLData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpGet]
        [Route("CreateNewCitizenshipApplicationSearch")]
        [SwaggerOperation(Tags = new[] { "Citizenship" }, Summary = "CreateNewCitizenshipApplicationSearch")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entCitizenshipApplicationSearch))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewCitizenshipApplicationSearch()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("CitizenshipApprovalEndPoint"))
                {
                    var client1 = new CitizenshipApprovalService.CitizenshipApprovalServiceClient(channel1);
                    Empty lempty = new Empty();
                    entCitizenshipApplicationSearch lentCitizenshipApplicationSearch = await client1.CreateNewCitizenshipApplicationSearchAsync(lempty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentCitizenshipApplicationSearch));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("SearchCitizenshipApplication")]
        [SwaggerOperation(Tags = new[] { "Citizenship" }, Summary = "SearchCitizenshipApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entCitizenshipApplicationSearch))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SearchCitizenshipApplication(entCitizenshipApplicationSearch aentCitizenshipApplicationSearch)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("CitizenshipApprovalEndPoint"))
                {
                    var client1 = new CitizenshipApprovalService.CitizenshipApprovalServiceClient(channel1);
                    Empty lempty = new Empty();
                    entCitizenshipApplicationSearchResult lentCitizenshipApplicationSearchResult = await client1.SearchCitizenshipApplicationAsync(aentCitizenshipApplicationSearch, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentCitizenshipApplicationSearchResult));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("SaveCitizenshipApplicationBasedOnStepNumber")]
        [SwaggerOperation(Tags = new[] { "Citizenship" }, Summary = "SaveCitizenshipApplicationBasedOnStepNumber")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveCitizenshipApplicationBasedOnStepNumber(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("CitizenshipApprovalEndPoint"))
                {
                    var client1 = new CitizenshipApprovalService.CitizenshipApprovalServiceClient(channel1);
                    Empty lempty = new Empty();
                    entPermitApplication lentPermitApplication = await client1.SavePermitApplicationBasedOnStepNumberAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        [HttpPost]
        [Route("OpenCitizenshipApplication")]
        [SwaggerOperation(Tags = new[] { "Citizenship" }, Summary = "OpenCitizenshipApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenCitizenshipApplication(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("CitizenshipApprovalEndPoint"))
                {
                    var client1 = new CitizenshipApprovalService.CitizenshipApprovalServiceClient(channel1);
                    Empty lempty = new Empty();
                    entPermitApplication lentPermitApplication = await client1.OpenPermitApplicationAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("SaveCitizenshipApplicationPrimaryApplicantDetail")]
        [SwaggerOperation(Tags = new[] { "Citizenship" }, Summary = "SaveCitizenshipApplicationPrimaryApplicantDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entCitizenshipApplicationPrimaryApplicantDetail))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveCitizenshipApplicationPrimaryApplicantDetail(entCitizenshipApplicationPrimaryApplicantDetail aentCitizenshipApplicationPrimaryApplicantDetail)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("CitizenshipApprovalEndPoint"))
                {
                    var client1 = new CitizenshipApprovalService.CitizenshipApprovalServiceClient(channel1);
                    Empty lempty = new Empty();
                    entCitizenshipApplicationPrimaryApplicantDetail lentCitizenshipApplicationPrimaryApplicantDetail = await client1.SaveCitizenshipApplicationPrimaryApplicantDetailAsync(aentCitizenshipApplicationPrimaryApplicantDetail, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentCitizenshipApplicationPrimaryApplicantDetail));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("OpenCitizenshipApplicationDocumentsDetail")]
        [SwaggerOperation(Tags = new[] { "Citizenship" }, Summary = "OpenCitizenshipApplicationDocumentsDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entCitizenshipApplicationDocumentDetail))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenCitizenshipApplicationDocumentsDetail(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("CitizenshipApprovalEndPoint"))
                {
                    var client1 = new CitizenshipApprovalService.CitizenshipApprovalServiceClient(channel1);
                    Empty lempty = new Empty();
                    entCitizenshipApplicationDocumentDetail lentCitizenshipApplicationDocumentDetail = await client1.OpenCitizenshipApplicationDocumentsDetailAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentCitizenshipApplicationDocumentDetail));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("OpenCitizensshipApplicationDocumentsDetail")]
        [SwaggerOperation(Tags = new[] { "Citizenship" }, Summary = "OpenCitizensshipApplicationDocumentsDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entCitizenshipApplicationDocumentDetail))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenCitizensshipApplicationDocumentsDetail(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("CitizenshipApprovalEndPoint"))
                {
                    var client1 = new CitizenshipApprovalService.CitizenshipApprovalServiceClient(channel1);
                    Empty lempty = new Empty();
                    entCitizenshipApplicationDocumentDetail lentCitizenshipApplicationDocumentDetail = await client1.OpenCitizenshipApplicationDocumentsDetailAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentCitizenshipApplicationDocumentDetail));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("SaveCitizenshipApplicationDocumentsDetail")]
        [SwaggerOperation(Tags = new[] { "Citizenship" }, Summary = "SaveCitizenshipApplicationDocumentsDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entCitizenshipApplicationDocumentDetailList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveCitizenshipApplicationDocumentsDetail(entCitizenshipApplicationDocumentDetail aentCitizenshipApplicationDocumentDetail)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("CitizenshipApprovalEndPoint"))
                {
                    var client1 = new CitizenshipApprovalService.CitizenshipApprovalServiceClient(channel1);
                    Empty lempty = new Empty();
                    entCitizenshipApplicationDocumentDetailList lentCitizenshipApplicationDocumentDetailList = await client1.SaveCitizenshipApplicationDocumentsDetailAsync(aentCitizenshipApplicationDocumentDetail, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentCitizenshipApplicationDocumentDetailList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }
        [HttpPost]
        [Route("LoadCitizenshipApplicantDocuments")]
        [SwaggerOperation(Tags = new[] { "Citizenship" }, Summary = "LoadCitizenshipApplicantDocuments")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadCitizenshipApplicantDocuments(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("CitizenshipApprovalEndPoint"))
                {
                    var client1 = new CitizenshipApprovalService.CitizenshipApprovalServiceClient(channel1);
                    Empty lempty = new Empty();
                    entPermitApplication lentPermitApplication = await client1.LoadCitizenshipApplicantDocumentsAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("DownloadCitizenshipApplicationSearch")]
        [SwaggerOperation(Tags = new[] { "Citizenship" }, Summary = "DownloadCitizenshipApplicationSearch")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> DownloadCitizenshipApplicationSearch(entCitizenshipApplicationSearch aentCitizenshipApplicationSearch)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("CitizenshipApprovalEndPoint"))
                {
                    var client1 = new CitizenshipApprovalService.CitizenshipApprovalServiceClient(channel1);
                    Empty lempty = new Empty();
                    entByteData lentByteData = await client1.DownloadCitizenshipApplicationSearchAsync(aentCitizenshipApplicationSearch, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentByteData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }

        }

        [HttpPost]
        [Route("LoadCitizenshipApplicationRecommendationDetails")]
        [SwaggerOperation(Tags = new[] { "Citizenship" }, Summary = "LoadCitizenshipApplicationRecommendationDetails")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadCitizenshipApplicationRecommendationDetails(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("CitizenshipApprovalEndPoint"))
                {
                    var client1 = new CitizenshipApprovalService.CitizenshipApprovalServiceClient(channel1);
                    Empty lempty = new Empty();
                    entPermitApplication lentPermitApplication = await client1.LoadCitizenshipApplicationRecommendationDetailsAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("SaveCitizenshipApplicationRecommendation")]
        [SwaggerOperation(Tags = new[] { "Citizenship" }, Summary = "SaveCitizenshipApplicationRecommendation")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveCitizenshipApplicationRecommendation(entPermitApplicationRecommendation aentPermitApplicationRecommendation)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("CitizenshipApprovalEndPoint"))
                {
                    var client1 = new CitizenshipApprovalService.CitizenshipApprovalServiceClient(channel1);
                    Empty lempty = new Empty();
                    entPermitApplication lentPermitApplication = await client1.SaveCitizenshipApplicationRecommendationAsync(aentPermitApplicationRecommendation, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("LoadCitizenshipNextActionAndOfficerByRecommendationValue")]
        [SwaggerOperation(Tags = new[] { "Citizenship" }, Summary = "LoadCitizenshipNextActionAndOfficerByRecommendationValue")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPassingParam))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadCitizenshipNextActionAndOfficerByRecommendationValue(entStringData aentStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("CitizenshipApprovalEndPoint"))
                {
                    var client1 = new CitizenshipApprovalService.CitizenshipApprovalServiceClient(channel1);
                    Empty lempty = new Empty();
                    entPassingParam lentPassingParam = await client1.LoadNextActionAndOfficerByRecommendationValueAsync(aentStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPassingParam));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpGet]
        [Route("CreateNewCitizenshipApplicationRecommendationOnhold")]
        [SwaggerOperation(Tags = new[] { "Citizenship" }, Summary = "CreateNewCitizenshipApplicationRecommendationOnhold")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplicationRecommendationOnhold))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewCitizenshipApplicationRecommendationOnhold()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("CitizenshipApprovalEndPoint"))
                {
                    var client1 = new CitizenshipApprovalService.CitizenshipApprovalServiceClient(channel1);
                    Empty lempty = new Empty();
                    entPermitApplicationRecommendationOnhold lentPermitApplicationRecommendationOnhold = await client1.CreateNewCitizenshipApplicationRecommendationOnholdAsync(lempty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplicationRecommendationOnhold));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("CheckWhetherLoggedinUserisHigherOfficerforCitizenship")]
        [SwaggerOperation(Tags = new[] { "Citizenship" }, Summary = "CheckWhetherLoggedinUserisHigherOfficerforCitizenship")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplicationAssignedOfficerHistory))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CheckWhetherLoggedinUserisHigherOfficerforCitizenship(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("CitizenshipApprovalEndPoint"))
                {
                    var client1 = new CitizenshipApprovalService.CitizenshipApprovalServiceClient(channel1);
                    Empty lempty = new Empty();
                    entPermitApplicationAssignedOfficerHistory lentPermitApplicationAssignedOfficerHistory = await client1.CheckWhetherLoggedinUserisHigherOfficerforCitizenshipAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplicationAssignedOfficerHistory));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("SaveCitizenshipApplicationHigherOfficerManualAssign")]
        [SwaggerOperation(Tags = new[] { "Citizenship" }, Summary = "SaveCitizenshipApplicationHigherOfficerManualAssign")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SavePermitApplicationHigherOfficerManualAssign(entPermitApplicationAssignedOfficerHistory aentPermitApplicationAssignedOfficerHistory)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("CitizenshipApprovalEndPoint"))
                {
                    var client1 = new CitizenshipApprovalService.CitizenshipApprovalServiceClient(channel1);
                    Empty lempty = new Empty();
                    entPermitApplication lentPermitApplication = await client1.SavePermitApplicationHigherOfficerManualAssignAsync(aentPermitApplicationAssignedOfficerHistory, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("SaveCitizenshipApplicationAssignedOfficerSelfAssign")]
        [SwaggerOperation(Tags = new[] { "Citizenship" }, Summary = "SaveCitizenshipApplicationAssignedOfficerSelfAssign")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveCitizenshipApplicationAssignedOfficerSelfAssign(entPermitApplicationAssignedOfficerHistory aentPermitApplicationAssignedOfficerHistory)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("CitizenshipApprovalEndPoint"))
                {
                    var client1 = new CitizenshipApprovalService.CitizenshipApprovalServiceClient(channel1);
                    Empty lempty = new Empty();
                    entPermitApplication lentPermitApplication = await client1.SavePermitApplicationAssignedOfficerSelfAssignAsync(aentPermitApplicationAssignedOfficerHistory, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("SaveCitizenshipRecommendationCustomerResponseDocumentDetail")]
        [SwaggerOperation(Tags = new[] { "Citizenship" }, Summary = "SaveCitizenshipRecommendationCustomerResponseDocumentDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplicationRecommendationCustomerResponseDocumentDetailList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveCitizenshipRecommendationCustomerResponseDocumentDetail(entPermitApplicationRecommendationCustomerResponseDocumentDetail aentPermitApplicationRecommendationCustomerResponseDocumentDetail)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("CitizenshipApprovalEndPoint"))
                {
                    var client1 = new CitizenshipApprovalService.CitizenshipApprovalServiceClient(channel1);
                    Empty lempty = new Empty();
                    entPermitApplicationRecommendationCustomerResponseDocumentDetailList lentPermitApplicationRecommendationCustomerResponseDocumentDetailList = await client1.SaveCitizenshipRecommendationCustomerResponseDocumentDetailAsync(aentPermitApplicationRecommendationCustomerResponseDocumentDetail, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplicationRecommendationCustomerResponseDocumentDetailList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        [HttpPost]
        [Route("OpenCitizenshipRecommendationCustomerResponseDocumentDetail")]
        [SwaggerOperation(Tags = new[] { "Citizenship" }, Summary = "OpenCitizenshipRecommendationCustomerResponseDocumentDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplicationRecommendationCustomerResponseDocumentDetail))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenCitizenshipRecommendationCustomerResponseDocumentDetail(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("CitizenshipApprovalEndPoint"))
                {
                    var client1 = new CitizenshipApprovalService.CitizenshipApprovalServiceClient(channel1);
                    Empty lempty = new Empty();
                    entPermitApplicationRecommendationCustomerResponseDocumentDetail lentPermitApplicationRecommendationCustomerResponseDocumentDetail = await client1.OpenCitizenshipRecommendationCustomerResponseDocumentDetailAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplicationRecommendationCustomerResponseDocumentDetail));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("PrintCitizenshipRejectionLetter")]
        [SwaggerOperation(Tags = new[] { "Citizenship" }, Summary = "PrintCitizenshipRejectionLetter")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> PrintCitizenshipRejectionLetter(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("CitizenshipApprovalEndPoint"))
                {
                    var client1 = new CitizenshipApprovalService.CitizenshipApprovalServiceClient(channel1);
                    Empty empty = new Empty();
                    entByteData lentByteData = await client1.PrintcitizenshipRejectionLetterAsync(aentLongData, this.gRPCMetadata.metadata);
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
        [Route("LoadInterviewSlotTimeBasedOnDate")]
        [SwaggerOperation(Tags = new[] { "Citizenship" }, Summary = "LoadInterviewSlotTimeBasedOnDate")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDDLData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadInterviewSlotTimeBasedOnDate(entStringData aentStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("CitizenshipApprovalEndPoint"))
                {
                    var client1 = new CitizenshipApprovalService.CitizenshipApprovalServiceClient(channel1);
                    Empty lempty = new Empty();
                    entDDLData lentDDLData = await client1.LoadInterviewSlotTimeBasedOnDateAsync(aentStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentDDLData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("UploadCitizenshipCertificate")]
        [SwaggerOperation(Tags = new[] { "Citizenship" }, Summary = "UploadCitizenshipCertificate")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> UploadCitizenshipCertificate(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("CitizenshipApprovalEndPoint"))
                {
                    var client1 = new CitizenshipApprovalService.CitizenshipApprovalServiceClient(channel1);
                    Empty lempty = new Empty();
                    entPermitApplication lentPermitApplication = await client1.UploadCitizenshipCertificateAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
                }

            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("DeleteCitizenshipCertificate")]
        [SwaggerOperation(Tags = new[] { "Citizenship" }, Summary = "DeleteCitizenshipCertificate")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> DeleteCitizenshipCertificate(entCitizenshipCertificateDelete aentCitizenshipCertificateDelete)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("CitizenshipApprovalEndPoint"))
                {
                    var client1 = new CitizenshipApprovalService.CitizenshipApprovalServiceClient(channel1);
                    Empty lempty = new Empty();
                    entPermitApplication lentPermitApplication = await client1.DeleteCitizenshipCertificateAsync(aentCitizenshipCertificateDelete, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));

                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


    }
}
