using ApplicationEntity;
using Galaxy.APIUtility;
using Google.Protobuf.WellKnownTypes;
using ITGCommonServiceContract;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using VisitorsVisaApprovalEntityService;
using static VisitorsVisaApprovalEntityService.VisitorsVisaApprovalService;

namespace InternalPortalAPI
{
    [ApiController]
    [Route("InternalPortal/VisitorsVisaApplication")]
    public class VisitorsVisaApprovalController : ControllerBase
    {
        private readonly IHttpContextAccessor _context;
        private readonly string Token;
        private gRPCMetadata gRPCMetadata;
        private VisitorsVisaApprovalService.VisitorsVisaApprovalServiceClient? _VisitorsVisaApprovalServiceClient = null;


        public VisitorsVisaApprovalController(IHttpContextAccessor context)
        {
            Token = context.HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            this.gRPCMetadata = new gRPCMetadata(Token);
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
                    var client = new VisitorsVisaApprovalEntityService.VisitorsVisaApprovalService.VisitorsVisaApprovalServiceClient(channel1);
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
                    var client = new VisitorsVisaApprovalEntityService.VisitorsVisaApprovalService.VisitorsVisaApprovalServiceClient(channel1);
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
                    var client1 = new VisitorsVisaApprovalEntityService.VisitorsVisaApprovalService.VisitorsVisaApprovalServiceClient(channel1);
                    Empty lempty = new Empty();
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
        [Route("LoadVisitorsVisaApplicationRecommendationDetails")]
        [SwaggerOperation(Tags = new[] { "VisitorsVisa" }, Summary = "LoadVisitorsVisaApplicationRecommendationDetails")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadVisitorsVisaApplicationRecommendationDetails(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("VisitorsVisaServiceEndPoint"))
                {
                    var client1 = new VisitorsVisaApprovalEntityService.VisitorsVisaApprovalService.VisitorsVisaApprovalServiceClient(channel1);
                    Empty lempty = new Empty();
                    entPermitApplication lentPermitApplication = await client1.LoadVisitorsVisaApplicationRecommendationDetailsAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("SaveVisitorsVisaApplicationRecommendation")]
        [SwaggerOperation(Tags = new[] { "VisitorsVisa" }, Summary = "SaveVisitorsVisaApplicationRecommendation")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveVisitorsVisaApplicationRecommendation(entPermitApplicationRecommendation aentPermitApplicationRecommendation)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("VisitorsVisaServiceEndPoint"))
                {
                    var client1 = new VisitorsVisaApprovalEntityService.VisitorsVisaApprovalService.VisitorsVisaApprovalServiceClient(channel1);
                    Empty lempty = new Empty();
                    entPermitApplication lentPermitApplication = await client1.SaveVisitorsVisaApplicationRecommendationAsync(aentPermitApplicationRecommendation, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpGet]
        [Route("CreateNewVisitorsPermitApplicationRecommendationOnhold")]
        [SwaggerOperation(Tags = new[] { "VisitorsVisa" }, Summary = "CreateNewVisitorsPermitApplicationRecommendationOnhold")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplicationRecommendationOnhold))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewVisitorsPermitApplicationRecommendationOnhold()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("VisitorsVisaServiceEndPoint"))
                {
                    var client1 = new VisitorsVisaApprovalEntityService.VisitorsVisaApprovalService.VisitorsVisaApprovalServiceClient(channel1);
                    Empty lempty = new Empty();
                    entPermitApplicationRecommendationOnhold lentPermitApplicationRecommendationOnhold = await client1.CreateNewVisitorsPermitApplicationRecommendationOnholdAsync(lempty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplicationRecommendationOnhold));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("CheckWhetherLoggedinUserisHigherOfficerforVisitorsVisa")]
        [SwaggerOperation(Tags = new[] { "VisitorsVisa" }, Summary = "CheckWhetherLoggedinUserisHigherOfficerforVisitorsVisa")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplicationRecommendationOnhold))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CheckWhetherLoggedinUserisHigherOfficerforVisitorsVisa(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("VisitorsVisaServiceEndPoint"))
                {
                    var client1 = new VisitorsVisaApprovalEntityService.VisitorsVisaApprovalService.VisitorsVisaApprovalServiceClient(channel1);
                    Empty lempty = new Empty();
                    entPermitApplicationAssignedOfficerHistory lentPermitApplicationAssignedOfficerHistory = await client1.CheckWhetherLoggedinUserisHigherOfficerforVisitorsVisaAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplicationAssignedOfficerHistory));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("SaveVisitorsApplicationHigherOfficerManualAssign")]
        [SwaggerOperation(Tags = new[] { "VisitorsVisa" }, Summary = "SaveVisitorsApplicationHigherOfficerManualAssign")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveVisitorsApplicationHigherOfficerManualAssign(entPermitApplicationAssignedOfficerHistory aentPermitApplicationAssignedOfficerHistory)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("VisitorsVisaServiceEndPoint"))
                {
                    var client1 = new VisitorsVisaApprovalEntityService.VisitorsVisaApprovalService.VisitorsVisaApprovalServiceClient(channel1);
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
        [Route("SaveVisitorsVisaPermitApplicationAssignedOfficerSelfAssign")]
        [SwaggerOperation(Tags = new[] { "VisitorsVisa" }, Summary = "SaveVisitorsVisaPermitApplicationAssignedOfficerSelfAssign")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveVisitorsVisaPermitApplicationAssignedOfficerSelfAssign(entPermitApplicationAssignedOfficerHistory aentPermitApplicationAssignedOfficerHistory)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("VisitorsVisaServiceEndPoint"))
                {
                    var client1 = new VisitorsVisaApprovalEntityService.VisitorsVisaApprovalService.VisitorsVisaApprovalServiceClient(channel1);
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


        #region OpenVisitorsVisaApplicationDocumentsDetail

        [HttpPost]
        [Route("OpenVisitorsVisaApplicationDocumentsDetail")]
        [SwaggerOperation(Tags = new[] { "VisitorsVisa" }, Summary = "OpenVisitorsVisaApplicationDocumentsDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entVisitorsVisaApplicationDocumentDetail))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenVisitorsVisaApplicationDocumentsDetail(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("VisitorsVisaServiceEndPoint"))
                {
                    var client1 = new VisitorsVisaApprovalEntityService.VisitorsVisaApprovalService.VisitorsVisaApprovalServiceClient(channel1);
                    entVisitorsVisaApplicationDocumentDetail lentVisitorsVisaApplicationDocumentDetail = await client1.OpenVisitorsVisaApplicationDocumentsDetailAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentVisitorsVisaApplicationDocumentDetail));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region SaveVisitorsVisaApplicationDocumentsDetail

        [HttpPost]
        [Route("SaveVisitorsVisaApplicationDocumentsDetail")]
        [SwaggerOperation(Tags = new[] { "VisitorsVisa" }, Summary = "SaveVisitorsVisaApplicationDocumentsDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entVisitorsVisaApplicationDocumentDetailList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveVisitorsVisaApplicationDocumentsDetail(entVisitorsVisaApplicationDocumentDetail aentVisitorsVisaApplicationDocumentDetail)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("VisitorsVisaServiceEndPoint"))
                {
                    var client1 = new VisitorsVisaApprovalEntityService.VisitorsVisaApprovalService.VisitorsVisaApprovalServiceClient(channel1);
                    entVisitorsVisaApplicationDocumentDetailList lentVisitorsVisaApplicationDocumentDetailList = await client1.SaveVisitorsVisaApplicationDocumentsDetailAsync(aentVisitorsVisaApplicationDocumentDetail, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentVisitorsVisaApplicationDocumentDetailList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        [HttpGet]
        [Route("GetVisitorVisaApplicationInitialData")]
        [SwaggerOperation(Tags = new[] { "VisitorsVisa" }, Summary = "GetVisitorVisaApplicationInitialData")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDDLData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> GetVisitorVisaApplicationInitialData()
        {
            try
            {
                using var channel = gRPCChannel.GetChannel("VisitorsVisaServiceEndPoint");
                Empty empty = new Empty();
                var client = new VisitorsVisaApprovalEntityService.VisitorsVisaApprovalService.VisitorsVisaApprovalServiceClient(channel);
                entDDLData response = await client.GetVisitorVisaApplicationInitialDataAsync(empty, gRPCMetadata.metadata);
                return await Task.FromResult(this.GetResponse(response));
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }

        #region LoadNextActionAndOfficerByRecommendationValue

        [HttpPost]
        [Route("LoadVisitorsNextActionAndOfficerByRecommendationValue")]
        [SwaggerOperation(Tags = new[] { "VisitorsVisa" }, Summary = "LoadVisitorsNextActionAndOfficerByRecommendationValue")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPassingParam))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadVisitorsNextActionAndOfficerByRecommendationValue(entStringData aentStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("VisitorsVisaServiceEndPoint"))
                {
                    var client1 = new VisitorsVisaApprovalEntityService.VisitorsVisaApprovalService.VisitorsVisaApprovalServiceClient(channel1);
                    entPassingParam lentPassingParam = await client1.LoadNextActionAndOfficerByRecommendationValueAsync(aentStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPassingParam));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region Print Permit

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
                    var client1 = new VisitorsVisaApprovalEntityService.VisitorsVisaApprovalService.VisitorsVisaApprovalServiceClient(channel1);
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
                    var client1 = new VisitorsVisaApprovalEntityService.VisitorsVisaApprovalService.VisitorsVisaApprovalServiceClient(channel1);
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


        #endregion

        #region DownloadVisitorsVisaApplicationSearch 


        [HttpPost]
        [Route("DownloadVisitorsVisaApplicationSearch")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        [SwaggerOperation(Tags = new[] { "VisitorsVisa" }, Summary = "DownloadVisitorsVisaApplicationSearch")]

        public async Task<IActionResult> DownloadVisitorsVisaApplicationSearch(entVisitorsVisaApplicationSearch arequest)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("VisitorsVisaServiceEndPoint"))
                {
                    _VisitorsVisaApprovalServiceClient = new VisitorsVisaApprovalEntityService.VisitorsVisaApprovalService.VisitorsVisaApprovalServiceClient(channel1);
                    entByteData lentByteData = await _VisitorsVisaApprovalServiceClient.DownloadVisitorsVisaApplicationSearchAsync(arequest, gRPCMetadata.metadata);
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



        #endregion

        #region SaveVisitorsVisaApplicationPrimaryApplicantDependentsDetail

        [HttpPost]
        [Route("OpenVisitorsVisaApplicationPrimaryApplicantDependentsDetail")]
        [SwaggerOperation(Tags = new string[] { "VisitorsVisa" }, Summary = "OpenVisitorsVisaApplicationPrimaryApplicantDependentsDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entVisitorsVisaApplicationPrimaryApplicantDependentsDetail))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenVisitorsVisaApplicationPrimaryApplicantDependentsDetail(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("VisitorsVisaServiceEndPoint"))
                {
                    Empty empty = new Empty();
                    var client = new VisitorsVisaApprovalEntityService.VisitorsVisaApprovalService.VisitorsVisaApprovalServiceClient(channel1);
                    entVisitorsVisaApplicationPrimaryApplicantDependentsDetail response = await client.OpenVisitorsVisaApplicationPrimaryApplicantDependentsDetailAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(response));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }


        [HttpPost]
        [Route("SaveVisitorsVisaApplicationPrimaryApplicantDependentsDetail")]
        [SwaggerOperation(Tags = new string[] { "VisitorsVisa" }, Summary = "SaveVisitorsVisaApplicationPrimaryApplicantDependentsDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveVisitorsVisaApplicationPrimaryApplicantDependentsDetail(entVisitorsVisaApplicationPrimaryApplicantDependentsDetail aentVisitorsVisaApplicationPrimaryApplicantDependentsDetail)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("VisitorsVisaServiceEndPoint"))
                {
                    Empty empty = new Empty();
                    var client = new VisitorsVisaApprovalEntityService.VisitorsVisaApprovalService.VisitorsVisaApprovalServiceClient(channel1);
                    entPermitApplication response = await client.SaveVisitorsVisaApplicationPrimaryApplicantDependentsDetailAsync(aentVisitorsVisaApplicationPrimaryApplicantDependentsDetail, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(response));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }

        #endregion

        #region SaveVisitorsVisaApplicationPrimaryApplicantDetail

        [HttpPost]
        [Route("SaveVisitorsVisaApplicationPrimaryApplicantDetail")]
        [SwaggerOperation(Tags = new string[] { "VisitorsVisa" }, Summary = "SaveVisitorsVisaApplicationPrimaryApplicantDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entVisitorsVisaApplicationPrimaryApplicantDetail))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveVisitorsVisaApplicationPrimaryApplicantDetail(entVisitorsVisaApplicationPrimaryApplicantDetail aentVisitorsVisaApplicationPrimaryApplicantDetail)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("VisitorsVisaServiceEndPoint"))
                {
                    Empty empty = new Empty();
                    var client = new VisitorsVisaApprovalEntityService.VisitorsVisaApprovalService.VisitorsVisaApprovalServiceClient(channel1);
                    entVisitorsVisaApplicationPrimaryApplicantDetail response = await client.SaveVisitorsVisaApplicationPrimaryApplicantDetailAsync(aentVisitorsVisaApplicationPrimaryApplicantDetail, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(response));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }

        #endregion


        #region Change In Details


        [HttpGet]
        [Route("CreateNewVisaSearch")]
        [SwaggerOperation(Tags = new[] { "VisitorsVisa" }, Summary = "CreateNewVisaSearch")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entVisaSearch))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewVisaSearch()
        {
            try
            {
                using var channel = gRPCChannel.GetChannel("VisitorsVisaServiceEndPoint");
                Empty empty = new Empty();
                var client = new VisitorsVisaApprovalEntityService.VisitorsVisaApprovalService.VisitorsVisaApprovalServiceClient(channel);
                entVisaSearch response = await client.CreateNewVisaSearchAsync(empty, gRPCMetadata.metadata);
                return await Task.FromResult(this.GetResponse(response));
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }

        [HttpPost]
        [Route("SearchVisa")]
        [SwaggerOperation(Tags = new[] { "VisitorsVisa" }, Summary = "SearchVisa")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entVisaSearch))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SearchVisa(entVisaSearch aentVisaSearch)
        {
            try
            {
                using var channel = gRPCChannel.GetChannel("VisitorsVisaServiceEndPoint");
                Empty empty = new Empty();
                var client = new VisitorsVisaApprovalEntityService.VisitorsVisaApprovalService.VisitorsVisaApprovalServiceClient(channel);
                entVisaSearchResult response = await client.SearchVisaAsync(aentVisaSearch, gRPCMetadata.metadata);
                return await Task.FromResult(this.GetResponse(response));
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }

        [HttpPost]
        [Route("OpenVisa")]
        [SwaggerOperation(Tags = new[] { "VisitorsVisa" }, Summary = "OpenVisa")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entVisa))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenVisa(entLongData aentLongData)
        {
            try
            {
                using var channel = gRPCChannel.GetChannel("VisitorsVisaServiceEndPoint");
                Empty empty = new Empty();
                var client = new VisitorsVisaApprovalEntityService.VisitorsVisaApprovalService.VisitorsVisaApprovalServiceClient(channel);
                entVisa response = await client.OpenVisaAsync(aentLongData, gRPCMetadata.metadata);
                return await Task.FromResult(this.GetResponse(response));
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }

        [HttpPost]
        [Route("DownloadVisaSearchResultAsExcel")]
        [SwaggerOperation(Tags = new[] { "VisitorsVisa" }, Summary = "DownloadVisaSearchResultAsExcel")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> DownloadVisaSearchResultAsExcel(entVisaSearch aentVisaSearch)
        {
            try
            {
                using var channel = gRPCChannel.GetChannel("VisitorsVisaServiceEndPoint");
                Empty empty = new Empty();
                var client = new VisitorsVisaApprovalEntityService.VisitorsVisaApprovalService.VisitorsVisaApprovalServiceClient(channel);
                entByteData response = await client.DownloadVisaSearchResultAsExcelAsync(aentVisaSearch, gRPCMetadata.metadata);
                if ((response?.Msg?.ErrorMessage == null || response?.Msg?.ErrorMessage?.Count == 0) && response.ByteData.Length > 0)
                {
                    HttpContext.Response.Headers.Add("Content-Disposition", "attachment; filename=" + response.FileName);
                    HttpContext.Response.Headers.Add("Access-Control-Expose-Headers", "Content-Disposition");      
                }
                return await Task.FromResult(File(response.ByteData.ToArray(), response.ContentType));
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }

        [HttpPost]
        [Route("CreateNewVisaChangeRequest")]
        [SwaggerOperation(Tags = new[] { "VisitorsVisa" }, Summary = "CreateNewVisaChangeRequest")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entVisaChangeRequest))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewVisaChangeRequest(entLongData aentLongData)
        {
            try
            {
                using var channel = gRPCChannel.GetChannel("VisitorsVisaServiceEndPoint");
                Empty empty = new Empty();
                var client = new VisitorsVisaApprovalEntityService.VisitorsVisaApprovalService.VisitorsVisaApprovalServiceClient(channel);
                entVisaChangeRequest response = await client.CreateNewVisaChangeRequestAsync(aentLongData, gRPCMetadata.metadata);
                return await Task.FromResult(this.GetResponse(response));
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }


        [HttpPost]
        [Route("SaveVisaChangeRequest")]
        [SwaggerOperation(Tags = new[] { "VisitorsVisa" }, Summary = "SaveVisaChangeRequest")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entVisaChangeRequest))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveVisaChangeRequest(entVisaChangeRequest aentVisaChangeRequest)
        {
            try
            {
                using var channel = gRPCChannel.GetChannel("VisitorsVisaServiceEndPoint");
                Empty empty = new Empty();
                var client = new VisitorsVisaApprovalEntityService.VisitorsVisaApprovalService.VisitorsVisaApprovalServiceClient(channel);
                entVisaChangeRequest response = await client.SaveVisaChangeRequestAsync(aentVisaChangeRequest, gRPCMetadata.metadata);
                return await Task.FromResult(this.GetResponse(response));
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }


        [HttpPost]
        [Route("OpenVisaChangeRequest")]
        [SwaggerOperation(Tags = new[] { "VisitorsVisa" }, Summary = "OpenVisaChangeRequest")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entVisaChangeRequest))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenVisaChangeRequest(entLongData aentLongData)
        {
            try
            {
                using var channel = gRPCChannel.GetChannel("VisitorsVisaServiceEndPoint");
                Empty empty = new Empty();
                var client = new VisitorsVisaApprovalEntityService.VisitorsVisaApprovalService.VisitorsVisaApprovalServiceClient(channel);
                entVisaChangeRequest response = await client.OpenVisaChangeRequestAsync(aentLongData, gRPCMetadata.metadata);
                return await Task.FromResult(this.GetResponse(response));
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }


        #endregion


        [HttpPost]
        [Route("SaveVisitorsVisaApplicationRecommendationCustomerResponseDocumentDetail")]
        [SwaggerOperation(Tags = new[] { "VisitorsVisa" }, Summary = "SaveVisitorsVisaApplicationRecommendationCustomerResponseDocumentDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplicationRecommendationCustomerResponseDocumentDetailList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveVisitorsVisaApplicationRecommendationCustomerResponseDocumentDetail(entPermitApplicationRecommendationCustomerResponseDocumentDetail aentPermitApplicationRecommendationCustomerResponseDocumentDetail)
        {
            try
            {
                using var channel = gRPCChannel.GetChannel("VisitorsVisaServiceEndPoint");
                Empty empty = new Empty();
                var client = new VisitorsVisaApprovalEntityService.VisitorsVisaApprovalService.VisitorsVisaApprovalServiceClient(channel);
                entPermitApplicationRecommendationCustomerResponseDocumentDetailList response = await client.SaveVisitorsVisaApplicationRecommendationCustomerResponseDocumentDetailAsync(aentPermitApplicationRecommendationCustomerResponseDocumentDetail, gRPCMetadata.metadata);
                return await Task.FromResult(this.GetResponse(response));
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }

        [HttpPost]
        [Route("OpenVisitorsVisaApplicationRecommendationCustomerResponseDocumentDetail")]
        [SwaggerOperation(Tags = new[] { "VisitorsVisa" }, Summary = "OpenVisitorsVisaApplicationRecommendationCustomerResponseDocumentDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplicationRecommendationCustomerResponseDocumentDetail))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenVisitorsVisaApplicationRecommendationCustomerResponseDocumentDetail(entLongData aentLongData)
        {
            try
            {
                using var channel = gRPCChannel.GetChannel("VisitorsVisaServiceEndPoint");
                Empty empty = new Empty();
                var client = new VisitorsVisaApprovalEntityService.VisitorsVisaApprovalService.VisitorsVisaApprovalServiceClient(channel);
                entPermitApplicationRecommendationCustomerResponseDocumentDetail response = await client.OpenInvestorPermitApplicationRecommendationCustomerResponseDocumentDetailAsync(aentLongData, gRPCMetadata.metadata);
                return await Task.FromResult(this.GetResponse(response));
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }

        [HttpPost]
        [Route("PrintPermitLetterForVisitorsVisaChangeInDetails")]
        [SwaggerOperation(Tags = new[] { "VisitorsVisa" }, Summary = "PrintPermitLetterForVisitorsVisaChangeInDetails")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> PrintPermitLetterForVisitorsVisaChangeInDetails(entLongData aentLongData)
        {
            try
            {
                using var channel = gRPCChannel.GetChannel("VisitorsVisaServiceEndPoint");
                Empty empty = new Empty();
                var client = new VisitorsVisaApprovalEntityService.VisitorsVisaApprovalService.VisitorsVisaApprovalServiceClient(channel);
                entByteData response = await client.PrintPermitLetterForVisitorsVisaChangeInDetailsAsync(aentLongData, gRPCMetadata.metadata);
                if (response.ByteData != null)
                {
                    MemoryStream ms = new MemoryStream(response.ByteData.ToByteArray());
                    return await Task.FromResult(new FileStreamResult(ms, "application/pdf"));
                }
                return null;
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }

        [HttpPost]
        [Route("PrintRejectedLetterForVisitorsVisaChangeInDetails")]
        [SwaggerOperation(Tags = new[] { "VisitorsVisa" }, Summary = "PrintRejectedLetterForVisitorsVisaChangeInDetails")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> PrintRejectedLetterForVisitorsVisaChangeInDetails(entLongData aentLongData)
        {
            try
            {
                using var channel = gRPCChannel.GetChannel("VisitorsVisaServiceEndPoint");
                Empty empty = new Empty();
                var client = new VisitorsVisaApprovalEntityService.VisitorsVisaApprovalService.VisitorsVisaApprovalServiceClient(channel);
                entByteData response = await client.PrintRejectedLetterForVisitorsVisaChangeInDetailsAsync(aentLongData, gRPCMetadata.metadata);
                if (response.ByteData != null)
                {
                    MemoryStream ms = new MemoryStream(response.ByteData.ToByteArray());
                    return await Task.FromResult(new FileStreamResult(ms, "application/pdf"));
                }
                return null;
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }
    }
}
