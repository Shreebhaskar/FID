using ApplicationEntity;
using Galaxy.APIUtility;
using Google.Protobuf.WellKnownTypes;
using ITGCommonServiceContract;
using Microsoft.AspNetCore.Mvc;
using PermitApplicationEntityService;
using Swashbuckle.AspNetCore.Annotations;



namespace InternalPortalAPI
{
    [ApiController]
    [Route("InternalPortal/StudyPermitApproval")]
    public class StudyPermitApprovalController : ControllerBase
    {
        private readonly IHttpContextAccessor _context;
        private readonly string Token;
        private gRPCMetadata gRPCMetadata;
        private StudyPermitApprovalApplicationService.StudyPermitApprovalApplicationServiceClient? _StudyPermitApprovalServiceClient = null;
        public StudyPermitApprovalController(IHttpContextAccessor context)
        {
            Token = context.HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            this.gRPCMetadata = new gRPCMetadata(Token);
        }

        #region CreateNewPermitApplicationSearch

        [HttpGet]
        [Route("CreateNewStudyPermitApplicationSearch")]
        [SwaggerOperation(Tags = new[] { "StudyPermit" }, Summary = "CreateNewStudyPermitApplicationSearch")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStudyPermitApplicationSearch))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewStudyPermitApplicationSearch()
        {
            try
            {
           
                using (var channel1 = gRPCChannel.GetChannel("StudyPermitApprovalServiceEndPoint"))
                {
                    var client1 = new StudyPermitApprovalApplicationService.StudyPermitApprovalApplicationServiceClient(channel1);
                    Empty lempty = new Empty();
                  //  entStudyPermitApplicationSearch lentStudyPermitApplicationSearch=new entStudyPermitApplicationSearch();
                    entStudyPermitApplicationSearch lentStudyPermitApplicationSearch = await client1.CreateNewStudyPermitApplicationSearchAsync(lempty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStudyPermitApplicationSearch));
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
                using (var channel1 = gRPCChannel.GetChannel("StudyPermitApprovalServiceEndPoint"))
                {
                    var client1 = new StudyPermitApprovalApplicationService.StudyPermitApprovalApplicationServiceClient(channel1);
                    Empty lempty = new Empty();
                    //entStudyPermitApplicationSearchResult lentStudyPermitApplicationSearchResult=new entStudyPermitApplicationSearchResult();
                   entStudyPermitApplicationSearchResult lentStudyPermitApplicationSearchResult = await client1.SearchStudyPermitApplicationAsync(aentStudyPermitApplicationSearch, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStudyPermitApplicationSearchResult));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }
        #endregion SearchStudyPermitApplication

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
                using (var channel1 = gRPCChannel.GetChannel("StudyPermitApprovalServiceEndPoint"))
                {
                    var client1 = new StudyPermitApprovalApplicationService.StudyPermitApprovalApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entPermitApplication lentPermitApplication = new entPermitApplication();
                    lentPermitApplication = await client1.OpenStudyPermitApplicationAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion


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
                using (var channel1 = gRPCChannel.GetChannel("StudyPermitApprovalServiceEndPoint"))
                {
                    var client1 = new StudyPermitApprovalApplicationService.StudyPermitApprovalApplicationServiceClient(channel1);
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

        #region OpenStudyPermitApplicationDocumentsDetail

        [HttpPost]
        [Route("OpenStudyPermitApplicationDocumentsDetail")]
        [SwaggerOperation(Tags = new[] { "StudyPermit" }, Summary = "OpenStudyPermitApplicationDocumentsDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStudyPermitApplicationDocumentDetail))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenStudyPermitApplicationDocumentsDetail(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("StudyPermitApprovalServiceEndPoint"))
                {
                    var client1 = new StudyPermitApprovalApplicationService.StudyPermitApprovalApplicationServiceClient(channel1);
                    entStudyPermitApplicationDocumentDetail lentStudyPermitApplicationDocumentDetail = await client1.OpenStudyPermitApplicationDocumentsDetailAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStudyPermitApplicationDocumentDetail));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion


        #region SaveStudyPermitApplicationDocumentsDetail

        [HttpPost]
        [Route("SaveStudyPermitApplicationDocumentsDetail")]
        [SwaggerOperation(Tags = new[] { "StudyPermit" }, Summary = "SaveStudyPermitApplicationDocumentsDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStudyPermitApplicationDocumentDetailList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveStudyPermitApplicationDocumentsDetail(entStudyPermitApplicationDocumentDetail aentStudyPermitApplicationDocumentDetail)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("StudyPermitApprovalServiceEndPoint"))
                {
                    var client1 = new StudyPermitApprovalApplicationService.StudyPermitApprovalApplicationServiceClient(channel1);
                    entStudyPermitApplicationDocumentDetailList lentStudyPermitApplicationDocumentDetailList = await client1.SaveStudyPermitApplicationDocumentsDetailAsync(aentStudyPermitApplicationDocumentDetail, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStudyPermitApplicationDocumentDetailList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion


        #region DownloadStudyPermitApplicationSearch 


        [HttpPost]
        [Route("DownloadStudyPermitApplicationSearch")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        [SwaggerOperation(Tags = new[] { "StudyPermit" }, Summary = "DownloadStudyPermitApplicationSearch")]

        public async Task<IActionResult> DownloadStudyPermitApplicationSearch(entStudyPermitApplicationSearch arequest)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("StudyPermitApprovalServiceEndPoint"))
                {
                    _StudyPermitApprovalServiceClient = new StudyPermitApprovalApplicationService.StudyPermitApprovalApplicationServiceClient(channel1);
                    entByteData lentByteData = await _StudyPermitApprovalServiceClient.DownloadStudyPermitApplicationSearchAsync(arequest, gRPCMetadata.metadata);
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

        #region Print Permit

        [HttpPost]
        [Route("PrintPermitLetterForStudyPermit")]
        [SwaggerOperation(Tags = new[] { "StudyPermit" }, Summary = "PrintPermitLetterForStudyPermit")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> PrintPermitLetterForStudyPermit(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("StudyPermitApprovalServiceEndPoint"))
                {
                    var client1 = new StudyPermitApprovalApplicationService.StudyPermitApprovalApplicationServiceClient(channel1);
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
        [Route("PrintRejectionStudyPermit")]
        [SwaggerOperation(Tags = new[] { "StudyPermit" }, Summary = "PrintRejectionStudyPermit")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> PrintRejectionStudyPermit(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("StudyPermitApprovalServiceEndPoint"))
                {
                    var client1 = new StudyPermitApprovalApplicationService.StudyPermitApprovalApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entByteData lentByteData = await client1.PrintRejectionStudyPermitAsync(aentLongData, this.gRPCMetadata.metadata);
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

        #region OpenStudyPermitApplicationPrimaryApplicantDependentsDetail

        [HttpPost]
        [Route("OpenStudyPermitApplicationPrimaryApplicantDependentsDetail")]
        [SwaggerOperation(Tags = new string[] { "StudyPermit" }, Summary = "OpenStudyPermitApplicationPrimaryApplicantDependentsDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStudyPermitApplicationPrimaryApplicantDependentDetails))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenStudyPermitApplicationPrimaryApplicantDependentsDetail(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("StudyPermitApprovalServiceEndPoint"))
                {
                    Empty empty = new Empty();
                    var client = new StudyPermitApprovalApplicationService.StudyPermitApprovalApplicationServiceClient(channel1);
                    entStudyPermitApplicationPrimaryApplicantDependentDetails response = await client.OpenStudyPermitApplicationPrimaryApplicantDependentsDetailAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(response));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }
        #endregion

        #region SaveStudyPermitApplicationPrimaryApplicantDependentsDetail

        [HttpPost]
        [Route("SaveStudyPermitApplicationPrimaryApplicantDependentsDetail")]
        [SwaggerOperation(Tags = new string[] { "StudyPermit" }, Summary = "SaveStudyPermitApplicationPrimaryApplicantDependentsDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStudyPermitApplicationPrimaryApplicantDependentDetailsList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveStudyPermitApplicationPrimaryApplicantDependentsDetail(entStudyPermitApplicationPrimaryApplicantDependentDetails aentStudyPermitApplicationPrimaryApplicantDependentDetails)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("StudyPermitApprovalServiceEndPoint"))
                {
                    Empty empty = new Empty();
                    var client = new StudyPermitApprovalApplicationService.StudyPermitApprovalApplicationServiceClient(channel1);
                    entStudyPermitApplicationPrimaryApplicantDependentDetailsList response = await client.SaveStudyPermitApplicationPrimaryApplicantDependentsDetailAsync(aentStudyPermitApplicationPrimaryApplicantDependentDetails, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(response));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }

        #endregion

        [HttpPost]
        [Route("SaveStudyPemritApplicationPrimaryApplicantDetail")]
        [SwaggerOperation(Tags = new string[] { "StudyPermit" }, Summary = "SaveStudyPemritApplicationPrimaryApplicantDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStudyPermitApplicationPrimaryApplicantDetail))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveStudyPemritApplicationPrimaryApplicantDetail(entStudyPermitApplicationPrimaryApplicantDetail aentStudyPermitApplicationPrimaryApplicantDetail)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("StudyPermitApprovalServiceEndPoint"))
                {
                    Empty empty = new Empty();
                    var client = new StudyPermitApprovalApplicationService.StudyPermitApprovalApplicationServiceClient(channel1);
                    entStudyPermitApplicationPrimaryApplicantDetail response = await client.SaveStudyPemritApplicationPrimaryApplicantDetailAsync(aentStudyPermitApplicationPrimaryApplicantDetail, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(response));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }


        [HttpPost]
        [Route("LoadStudyPermitApplicationRecommendationDetails")]
        [SwaggerOperation(Tags = new string[] { "StudyPermit" }, Summary = "LoadStudyPermitApplicationRecommendationDetails")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadStudyPermitApplicationRecommendationDetails(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("StudyPermitApprovalServiceEndPoint"))
                {
                    Empty empty = new Empty();
                    var client = new StudyPermitApprovalApplicationService.StudyPermitApprovalApplicationServiceClient(channel1);
                    entPermitApplication response = await client.LoadStudyPermitApplicationRecommendationDetailsAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(response));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }

        [HttpPost]
        [Route("SaveStudyPermitApplicationRecommendation")]
        [SwaggerOperation(Tags = new string[] { "StudyPermit" }, Summary = "SaveStudyPermitApplicationRecommendation")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveStudyPermitApplicationRecommendation(entPermitApplicationRecommendation aentPermitApplicationRecommendation)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("StudyPermitApprovalServiceEndPoint"))
                {
                    Empty empty = new Empty();
                    var client = new StudyPermitApprovalApplicationService.StudyPermitApprovalApplicationServiceClient(channel1);
                    entPermitApplication response = await client.SaveStudyPermitApplicationRecommendationAsync(aentPermitApplicationRecommendation, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(response));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }

        [HttpPost]
        [Route("LoadStudyNextActionAndOfficerByRecommendationValue")]
        [SwaggerOperation(Tags = new string[] { "StudyPermit" }, Summary = "LoadStudyNextActionAndOfficerByRecommendationValue")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPassingParam))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadStudyNextActionAndOfficerByRecommendationValue(entStringData aentStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("StudyPermitApprovalServiceEndPoint"))
                {
                    Empty empty = new Empty();
                    var client = new StudyPermitApprovalApplicationService.StudyPermitApprovalApplicationServiceClient(channel1);
                    entPassingParam response = await client.LoadNextActionAndOfficerByRecommendationValueAsync(aentStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(response));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }


        [HttpGet]
        [Route("CreateNewStudyPermitPermitApplicationRecommendationOnhold")]
        [SwaggerOperation(Tags = new string[] { "StudyPermit" }, Summary = "CreateNewStudyPermitPermitApplicationRecommendationOnhold")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplicationRecommendationOnhold))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewStudyPermitPermitApplicationRecommendationOnhold()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("StudyPermitApprovalServiceEndPoint"))
                {
                    Empty lempty = new Empty();
                    var client = new StudyPermitApprovalApplicationService.StudyPermitApprovalApplicationServiceClient(channel1);
                    entPermitApplicationRecommendationOnhold response = await client.CreateNewStudyPermitPermitApplicationRecommendationOnholdAsync(lempty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(response));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }

        [HttpPost]
        [Route("CheckWhetherLoggedinUserisHigherOfficerforStudyPermit")]
        [SwaggerOperation(Tags = new string[] { "StudyPermit" }, Summary = "CheckWhetherLoggedinUserisHigherOfficerforStudyPermit")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplicationAssignedOfficerHistory))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CheckWhetherLoggedinUserisHigherOfficerforStudyPermit(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("StudyPermitApprovalServiceEndPoint"))
                {
                    Empty empty = new Empty();
                    var client = new StudyPermitApprovalApplicationService.StudyPermitApprovalApplicationServiceClient(channel1);
                    entPermitApplicationAssignedOfficerHistory response = await client.CheckWhetherLoggedinUserisHigherOfficerforStudyPermitAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(response));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }

        [HttpPost]
        [Route("SaveStudyPermitApplicationHigherOfficerManualAssign")]
        [SwaggerOperation(Tags = new string[] { "StudyPermit" }, Summary = "SaveStudyPermitApplicationHigherOfficerManualAssign")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveStudyPermitApplicationHigherOfficerManualAssign(entPermitApplicationAssignedOfficerHistory aentPermitApplicationAssignedOfficerHistory)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("StudyPermitApprovalServiceEndPoint"))
                {
                    Empty empty = new Empty();
                    var client = new StudyPermitApprovalApplicationService.StudyPermitApprovalApplicationServiceClient(channel1);
                    entPermitApplication response = await client.SavePermitApplicationHigherOfficerManualAssignAsync(aentPermitApplicationAssignedOfficerHistory, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(response));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }

        [HttpPost]
        [Route("SaveStudyPermitApplicationAssignedOfficerSelfAssign")]
        [SwaggerOperation(Tags = new string[] { "StudyPermit" }, Summary = "SaveStudyPermitApplicationAssignedOfficerSelfAssign")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveStudyPermitApplicationAssignedOfficerSelfAssign(entPermitApplicationAssignedOfficerHistory aentPermitApplicationAssignedOfficerHistory)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("StudyPermitApprovalServiceEndPoint"))
                {
                    Empty empty = new Empty();
                    var client = new StudyPermitApprovalApplicationService.StudyPermitApprovalApplicationServiceClient(channel1);
                    entPermitApplication response = await client.SavePermitApplicationAssignedOfficerSelfAssignAsync(aentPermitApplicationAssignedOfficerHistory, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(response));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }


        [HttpPost]
        [Route("SaveStudyPermitRecommendationCustomerResponseDocumentDetail")]
        [SwaggerOperation(Tags = new string[] { "StudyPermit" }, Summary = "SaveStudyPermitRecommendationCustomerResponseDocumentDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplicationRecommendationCustomerResponseDocumentDetailList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveStudyPermitRecommendationCustomerResponseDocumentDetail(entPermitApplicationRecommendationCustomerResponseDocumentDetail aentPermitApplicationRecommendationCustomerResponseDocumentDetail)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("StudyPermitApprovalServiceEndPoint"))
                {
                    Empty empty = new Empty();
                    var client = new StudyPermitApprovalApplicationService.StudyPermitApprovalApplicationServiceClient(channel1);
                    entPermitApplicationRecommendationCustomerResponseDocumentDetailList response = await client.SaveStudyPermitRecommendationCustomerResponseDocumentDetailAsync(aentPermitApplicationRecommendationCustomerResponseDocumentDetail, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(response));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }

        [HttpPost]
        [Route("OpenStudyPermitRecommendationCustomerResponseDocumentDetail")]
        [SwaggerOperation(Tags = new string[] { "StudyPermit" }, Summary = "OpenStudyPermitRecommendationCustomerResponseDocumentDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenStudyPermitRecommendationCustomerResponseDocumentDetail(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("StudyPermitApprovalServiceEndPoint"))
                {
                    Empty empty = new Empty();
                    var client = new StudyPermitApprovalApplicationService.StudyPermitApprovalApplicationServiceClient(channel1);
                    entPermitApplicationRecommendationCustomerResponseDocumentDetail response = await client.OpenStudyPermitRecommendationCustomerResponseDocumentDetailAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(response));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }


        ///New mwthod for Summary tab
        ///24-02-2026 by Shreebhaskar
        //[HttpGet]
        //[Route("LoadAllRecommendationSummaryDetails")]
        //[SwaggerOperation(Tags = new string[] { "StudyPermit" }, Summary = "LoadAllRecommendationSummaryDetails")]
        //[ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        //[ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        //public async Task<IActionResult> LoadAllRecommendationSummaryDetails


    }
}
