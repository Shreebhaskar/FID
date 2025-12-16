using ApplicationEntity;
using Galaxy.APIUtility;
using Google.Protobuf.WellKnownTypes;
using IBMSIntegrationEntity;
using ITGAdminServiceContract;
using ITGCommonServiceContract;
using Master.Entity;
using Microsoft.AspNetCore.Mvc;
using PaymentEntityService;
using Swashbuckle.AspNetCore.Annotations;
using WorkPermitApprovalEntity;
using static WorkPermitApprovalEntity.WorkPermitApprovalService;

namespace InternalPortalAPI
{
    [ApiController]
    [Route("InternalPortal/PermitApplication")]
    public class WorkPermitApplicationController : ControllerBase
    {
        private readonly IHttpContextAccessor _context;
        private readonly string Token;
        private gRPCMetadata gRPCMetadata;
        private WorkPermitApprovalService.WorkPermitApprovalServiceClient? _WorkPermitApprovalServiceClient = null;
      
        public WorkPermitApplicationController(IHttpContextAccessor context)
        {
            Token = context.HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            this.gRPCMetadata = new gRPCMetadata(Token);
        }

        #region Permit Application

        #region SearchWorkFlowForApplication

        [HttpPost]
        [Route("SearchWorkFlowForApplication")]
        [SwaggerOperation(Tags = new[] { "PermitApplication" }, Summary = "SearchWorkFlowForApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entWorkflowSearchResult))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SearchWorkFlowForApplication(entWorkflowSearch aentWorkflowSearch)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("WorkPermitApprovalEndPoint"))
                {
                    var client1 = new WorkPermitApprovalService.WorkPermitApprovalServiceClient(channel1);
                    entWorkflowSearchResult lentWorkflowSearchResult = await client1.SearchWorkFlowForApplicationAsync(aentWorkflowSearch, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentWorkflowSearchResult));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region SearchWorkFlow

        [HttpPost]
        [Route("SearchWorkFlow")]
        [SwaggerOperation(Tags = new[] { "PermitApplication" }, Summary = "SearchWorkFlow")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entWorkflowSearchResultForApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SearchWorkFlow(entWorkflowSearchForApplication aentWorkflowSearch)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("WorkPermitApprovalEndPoint"))
                {
                    var client1 = new WorkPermitApprovalService.WorkPermitApprovalServiceClient(channel1);
                    entWorkflowSearchResultForApplication lentWorkflowSearchResult = await client1.SearchWorkFlowAsync(aentWorkflowSearch, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentWorkflowSearchResult));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region Common

        #region GetPermitApplicationInitialData

        [HttpGet]
        [Route("GetPermitApplicationInitialData")]
        [SwaggerOperation(Tags = new[] { "PermitApplication" }, Summary = "GetPermitApplicationInitialData")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDDLData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> GetPermitApplicationInitialData()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("WorkPermitApprovalEndPoint"))
                {
                    var client1 = new WorkPermitApprovalService.WorkPermitApprovalServiceClient(channel1);
                    Empty empty = new Empty();
                    entDDLData lentDDLData = await client1.GetPermitApplicationInitialDataAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentDDLData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region CreateNewPermitApplicationSearch

        [HttpGet]
        [Route("CreateNewPermitApplicationSearch")]
        [SwaggerOperation(Tags = new[] { "PermitApplication" }, Summary = "CreateNewPermitApplicationSearch")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplicationSearch))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewPermitApplicationSearch()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("WorkPermitApprovalEndPoint"))
                {
                    var client1 = new WorkPermitApprovalService.WorkPermitApprovalServiceClient(channel1);
                    Empty empty = new Empty();
                    entPermitApplicationSearch lentPermitApplicationSearch = await client1.CreateNewPermitApplicationSearchAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplicationSearch));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region SearchPermitApplication

