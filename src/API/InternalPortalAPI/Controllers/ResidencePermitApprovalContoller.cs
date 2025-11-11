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
    [Route("InternalPortal/ResidentPermitApproval")]
    public class ResidencePermitApprovalContoller : ControllerBase
    {
        private readonly IHttpContextAccessor _context;
        private readonly string Token;
        private gRPCMetadata gRPCMetadata;
        private ResidencePermitApprovalEntityService.ResidencePermitApprovalApplicationService.ResidencePermitApprovalApplicationServiceClient? _ResidentPermitApprovalServiceClient = null;
        public ResidencePermitApprovalContoller(IHttpContextAccessor context)
        {
            Token = context.HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            this.gRPCMetadata = new gRPCMetadata(Token);
        }


        [HttpGet]
        [Route("GetResidentPermitApplicationInitialData")]
        [SwaggerOperation(Tags = new[] { "ResidentPermit" }, Summary = "GetResidentPermitApplicationInitialData")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDDLData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> GetResidentPermitApplicationInitialData()
        {
            try
            {

                using (var channel1 = gRPCChannel.GetChannel("ResidentPermitApprovalServiceEndPoint"))
                {
                    var client1 = new ResidencePermitApprovalEntityService.ResidencePermitApprovalApplicationService.ResidencePermitApprovalApplicationServiceClient(channel1);
                    Empty lempty = new Empty();
                    entDDLData lentDDLData = await client1.GetResidentPermitApplicationInitialDataAsync(lempty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentDDLData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        [HttpGet]
        [Route("CreateNewResidentPermitApplicationSearch")]
        [SwaggerOperation(Tags = new string[] { "ResidentPermit" }, Summary = "CreateNewResidentPermitApplicationSearch")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entResidentPermitApplicationSearch))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewResidentPermitApplicationSearch()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ResidentPermitApprovalServiceEndPoint"))
                {
                    Empty lempty = new Empty();
                    var client = new ResidencePermitApprovalEntityService.ResidencePermitApprovalApplicationService.ResidencePermitApprovalApplicationServiceClient(channel1);
                    entResidentPermitApplicationSearch response = await client.CreateNewResidentPermitApplicationSearchAsync(lempty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(response));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }


        [HttpPost]
        [Route("SearchResidentPermitApplication")]
        [SwaggerOperation(Tags = new string[] { "ResidentPermit" }, Summary = "SearchResidentPermitApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entResidentPermitApplicationSearchResult))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SearchResidentPermitApplication(entResidentPermitApplicationSearch aentResidentPermitApplicationSearch)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ResidentPermitApprovalServiceEndPoint"))
                {
                    Empty lempty = new Empty();
                    var client = new ResidencePermitApprovalEntityService.ResidencePermitApprovalApplicationService.ResidencePermitApprovalApplicationServiceClient(channel1);
                    entResidentPermitApplicationSearchResult response = await client.SearchResidentPermitApplicationAsync(aentResidentPermitApplicationSearch, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(response));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }

        [HttpPost]
        [Route("CreateNewPermitApplication")]
        [SwaggerOperation(Tags = new string[] { "ResidentPermit" }, Summary = "CreateNewPermitApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewPermitApplication(entCreateApplicationBasedonQuestionaries aentCreateApplicationBasedonQuestionaries)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ResidentPermitApprovalServiceEndPoint"))
                {
                    Empty lempty = new Empty();
                    var client = new ResidencePermitApprovalEntityService.ResidencePermitApprovalApplicationService.ResidencePermitApprovalApplicationServiceClient(channel1);
                    entPermitApplication response = await client.CreateNewPermitApplicationAsync(aentCreateApplicationBasedonQuestionaries, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(response));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }


        [HttpPost]
        [Route("SavePermitApplicationBasedOnStepNumber")]
        [SwaggerOperation(Tags = new string[] { "ResidentPermit" }, Summary = "SavePermitApplicationBasedOnStepNumber")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SavePermitApplicationBasedOnStepNumber(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ResidentPermitApprovalServiceEndPoint"))
                {
                    Empty lempty = new Empty();
                    var client = new ResidencePermitApprovalEntityService.ResidencePermitApprovalApplicationService.ResidencePermitApprovalApplicationServiceClient(channel1);
                    entPermitApplication response = await client.SavePermitApplicationBasedOnStepNumberAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(response));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }

        [HttpPost]
        [Route("OpenResidentPermitApplication")]
        [SwaggerOperation(Tags = new string[] { "ResidentPermit" }, Summary = "OpenResidentPermitApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenResidentPermitApplication(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ResidentPermitApprovalServiceEndPoint"))
                {
                    Empty lempty = new Empty();
                    var client = new ResidencePermitApprovalEntityService.ResidencePermitApprovalApplicationService.ResidencePermitApprovalApplicationServiceClient(channel1);
                    entPermitApplication response = await client.OpenResidentPermitApplicationAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(response));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }


        [HttpPost]
        [Route("OpenResidentPermitApplicationDocumentsDetail")]
        [SwaggerOperation(Tags = new string[] { "ResidentPermit" }, Summary = "OpenResidentPermitApplicationDocumentsDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entResidentPermitApplicationDocumentDetail))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenResidentPermitApplicationDocumentsDetail(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ResidentPermitApprovalServiceEndPoint"))
                {
                    Empty lempty = new Empty();
                    var client = new ResidencePermitApprovalEntityService.ResidencePermitApprovalApplicationService.ResidencePermitApprovalApplicationServiceClient(channel1);
                    entResidentPermitApplicationDocumentDetail response = await client.OpenResidentPermitApplicationDocumentsDetailAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(response));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }



        [HttpPost]
        [Route("SaveResidentPermitApplicationDocumentsDetail")]
        [SwaggerOperation(Tags = new string[] { "ResidentPermit" }, Summary = "SaveResidentPermitApplicationDocumentsDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entResidentPermitApplicationDocumentDetailList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveResidentPermitApplicationDocumentsDetail(entResidentPermitApplicationDocumentDetail aentResidentPermitApplicationDocumentDetail)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ResidentPermitApprovalServiceEndPoint"))
                {
                    Empty lempty = new Empty();
                    var client = new ResidencePermitApprovalEntityService.ResidencePermitApprovalApplicationService.ResidencePermitApprovalApplicationServiceClient(channel1);
                    entResidentPermitApplicationDocumentDetailList response = await client.SaveResidentPermitApplicationDocumentsDetailAsync(aentResidentPermitApplicationDocumentDetail, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(response));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }

        [HttpPost]
        [Route("LoadResidentPermitApplicantDocuments")]
        [SwaggerOperation(Tags = new string[] { "ResidentPermit" }, Summary = "LoadResidentPermitApplicantDocuments")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadResidentPermitApplicantDocuments(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ResidentPermitApprovalServiceEndPoint"))
                {
                    Empty lempty = new Empty();
                    var client = new ResidencePermitApprovalEntityService.ResidencePermitApprovalApplicationService.ResidencePermitApprovalApplicationServiceClient(channel1);
                    entPermitApplication response = await client.LoadResidentPermitApplicantDocumentsAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(response));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }


        [HttpPost]
        [Route("DownloadResidentPermitApplicationSearch")]
        [SwaggerOperation(Tags = new string[] { "ResidentPermit" }, Summary = "DownloadResidentPermitApplicationSearch")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> DownloadResidentPermitApplicationSearch(entResidentPermitApplicationSearch aentResidentPermitApplicationSearch)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ResidentPermitApprovalServiceEndPoint"))
                {
                    Empty lempty = new Empty();
                    var client = new ResidencePermitApprovalEntityService.ResidencePermitApprovalApplicationService.ResidencePermitApprovalApplicationServiceClient(channel1);
                    entByteData lentByteData = await client.DownloadResidentPermitApplicationSearchAsync(aentResidentPermitApplicationSearch, gRPCMetadata.metadata);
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
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }


        [HttpPost]
        [Route("CheckWhetherLoggedinUserisHigherOfficerforResidentPermit")]
        [SwaggerOperation(Tags = new string[] { "ResidentPermit" }, Summary = "CheckWhetherLoggedinUserisHigherOfficerforResidentPermit")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplicationAssignedOfficerHistory))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CheckWhetherLoggedinUserisHigherOfficerforResidentPermit(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ResidentPermitApprovalServiceEndPoint"))
                {
                    Empty lempty = new Empty();
                    var client = new ResidencePermitApprovalEntityService.ResidencePermitApprovalApplicationService.ResidencePermitApprovalApplicationServiceClient(channel1);
                    entPermitApplicationAssignedOfficerHistory response = await client.CheckWhetherLoggedinUserisHigherOfficerforResidentPermitAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(response));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }


        [HttpPost]
        [Route("LoadResidentNextActionAndOfficerByRecommendationValue")]
        [SwaggerOperation(Tags = new string[] { "ResidentPermit" }, Summary = "LoadResidentNextActionAndOfficerByRecommendationValue")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPassingParam))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadResidentNextActionAndOfficerByRecommendationValue(entStringData aentStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ResidentPermitApprovalServiceEndPoint"))
                {
                    Empty lempty = new Empty();
                    var client = new ResidencePermitApprovalEntityService.ResidencePermitApprovalApplicationService.ResidencePermitApprovalApplicationServiceClient(channel1);
                    entPassingParam response = await client.LoadNextActionAndOfficerByRecommendationValueAsync(aentStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(response));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }

        [HttpPost]
        [Route("SaveResidentPermitApplicationAssignedOfficerSelfAssign")]
        [SwaggerOperation(Tags = new string[] { "ResidentPermit" }, Summary = "SaveResidentPermitApplicationAssignedOfficerSelfAssign")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveResidentPermitApplicationAssignedOfficerSelfAssign(entPermitApplicationAssignedOfficerHistory aentPermitApplicationAssignedOfficerHistory)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ResidentPermitApprovalServiceEndPoint"))
                {
                    Empty lempty = new Empty();
                    var client = new ResidencePermitApprovalEntityService.ResidencePermitApprovalApplicationService.ResidencePermitApprovalApplicationServiceClient(channel1);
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
        [Route("SaveResidentPermitApplicationHigherOfficerManualAssign")]
        [SwaggerOperation(Tags = new string[] { "ResidentPermit" }, Summary = "SaveResidentPermitApplicationHigherOfficerManualAssign")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveResidentPermitApplicationHigherOfficerManualAssign(entPermitApplicationAssignedOfficerHistory aentPermitApplicationAssignedOfficerHistory)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ResidentPermitApprovalServiceEndPoint"))
                {
                    Empty lempty = new Empty();
                    var client = new ResidencePermitApprovalEntityService.ResidencePermitApprovalApplicationService.ResidencePermitApprovalApplicationServiceClient(channel1);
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
        [Route("LoadResidentPermitApplicationRecommendationDetails")]
        [SwaggerOperation(Tags = new string[] { "ResidentPermit" }, Summary = "LoadResidentPermitApplicationRecommendationDetails")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadResidentPermitApplicationRecommendationDetails(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ResidentPermitApprovalServiceEndPoint"))
                {
                    Empty lempty = new Empty();
                    var client = new ResidencePermitApprovalEntityService.ResidencePermitApprovalApplicationService.ResidencePermitApprovalApplicationServiceClient(channel1);
                    entPermitApplication response = await client.LoadResidentPermitApplicationRecommendationDetailsAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(response));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }


        [HttpPost]
        [Route("SaveResidentPermitApplicationRecommendation")]
        [SwaggerOperation(Tags = new string[] { "ResidentPermit" }, Summary = "SaveResidentPermitApplicationRecommendation")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveResidentPermitApplicationRecommendation(entPermitApplicationRecommendation aentPermitApplicationRecommendation)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ResidentPermitApprovalServiceEndPoint"))
                {
                    Empty lempty = new Empty();
                    var client = new ResidencePermitApprovalEntityService.ResidencePermitApprovalApplicationService.ResidencePermitApprovalApplicationServiceClient(channel1);
                    entPermitApplication response = await client.SaveResidentPermitApplicationRecommendationAsync(aentPermitApplicationRecommendation, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(response));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }


        [HttpGet]
        [Route("CreateNewResidentPermitPermitApplicationRecommendationOnhold")]
        [SwaggerOperation(Tags = new string[] { "ResidentPermit" }, Summary = "CreateNewResidentPermitPermitApplicationRecommendationOnhold")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplicationRecommendationOnhold))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewResidentPermitPermitApplicationRecommendationOnhold()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ResidentPermitApprovalServiceEndPoint"))
                {
                    Empty lempty = new Empty();
                    var client = new ResidencePermitApprovalEntityService.ResidencePermitApprovalApplicationService.ResidencePermitApprovalApplicationServiceClient(channel1);
                    entPermitApplicationRecommendationOnhold response = await client.CreateNewResidentPermitPermitApplicationRecommendationOnholdAsync(lempty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(response));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }


        [HttpPost]
        [Route("OpenResidentPermitRecommendationCustomerResponseDocumentDetail")]
        [SwaggerOperation(Tags = new string[] { "ResidentPermit" }, Summary = "OpenResidentPermitRecommendationCustomerResponseDocumentDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplicationRecommendationCustomerResponseDocumentDetail))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenResidentPermitRecommendationCustomerResponseDocumentDetail(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ResidentPermitApprovalServiceEndPoint"))
                {
                    Empty lempty = new Empty();
                    var client = new ResidencePermitApprovalEntityService.ResidencePermitApprovalApplicationService.ResidencePermitApprovalApplicationServiceClient(channel1);
                  entPermitApplicationRecommendationCustomerResponseDocumentDetail response = await client.OpenResidentPermitRecommendationCustomerResponseDocumentDetailAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(response));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }

        [HttpPost]
        [Route("SaveResidentPermitRecommendationCustomerResponseDocumentDetail")]
        [SwaggerOperation(Tags = new string[] { "ResidentPermit" }, Summary = "SaveResidentPermitRecommendationCustomerResponseDocumentDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplicationRecommendationCustomerResponseDocumentDetailList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveResidentPermitRecommendationCustomerResponseDocumentDetail(entPermitApplicationRecommendationCustomerResponseDocumentDetail aentPermitApplicationRecommendationCustomerResponseDocumentDetail)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ResidentPermitApprovalServiceEndPoint"))
                {
                    Empty lempty = new Empty();
                    var client = new ResidencePermitApprovalEntityService.ResidencePermitApprovalApplicationService.ResidencePermitApprovalApplicationServiceClient(channel1);
                    entPermitApplicationRecommendationCustomerResponseDocumentDetailList response = await client.SaveResidentPermitRecommendationCustomerResponseDocumentDetailAsync(aentPermitApplicationRecommendationCustomerResponseDocumentDetail, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(response));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }

        #region SaveResidentPermitApplicationPrimaryApplicantDependentsDetail

        [HttpPost]
        [Route("SaveResidentPermitApplicationPrimaryApplicantDependentsDetail")]
        [SwaggerOperation(Tags = new string[] { "ResidentPermit" }, Summary = "SaveResidentPermitApplicationPrimaryApplicantDependentsDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entResidentPermitApplicationPrimaryApplicantDependentDetailsList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveResidentPermitApplicationPrimaryApplicantDependentsDetail(entResidentPermitApplicationPrimaryApplicantDependentDetails aentResidentPermitApplicationPrimaryApplicantDependentDetails)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ResidentPermitApprovalServiceEndPoint"))
                {
                    Empty empty = new Empty();
                    var client = new ResidencePermitApprovalEntityService.ResidencePermitApprovalApplicationService.ResidencePermitApprovalApplicationServiceClient(channel1);
                   entResidentPermitApplicationPrimaryApplicantDependentDetailsList response = await client.SaveResidentPermitApplicationPrimaryApplicantDependentsDetailAsync(aentResidentPermitApplicationPrimaryApplicantDependentDetails, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(response));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }

        #endregion


        #region OpenResidentPermitApplicationPrimaryApplicantDependentsDetail

        [HttpPost]
        [Route("OpenResidentPermitApplicationPrimaryApplicantDependentsDetail")]
        [SwaggerOperation(Tags = new string[] { "ResidentPermit" }, Summary = "OpenResidentPermitApplicationPrimaryApplicantDependentsDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entResidentPermitApplicationPrimaryApplicantDependentDetails))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenResidentPermitApplicationPrimaryApplicantDependentsDetail(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ResidentPermitApprovalServiceEndPoint"))
                {
                    Empty empty = new Empty();
                    var client = new ResidencePermitApprovalEntityService.ResidencePermitApprovalApplicationService.ResidencePermitApprovalApplicationServiceClient(channel1);
                   // entResidentPermitApplicationPrimaryApplicantDependentDetails response = await client.OpenResidentPermitApplicationPrimaryApplicantDependentsDetailAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(new entResidentPermitApplicationPrimaryApplicantDependentDetails()));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }
        #endregion


        [HttpPost]
        [Route("SaveResidentPemritApplicationPrimaryApplicantDetail")]
        [SwaggerOperation(Tags = new string[] { "ResidentPermit" }, Summary = "SaveResidentPemritApplicationPrimaryApplicantDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entResidentPermitApplicationPrimaryApplicantDetail))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveResidentPemritApplicationPrimaryApplicantDetail(entResidentPermitApplicationPrimaryApplicantDetail aentResidentPermitApplicationPrimaryApplicantDetail)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ResidentPermitApprovalServiceEndPoint"))
                {
                    Empty empty = new Empty();
                    var client = new ResidencePermitApprovalEntityService.ResidencePermitApprovalApplicationService.ResidencePermitApprovalApplicationServiceClient(channel1);
                    entResidentPermitApplicationPrimaryApplicantDetail response = await client.SaveResidentPemritApplicationPrimaryApplicantDetailAsync(aentResidentPermitApplicationPrimaryApplicantDetail, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(response));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }
        #region LoadResidentPermitApplicationDependentDetails

        [HttpPost]
        [Route("LoadResidentPermitApplicationDependentDetails")]
        [SwaggerOperation(Tags = new[] { "ResidentPermit" }, Summary = "LoadResidentPermitApplicationDependentDetails")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadResidentPermitApplicationDependentDetails(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ResidentPermitApprovalServiceEndPoint"))
                {
                    var client1 = new ResidencePermitApprovalEntityService.ResidencePermitApprovalApplicationService.ResidencePermitApprovalApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entPermitApplication lentPermitApplication = await client1.LoadResidentPermitApplicationDependentDetailsAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region LoadResidentPermitApplicationPrimaryApplicantDetails

        [HttpPost]
        [Route("LoadResidentPermitApplicationPrimaryApplicantDetails")]
        [SwaggerOperation(Tags = new[] { "ResidentPermit" }, Summary = "LoadResidentPermitApplicationPrimaryApplicantDetails")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadResidentPermitApplicationPrimaryApplicantDetails(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ResidentPermitApprovalServiceEndPoint"))
                {
                    var client1 = new ResidencePermitApprovalEntityService.ResidencePermitApprovalApplicationService.ResidencePermitApprovalApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entPermitApplication lentPermitApplication = await client1.LoadResidentPermitApplicationPrimaryApplicantDetailsAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

    }
}
