using Galaxy.APIUtility;
using Google.Protobuf.WellKnownTypes;
using ITGCommonServiceContract;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using ApplicationEntity;
using RegistrationApprovalEntity;
using AppealApprovalEntity;

namespace AppealApproval.API.Controllers
{
    [ApiController]
    [Route("InternalPortal/AppealApproval")]

    public class AppealApprovalController : ControllerBase
    {

        private readonly IHttpContextAccessor _context;
        private readonly string Token;
        private gRPCMetadata gRPCMetadata;
        public AppealApprovalController(IHttpContextAccessor context)
        {
            Token = context.HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            this.gRPCMetadata = new gRPCMetadata(Token);
        }
        private AppealApprovalService.AppealApprovalServiceClient? _AppealApprovalServiceClient = null;

        #region Appeal Application Search

        [HttpGet]
        [Route("GetAppealApplicationSearchInitialData")]
        [SwaggerOperation(Tags = new[] { "Appeal Application" }, Summary = "getappealapplicationsearchinitialdata")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDDLData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> GetAppealApplicationSearchInitialData()
        {
            entDDLData lentDDLData;
            try
            {
                using (var lchannel = gRPCChannel.GetChannel("AppealApprovalEndPoint"))
                {
                    _AppealApprovalServiceClient = new AppealApprovalService.AppealApprovalServiceClient(lchannel);
                    lentDDLData = await _AppealApprovalServiceClient.GetAppealApplicationSearchInitialDataAsync(new Empty(), gRPCMetadata.metadata);
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }

            return await Task.FromResult(this.GetResponse(lentDDLData));
        }

        [HttpGet]
        [Route("GetAppealApplicationSearch")]
        [SwaggerOperation(Tags = new string[] { "Appeal Application" }, Summary = "getappealapplicationsearch")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplicationSearch))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> GetAppealApplicationSearch()
        {
            entPermitApplicationSearch lentPermitApplicationSearch = new entPermitApplicationSearch();
            try
            {
                using (var lchannel = gRPCChannel.GetChannel("AppealApprovalEndPoint"))
                {
                    _AppealApprovalServiceClient = new AppealApprovalService.AppealApprovalServiceClient(lchannel);
                    lentPermitApplicationSearch = await _AppealApprovalServiceClient.GetAppealApplicationSearchAsync(new Empty(), gRPCMetadata.metadata);
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
            return await Task.FromResult(this.GetResponse(lentPermitApplicationSearch));
        }

        [HttpPost]
        [Route("SearchAppealApplication")]
        [SwaggerOperation(Tags = new string[] { "Appeal Application" }, Summary = "searchappealapplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplicationSearchResult))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SearchAppealApplication(entPermitApplicationSearch aentPermitApplicationSearch)
        {
            entPermitApplicationSearchResult lentPermitApplicationSearchResults = new entPermitApplicationSearchResult();
            try
            {
                using (var lchannel = gRPCChannel.GetChannel("AppealApprovalEndPoint"))
                {
                    _AppealApprovalServiceClient = new AppealApprovalService.AppealApprovalServiceClient(lchannel);
                    lentPermitApplicationSearchResults = await _AppealApprovalServiceClient.SearchAppealApplicationAsync(aentPermitApplicationSearch, gRPCMetadata.metadata);
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
            return await Task.FromResult(this.GetResponse(lentPermitApplicationSearchResults));
        }


        [HttpPost]
        [Route("LoadAppealApplicationWithAllChilds")]
        [SwaggerOperation(Tags = new string[] { "Appeal Application" }, Summary = "loadappealapplicationwithallchilds")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadAppealApplicationWithAllChilds(entLongData aentLongData)
        {
            entPermitApplication lentPermitApplication = new entPermitApplication();
            try
            {
                using (var lchannel = gRPCChannel.GetChannel("AppealApprovalEndPoint"))
                {
                    _AppealApprovalServiceClient = new AppealApprovalService.AppealApprovalServiceClient(lchannel);
                    lentPermitApplication = await _AppealApprovalServiceClient.LoadAppealApplicationWithAllChildsAsync(aentLongData, gRPCMetadata.metadata);
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
            return await Task.FromResult(this.GetResponse(lentPermitApplication));
        }

        #endregion

        #region Appeal Application Detail

        #region Save Appeal Application  

        [HttpPost]
        [Route("SaveAppealApplication")]
        [SwaggerOperation(Tags = new[] { "Appeal Application" }, Summary = "saveappealapplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveAppealApplication(entPermitApplication request)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("AppealApprovalEndPoint"))
                {
                    _AppealApprovalServiceClient = new AppealApprovalService.AppealApprovalServiceClient(channel1);
                    entPermitApplication lentPermitApplication = await _AppealApprovalServiceClient.SaveAppealApplicationAsync(request, gRPCMetadata.metadata);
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

       

        #region Appeal Application Notes

        #region Create New Appeal Application Notes
        [HttpPost]
        [Route("Notes/CreateNewAppealApplicationNotes")]
        [SwaggerOperation(Tags = new[] { "Appeal Application / Recommendation" }, Summary = "createnewappealapplicationnotes")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplicationRecommendation))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewAppealApplicationRecommendation(entStringData request)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("AppealApprovalEndPoint"))
                {
                    _AppealApprovalServiceClient = new AppealApprovalService.AppealApprovalServiceClient(channel1);
                    entPermitApplicationRecommendation lentMemberApplicationNotes = await _AppealApprovalServiceClient.CreateNewAppealApplicationRecommendationAsync(request, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentMemberApplicationNotes));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }



        #endregion

        #region Save Appeal Application Notes  

        [HttpPost]
        [Route("Notes/SaveAppealApplicationNotes")]
        [SwaggerOperation(Tags = new[] { "Appeal Application / Recommendation" }, Summary = "saveappealapplicationnotes")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveAppealApplicationRecommendation(entPermitApplicationRecommendation request)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("AppealApprovalEndPoint"))
                {
                    _AppealApprovalServiceClient = new AppealApprovalService.AppealApprovalServiceClient(channel1);
                    entPermitApplication lentPermitApplication = await _AppealApprovalServiceClient.SaveAppealApplicationRecommendationAsync(request, gRPCMetadata.metadata);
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

        #region Appeal Application Assigned Officer

        #region Create Appeal Application Assigned Officer History

        [HttpPost]
        [Route("AssignedOfficer/CreateAppealApplicationAssignedOfficerHistory")]
        [SwaggerOperation(Tags = new[] { "Appeal Application / Assigned Officer" }, Summary = "createappealapplicationassignedofficerhistory")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplicationAssignedOfficerHistory))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateAppealApplicationAssignedOfficerHistory(entPermitApplicationAssignedOfficerHistory aentPermitApplicationAssignedOfficerHistory)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("AppealApprovalEndPoint"))
                {
                    _AppealApprovalServiceClient = new AppealApprovalService.AppealApprovalServiceClient(channel1);
                    entPermitApplicationAssignedOfficerHistory lentPermitApplicationAssignedOfficerHistory = await _AppealApprovalServiceClient.CreateAppealApplicationAssignedOfficerHistoryAsync(aentPermitApplicationAssignedOfficerHistory, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplicationAssignedOfficerHistory));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region Save Appeal Application Assigned Officer Manual Assign

        //[HttpPost]
        //[Route("AssignedOfficer/SaveAppealApplicationAssignedOfficerManualAssign")]
        //[SwaggerOperation(Tags = new[] { "Appeal Application / Assigned Officer" }, Summary = "saveappealapplicationassignedofficermanualassign")]
        //[ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplicationAssignedOfficerHistoryList))]
        //[ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        //public async Task<IActionResult> SaveAppealApplicationAssignedOfficerManualAssign(entPermitApplicationAssignedOfficerHistory request)
        //{
        //    try
        //    {
        //        using (var channel1 = gRPCChannel.GetChannel("AppealApprovalEndPoint"))
        //        {
        //            _AppealApprovalServiceClient = new AppealApprovalService.AppealApprovalServiceClient(channel1);
        //            entPermitApplicationAssignedOfficerHistoryList lentPermitApplicationAssignedOfficerHistoryList = await _AppealApprovalServiceClient.SaveAppealApplicationAssignedOfficerManualAssignAsync(request, gRPCMetadata.metadata);
        //            return await Task.FromResult(this.GetResponse(lentPermitApplicationAssignedOfficerHistoryList));
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return await Task.FromResult(this.GetErrorMessage(ex));
        //    }
        //}

        #endregion

        #region Save Appeal Application Assigned Officer Self Assign

        //[HttpPost]
        //[Route("AssignedOfficer/SaveAppealApplicationAssignedOfficerSelfAssign")]
        //[SwaggerOperation(Tags = new[] { "Appeal Application / Assigned Officer" }, Summary = "saveappealapplicationassignedofficerselfassign")]
        //[ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplicationAssignedOfficerHistoryList))]
        //[ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        //public async Task<IActionResult> SaveAppealApplicationAssignedOfficerSelfAssign(entPermitApplicationAssignedOfficerHistory request)
        //{
        //    try
        //    {
        //        using (var channel1 = gRPCChannel.GetChannel("AppealApprovalEndPoint"))
        //        {
        //            _AppealApprovalServiceClient = new AppealApprovalService.AppealApprovalServiceClient(channel1);
        //            entPermitApplicationAssignedOfficerHistoryList lentPermitApplicationAssignedOfficerHistoryList = await _AppealApprovalServiceClient.SaveAppealApplicationAssignedOfficerSelfAssignAsync(request, gRPCMetadata.metadata);
        //            return await Task.FromResult(this.GetResponse(lentPermitApplicationAssignedOfficerHistoryList));
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return await Task.FromResult(this.GetErrorMessage(ex));
        //    }
        //}

        #endregion

        #endregion

        #region Appeal Application EmailHistory

        [HttpPost]
        [Route("Email/LoadAppealApplicationEmailHistoryByEmailHistoryId")]
        [SwaggerOperation(Tags = new[] { "Appeal Application / Email History" }, Summary = "loadappealapplicationemailhistorybyemailhistoryid")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplicationEmailHistory))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadAppealApplicationEmailHistoryByEmailHistoryId(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("AppealApprovalEndPoint"))
                {
                    _AppealApprovalServiceClient = new AppealApprovalService.AppealApprovalServiceClient(channel1);
                    entPermitApplicationEmailHistory lentPermitApplicationEmailHistory = await _AppealApprovalServiceClient.LoadAppealApplicationEmailHistoryByEmailHistoryIdAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplicationEmailHistory));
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