        [HttpPost]
        [Route("SearchPermitApplication")]
        [SwaggerOperation(Tags = new[] { "PermitApplication" }, Summary = "SearchPermitApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplicationSearchResult))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SearchPermitApplication(entPermitApplicationSearch aentPermitApplicationSearch)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("WorkPermitApprovalEndPoint"))
                {
                    var client1 = new WorkPermitApprovalService.WorkPermitApprovalServiceClient(channel1);
                    entPermitApplicationSearchResult lentPermitApplicationSearchResult = await client1.SearchPermitApplicationAsync(aentPermitApplicationSearch, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplicationSearchResult));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region SaveWorkPermitApplicationDetails

        [HttpPost]
        [Route("SaveWorkPermitApplicationDetails")]
        [SwaggerOperation(Tags = new[] { "PermitApplication" }, Summary = "SaveWorkPermitApplicationDetails")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SavePermitApplication(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("WorkPermitApprovalEndPoint"))
                {
                    var client1 = new WorkPermitApprovalService.WorkPermitApprovalServiceClient(channel1);
                    Empty empty = new Empty();
                    entPermitApplication lentPermitApplication = await client1.SaveWorkPermitApplicationDetailsAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region ChangeWorkPermitApplicationRecommendation

        [HttpPost]
        [Route("ChangeWorkPermitApplicationRecommendation")]
        [SwaggerOperation(Tags = new[] { "PermitApplication" }, Summary = "ChangeWorkPermitApplicationRecommendation")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ChangeWorkPermitApplicationRecommendation(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("WorkPermitApprovalEndPoint"))
                {
                    var client1 = new WorkPermitApprovalService.WorkPermitApprovalServiceClient(channel1);
                    Empty empty = new Empty();
                    entPermitApplication lentPermitApplication = await client1.ChangeWorkPermitApplicationRecommendationAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region OpenPermitApplicationWithAllChilds

        [HttpPost]
        [Route("OpenPermitApplicationWithAllChilds")]
        [SwaggerOperation(Tags = new[] { "PermitApplication" }, Summary = "OpenPermitApplicationWithAllChilds")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenPermitApplicationWithAllChilds(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("WorkPermitApprovalEndPoint"))
                {
                    var client1 = new WorkPermitApprovalService.WorkPermitApprovalServiceClient(channel1);
                    Empty empty = new Empty();
                    entPermitApplication lentPermitApplication = await client1.OpenPermitApplicationWithAllChildsAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region LoadPermitApplicationPrimaryApplicantDetails

        [HttpPost]
        [Route("LoadPermitApplicationPrimaryApplicantDetails")]
        [SwaggerOperation(Tags = new[] { "PermitApplication" }, Summary = "LoadPermitApplicationPrimaryApplicantDetails")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadPermitApplicationPrimaryApplicantDetails(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("WorkPermitApprovalEndPoint"))
                {
                    var client1 = new WorkPermitApprovalService.WorkPermitApprovalServiceClient(channel1);
                    Empty empty = new Empty();
                    entPermitApplication lentPermitApplication = await client1.LoadPermitApplicationPrimaryApplicantDetailsAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region LoadPermitApplicationPrimaryApplicantDocuments

        [HttpPost]
        [Route("LoadPermitApplicationPrimaryApplicantDocuments")]
        [SwaggerOperation(Tags = new[] { "PermitApplication" }, Summary = "LoadPermitApplicationPrimaryApplicantDocuments")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadPermitApplicationPrimaryApplicantDocuments(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("WorkPermitApprovalEndPoint"))
                {
                    var client1 = new WorkPermitApprovalService.WorkPermitApprovalServiceClient(channel1);
                    Empty empty = new Empty();
                    entPermitApplication lentPermitApplication = await client1.LoadPermitApplicationPrimaryApplicantDocumentsAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region LoadPermitApplicationDependentDetails

        [HttpPost]
        [Route("LoadPermitApplicationDependentDetails")]
        [SwaggerOperation(Tags = new[] { "PermitApplication" }, Summary = "LoadPermitApplicationDependentDetails")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadPermitApplicationDependentDetails(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("WorkPermitApprovalEndPoint"))
                {
                    var client1 = new WorkPermitApprovalService.WorkPermitApprovalServiceClient(channel1);
                    Empty empty = new Empty();
                    entPermitApplication lentPermitApplication = await client1.LoadPermitApplicationDependentDetailsAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region LoadPermitApplicationEmploymentDetails

        [HttpPost]
        [Route("LoadPermitApplicationEmploymentDetails")]
        [SwaggerOperation(Tags = new[] { "PermitApplication" }, Summary = "LoadPermitApplicationEmploymentDetails")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadPermitApplicationEmploymentDetails(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("WorkPermitApprovalEndPoint"))
                {
                    var client1 = new WorkPermitApprovalService.WorkPermitApprovalServiceClient(channel1);
                    Empty empty = new Empty();
                    entPermitApplication lentPermitApplication = await client1.LoadPermitApplicationEmploymentDetailsAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region LoadPermitApplicationEmployerDetails

        [HttpPost]
        [Route("LoadPermitApplicationEmployerDetails")]
        [SwaggerOperation(Tags = new[] { "PermitApplication" }, Summary = "LoadPermitApplicationEmployerDetails")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadPermitApplicationEmployerDetails(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("WorkPermitApprovalEndPoint"))
                {
                    var client1 = new WorkPermitApprovalService.WorkPermitApprovalServiceClient(channel1);
                    Empty empty = new Empty();
                    entPermitApplication lentPermitApplication = await client1.LoadPermitApplicationEmployerDetailsAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region LoadPermitApplicationOverSeasEmployerDetails

        [HttpPost]
        [Route("LoadPermitApplicationOverSeasEmployerDetails")]
        [SwaggerOperation(Tags = new[] { "PermitApplication" }, Summary = "LoadPermitApplicationOverSeasEmployerDetails")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadPermitApplicationOverSeasEmployerDetails(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("WorkPermitApprovalEndPoint"))
                {
                    var client1 = new WorkPermitApprovalService.WorkPermitApprovalServiceClient(channel1);
                    Empty empty = new Empty();
                    entPermitApplication lentPermitApplication = await client1.LoadPermitApplicationOverSeasEmployerDetailsAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region LoadPermitApplicationRecommendationDetails

        [HttpPost]
        [Route("LoadPermitApplicationRecommendationDetails")]
        [SwaggerOperation(Tags = new[] { "PermitApplication" }, Summary = "LoadPermitApplicationRecommendationDetails")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadPermitApplicationRecommendationDetails(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("WorkPermitApprovalEndPoint"))
                {
                    var client1 = new WorkPermitApprovalService.WorkPermitApprovalServiceClient(channel1);
                    Empty empty = new Empty();
                    entPermitApplication lentPermitApplication = await client1.LoadPermitApplicationRecommendationDetailsAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region LoadPermitApplicationBorderInformationDetails

        [HttpPost]
        [Route("LoadPermitApplicationBorderInformationDetails")]
        [SwaggerOperation(Tags = new[] { "PermitApplication" }, Summary = "LoadPermitApplicationBorderInformationDetails")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadPermitApplicationBorderInformationDetails(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("WorkPermitApprovalEndPoint"))
                {
                    var client1 = new WorkPermitApprovalService.WorkPermitApprovalServiceClient(channel1);
                    Empty empty = new Empty();
                    entPermitApplication lentPermitApplication = await client1.LoadPermitApplicationBorderInformationDetailsAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region LoadPermitApplicationRequiredInfoAppealDetails

        [HttpPost]
        [Route("LoadPermitApplicationRequiredInfoAppealDetails")]
        [SwaggerOperation(Tags = new[] { "PermitApplication" }, Summary = "LoadPermitApplicationRequiredInfoAppealDetails")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadPermitApplicationRequiredInfoAppealDetails(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("WorkPermitApprovalEndPoint"))
                {
                    var client1 = new WorkPermitApprovalService.WorkPermitApprovalServiceClient(channel1);
                    Empty empty = new Empty();
                    entPermitApplication lentPermitApplication = await client1.LoadPermitApplicationRequiredInfoAppealDetailsAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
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
        [Route("PrintPermitLetter")]
        [SwaggerOperation(Tags = new[] { "PermitApplication" }, Summary = "PrintPermitLetter")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> PrintPermitLetter(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("WorkPermitApprovalEndPoint"))
                {
                    var client1 = new WorkPermitApprovalService.WorkPermitApprovalServiceClient(channel1);
                    Empty empty = new Empty();
                    entByteData lentByteData = await client1.PrintPermitLetterAsync(aentLongData, this.gRPCMetadata.metadata);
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

        #region Print Rejection Letter

        [HttpPost]
        [Route("PrintRejectionLetter")]
        [SwaggerOperation(Tags = new[] { "PermitApplication" }, Summary = "PrintRejectionLetter")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> PrintRejectionLetter(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("WorkPermitApprovalEndPoint"))
                {
                    var client1 = new WorkPermitApprovalService.WorkPermitApprovalServiceClient(channel1);
                    Empty empty = new Empty();
                    entByteData lentByteData = await client1.PrintRejectionLetterAsync(aentLongData, this.gRPCMetadata.metadata);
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

        #region UpdateStatusForPermitDetails

        [HttpPost]
        [Route("UpdateStatusForPermitDetails")]
        [SwaggerOperation(Tags = new[] { "WorkPermitApplication" }, Summary = "UpdateStatusForPermitDetails")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermit))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> UpdateStatusForPermitDetails(entPermit aentPermit)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("WorkPermitApprovalEndPoint"))
                {
                    var client1 = new WorkPermitApprovalService.WorkPermitApprovalServiceClient(channel1);
                    entPermit lentPermit = await client1.UpdateStatusForPermitDetailsAsync(aentPermit, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermit));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #endregion

        #region PermitApplicationRecommendation

        #region CreateNewPermitApplicationRecommendation

        [HttpPost]
        [Route("CreateNewPermitApplicationRecommendation")]
        [SwaggerOperation(Tags = new[] { "PermitApplication" }, Summary = "CreateNewPermitApplicationRecommendation")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplicationRecommendation))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewPermitApplicationRecommendation(entPassingParam aentPassingParam)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("WorkPermitApprovalEndPoint"))
                {
                    var client1 = new WorkPermitApprovalService.WorkPermitApprovalServiceClient(channel1);
                    entPermitApplicationRecommendation lentPermitApplicationRecommendation = await client1.CreateNewPermitApplicationRecommendationAsync(aentPassingParam, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplicationRecommendation));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region CreateNewPermitApplicationRecommendationOnhold

        [HttpGet]
        [Route("CreateNewPermitApplicationRecommendationOnhold")]
        [SwaggerOperation(Tags = new[] { "PermitApplication" }, Summary = "CreateNewPermitApplicationRecommendationOnhold")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplicationRecommendationOnhold))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewPermitApplicationRecommendationOnhold()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("WorkPermitApprovalEndPoint"))
                {
                    var client1 = new WorkPermitApprovalService.WorkPermitApprovalServiceClient(channel1);
                    Empty empty = new Empty();
                    entPermitApplicationRecommendationOnhold lentPermitApplicationRecommendationOnhold = await client1.CreateNewPermitApplicationRecommendationOnholdAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplicationRecommendationOnhold));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region CreateNewPermitApplicationRecommendationConditionalApprove

        [HttpGet]
        [Route("CreateNewPermitApplicationRecommendationConditionalApprove")]
        [SwaggerOperation(Tags = new[] { "PermitApplication" }, Summary = "CreateNewPermitApplicationRecommendationConditionalApprove")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplicationRecommendationConditionalApprove))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewPermitApplicationRecommendationConditionalApprove()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("WorkPermitApprovalEndPoint"))
                {
                    var client1 = new WorkPermitApprovalService.WorkPermitApprovalServiceClient(channel1);
                    Empty empty = new Empty();
                    entPermitApplicationRecommendationConditionalApprove lentPermitApplicationRecommendationConditionalApprove = await client1.CreateNewPermitApplicationRecommendationConditionalApproveAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplicationRecommendationConditionalApprove));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region LoadNextActionAndOfficerByRecommendationValue

        [HttpPost]
        [Route("LoadNextActionAndOfficerByRecommendationValue")]
        [SwaggerOperation(Tags = new[] { "PermitApplication" }, Summary = "LoadNextActionAndOfficerByRecommendationValue")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPassingParam))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadNextActionAndOfficerByRecommendationValue(entStringData aentStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("WorkPermitApprovalEndPoint"))
                {
                    var client1 = new WorkPermitApprovalService.WorkPermitApprovalServiceClient(channel1);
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

        #region SavePermitApplicationRecommendation

        [HttpPost]
        [Route("SavePermitApplicationRecommendation")]
        [SwaggerOperation(Tags = new[] { "PermitApplication" }, Summary = "SavePermitApplicationRecommendation")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SavePermitApplicationRecommendation(entPermitApplicationRecommendation aentPermitApplicationRecommendation)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("WorkPermitApprovalEndPoint"))
                {
                    var client1 = new WorkPermitApprovalService.WorkPermitApprovalServiceClient(channel1);
                    entPermitApplication lentPermitApplication = await client1.SavePermitApplicationRecommendationAsync(aentPermitApplicationRecommendation, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region DeletePermitApplicationRecommendationDocument

        [HttpPost]
        [Route("DeletePermitApplicationRecommendationDocument")]
        [SwaggerOperation(Tags = new[] { "PermitApplication" }, Summary = "DeletePermitApplicationRecommendationDocument")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplicationRecommendationDocumentList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> DeletePermitApplicationRecommendationDocument(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("WorkPermitApprovalEndPoint"))
                {
                    var client1 = new WorkPermitApprovalService.WorkPermitApprovalServiceClient(channel1);
                    entPermitApplicationRecommendationDocumentList lentPermitApplicationRecommendationDocumentList = await client1.DeletePermitApplicationRecommendationDocumentAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplicationRecommendationDocumentList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #endregion

        #region PermitApplicationAssignedOfficerHistory

        #region CheckWhetherLoggedinUserisHigherOfficer

        [HttpPost]
        [Route("CheckWhetherLoggedinUserisHigherOfficer")]
        [SwaggerOperation(Tags = new[] { "PermitApplication" }, Summary = "CheckWhetherLoggedinUserisHigherOfficer")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplicationAssignedOfficerHistory))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CheckWhetherLoggedinUserisHigherOfficer(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("WorkPermitApprovalEndPoint"))
                {
                    var client1 = new WorkPermitApprovalService.WorkPermitApprovalServiceClient(channel1);
                    Empty empty = new Empty();
                    entPermitApplicationAssignedOfficerHistory lentPermitApplicationAssignedOfficerHistory = await client1.CheckWhetherLoggedinUserisHigherOfficerAsync(aentLongData, this.gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplicationAssignedOfficerHistory));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region CreateNewPermitApplicationAssignedOfficerHistory

        [HttpPost]
        [Route("CreateNewPermitApplicationAssignedOfficerHistory")]
        [SwaggerOperation(Tags = new[] { "PermitApplication" }, Summary = "CreateNewPermitApplicationAssignedOfficerHistory")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplicationAssignedOfficerHistory))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewPermitApplicationAssignedOfficerHistory(entPermitApplicationAssignedOfficerHistory aentPermitApplicationAssignedOfficerHistory)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("WorkPermitApprovalEndPoint"))
                {
                    var client1 = new WorkPermitApprovalService.WorkPermitApprovalServiceClient(channel1);
                    entPermitApplicationAssignedOfficerHistory lentPermitApplicationAssignedOfficerHistory = await client1.CreatePermitApplicationAssignedOfficerHistoryAsync(aentPermitApplicationAssignedOfficerHistory, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplicationAssignedOfficerHistory));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region SavePermitApplicationHigherOfficerManualAssign

        [HttpPost]
        [Route("SavePermitApplicationHigherOfficerManualAssign")]
        [SwaggerOperation(Tags = new[] { "PermitApplication" }, Summary = "SavePermitApplicationHigherOfficerManualAssign")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SavePermitApplicationHigherOfficerManualAssign(entPermitApplicationAssignedOfficerHistory aentPermitApplicationAssignedOfficerHistory)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("WorkPermitApprovalEndPoint"))
                {
                    var client1 = new WorkPermitApprovalService.WorkPermitApprovalServiceClient(channel1);
                    entPermitApplication lentPermitApplication = await client1.SavePermitApplicationHigherOfficerManualAssignAsync(aentPermitApplicationAssignedOfficerHistory, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region SavePermitApplicationAssignedOfficerHistoryManualAssign

        [HttpPost]
        [Route("SavePermitApplicationAssignedOfficerHistoryManualAssign")]
        [SwaggerOperation(Tags = new[] { "PermitApplication" }, Summary = "SavePermitApplicationAssignedOfficerHistoryManualAssign")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SavePermitApplicationAssignedOfficerHistoryManualAssign(entPermitApplicationAssignedOfficerHistory aentPermitApplicationAssignedOfficerHistory)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("WorkPermitApprovalEndPoint"))
                {
                    var client1 = new WorkPermitApprovalService.WorkPermitApprovalServiceClient(channel1);
                    entPermitApplication lentPermitApplication = await client1.SavePermitApplicationAssignedOfficerManualAssignAsync(aentPermitApplicationAssignedOfficerHistory, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region SavePermitApplicationAssignedOfficerHistorySelfAssign

        [HttpPost]
        [Route("SavePermitApplicationAssignedOfficerHistorySelfAssign")]
        [SwaggerOperation(Tags = new[] { "PermitApplication" }, Summary = "SavePermitApplicationAssignedOfficerHistorySelfAssign")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SavePermitApplicationAssignedOfficerHistorySelfAssign(entPermitApplicationAssignedOfficerHistory aentPermitApplicationAssignedOfficerHistory)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("WorkPermitApprovalEndPoint"))
                {
                    var client1 = new WorkPermitApprovalService.WorkPermitApprovalServiceClient(channel1);
                    entPermitApplication lentPermitApplication = await client1.SavePermitApplicationAssignedOfficerSelfAssignAsync(aentPermitApplicationAssignedOfficerHistory, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #endregion



        #region PermitApplicationRecommendationCustomerResponseDocumentDetail

        #region OpenPermitApplicationRecommendationCustomerResponseDocumentDetail

        [HttpPost]
        [Route("OpenPermitApplicationRecommendationCustomerResponseDocumentDetail")]
        [SwaggerOperation(Tags = new[] { "WorkPermitApplication" }, Summary = "OpenPermitApplicationRecommendationCustomerResponseDocumentDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplicationRecommendationCustomerResponseDocumentDetail))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenPermitApplicationRecommendationCustomerResponseDocumentDetail(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("WorkPermitApprovalEndPoint"))
                {
                    var client1 = new WorkPermitApprovalService.WorkPermitApprovalServiceClient(channel1);
                    entPermitApplicationRecommendationCustomerResponseDocumentDetail lentPermitApplicationRecommendationCustomerResponseDocumentDetail = await client1.OpenPermitApplicationRecommendationCustomerResponseDocumentDetailAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplicationRecommendationCustomerResponseDocumentDetail));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region SavePermitApplicationRecommendationCustomerResponseDocumentDetail

        [HttpPost]
        [Route("SavePermitApplicationRecommendationCustomerResponseDocumentDetail")]
        [SwaggerOperation(Tags = new[] { "WorkPermitApplication" }, Summary = "SavePermitApplicationRecommendationCustomerResponseDocumentDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplicationRecommendationCustomerResponseDocumentDetailList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SavePermitApplicationRecommendationCustomerResponseDocumentDetail(entPermitApplicationRecommendationCustomerResponseDocumentDetail aentPermitApplicationRecommendationCustomerResponseDocumentDetail)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("WorkPermitApprovalEndPoint"))
                {
                    var client1 = new WorkPermitApprovalService.WorkPermitApprovalServiceClient(channel1);
                    entPermitApplicationRecommendationCustomerResponseDocumentDetailList lentPermitApplicationRecommendationCustomerResponseDocumentDetailList = await client1.SavePermitApplicationRecommendationCustomerResponseDocumentDetailAsync(aentPermitApplicationRecommendationCustomerResponseDocumentDetail, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplicationRecommendationCustomerResponseDocumentDetailList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #endregion

        #region WorkPermit

        #region WorkPermitApplicationDocumentsDetail

        #region OpenWorkPermitApplicationDocumentsDetail

        [HttpPost]
        [Route("OpenWorkPermitApplicationDocumentsDetail")]
        [SwaggerOperation(Tags = new[] { "WorkPermitApplication" }, Summary = "OpenWorkPermitApplicationDocumentsDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entWorkPermitApplicationDocumentsDetail))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenWorkPermitApplicationDocumentsDetail(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("WorkPermitApprovalEndPoint"))
                {
                    var client1 = new WorkPermitApprovalService.WorkPermitApprovalServiceClient(channel1);
                    entWorkPermitApplicationDocumentsDetail lentWorkPermitApplicationDocumentsDetail = await client1.OpenWorkPermitApplicationDocumentsDetailAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentWorkPermitApplicationDocumentsDetail));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region SaveWorkPermitApplicationDocumentsDetail

        [HttpPost]
        [Route("SaveWorkPermitApplicationDocumentsDetail")]
        [SwaggerOperation(Tags = new[] { "WorkPermitApplication" }, Summary = "SaveWorkPermitApplicationDocumentsDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entWorkPermitApplicationDocumentsDetailList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveWorkPermitApplicationDocumentsDetail(entWorkPermitApplicationDocumentsDetail aentWorkPermitApplicationDocumentsDetail)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("WorkPermitApprovalEndPoint"))
                {
                    var client1 = new WorkPermitApprovalService.WorkPermitApprovalServiceClient(channel1);
                    entWorkPermitApplicationDocumentsDetailList lentWorkPermitApplicationDocumentsDetailList = await client1.SaveWorkPermitApplicationDocumentsDetailAsync(aentWorkPermitApplicationDocumentsDetail, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentWorkPermitApplicationDocumentsDetailList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #endregion

        #region WorkPermitPrimaryApplicantDetail

        #region SaveWorkPermitPrimaryApplicantDetail

        [HttpPost]
        [Route("SaveWorkPermitPrimaryApplicantDetail")]
        [SwaggerOperation(Tags = new string[] { "PermitApplication" }, Summary = "SaveWorkPermitPrimaryApplicantDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entWorkPermitApplicationPrimaryApplicantDetail))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveWorkPermitPrimaryApplicantDetail(entWorkPermitApplicationPrimaryApplicantDetail aentWorkPermitApplicationPrimaryApplicantDetail)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("WorkPermitApprovalEndPoint"))
                {
                    Empty empty = new Empty();
                    var client = new WorkPermitApprovalService.WorkPermitApprovalServiceClient(channel1);
                    entWorkPermitApplicationPrimaryApplicantDetail response = await client.SaveWorkPermitPrimaryApplicantDetailAsync(aentWorkPermitApplicationPrimaryApplicantDetail, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(response));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }

        #endregion

        #endregion

        #region WorkPermitPrimaryApplicantDependentDetail

        #region SaveWorkPermitPrimaryApplicantDependentDetail

        [HttpPost]
        [Route("SaveWorkPermitApplicationPrimaryApplicantDependentsDetail")]
        [SwaggerOperation(Tags = new string[] { "PermitApplication" }, Summary = "SaveWorkPermitApplicationPrimaryApplicantDependentsDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveWorkPermitApplicationPrimaryApplicantDependentsDetail(entWorkPermitApplicationPrimaryApplicantDependentsDetail aentWorkPermitApplicationPrimaryApplicantDependentsDetail)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("WorkPermitApprovalEndPoint"))
                {
                    Empty empty = new Empty();
                    var client = new WorkPermitApprovalService.WorkPermitApprovalServiceClient(channel1);
                    entPermitApplication response = await client.SaveWorkPermitApplicationPrimaryApplicantDependentsDetailAsync(aentWorkPermitApplicationPrimaryApplicantDependentsDetail, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(response));
                }                
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }

        #endregion

        #endregion

        #region EmploymentDetail

        #region SaveWorkPermitPrimaryApplicantPositionDetail

        [HttpPost]
        [Route("SaveWorkPermitPrimaryApplicantPositionDetail")]
        [SwaggerOperation(Tags = new string[] { "PermitApplication" }, Summary = "SaveWorkPermitPrimaryApplicantPositionDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entWorkPermitApplicationPrimaryApplicantPositionDetail))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveWorkPermitPrimaryApplicantPositionDetail(entWorkPermitApplicationPrimaryApplicantPositionDetail aentWorkPermitApplicationPrimaryApplicantDetail)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("WorkPermitApprovalEndPoint"))
                {
                    Empty empty = new Empty();
                    var client = new WorkPermitApprovalService.WorkPermitApprovalServiceClient(channel1);
                    entWorkPermitApplicationPrimaryApplicantPositionDetail response = await client.SaveEmployementPositionDetailAsync(aentWorkPermitApplicationPrimaryApplicantDetail, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(response));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }

        #endregion

        #endregion

        #endregion

        #endregion

        #region Payment And Receipt

        [HttpGet]
        [Route("CreatePaymentVerificationSearch")]
        [SwaggerOperation(Tags = new string[] { "PaymentTransaction" }, Summary = "CreatePaymentVerificationSearch")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entSearchPaymentVerification))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreatePaymentVerificationSearch()
        {
            try
            {
                using var channel = gRPCChannel.GetChannel("PaymentServiceEndPoint");
                Empty empty = new Empty();
                var client = new PaymentEntityService.PaymentService.PaymentServiceClient(channel);
                entSearchPaymentVerification response = await client.CreatePaymentVerificationSearchAsync(empty,gRPCMetadata.metadata);
                return await Task.FromResult(this.GetResponse(response));
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }

        [HttpPost]
        [Route("SearchPaymentVerification")]
        [SwaggerOperation(Tags = new string[] { "PaymentTransaction" }, Summary = "SearchPaymentVerification")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPaymentVerificationResultSet))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SearchPaymentVerification(entSearchPaymentVerification request)
        {
            try
            {
                using var channel = gRPCChannel.GetChannel("PaymentServiceEndPoint");
                var client = new PaymentEntityService.PaymentService.PaymentServiceClient(channel);
                entPaymentVerificationResultSet response = await client.SearchPaymentVerificationAsync(request, gRPCMetadata.metadata);
                return await Task.FromResult(this.GetResponse(response));
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }

        [HttpPost]
        [Route("SaveOfflinePaymentTransaction")]
        [SwaggerOperation(Tags = new string[] { "PaymentTransaction" }, Summary = "SaveOfflinePaymentTransaction")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entOfflinePaymentTransaction))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveOfflinePaymentTransaction(entOfflinePaymentTransaction request)
        {
            try
            {
                using var channel = gRPCChannel.GetChannel("PaymentServiceEndPoint");
                Empty empty = new Empty();
                var client = new PaymentEntityService.PaymentService.PaymentServiceClient(channel);
                entOfflinePaymentTransaction response = await client.SaveOfflinePaymentTransactionAsync(request, gRPCMetadata.metadata);
                return await Task.FromResult(this.GetResponse(response));
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }


        [HttpPost]
        [Route("OpenOfflinePaymentTransaction")]
        [SwaggerOperation(Tags = new string[] { "PaymentTransaction" }, Summary = "OpenOfflinePaymentTransaction")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entOfflinePaymentTransaction))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenOfflinePaymentTransaction(entLongData request)
        {
            try
            {
                using var channel = gRPCChannel.GetChannel("PaymentServiceEndPoint");
                Empty empty = new Empty();
                var client = new PaymentEntityService.PaymentService.PaymentServiceClient(channel);
                entOfflinePaymentTransaction response = await client.OpenOfflinePaymentTransactionAsync(request, gRPCMetadata.metadata);
                return await Task.FromResult(this.GetResponse(response));
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }


        [HttpPost]
        [Route("GeneratePaymentTransactionReceipt")]
        [SwaggerOperation(Tags = new[] { "PaymentTransaction" }, Summary = "GeneratePaymentTransactionReceipt")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> GeneratePaymentTransactionReceipt(entLongStringData aentLongStringData)
        {
            try
            {
                using var channel = gRPCChannel.GetChannel("PaymentServiceEndPoint");
                Empty empty = new Empty();
                var client = new PaymentEntityService.PaymentService.PaymentServiceClient(channel);
                entByteData lentByteData = await client.GeneratePaymentTransactionReceiptAsync(aentLongStringData, gRPCMetadata.metadata);
                if (lentByteData.ByteData != null)
                {
                    HttpContext.Response.Headers.Add("Content-Disposition", "attachment; filename=" + lentByteData.FileName);
                    HttpContext.Response.Headers.Add("Access-Control-Expose-Headers", "Content-Disposition");
                    MemoryStream ms = new MemoryStream(lentByteData.ByteData.ToByteArray());
                    return await Task.FromResult(new FileStreamResult(ms, "application/pdf"));
                }
                return null;
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpGet]
        [Route("GetPaymentInitialData")]
        [SwaggerOperation(Tags = new[] { "PaymentTransaction" }, Summary = "GetPaymentInitialData")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDDLData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> GetPaymentInitialData()
        {
            try
            {
                using var channel = gRPCChannel.GetChannel("PaymentServiceEndPoint");
                Empty empty = new Empty();
                var client = new PaymentEntityService.PaymentService.PaymentServiceClient(channel);
                entDDLData response = await client.GetPaymentInitialDataAsync(empty, gRPCMetadata.metadata);
                return await Task.FromResult(this.GetResponse(response));
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }

        [HttpGet]
        [Route("CreatePermitApplicationPaymentReceiptSearch")]
        [SwaggerOperation(Tags = new[] { "PaymentTransaction" }, Summary = "CreatePermitApplicationPaymentReceiptSearch")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entSearchPermitApplicationPaymentReceipt))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreatePermitApplicationReceiptPaymentSearch()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("PaymentServiceEndPoint"))
                {
                    var client = new PaymentEntityService.PaymentService.PaymentServiceClient(channel1);
                    Empty empty = new Empty();
                    entSearchPermitApplicationPaymentReceipt lentSearchPermitApplicationPayment = await client.CreatePermitApplicationPaymentReceiptSearchAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentSearchPermitApplicationPayment));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("SearchPermitApplicationPaymentReceipt")]
        [SwaggerOperation(Tags = new[] { "PaymentTransaction" }, Summary = "SearchPermitApplicationPaymentReceipt")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplicationPaymentReceiptResultSet))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SearchPermitApplicationPaymentReceipt(entSearchPermitApplicationPaymentReceipt aentSearchPermitApplicationPaymentReceipt)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("PaymentServiceEndPoint"))
                {
                    var client = new PaymentEntityService.PaymentService.PaymentServiceClient(channel1);
                    Empty empty = new Empty();
                    entPermitApplicationPaymentReceiptResultSet lentPermitApplicationPaymentReceiptResultSet = await client.SearchPermitApplicationPaymentReceiptAsync(aentSearchPermitApplicationPaymentReceipt, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplicationPaymentReceiptResultSet));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }



        [HttpPost]
        [Route("ViewDocumentFile")]
        [SwaggerOperation(Tags = new[] { "InternalCommon" }, Summary = "ViewDocumentFile")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ViewDocumentFile(entLongData aentlongdata)
        {
            try
            {
                entByteData Response = new entByteData();
                using (var channel1 = gRPCChannel.GetChannel("MasterServiceEndPoint"))
                {
                    var client1 = new MasterService.MasterServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    Response = await client1.ViewDocumentFileAsync(aentlongdata, gRPCMetadata.metadata);
                    if (Response.ByteData != null)
                    {
                        MemoryStream ms = new MemoryStream(Response.ByteData.ToByteArray());
                        return await Task.FromResult(new FileStreamResult(ms, Response.ContentType));
                    }
                    return await Task.FromResult(this.GetResponse(Response));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        [HttpPost]
        [Route("LoadPaymentReceiptForAlter")]
        [SwaggerOperation(Tags = new[] { "PaymentReceipt" }, Summary = "LoadPaymentReceiptForAlter")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entReceipt))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadPaymentReceiptForAlter(entLongData request)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("PaymentServiceEndPoint"))
                {
                    var client = new PaymentEntityService.PaymentService.PaymentServiceClient(channel1);
                    entReceipt response = await client.LoadPaymentReceiptForAlterAsync(request, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(response));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpGet]
        [Route("GetListOfPermitApplicationNo")]
        [SwaggerOperation(Tags = new[] { "PaymentReceipt" }, Summary = "GetListOfPermitApplicationNo")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDDL))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> GetListOfPermitApplicationNo()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("PaymentServiceEndPoint"))
                {
                    var client = new PaymentEntityService.PaymentService.PaymentServiceClient(channel1);
                    entDDL response = await client.GetListOfPermitApplicationNoAsync(new Google.Protobuf.WellKnownTypes.Empty(), gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(response));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("AlterPermitApplicationPaymentReceipt")]
        [SwaggerOperation(Tags = new[] { "PaymentReceipt" }, Summary = "AlterPermitApplicationPaymentReceipt")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entReceipt))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> AlterPermitApplicationPaymentReceipt(entReceipt request)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("PaymentServiceEndPoint"))
                {
                    var client = new PaymentEntityService.PaymentService.PaymentServiceClient(channel1);
                    entReceipt response = await client.AlterPermitApplicationPaymentReceiptAsync(request, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(response));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }
        [HttpGet]
        [Route("CreateOfflinePaymentTransaction")]
        [SwaggerOperation(Tags = new string[] { "OfflinePaymentTransaction" }, Summary = "CreateOfflinePaymentTransaction")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entOfflinePaymentTransaction))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateOfflinePaymentTransaction()
        {
            try
            {
                using var channel = gRPCChannel.GetChannel("PaymentServiceEndPoint");
                var client = new PaymentService.PaymentServiceClient(channel);
                Empty lempty = new Empty();
                entOfflinePaymentTransaction response = await client.CreateOfflinePaymentTransactionAsync(lempty, gRPCMetadata.metadata);
                return await Task.FromResult(this.GetResponse(response));
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }
        [HttpPost]
        [Route("LoadPermitApplicationPaymentDetails")]
        [SwaggerOperation(Tags = new[] { "OfflinePaymentTransaction" }, Summary = "LoadPermitApplicationPaymentDetails")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplicationPaymentDetails))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadPermitApplicationPaymentDetails(entLongData request)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("PaymentServiceEndPoint"))
                {
                    var client1 = new PaymentEntityService.PaymentService.PaymentServiceClient(channel1);
                    Empty empty = new Empty();
                    entPermitApplicationPaymentDetails response = await client1.LoadPermitApplicationPaymentDetailsAsync(request, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(response));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        // Online Payment Verification

        [HttpGet]
        [Route("CreateNewOnlinePaymentVerificationSearch")]
        [SwaggerOperation(Tags = new[] { "OnlinePaymentTransaction" }, Summary = "CreateNewOnlinePaymentVerificationSearch")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entOnlinePaymentVerificationSearch))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewOnlinePaymentVerificationSearch()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("PaymentServiceEndPoint"))
                {
                    var client1 = new PaymentEntityService.PaymentService.PaymentServiceClient(channel1);
                    entOnlinePaymentVerificationSearch response = await client1.CreateNewOnlinePaymentVerificationSearchAsync(new Google.Protobuf.WellKnownTypes.Empty(), gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(response));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("SearchOnlinePaymentVerification")]
        [SwaggerOperation(Tags = new[] { "OnlinePaymentTransaction" }, Summary = "SearchOnlinePaymentVerification")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entOnlinePaymentVerificationSearchResult))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SearchOnlinePaymentVerification(entOnlinePaymentVerificationSearch request)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("PaymentServiceEndPoint"))
                {
                    var client1 = new PaymentEntityService.PaymentService.PaymentServiceClient(channel1);
                    entOnlinePaymentVerificationSearchResult response = await client1.SearchOnlinePaymentVerificationAsync(request, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(response));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("VerifyOnlinePaymentTransaction")]
        [SwaggerOperation(Tags = new[] { "OnlinePaymentTransaction" }, Summary = "VerifyOnlinePaymentTransaction")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> VerifyOnlinePaymentTransaction(entLongStringData request)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("PaymentServiceEndPoint"))
                {
                    var client1 = new PaymentEntityService.PaymentService.PaymentServiceClient(channel1);
                    entStringData response = await client1.VerifyOnlinePaymentTransactionAsync(request, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(response));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region IBMS Integration

        [HttpPost]
        [Route("GetControversialList")]
        [SwaggerOperation(Tags = new[] { "IBMS" }, Summary = "GetControversialList")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entGetActiveControversiallist))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> GetControversialList(entGetActiveControversiallistInput aentGetActiveControversiallistInput)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("WorkPermitApprovalEndPoint"))
                {
                    var client1 = new WorkPermitApprovalService.WorkPermitApprovalServiceClient(channel1);
                    Empty empty = new Empty();
                    entGetActiveControversiallist lentGetActiveControversiallist = await client1.GetControversialListAsync(aentGetActiveControversiallistInput, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentGetActiveControversiallist));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("GetTravelHistory")]
        [SwaggerOperation(Tags = new[] { "IBMS" }, Summary = "GetTravelHistory")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entTravelhistory))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> GetTravelHistory(entTravelhistoryInput aentTravelhistoryInput)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("WorkPermitApprovalEndPoint"))
                {
                    var client1 = new WorkPermitApprovalService.WorkPermitApprovalServiceClient(channel1);
                    Empty empty = new Empty();
                    entTravelhistory lentTravelhistory = await client1.GetTravelHistoryAsync(aentTravelhistoryInput, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentTravelhistory));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("GetPermitDetails")]
        [SwaggerOperation(Tags = new[] { "IBMS" }, Summary = "GetPermitDetails")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitInfo))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> GetPermitDetails(entPermitInfoInput aentPermitInfoInput)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("WorkPermitApprovalEndPoint"))
                {
                    var client1 = new WorkPermitApprovalService.WorkPermitApprovalServiceClient(channel1);
                    Empty empty = new Empty();
                    entPermitInfo lentPermitInfo = await client1.GetPermitDetailsAsync(aentPermitInfoInput, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitInfo));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        [HttpPost]
        [Route("GetPassportList")]
        [SwaggerOperation(Tags = new[] { "IBMS" }, Summary = "GetPassportList")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entGetListOfPassportInfo))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> GetPassportList(entGetListOfPassportInfoInput aentGetListOfPassportInfoInput)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("WorkPermitApprovalEndPoint"))
                {
                    var client1 = new WorkPermitApprovalService.WorkPermitApprovalServiceClient(channel1);
                    Empty empty = new Empty();
                    entGetListOfPassportInfo lentGetListOfPassportInfo = await client1.GetPassportListAsync(aentGetListOfPassportInfoInput, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentGetListOfPassportInfo));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }



        [HttpPost]
        [Route("CheckifPersonLeftCountry")]
        [SwaggerOperation(Tags = new[] { "IBMS" }, Summary = "CheckifPersonLeftCountry")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entLastTravelRecord))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CheckifPersonLeftCountry(entLastTravelRecordInput aentLastTravelRecordInput)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("WorkPermitApprovalEndPoint"))
                {
                    var client1 = new WorkPermitApprovalService.WorkPermitApprovalServiceClient(channel1);
                    Empty empty = new Empty();
                    entLastTravelRecord lentLastTravelRecord = await client1.CheckifPersonLeftCountryAsync(aentLastTravelRecordInput, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentLastTravelRecord));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        //[HttpPost]
        //[Route("CreatePermit")]
        //[SwaggerOperation(Tags = new[] { "IBMS" }, Summary = "CreatePermit")]
        //[ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entCreatePermit))]
        //[ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        //public async Task<IActionResult> CreatePermit(entCreatePermitInput aentCreatePermitInput)
        //{
        //    try
        //    {
        //        using (var channel1 = gRPCChannel.GetChannel("WorkPermitApprovalEndPoint"))
        //        {
        //            var client1 = new WorkPermitApprovalService.WorkPermitApprovalServiceClient(channel1);
        //            Empty empty = new Empty();
        //            entCreatePermit lentCreatePermit = await client1.CreatePermitAsync(aentCreatePermitInput, gRPCMetadata.metadata);
        //            return await Task.FromResult(this.GetResponse(lentCreatePermit));
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return await Task.FromResult(this.GetErrorMessage(ex));
        //    }
        //}
        #endregion

        #region DownloadWorkPermitSearchScreenResultData 


        [HttpPost]
        [Route("DownloadWorkPermitSearchScreenResultData")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        [SwaggerOperation(Tags = new[] { "PermitApplication / Common " }, Summary = "DownloadWorkPermitSearchScreenResultData")]

        public async Task<IActionResult> DownloadWorkPermitSearchScreenResultData(entPermitApplicationSearch arequest)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("WorkPermitApprovalEndPoint"))
                {
                    _WorkPermitApprovalServiceClient = new WorkPermitApprovalService.WorkPermitApprovalServiceClient(channel1);
                    entByteData lentByteData = await _WorkPermitApprovalServiceClient.DownloadWorkPermitSearchScreenResultDataAsync(arequest, gRPCMetadata.metadata);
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

        #region DownloadWorkPermitApplicationSearchScreenResultData 


        [HttpPost]
        [Route("DownloadWorkPermitApplicationSearchScreenResultData")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        [SwaggerOperation(Tags = new[] { "PermitApplication / Common " }, Summary = "DownloadWorkPermitApplicationSearchScreenResultData")]

        public async Task<IActionResult> DownloadWorkPermitApplicationSearchScreenResultData(entPermitApplicationSearch arequest)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("WorkPermitApprovalEndPoint"))
                {
                    _WorkPermitApprovalServiceClient = new WorkPermitApprovalService.WorkPermitApprovalServiceClient(channel1);
                    entByteData lentByteData = await _WorkPermitApprovalServiceClient.DownloadWorkPermitApplicationSearchScreenResultDataAsync(arequest, gRPCMetadata.metadata);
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

        #region SearchScreenPermitApplication

        [HttpPost]
        [Route("SearchScreenPermitApplication")]
        [SwaggerOperation(Tags = new[] { "PermitApplication" }, Summary = "SearchScreenPermitApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplicationSearchResult))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SearchScreenPermitApplication(entPermitApplicationSearch aentPermitApplicationSearch)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("WorkPermitApprovalEndPoint"))
                {
                    var client1 = new WorkPermitApprovalService.WorkPermitApprovalServiceClient(channel1);
                    entPermitApplicationSearchResult lentPermitApplicationSearchResult = await client1.SearchScreenPermitApplicationAsync(aentPermitApplicationSearch, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplicationSearchResult));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region DeletePermitApplicationWithAllChilds

        [HttpPost]
        [Route("DeletePermitApplicationWithAllChilds")]
        [SwaggerOperation(Tags = new[] { "PermitApplication" }, Summary = "DeletePermitApplicationWithAllChilds")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> DeletePermitApplicationWithAllChilds(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("WorkPermitApprovalEndPoint"))
                {
                    var client1 = new WorkPermitApprovalService.WorkPermitApprovalServiceClient(channel1);
                    Empty empty = new Empty();
                    entPermitApplication lentPermitApplication = await client1.DeletePermitApplicationWithAllChildsAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region DownloadPermitApplicationSearchScreenResultData 


        [HttpPost]
        [Route("DownloadPermitApplicationSearchScreenResultData")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        [SwaggerOperation(Tags = new[] { "PermitApplication / Common " }, Summary = "DownloadPermitApplicationSearchScreenResultData")]

        public async Task<IActionResult> DownloadPermitApplicationSearchScreenResultData(entPermitApplicationSearch arequest)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("WorkPermitApprovalEndPoint"))
                {
                    _WorkPermitApprovalServiceClient = new WorkPermitApprovalService.WorkPermitApprovalServiceClient(channel1);
                    entByteData lentByteData = await _WorkPermitApprovalServiceClient.DownloadPermitApplicationSearchScreenResultDataAsync(arequest, gRPCMetadata.metadata);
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

        #region LoadPermitApplicationAdditonalInfoDetails 


        [HttpPost]
        [Route("LoadPermitApplicationAdditonalInfoDetails")]
        [SwaggerOperation(Tags = new[] { "PermitApplication" }, Summary = "LoadPermitApplicationAdditonalInfoDetails")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadPermitApplicationAdditonalInfoDetails(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("WorkPermitApprovalEndPoint"))
                {
                    var client1 = new WorkPermitApprovalService.WorkPermitApprovalServiceClient(channel1);
                    Empty empty = new Empty();
                    entPermitApplication lentPermitApplication = await client1.LoadPermitApplicationAdditonalInfoDetailsAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }



        #endregion

        #region LoadPreviousPermitApplication 


        [HttpPost]
        [Route("LoadPreviousPermitApplication")]
        [SwaggerOperation(Tags = new[] { "PermitApplication" }, Summary = "LoadPreviousPermitApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplicationList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadPreviousPermitApplication(entPreviousApplicationInput aentPreviousApplicationInput)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("WorkPermitApprovalEndPoint"))
                {
                    var client1 = new WorkPermitApprovalService.WorkPermitApprovalServiceClient(channel1);
                    Empty empty = new Empty();
                    entPermitApplicationList lentPermitApplicationList = await client1.LoadPreviousApplicationAsync(aentPreviousApplicationInput, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplicationList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }



        #endregion

        [HttpPost]
        [Route("LoadPermitApplicationPIUpliftDocumentDetails")]
        [SwaggerOperation(Tags = new[] { "PermitApplication" }, Summary = "LoadPermitApplicationPIUpliftDocumentDetails")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadPermitApplicationPIUpliftDocumentDetails(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("WorkPermitApprovalEndPoint"))
                {
                    var client1 = new WorkPermitApprovalService.WorkPermitApprovalServiceClient(channel1);
                    Empty empty = new Empty();
                    entPermitApplication lentPermitApplication = await client1.LoadPermitApplicationPIUpliftDocumentDetailsAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("RemoveValidationForAppealApplicationSubmit")]
        [SwaggerOperation(Tags = new[] { "PermitApplication" }, Summary = "RemoveValidationForAppealApplicationSubmit")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> RemoveValidationForAppealApplicationSubmit(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("WorkPermitApprovalEndPoint"))
                {
                    var client1 = new WorkPermitApprovalService.WorkPermitApprovalServiceClient(channel1);
                    Empty empty = new Empty();
                    entPermitApplication lentPermitApplication = await client1.RemoveValidationForAppealApplicationSubmitAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("ValidationForAppealApplicationSubmit")]
        [SwaggerOperation(Tags = new[] { "PermitApplication" }, Summary = "ValidationForAppealApplicationSubmit")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ValidationForAppealApplicationSubmit(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("WorkPermitApprovalEndPoint"))
                {
                    var client1 = new WorkPermitApprovalService.WorkPermitApprovalServiceClient(channel1);
                    Empty empty = new Empty();
                    entStringData lentStringData = await client1.ValidationForAppealApplicationSubmitAsync(aentLongData, gRPCMetadata.metadata);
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
