using ApplicationEntity;
using Galaxy.APIUtility;
using Google.Protobuf.WellKnownTypes;
using ITGCommonServiceContract;
using Microsoft.AspNetCore.Mvc;
using PaymentEntityService;
using Swashbuckle.AspNetCore.Annotations;
using static ApplicationEntity.InvestorPermitService;

namespace InternalPortalAPI
{
    [ApiController]
    [Route("InternalPortal/InvestorPermitApplication")]
    public class InvestorPermitApplicationController : ControllerBase
    {
        private readonly IHttpContextAccessor _context;
        private readonly string Token;
        private gRPCMetadata gRPCMetadata;
        private InvestorPermitService.InvestorPermitServiceClient? _InvestorPermitServiceClient = null;

        public InvestorPermitApplicationController(IHttpContextAccessor context)
        {
            Token = context.HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            this.gRPCMetadata = new gRPCMetadata(Token);
        }

        #region ChangeInvestorPermitApplicationRecommendation

        [HttpPost]
        [Route("ChangeInvestorPermitApplicationRecommendation")]
        [SwaggerOperation(Tags = new[] { "PermitApplication" }, Summary = "ChangeInvestorPermitApplicationRecommendation")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ChangeInvestorPermitApplicationRecommendation(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InvestorPermitApprovalEndPoint"))
                {
                    var client = new InvestorPermitService.InvestorPermitServiceClient(channel1);
                    Empty empty = new Empty();
                    entPermitApplication lentPermitApplication = await client.ChangeInvestorPermitApplicationRecommendationAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region OpenInvestorPermitApplicationWithAllChilds
        [HttpPost]
        [Route("OpenInvestorPermitApplicationWithAllChilds")]
        [SwaggerOperation(Tags = new string[] { "InvestorPermitApplication" }, Summary = "OpenInvestorPermitApplicationWithAllChilds")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenInvestorPermitApplicationWithAllChilds(entLongData request)
        {
            try
            {
                using var channel = gRPCChannel.GetChannel("InvestorPermitApprovalEndPoint");
                Empty empty = new Empty();
                var client = new InvestorPermitService.InvestorPermitServiceClient(channel);
                entPermitApplication response = await client.OpenInvestorPermitApplicationWithAllChildsAsync(request, gRPCMetadata.metadata);
                return await Task.FromResult(this.GetResponse(response));
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }
        #endregion

        #region LoadInvesterPermitApplicationPrimaryApplicantDetails
        [HttpPost]
        [Route("LoadInvesterPermitApplicationPrimaryApplicantDetails")]
        [SwaggerOperation(Tags = new string[] { "InvestorPermitApplication" }, Summary = "LoadInvesterPermitApplicationPrimaryApplicantDetails")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadInvesterPermitApplicationPrimaryApplicantDetails(entPermitApplication aentPermitApplication)
        {
            try
            {
                using var channel = gRPCChannel.GetChannel("InvestorPermitApprovalEndPoint");
                Empty empty = new Empty();
                var client = new InvestorPermitService.InvestorPermitServiceClient(channel);
                entPermitApplication response = await client.LoadInvesterPermitApplicationPrimaryApplicantDetailsAsync(aentPermitApplication, gRPCMetadata.metadata);
                return await Task.FromResult(this.GetResponse(response));
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }
        #endregion

        #region LoadInvesterPermitApplicationPrimaryApplicantDocuments
        [HttpPost]
        [Route("LoadInvesterPermitApplicationPrimaryApplicantDocuments")]
        [SwaggerOperation(Tags = new string[] { "InvestorPermitApplication" }, Summary = "LoadInvesterPermitApplicationPrimaryApplicantDocuments")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadInvesterPermitApplicationPrimaryApplicantDocuments(entPermitApplication aentPermitApplication)
        {
            try
            {
                using var channel = gRPCChannel.GetChannel("InvestorPermitApprovalEndPoint");
                Empty empty = new Empty();
                var client = new ApplicationEntity.InvestorPermitService.InvestorPermitServiceClient(channel);
                entPermitApplication response = await client.LoadInvesterPermitApplicationPrimaryApplicantDocumentsAsync(aentPermitApplication, gRPCMetadata.metadata);
                return await Task.FromResult(this.GetResponse(response));
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }
        #endregion

        #region LoadInvestorPermitApplicationDependentDetails
        [HttpPost]
        [Route("LoadInvestorPermitApplicationDependentDetails")]
        [SwaggerOperation(Tags = new string[] { "InvestorPermitApplication" }, Summary = "LoadInvestorPermitApplicationDependentDetails")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadInvestorPermitApplicationDependentDetails(entPermitApplication aentPermitApplication)
        {
            try
            {
                using var channel = gRPCChannel.GetChannel("InvestorPermitApprovalEndPoint");
                Empty empty = new Empty();
                var client = new ApplicationEntity.InvestorPermitService.InvestorPermitServiceClient(channel);
                entPermitApplication response = await client.LoadInvestorPermitApplicationDependentDetailsAsync(aentPermitApplication, gRPCMetadata.metadata);
                return await Task.FromResult(this.GetResponse(response));
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }
        #endregion

        #region OpenInvestorPermitApplicationDocumentsDetail

        [HttpPost]
        [Route("OpenInvestorPermitApplicationDocumentsDetail")]
        [SwaggerOperation(Tags = new string[] { "InvestorPermitApplication" }, Summary = "OpenInvestorPermitApplicationDocumentsDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entInvestorPermitApplicationDocumentsDetail))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenInvestorPermitApplicationDocumentsDetail(entLongData request)
        {
            try
            {
                using var channel = gRPCChannel.GetChannel("InvestorPermitApprovalEndPoint");
                Empty empty = new Empty();
                var client = new ApplicationEntity.InvestorPermitService.InvestorPermitServiceClient(channel);
                entInvestorPermitApplicationDocumentsDetail response = await client.OpenInvestorPermitApplicationDocumentsDetailAsync(request, gRPCMetadata.metadata);
                return await Task.FromResult(this.GetResponse(response));
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }
        #endregion

        #region ViewWorkPermitApplicationDocument
        [HttpPost]
        [Route("ViewWorkPermitApplicationDocument")]
        [SwaggerOperation(Tags = new string[] { "InvestorPermitApplication" }, Summary = "ViewWorkPermitApplicationDocument")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ViewWorkPermitApplicationDocument(entLongData request)
        {
            try
            {
                using var channel = gRPCChannel.GetChannel("InvestorPermitApprovalEndPoint");
                Empty empty = new Empty();
                var client = new ApplicationEntity.InvestorPermitService.InvestorPermitServiceClient(channel);
                entByteData response = await client.ViewWorkPermitApplicationDocumentAsync(request, gRPCMetadata.metadata);
                return await Task.FromResult(this.GetResponse(response));
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }
        #endregion

        #region  SaveInvestorPermitApplicationDocumentsDetail
        [HttpPost]
        [Route("SaveInvestorPermitApplicationDocumentsDetail")]
        [SwaggerOperation(Tags = new string[] { "InvestorPermitApplication" }, Summary = "SaveInvestorPermitApplicationDocumentsDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entInvestorPermitApplicationDocumentsDetailList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveInvestorPermitApplicationDocumentsDetail(entInvestorPermitApplicationDocumentsDetail request)
        {
            try
            {
                using var channel = gRPCChannel.GetChannel("InvestorPermitApprovalEndPoint");
                Empty empty = new Empty();
                var client = new ApplicationEntity.InvestorPermitService.InvestorPermitServiceClient(channel);
                entInvestorPermitApplicationDocumentsDetailList response = await client.SaveInvestorPermitApplicationDocumentsDetailAsync(request, gRPCMetadata.metadata);
                return await Task.FromResult(this.GetResponse(response));
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }
        #endregion

        #region PermitApplicationRecommendation

        #region CreateNewPermitApplicationRecommendation

        [HttpPost]
        [Route("CreateNewInvestorPermitApplicationRecommendation")]
        [SwaggerOperation(Tags = new string[] { "InvestorPermitApplication" }, Summary = "CreateNewInvestorPermitApplicationRecommendation")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplicationRecommendation))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewInvestorPermitApplicationRecommendation(entPassingParam aentPassingParam)
        {
            try
            {
                using var channel = gRPCChannel.GetChannel("InvestorPermitApprovalEndPoint");
                Empty empty = new Empty();
                var client = new ApplicationEntity.InvestorPermitService.InvestorPermitServiceClient(channel);
                entPermitApplicationRecommendation lentPermitApplicationRecommendation = await client.CreateNewInvestorPermitApplicationRecommendationAsync(aentPassingParam, gRPCMetadata.metadata);
                return await Task.FromResult(this.GetResponse(lentPermitApplicationRecommendation));
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }


       
        #endregion

        #region CreateNewPermitApplicationRecommendationOnhold

        [HttpGet]
        [Route("CreateNewInvestorPermitApplicationRecommendationOnhold")]
        [SwaggerOperation(Tags = new[] { "InvestorPermitApplication" }, Summary = "CreateNewInvestorPermitApplicationRecommendationOnhold")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplicationRecommendationOnhold))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewInvestorPermitApplicationRecommendationOnhold()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InvestorPermitApprovalEndPoint"))
                {
                    var client1 = new ApplicationEntity.InvestorPermitService.InvestorPermitServiceClient(channel1);

                    Empty empty = new Empty();
                    entPermitApplicationRecommendationOnhold lentPermitApplicationRecommendationOnhold = await client1.CreateNewInvestorPermitApplicationRecommendationOnholdAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplicationRecommendationOnhold));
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
        [Route("LoadNextActionAndOfficerByInvestorRecommendationValue")]
        [SwaggerOperation(Tags = new[] { "InvestorPermitApplication" }, Summary = "LoadNextActionAndOfficerByInvestorRecommendationValue")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPassingParam))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadNextActionAndOfficerByInvestorRecommendationValue(entStringData aentStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InvestorPermitApprovalEndPoint"))
                {
                    var client1 = new ApplicationEntity.InvestorPermitService.InvestorPermitServiceClient(channel1);

                    entPassingParam lentPassingParam = await client1.LoadNextActionAndOfficerByInvestorRecommendationValueAsync(aentStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPassingParam));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region SaveInvestorPermitApplicationRecommendation

        [HttpPost]
        [Route("SaveInvestorPermitApplicationRecommendation")]
        [SwaggerOperation(Tags = new[] { "InvestorPermitApplication" }, Summary = "SaveInvestorPermitApplicationRecommendation")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveInvestorPermitApplicationRecommendation(entPermitApplicationRecommendation aentPermitApplicationRecommendation)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InvestorPermitApprovalEndPoint"))
                {
                    var client1 = new ApplicationEntity.InvestorPermitService.InvestorPermitServiceClient(channel1);

                    entPermitApplication lentPermitApplication = await client1.SaveInvestorPermitApplicationRecommendationAsync(aentPermitApplicationRecommendation, gRPCMetadata.metadata);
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

        #region InvestorPermitApplicationAssignedOfficerHistory

        #region CheckWhetherLoggedinUserisHigherOfficer

        [HttpPost]
        [Route("CheckWhetherLoggedinUserisHigherOfficerforInvestor")]
        [SwaggerOperation(Tags = new[] { "InvestorPermitApplication" }, Summary = "CheckWhetherLoggedinUserisHigherOfficerforInvestor")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplicationAssignedOfficerHistory))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CheckWhetherLoggedinUserisHigherOfficerforInvestor(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InvestorPermitApprovalEndPoint"))
                {
                    var client1 = new ApplicationEntity.InvestorPermitService.InvestorPermitServiceClient(channel1);
                    Empty empty = new Empty();
                    entPermitApplicationAssignedOfficerHistory lentPermitApplicationAssignedOfficerHistory = await client1.CheckWhetherLoggedinUserisHigherOfficerforInvestorAsync(aentLongData, this.gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplicationAssignedOfficerHistory));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region CreateInvestorPermitApplicationAssignedOfficerHistory

        [HttpPost]
        [Route("CreateInvestorPermitApplicationAssignedOfficerHistory")]
        [SwaggerOperation(Tags = new[] { "InvestorPermitApplication" }, Summary = "CreateInvestorPermitApplicationAssignedOfficerHistory")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplicationAssignedOfficerHistory))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateInvestorPermitApplicationAssignedOfficerHistory(entPermitApplicationAssignedOfficerHistory aentPermitApplicationAssignedOfficerHistory)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InvestorPermitApprovalEndPoint"))
                {
                    var client1 = new ApplicationEntity.InvestorPermitService.InvestorPermitServiceClient(channel1);
                    entPermitApplicationAssignedOfficerHistory lentPermitApplicationAssignedOfficerHistory = await client1.CreateInvestorPermitApplicationAssignedOfficerHistoryAsync(aentPermitApplicationAssignedOfficerHistory, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplicationAssignedOfficerHistory));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region SaveInvestorPermitApplicationHigherOfficerManualAssign

        [HttpPost]
        [Route("SaveInvestorPermitApplicationHigherOfficerManualAssign")]
        [SwaggerOperation(Tags = new[] { "InvestorPermitApplication" }, Summary = "SaveInvestorPermitApplicationHigherOfficerManualAssign")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveInvestorPermitApplicationHigherOfficerManualAssign(entPermitApplicationAssignedOfficerHistory aentPermitApplicationAssignedOfficerHistory)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InvestorPermitApprovalEndPoint"))
                {
                    var client1 = new ApplicationEntity.InvestorPermitService.InvestorPermitServiceClient(channel1);
                    entPermitApplication lentPermitApplication = await client1.SaveInvestorPermitApplicationHigherOfficerManualAssignAsync(aentPermitApplicationAssignedOfficerHistory, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region SaveInvestorPermitApplicationAssignedOfficerManualAssign

        [HttpPost]
        [Route("SaveInvestorPermitApplicationAssignedOfficerManualAssign")]
        [SwaggerOperation(Tags = new[] { "InvestorPermitApplication" }, Summary = "SaveInvestorPermitApplicationAssignedOfficerManualAssign")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveInvestorPermitApplicationAssignedOfficerManualAssign(entPermitApplicationAssignedOfficerHistory aentPermitApplicationAssignedOfficerHistory)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InvestorPermitApprovalEndPoint"))
                {
                    var client1 = new ApplicationEntity.InvestorPermitService.InvestorPermitServiceClient(channel1);
                    entPermitApplication lentPermitApplication = await client1.SaveInvestorPermitApplicationAssignedOfficerManualAssignAsync(aentPermitApplicationAssignedOfficerHistory, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region SaveInvestorPermitApplicationAssignedOfficerSelfAssign

        [HttpPost]
        [Route("SaveInvestorPermitApplicationAssignedOfficerSelfAssign")]
        [SwaggerOperation(Tags = new[] { "InvestorPermitApplication" }, Summary = "SaveInvestorPermitApplicationAssignedOfficerSelfAssign")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveInvestorPermitApplicationAssignedOfficerSelfAssign(entPermitApplicationAssignedOfficerHistory aentPermitApplicationAssignedOfficerHistory)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InvestorPermitApprovalEndPoint"))
                {
                    var client1 = new ApplicationEntity.InvestorPermitService.InvestorPermitServiceClient(channel1);

                    entPermitApplication lentPermitApplication = await client1.SaveInvestorPermitApplicationAssignedOfficerSelfAssignAsync(aentPermitApplicationAssignedOfficerHistory, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region LoadInvestorPermitApplicationRequiredInfoAppealDetails
        [HttpPost]
        [Route("LoadInvestorPermitApplicationRequiredInfoAppealDetails")]
        [SwaggerOperation(Tags = new[] { "InvestorPermitApplication" }, Summary = "LoadInvestorPermitApplicationRequiredInfoAppealDetails")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadInvestorPermitApplicationRequiredInfoAppealDetails(entPermitApplication aentPermitApplicationAssignedOfficerHistory)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InvestorPermitApprovalEndPoint"))
                {
                    var client1 = new ApplicationEntity.InvestorPermitService.InvestorPermitServiceClient(channel1);

                    entPermitApplication lentPermitApplication = await client1.LoadInvestorPermitApplicationRequiredInfoAppealDetailsAsync(aentPermitApplicationAssignedOfficerHistory, gRPCMetadata.metadata);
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

        #region CreateNewInvestorPermitApplicationSearch

        [HttpGet]
        [Route("CreateNewInvestorPermitApplicationSearch")]
        [SwaggerOperation(Tags = new[] { "InvestorPermitApplication" }, Summary = "CreateNewInvestorPermitApplicationSearch")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entInvestorPermitApplicationSearch))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewInvestorPermitApplicationSearch()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InvestorPermitApprovalEndPoint"))
                {
                    var client1 = new ApplicationEntity.InvestorPermitService.InvestorPermitServiceClient(channel1);
                    Empty empty = new Empty();
                    entInvestorPermitApplicationSearch lentInvestorPermitApplicationSearch = new entInvestorPermitApplicationSearch();
                    lentInvestorPermitApplicationSearch = await client1.CreateNewInvestorPermitApplicationSearchAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentInvestorPermitApplicationSearch));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region SearchInvestorPermitApplication

        [HttpPost]
        [Route("SearchInvestorPermitApplication")]
        [SwaggerOperation(Tags = new[] { "InvestorPermitApplication" }, Summary = "SearchInvestorPermitApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entInvestorPermitApplicationSearchResult))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SearchInvestorPermitApplication(entInvestorPermitApplicationSearch aentInvestorPermitApplicationSearch)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InvestorPermitApprovalEndPoint"))
                {
                    var client1 = new ApplicationEntity.InvestorPermitService.InvestorPermitServiceClient(channel1);
                    entInvestorPermitApplicationSearchResult lentInvestorPermitApplicationSearchResult = new entInvestorPermitApplicationSearchResult();
                    lentInvestorPermitApplicationSearchResult = await client1.SearchInvestorPermitApplicationAsync(aentInvestorPermitApplicationSearch, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentInvestorPermitApplicationSearchResult));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region GetInvestorPermitApplicationInitialData

        [HttpGet]
        [Route("GetInvestorPermitApplicationInitialData")]
        [SwaggerOperation(Tags = new[] { "InvestorPermitApplication" }, Summary = "GetInvestorPermitApplicationInitialData")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDDLData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> GetInvestorPermitApplicationInitialData()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InvestorPermitApprovalEndPoint"))
                {
                    var client1 = new ApplicationEntity.InvestorPermitService.InvestorPermitServiceClient(channel1);
                    Empty empty = new Empty();
                    entDDLData lentDDLData = new entDDLData();
                    lentDDLData = await client1.GetInvestorPermitApplicationInitialDataAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentDDLData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion



        #region LoadInvestorPermitApplicationEmployerDetails
        [HttpPost]
        [Route("LoadInvestorPermitApplicationEmployerDetails")]
        [SwaggerOperation(Tags = new[] { "InvestorPermitApplication" }, Summary = "LoadInvestorPermitApplicationEmployerDetails")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadInvestorPermitApplicationEmployerDetails(entPermitApplication aentPermitApplicationAssignedOfficerHistory)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InvestorPermitApprovalEndPoint"))
                {
                    var client1 = new ApplicationEntity.InvestorPermitService.InvestorPermitServiceClient(channel1);

                    entPermitApplication lentPermitApplication = await client1.LoadInvestorPermitApplicationEmployerDetailsAsync(aentPermitApplicationAssignedOfficerHistory, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region LoadAssisgtingPersonDeclaration
        [HttpPost]
        [Route("LoadInvestorPermitApplicationRecommendationDetails")]
        [SwaggerOperation(Tags = new[] { "InvestorPermitApplication" }, Summary = "LoadInvestorPermitApplicationRecommendationDetails")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadInvestorPermitApplicationRecommendationDetails(entPermitApplication aentPermitApplicationAssignedOfficerHistory)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InvestorPermitApprovalEndPoint"))
                {
                    var client1 = new ApplicationEntity.InvestorPermitService.InvestorPermitServiceClient(channel1);

                    entPermitApplication lentPermitApplication = await client1.LoadInvestorPermitApplicationRecommendationDetailsAsync(aentPermitApplicationAssignedOfficerHistory, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region DownloadInvestorPermitApplicationSearchScreenResultData 


        [HttpPost]
        [Route("DownloadInvestorPermitApplicationSearchScreenResultData")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        [SwaggerOperation(Tags = new[] { "PermitApplication / Common " }, Summary = "DownloadInvestorPermitApplicationSearchScreenResultData")]

        public async Task<IActionResult> DownloadInvestorPermitApplicationSearchScreenResultData(entInvestorPermitApplicationSearch arequest)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InvestorPermitApprovalEndPoint"))
                {
                    _InvestorPermitServiceClient = new InvestorPermitService.InvestorPermitServiceClient(channel1);
                    entByteData lentByteData = await _InvestorPermitServiceClient.DownloadInvestorPermitApplicationSearchScreenResultDataAsync(arequest, gRPCMetadata.metadata);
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



        #region InvestorPermitPrimaryApplicantDetail

        #region SaveInvestorPermitPrimaryApplicantDetail

        [HttpPost]
        [Route("SaveInvestorPermitPrimaryApplicantDetail")]
        [SwaggerOperation(Tags = new string[] { "InvestorPermitApplication" }, Summary = "SaveInvestorPermitPrimaryApplicantDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entInvestorPermitApplicationPrimaryApplicantDetail))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveInvestorPermitPrimaryApplicantDetail(entInvestorPermitApplicationPrimaryApplicantDetail aentInvestorPermitApplicationPrimaryApplicantDetail)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InvestorPermitApprovalEndPoint"))
                {
                    Empty empty = new Empty();
                    var client = new InvestorPermitService.InvestorPermitServiceClient(channel1);
                    entInvestorPermitApplicationPrimaryApplicantDetail response = await client.SaveInvestorPermitPrimaryApplicantDetailAsync(aentInvestorPermitApplicationPrimaryApplicantDetail, gRPCMetadata.metadata);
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

        #region InvestorPermitPrimaryApplicantDependentDetail

        #region SaveInvestorPermitPrimaryApplicantDependentDetail

        [HttpPost]
        [Route("SaveInvestorPermitApplicationPrimaryApplicantDependentsDetail")]
        [SwaggerOperation(Tags = new string[] { "InvestorPermitApplication" }, Summary = "SaveInvestorPermitApplicationPrimaryApplicantDependentsDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveInvestorPermitApplicationPrimaryApplicantDependentsDetail(entInvestorPermitApplicationPrimaryApplicantDependentsDetail aentInvestorPermitApplicationPrimaryApplicantDependentsDetail)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InvestorPermitApprovalEndPoint"))
                {
                    Empty empty = new Empty();
                    var client = new InvestorPermitService.InvestorPermitServiceClient(channel1);
                    entPermitApplication response = await client.SaveInvestorPermitApplicationPrimaryApplicantDependentsDetailAsync(aentInvestorPermitApplicationPrimaryApplicantDependentsDetail, gRPCMetadata.metadata);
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


        #region InvestorPermitApplicationRecommendationCustomerResponseDocumentDetail

        #region OpenInvestorPermitApplicationRecommendationCustomerResponseDocumentDetail

        [HttpPost]
        [Route("OpenInvestorPermitApplicationRecommendationCustomerResponseDocumentDetail")]
        [SwaggerOperation(Tags = new[] { "WorkPermitApplication" }, Summary = "OpenInvestorPermitApplicationRecommendationCustomerResponseDocumentDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplicationRecommendationCustomerResponseDocumentDetail))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenInvestorPermitApplicationRecommendationCustomerResponseDocumentDetail(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InvestorPermitApprovalEndPoint"))
                {
                    var client1 = new InvestorPermitService.InvestorPermitServiceClient(channel1);
                    entPermitApplicationRecommendationCustomerResponseDocumentDetail lentPermitApplicationRecommendationCustomerResponseDocumentDetail = await client1.OpenInvestorPermitApplicationRecommendationCustomerResponseDocumentDetailAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplicationRecommendationCustomerResponseDocumentDetail));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region SaveInvestorPermitApplicationRecommendationCustomerResponseDocumentDetail

        [HttpPost]
        [Route("SaveInvestorPermitApplicationRecommendationCustomerResponseDocumentDetail")]
        [SwaggerOperation(Tags = new[] { "WorkPermitApplication" }, Summary = "SaveInvestorPermitApplicationRecommendationCustomerResponseDocumentDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplicationRecommendationCustomerResponseDocumentDetailList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveInvestorPermitApplicationRecommendationCustomerResponseDocumentDetail(entPermitApplicationRecommendationCustomerResponseDocumentDetail aentPermitApplicationRecommendationCustomerResponseDocumentDetail)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InvestorPermitApprovalEndPoint"))
                {
                    var client1 = new InvestorPermitService.InvestorPermitServiceClient(channel1);
                    entPermitApplicationRecommendationCustomerResponseDocumentDetailList lentPermitApplicationRecommendationCustomerResponseDocumentDetailList = await client1.SaveInvestorPermitApplicationRecommendationCustomerResponseDocumentDetailAsync(aentPermitApplicationRecommendationCustomerResponseDocumentDetail, gRPCMetadata.metadata);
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

        #region LoadInvesterPermitApplicationAdditionalInfo
        [HttpPost]
        [Route("LoadInvesterPermitApplicationAdditionalInfo")]
        [SwaggerOperation(Tags = new string[] { "InvestorPermitApplication" }, Summary = "LoadInvesterPermitApplicationAdditionalInfo")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadInvesterPermitApplicationAdditionalInfo(entPermitApplication aentPermitApplication)
        {
            try
            {
                using var channel = gRPCChannel.GetChannel("InvestorPermitApprovalEndPoint");
                Empty empty = new Empty();
                var client = new ApplicationEntity.InvestorPermitService.InvestorPermitServiceClient(channel);
                entPermitApplication response = await client.LoadInvesterPermitApplicationAdditionalInfoAsync(aentPermitApplication, gRPCMetadata.metadata);
                return await Task.FromResult(this.GetResponse(response));
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }
        #endregion

        [HttpPost]
        [Route("LoadInvesterPermitApplicationPIupliftDocument")]
        [SwaggerOperation(Tags = new string[] { "InvestorPermitApplication" }, Summary = "LoadInvesterPermitApplicationPIupliftDocument")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadInvesterPermitApplicationPIupliftDocument(entPermitApplication aentPermitApplication)
        {
            try
            {
                using var channel = gRPCChannel.GetChannel("InvestorPermitApprovalEndPoint");
                Empty empty = new Empty();
                var client = new ApplicationEntity.InvestorPermitService.InvestorPermitServiceClient(channel);
                entPermitApplication response = await client.LoadInvesterPermitApplicationPIupliftDocumentAsync(aentPermitApplication, gRPCMetadata.metadata);
                return await Task.FromResult(this.GetResponse(response));
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }


    }
}
