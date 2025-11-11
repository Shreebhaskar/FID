using ApplicationEntity;
using Galaxy.APIUtility;
using Google.Protobuf.WellKnownTypes;
using ITGCommonServiceContract;
using Microsoft.AspNetCore.Mvc;
using PermitApplicationEntityService;
using Swashbuckle.AspNetCore.Annotations;
using EmployerEntityService;
using PermitApplicationEntityService;
using CommonEntity;
using System.IO.Pipelines;

namespace ExternalPortalAPI
{
    [ApiController]
    [Route("ExternalPortal/PermitApplication")]
    public class PermitApplicationController : ControllerBase
    {
        private readonly IHttpContextAccessor _context;
        private readonly string Token;
        private gRPCMetadata gRPCMetadata;
        public const string ADMINSERVICE_ENDPOINT = "";
        public PermitApplicationController(IHttpContextAccessor context)
        {
            Token = context.HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            this.gRPCMetadata = new gRPCMetadata(Token);
        }

        #region Permit Application

        #region Common

        #region GetPermitApplicationInitialData

        [HttpPost]
        [Route("GetPermitApplicationInitialData")]
        [SwaggerOperation(Tags = new[] { "PermitApplication/Common" }, Summary = "GetPermitApplicationInitialData")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDDLData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> GetPermitApplicationInitialData(entStringData3 aentStringData3)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentApplicationServiceEndPoint"))
                {
                    var client1 = new WorkPermitApplicationService.WorkPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entDDLData lentDDLData = await client1.GetPermitApplicationInitialDataAsync(aentStringData3, gRPCMetadata.metadata);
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
        [SwaggerOperation(Tags = new[] { "PermitApplication/Common" }, Summary = "CreateNewPermitApplicationSearch")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entExternalPermitApplicationSearch))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewPermitApplicationSearch()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentApplicationServiceEndPoint"))
                {
                    var client1 = new WorkPermitApplicationService.WorkPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entExternalPermitApplicationSearch lentPermitApplicationSearch = new entExternalPermitApplicationSearch();
                    lentPermitApplicationSearch = await client1.CreateNewPermitApplicationSearchAsync(empty, gRPCMetadata.metadata);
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
        [SwaggerOperation(Tags = new[] { "PermitApplication/Common" }, Summary = "SearchPermitApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplicationSearchResult))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SearchPermitApplication(entExternalPermitApplicationSearch aentExternalPermitApplicationSearch)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentApplicationServiceEndPoint"))
                {
                    var client1 = new WorkPermitApplicationService.WorkPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entPermitApplicationSearchResult lentPermitApplicationSearchResult = new entPermitApplicationSearchResult();
                    lentPermitApplicationSearchResult = await client1.SearchPermitApplicationAsync(aentExternalPermitApplicationSearch, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplicationSearchResult));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region CreateNewPermitApplication

        [HttpPost]
        [Route("CreateNewPermitApplication")]
        [SwaggerOperation(Tags = new[] { "PermitApplication/Common" }, Summary = "CreateNewPermitApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewPermitApplication(entCreateApplicationBasedonQuestionaries aentPassingParam)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentApplicationServiceEndPoint"))
                {
                    var client1 = new WorkPermitApplicationService.WorkPermitApplicationServiceClient(channel1);
                    entPermitApplication lentPermitApplication = await client1.CreateNewPermitApplicationAsync(aentPassingParam, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region SavePermitApplicationBasedOnStepNumberS

        [HttpPost]
        [Route("SavePermitApplicationBasedOnStepNumber")]
        [SwaggerOperation(Tags = new[] { "PermitApplication/Common" }, Summary = "SavePermitApplicationBasedOnStepNumber")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SavePermitApplicationBasedOnStepNumber(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentApplicationServiceEndPoint"))
                {
                    var client1 = new WorkPermitApplicationService.WorkPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entPermitApplication lentPermitApplication = await client1.SavePermitApplicationBasedOnStepNumberAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region OpenPermitApplication

        [HttpPost]
        [Route("OpenPermitApplication")]
        [SwaggerOperation(Tags = new[] { "PermitApplication/Common" }, Summary = "OpenPermitApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenPermitApplication(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentApplicationServiceEndPoint"))
                {
                    var client1 = new WorkPermitApplicationService.WorkPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    //entPermitApplication lentPermitApplication = new entPermitApplication();
                    entPermitApplication lentPermitApplication = await client1.OpenPermitApplicationAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region UpdatePermitApplicationWhenClickingMakePayment

        [HttpPost]
        [Route("UpdatePermitApplicationWhenClickingMakePayment")]
        [SwaggerOperation(Tags = new[] { "PermitApplication/Common" }, Summary = "UpdatePermitApplicationWhenClickingMakePayment")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> UpdatePermitApplicationWhenClickingMakePayment(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentApplicationServiceEndPoint"))
                {
                    var client1 = new WorkPermitApplicationService.WorkPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    //entPermitApplication lentPermitApplication = new entPermitApplication();
                    entPermitApplication lentPermitApplication = await client1.UpdatePermitApplicationWhenClickingMakePaymentAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region SubmitPermitApplication

        [HttpPost]
        [Route("SubmitPermitApplication")]
        [SwaggerOperation(Tags = new[] { "PermitApplication/Common" }, Summary = "SubmitPermitApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SubmitPermitApplication(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentApplicationServiceEndPoint"))
                {
                    var client1 = new WorkPermitApplicationService.WorkPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entPermitApplication lentPermitApplication = await client1.SubmitPermitApplicationAsync(aentPermitApplication,this.gRPCMetadata.metadata);
                    //entDDLData lentDDLData = await client1.GetPermitApplicationInitialDataAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region CreateNewPermitApplicationBasedonQuestionaries

        [HttpPost]
        [Route("CreateNewPermitApplicationBasedonQuestionaries")]
        [SwaggerOperation(Tags = new[] { "PermitApplication/Common" }, Summary = "CreateNewPermitApplicationBasedonQuestionaries")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewPermitApplicationBasedonQuestionaries(entCreateApplicationBasedonQuestionaries aentCreateApplicationBasedonQuestionaries)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentApplicationServiceEndPoint"))
                {
                    var client1 = new WorkPermitApplicationService.WorkPermitApplicationServiceClient(channel1);
                    entPermitApplication lentPermitApplication = await client1.CreateNewPermitApplicationBasedonQuestionariesAsync(aentCreateApplicationBasedonQuestionaries, gRPCMetadata.metadata);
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

        #region Work Permit Application

        #region WorkPermitApplicationPrimaryApplicantOtherPassports

        #region CreateNewWorkPermitApplicationPrimaryApplicantOtherPassports

        [HttpGet]
        [Route("CreateNewWorkPermitApplicationPrimaryApplicantOtherPassports")]
        [SwaggerOperation(Tags = new[] { "PermitApplication/WorkPermit" }, Summary = "CreateNewWorkPermitApplicationPrimaryApplicantOtherPassports")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entWorkPermitApplicationPrimaryApplicantOtherPassports))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewWorkPermitApplicationPrimaryApplicantOtherPassports()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentApplicationServiceEndPoint"))
                {
                    var client1 = new WorkPermitApplicationService.WorkPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entWorkPermitApplicationPrimaryApplicantOtherPassports lentWorkPermitApplicationPrimaryApplicantOtherPassports = new entWorkPermitApplicationPrimaryApplicantOtherPassports();
                    //entDDLData lentDDLData = await client1.GetPermitApplicationInitialDataAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentWorkPermitApplicationPrimaryApplicantOtherPassports));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #endregion

        #region WorkPermitApplicationPrimaryApplicantPreviousPassports

        #region CreateNewWorkPermitApplicationPrimaryApplicantPreviousPassports

        [HttpGet]
        [Route("CreateNewWorkPermitApplicationPrimaryApplicantPreviousPassports")]
        [SwaggerOperation(Tags = new[] { "PermitApplication/WorkPermit" }, Summary = "CreateNewWorkPermitApplicationPrimaryApplicantPreviousPassports")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entWorkPermitApplicationPrimaryApplicantPreviousPassports))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewWorkPermitApplicationPrimaryApplicantPreviousPassports()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentApplicationServiceEndPoint"))
                {
                    var client1 = new WorkPermitApplicationService.WorkPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entWorkPermitApplicationPrimaryApplicantPreviousPassports lentWorkPermitApplicationPrimaryApplicantPreviousPassports = new entWorkPermitApplicationPrimaryApplicantPreviousPassports();
                    //entDDLData lentDDLData = await client1.GetPermitApplicationInitialDataAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentWorkPermitApplicationPrimaryApplicantPreviousPassports));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #endregion

        #region WorkPermitApplicationPrimaryApplicantPreviousVisitDetail

        #region CreateNewWorkPermitApplicationPrimaryApplicantPreviousVisitDetail

        [HttpGet]
        [Route("CreateNewWorkPermitApplicationPrimaryApplicantPreviousVisitDetail")]
        [SwaggerOperation(Tags = new[] { "PermitApplication/WorkPermit" }, Summary = "CreateNewWorkPermitApplicationPrimaryApplicantPreviousVisitDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entWorkPermitApplicationPrimaryApplicantPreviousVisitDetail))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewWorkPermitApplicationPrimaryApplicantPreviousVisitDetail()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentApplicationServiceEndPoint"))
                {
                    var client1 = new WorkPermitApplicationService.WorkPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entWorkPermitApplicationPrimaryApplicantPreviousVisitDetail lentWorkPermitApplicationPrimaryApplicantPreviousVisitDetail = await client1.CreateNewWorkPermitApplicationPrimaryApplicantPreviousVisitDetailAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentWorkPermitApplicationPrimaryApplicantPreviousVisitDetail));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region DeleteWorkPermitApplicationPrimaryApplicantPreviousVisitDetail

        [HttpPost]
        [Route("DeleteWorkPermitApplicationPrimaryApplicantPreviousVisitDetail")]
        [SwaggerOperation(Tags = new[] { "PermitApplication/WorkPermit" }, Summary = "DeleteWorkPermitApplicationPrimaryApplicantPreviousVisitDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entWorkPermitApplicationPrimaryApplicantPreviousVisitDetailList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> DeleteWorkPermitApplicationPrimaryApplicantPreviousVisitDetail(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentApplicationServiceEndPoint"))
                {
                    var client1 = new WorkPermitApplicationService.WorkPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entWorkPermitApplicationPrimaryApplicantPreviousVisitDetailList lentWorkPermitApplicationPrimaryApplicantPreviousVisitDetailList = await client1.DeleteWorkPermitApplicationPrimaryApplicantPreviousVisitDetailAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentWorkPermitApplicationPrimaryApplicantPreviousVisitDetailList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #endregion

        #region WorkPermitApplicationPrimaryApplicantCriminalOffenceDetail

        //#region CreateNewWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail

        //[HttpGet]
        //[Route("CreateNewWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail")]
        //[SwaggerOperation(Tags = new[] { "PermitApplication/WorkPermit" }, Summary = "CreateNewWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail")]
        //[ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail))]
        //[ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        //public async Task<IActionResult> CreateNewWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail()
        //{
        //    try
        //    {
        //        using (var channel1 = gRPCChannel.GetChannel("EmployerAgentApplicationServiceEndPoint"))
        //        {
        //            var client1 = new WorkPermitApplicationService.WorkPermitApplicationServiceClient(channel1);
        //            Empty empty = new Empty();
        //            entWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail lentWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail = new entWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail();
        //            //entDDLData lentDDLData = await client1.GetPermitApplicationInitialDataAsync(empty, gRPCMetadata.metadata);
        //            return await Task.FromResult(this.GetResponse(lentWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail));
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return await Task.FromResult(this.GetErrorMessage(ex));
        //    }
        //}

        //#endregion

        //#region DeleteWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail

        //[HttpPost]
        //[Route("DeleteWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail")]
        //[SwaggerOperation(Tags = new[] { "PermitApplication/WorkPermit" }, Summary = "DeleteWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail")]
        //[ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entWorkPermitApplicationPrimaryApplicantCriminalOffenceDetailList))]
        //[ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        //public async Task<IActionResult> DeleteWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail(entLongData aentLongData)
        //{
        //    try
        //    {
        //        using (var channel1 = gRPCChannel.GetChannel("EmployerAgentApplicationServiceEndPoint"))
        //        {
        //            var client1 = new WorkPermitApplicationService.WorkPermitApplicationServiceClient(channel1);
        //            Empty empty = new Empty();
        //            entWorkPermitApplicationPrimaryApplicantCriminalOffenceDetailList lentWorkPermitApplicationPrimaryApplicantCriminalOffenceDetailList = new entWorkPermitApplicationPrimaryApplicantCriminalOffenceDetailList();
        //            //entDDLData lentDDLData = await client1.GetPermitApplicationInitialDataAsync(empty, gRPCMetadata.metadata);
        //            return await Task.FromResult(this.GetResponse(lentWorkPermitApplicationPrimaryApplicantCriminalOffenceDetailList));
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return await Task.FromResult(this.GetErrorMessage(ex));
        //    }
        //}

        //#endregion

        #endregion

        #region WorkPermitApplicationPrimaryApplicantSpouseResidentialDetail

        //#region CreateNewWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail

        //[HttpGet]
        //[Route("CreateNewWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail")]
        //[SwaggerOperation(Tags = new[] { "PermitApplication/WorkPermit" }, Summary = "CreateNewWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail")]
        //[ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail))]
        //[ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        //public async Task<IActionResult> CreateNewWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail()
        //{
        //    try
        //    {
        //        using (var channel1 = gRPCChannel.GetChannel("EmployerAgentApplicationServiceEndPoint"))
        //        {
        //            var client1 = new WorkPermitApplicationService.WorkPermitApplicationServiceClient(channel1);
        //            Empty empty = new Empty();
        //            entWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail lentWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail = new entWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail();
        //            //entDDLData lentDDLData = await client1.GetPermitApplicationInitialDataAsync(empty, gRPCMetadata.metadata);
        //            return await Task.FromResult(this.GetResponse(lentWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail));
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return await Task.FromResult(this.GetErrorMessage(ex));
        //    }
        //}

        //#endregion

        //#region DeleteWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail

        //[HttpPost]
        //[Route("DeleteWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail")]
        //[SwaggerOperation(Tags = new[] { "PermitApplication/WorkPermit" }, Summary = "DeleteWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail")]
        //[ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entWorkPermitApplicationPrimaryApplicantSpouseResidentialDetailList))]
        //[ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        //public async Task<IActionResult> DeleteWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail(entLongData aentLongData)
        //{
        //    try
        //    {
        //        using (var channel1 = gRPCChannel.GetChannel("EmployerAgentApplicationServiceEndPoint"))
        //        {
        //            var client1 = new WorkPermitApplicationService.WorkPermitApplicationServiceClient(channel1);
        //            Empty empty = new Empty();
        //            entWorkPermitApplicationPrimaryApplicantSpouseResidentialDetailList lentWorkPermitApplicationPrimaryApplicantSpouseResidentialDetailList = new entWorkPermitApplicationPrimaryApplicantSpouseResidentialDetailList();
        //            //entDDLData lentDDLData = await client1.GetPermitApplicationInitialDataAsync(empty, gRPCMetadata.metadata);
        //            return await Task.FromResult(this.GetResponse(lentWorkPermitApplicationPrimaryApplicantSpouseResidentialDetailList));
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return await Task.FromResult(this.GetErrorMessage(ex));
        //    }
        //}

        //#endregion

        #endregion

        #region WorkPermitApplicationPrimaryApplicantDependentsDetail

        #region CreateNewWorkPermitApplicationPrimaryApplicantDependentsDetail

        [HttpGet]
        [Route("CreateNewWorkPermitApplicationPrimaryApplicantDependentsDetail")]
        [SwaggerOperation(Tags = new[] { "PermitApplication/WorkPermit" }, Summary = "CreateNewWorkPermitApplicationPrimaryApplicantDependentsDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entWorkPermitApplicationPrimaryApplicantDependentsDetail))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewWorkPermitApplicationPrimaryApplicantDependentsDetail()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentApplicationServiceEndPoint"))
                {
                    var client1 = new WorkPermitApplicationService.WorkPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entWorkPermitApplicationPrimaryApplicantDependentsDetail lentWorkPermitApplicationPrimaryApplicantDependentsDetail = await client1.CreateNewWorkPermitApplicationPrimaryApplicantDependentsDetailAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentWorkPermitApplicationPrimaryApplicantDependentsDetail));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region SaveWorkPermitApplicationPrimaryApplicantDependentsDetail

        [HttpPost]
        [Route("SaveWorkPermitApplicationPrimaryApplicantDependentsDetail")]
        [SwaggerOperation(Tags = new[] { "PermitApplication/WorkPermit" }, Summary = "SaveWorkPermitApplicationPrimaryApplicantDependentsDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entWorkPermitApplicationPrimaryApplicantDetail))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveWorkPermitApplicationPrimaryApplicantDependentsDetail(entWorkPermitApplicationPrimaryApplicantDetail aentWorkPermitApplicationPrimaryApplicantDetail)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentApplicationServiceEndPoint"))
                {
                    var client1 = new WorkPermitApplicationService.WorkPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entWorkPermitApplicationPrimaryApplicantDetail lentWorkPermitApplicationPrimaryApplicantDetail = new entWorkPermitApplicationPrimaryApplicantDetail();
                    lentWorkPermitApplicationPrimaryApplicantDetail = await client1.SaveWorkPermitApplicationPrimaryApplicantDependentsDetailAsync(aentWorkPermitApplicationPrimaryApplicantDetail, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentWorkPermitApplicationPrimaryApplicantDetail));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("SaveWorkPermitApplicationDependentsDetail")]
        [SwaggerOperation(Tags = new[] { "PermitApplication/WorkPermit" }, Summary = "SaveWorkPermitApplicationDependentsDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entWorkPermitApplicationPrimaryApplicantDependentsDetail))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveWorkPermitApplicationDependentsDetail(entWorkPermitApplicationPrimaryApplicantDependentsDetail aentWorkPermitApplicationPrimaryApplicantDependentsDetail)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentApplicationServiceEndPoint"))
                {
                    var client1 = new WorkPermitApplicationService.WorkPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    // entWorkPermitApplicationPrimaryApplicantDetail lentWorkPermitApplicationPrimaryApplicantDetail = new entWorkPermitApplicationPrimaryApplicantDetail();
                    entWorkPermitApplicationPrimaryApplicantDependentsDetail lentWorkPermitApplicationPrimaryApplicantDependentsDetail = await client1.SaveWorkPermitApplicationDependentsDetailAsync(aentWorkPermitApplicationPrimaryApplicantDependentsDetail, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentWorkPermitApplicationPrimaryApplicantDependentsDetail));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region DeleteWorkPermitApplicationPrimaryApplicantDependentsDetail

        [HttpPost]
        [Route("DeleteWorkPermitApplicationPrimaryApplicantDependentsDetail")]
        [SwaggerOperation(Tags = new[] { "PermitApplication/WorkPermit" }, Summary = "DeleteWorkPermitApplicationPrimaryApplicantDependentsDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entWorkPermitApplicationPrimaryApplicantDependentsDetailList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> DeleteWorkPermitApplicationPrimaryApplicantDependentsDetail(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentApplicationServiceEndPoint"))
                {
                    var client1 = new WorkPermitApplicationService.WorkPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entWorkPermitApplicationPrimaryApplicantDependentsDetailList lentWorkPermitApplicationPrimaryApplicantDependentsDetailList = await client1.DeleteWorkPermitApplicationPrimaryApplicantDependentsDetailAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentWorkPermitApplicationPrimaryApplicantDependentsDetailList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #endregion

        #region WorkPermitApplicationPositionAdvertisementDetail

        #region CreateNewWorkPermitApplicationPositionAdvertisementDetail

        [HttpGet]
        [Route("CreateNewWorkPermitApplicationPositionAdvertisementDetail")]
        [SwaggerOperation(Tags = new[] { "PermitApplication/WorkPermit" }, Summary = "CreateNewWorkPermitApplicationPositionAdvertisementDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entWorkPermitApplicationPositionAdvertisementDetail))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewWorkPermitApplicationPositionAdvertisementDetail()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentApplicationServiceEndPoint"))
                {
                    var client1 = new WorkPermitApplicationService.WorkPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entWorkPermitApplicationPositionAdvertisementDetail lentWorkPermitApplicationPositionAdvertisementDetail = await client1.CreateNewWorkPermitApplicationPositionAdvertisementDetailAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentWorkPermitApplicationPositionAdvertisementDetail));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region DeleteWorkPermitApplicationPositionAdvertisementDetail

        [HttpPost]
        [Route("DeleteWorkPermitApplicationPositionAdvertisementDetail")]
        [SwaggerOperation(Tags = new[] { "PermitApplication/WorkPermit" }, Summary = "DeleteWorkPermitApplicationPositionAdvertisementDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entWorkPermitApplicationPositionAdvertisementDetailList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> DeleteWorkPermitApplicationPositionAdvertisementDetail(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentApplicationServiceEndPoint"))
                {
                    var client1 = new WorkPermitApplicationService.WorkPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entWorkPermitApplicationPositionAdvertisementDetailList lentWorkPermitApplicationPositionAdvertisementDetailList = await client1.DeleteWorkPermitApplicationPositionAdvertisementDetailAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentWorkPermitApplicationPositionAdvertisementDetailList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #endregion

        #region WorkPermitApplicationPreviousEmploymentDetail

        #region CreateNewWorkPermitApplicationPositionAdvertisementDetail

        [HttpGet]
        [Route("CreateNewWorkPermitApplicationPersonPreviousEmployment")]
        [SwaggerOperation(Tags = new[] { "PermitApplication/WorkPermit" }, Summary = "CreateNewWorkPermitApplicationPersonPreviousEmployment")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entWorkPermitApplicationPersonPreviousEmployment))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewWorkPermitApplicationPersonPreviousEmployment()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentApplicationServiceEndPoint"))
                {
                    var client1 = new WorkPermitApplicationService.WorkPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();

                    entWorkPermitApplicationPersonPreviousEmployment lentWorkPermitApplicationPositionAdvertisementDetail = await client1.CreateNewWorkPermitApplicationPreviousEmploymentDetailAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(new entWorkPermitApplicationPersonPreviousEmployment()));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region DeleteWorkPermitApplicationPersonPreviousEmployment

        [HttpPost]
        [Route("DeleteWorkPermitApplicationPersonPreviousEmployment")]
        [SwaggerOperation(Tags = new[] { "PermitApplication/WorkPermit" }, Summary = "DeleteWorkPermitApplicationPersonPreviousEmployment")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entWorkPermitApplicationPersonPreviousEmploymentList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> DeleteWorkPermitApplicationPersonPreviousEmployment(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentApplicationServiceEndPoint"))
                {
                    var client1 = new WorkPermitApplicationService.WorkPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entWorkPermitApplicationPersonPreviousEmploymentList lentWorkPermitApplicationPersonPreviousEmploymentList = await client1.DeleteWorkPermitApplicationPreviousEmploymentDetailAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentWorkPermitApplicationPersonPreviousEmploymentList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #endregion

        #region WorkPermitApplicationPersonEducationDetail

        #region CreateNewWorkPermitApplicationPersonEducationDetail

        [HttpGet]
        [Route("CreateNewWorkPermitApplicationPersonEducation")]
        [SwaggerOperation(Tags = new[] { "PermitApplication/WorkPermit" }, Summary = "CreateNewWorkPermitApplicationPersonEducation")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entWorkPermitApplicationPersonEducationDetails))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewWorkPermitApplicationPersonEducation()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentApplicationServiceEndPoint"))
                {
                    var client1 = new WorkPermitApplicationService.WorkPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();

                    entWorkPermitApplicationPersonEducationDetails lentWorkPermitApplicationPersonEducationDetail = await client1.CreateNewWorkPermitApplicationPersonEducationDetailAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(new entWorkPermitApplicationPersonEducationDetails()));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region DeleteWorkPermitApplicationPersonEducation

        [HttpPost]
        [Route("DeleteWorkPermitApplicationPersonEducation")]
        [SwaggerOperation(Tags = new[] { "PermitApplication/WorkPermit" }, Summary = "DeleteWorkPermitApplicationPersonEducation")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entWorkPermitApplicationPersonEducationDetailsList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> DeleteWorkPermitApplicationPersonEducation(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentApplicationServiceEndPoint"))
                {
                    var client1 = new WorkPermitApplicationService.WorkPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entWorkPermitApplicationPersonEducationDetailsList lentWorkPermitApplicationPersonEducationDetailList = await client1.DeleteWorkPermitApplicationPersonEducationDetailAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(new entWorkPermitApplicationPersonEducationDetailsList()));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #endregion

        #region WorkPermitApplicationPrimaryApplicantSpouseResidentialDetail

        #region CreateNewWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail

        [HttpGet]
        [Route("CreateNewWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail")]
        [SwaggerOperation(Tags = new[] { "PermitApplication/WorkPermit" }, Summary = "CreateNewWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentApplicationServiceEndPoint"))
                {
                    var client1 = new WorkPermitApplicationService.WorkPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail lentWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail = await client1.CreateNewWorkPermitApplicationPrimaryApplicantSpouseResidentialDetailAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region SaveWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail

        [HttpPost]
        [Route("SaveWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail")]
        [SwaggerOperation(Tags = new[] { "PermitApplication/WorkPermit" }, Summary = "SaveWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail(entWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail aentWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentApplicationServiceEndPoint"))
                {
                    var client1 = new WorkPermitApplicationService.WorkPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail lentWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail = await client1.SaveWorkPermitApplicationPrimaryApplicantSpouseResidentialDetailAsync(aentWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region DeleteWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail

        [HttpPost]
        [Route("DeleteWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail")]
        [SwaggerOperation(Tags = new[] { "PermitApplication/WorkPermit" }, Summary = "DeleteWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entWorkPermitApplicationPrimaryApplicantSpouseResidentialDetailList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> DeleteWorkPermitApplicationPrimaryApplicantSpouseResidentialDetail(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentApplicationServiceEndPoint"))
                {
                    var client1 = new WorkPermitApplicationService.WorkPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entWorkPermitApplicationPrimaryApplicantSpouseResidentialDetailList lentWorkPermitApplicationPrimaryApplicantSpouseResidentialDetailList = await client1.DeleteWorkPermitApplicationPrimaryApplicantSpouseResidentialDetailAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentWorkPermitApplicationPrimaryApplicantSpouseResidentialDetailList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #endregion

        #region WorkPermitApplicationPrimaryApplicantCriminalOffenceDetail

        #region CreateNewWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail

        [HttpGet]
        [Route("CreateNewWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail")]
        [SwaggerOperation(Tags = new[] { "PermitApplication/WorkPermit" }, Summary = "CreateNewWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentApplicationServiceEndPoint"))
                {
                    var client1 = new WorkPermitApplicationService.WorkPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail lentWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail = await client1.CreateNewWorkPermitApplicationPrimaryApplicantCriminalOffenceDetailAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region DeleteWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail

        [HttpPost]
        [Route("DeleteWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail")]
        [SwaggerOperation(Tags = new[] { "PermitApplication/WorkPermit" }, Summary = "DeleteWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entWorkPermitApplicationPrimaryApplicantCriminalOffenceDetailList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> DeleteWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentApplicationServiceEndPoint"))
                {
                    var client1 = new WorkPermitApplicationService.WorkPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entWorkPermitApplicationPrimaryApplicantCriminalOffenceDetailList lentWorkPermitApplicationPrimaryApplicantCriminalOffenceDetailList = await client1.DeleteWorkPermitApplicationPrimaryApplicantCriminalOffenceDetailAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentWorkPermitApplicationPrimaryApplicantCriminalOffenceDetailList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #endregion

        #region WorkPermitApplicationLocalPersonAndPositionDetail

        #region CreateNewWorkPermitApplicationLocalPersonAndPositionDetail

        [HttpGet]
        [Route("CreateNewWorkPermitApplicationLocalPersonAndPositionDetail")]
        [SwaggerOperation(Tags = new[] { "PermitApplication/WorkPermit" }, Summary = "CreateNewWorkPermitApplicationLocalPersonAndPositionDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entWorkPermitApplicationLocalPersonAndPositionDetail))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewWorkPermitApplicationLocalPersonAndPositionDetail()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentApplicationServiceEndPoint"))
                {
                    var client1 = new WorkPermitApplicationService.WorkPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entWorkPermitApplicationLocalPersonAndPositionDetail lentWorkPermitApplicationLocalPersonAndPositionDetail = await client1.CreateNewWorkPermitApplicationLocalPersonAndPositionDetailAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentWorkPermitApplicationLocalPersonAndPositionDetail));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region DeleteWorkPermitApplicationLocalPersonAndPositionDetail

        [HttpPost]
        [Route("DeleteWorkPermitApplicationLocalPersonAndPositionDetail")]
        [SwaggerOperation(Tags = new[] { "PermitApplication/WorkPermit" }, Summary = "DeleteWorkPermitApplicationLocalPersonAndPositionDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entWorkPermitApplicationLocalPersonAndPositionDetailList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> DeleteWorkPermitApplicationLocalPersonAndPositionDetail(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentApplicationServiceEndPoint"))
                {
                    var client1 = new WorkPermitApplicationService.WorkPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entWorkPermitApplicationLocalPersonAndPositionDetailList lentWorkPermitApplicationLocalPersonAndPositionDetailList = await client1.DeleteWorkPermitApplicationLocalPersonAndPositionDetailAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentWorkPermitApplicationLocalPersonAndPositionDetailList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region DeleteWorkPermitApplicationLocalPersonAndPositionDetailDocmunet

        [HttpPost]
        [Route("DeleteWorkPermitApplicationLocalPersonAndPositionDetailDocument")]
        [SwaggerOperation(Tags = new[] { "PermitApplication/WorkPermit" }, Summary = "DeleteWorkPermitApplicationLocalPersonAndPositionDetailDocument")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entWorkPermitApplicationDocuments))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> DeleteWorkPermitApplicationLocalPersonAndPositionDetailDocument(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentApplicationServiceEndPoint"))
                {
                    var client1 = new WorkPermitApplicationService.WorkPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entWorkPermitApplicationDocuments lentWorkPermitApplicationDocuments = await client1.DeleteLocalPersonAndPositionDetailDocumentAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentWorkPermitApplicationDocuments));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #endregion

        #region LoadDiclaimerDocumentsList

        [HttpPost]
        [Route("LoadDiclaimerDocumentsList")]
        [SwaggerOperation(Tags = new[] { "PermitApplication/Common" }, Summary = "LoadDiclaimerDocumentsList")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDDLData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadDiclaimerDocumentsList(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentApplicationServiceEndPoint"))
                {
                    var client1 = new WorkPermitApplicationService.WorkPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entDDLData lentDDLData = await client1.LoadDiclaimerDocumentsListAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentDDLData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region LoadDocumentBasedonReferenceType

        [HttpPost]
        [Route("LoadDocumentBasedonReferenceType")]
        [SwaggerOperation(Tags = new[] { "PermitApplication/Common" }, Summary = "LoadDocumentBasedonReferenceType")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entWorkPermitApplicationDocumentsList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadDocumentBasedonReferenceType(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentApplicationServiceEndPoint"))
                {
                    var client1 = new WorkPermitApplicationService.WorkPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entWorkPermitApplicationDocumentsList lentWorkPermitApplicationDocumentsList = await client1.LoadDocumentBasedonReferenceTypeAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentWorkPermitApplicationDocumentsList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region UploadDocumentusingReferenceType

        [HttpPost]
        [Route("UploadDocumentusingReferenceType")]
        [SwaggerOperation(Tags = new[] { "PermitApplication/Common" }, Summary = "UploadDocumentusingReferenceType")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entWorkPermitApplicationDocuments))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> UploadDocumentusingReferenceType(entWorkPermitApplicationDocuments aentWorkPermitApplicationDocuments)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentApplicationServiceEndPoint"))
                {
                    var client1 = new WorkPermitApplicationService.WorkPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entWorkPermitApplicationDocuments lentWorkPermitApplicationDocuments = await client1.UploadDocumentusingReferenceTypeAsync(aentWorkPermitApplicationDocuments, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentWorkPermitApplicationDocuments));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region DeleteApplicationDocument

        [HttpPost]
        [Route("DeleteApplicationDocument")]
        [SwaggerOperation(Tags = new[] { "PermitApplication/Common" }, Summary = "DeleteApplicationDocument")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entWorkPermitApplicationDocumentsList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> DeleteApplicationDocument(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentApplicationServiceEndPoint"))
                {
                    var client1 = new WorkPermitApplicationService.WorkPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entWorkPermitApplicationDocumentsList lentWorkPermitApplicationDocumentsList = await client1.DeleteApplicationDocumentAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentWorkPermitApplicationDocumentsList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("DeleteApplicationDocumentBasedOnParameter")]
        [SwaggerOperation(Tags = new[] { "PermitApplication/Common" }, Summary = "DeleteApplicationDocumentBasedOnParameter")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entWorkPermitApplicationDocumentsList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> DeleteApplicationDocumentBasedOnParameter(entDocumentDelete aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentApplicationServiceEndPoint"))
                {
                    var client1 = new WorkPermitApplicationService.WorkPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entWorkPermitApplicationDocumentsList lentWorkPermitApplicationDocumentsList = await client1.DeleteApplicationDocumentBasedOnParameterAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentWorkPermitApplicationDocumentsList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region LoadQuestionsBasedonReferenceType

        [HttpPost]
        [Route("LoadQuestionsBasedonReferenceType")]
        [SwaggerOperation(Tags = new[] { "PermitApplication/Common" }, Summary = "LoadQuestionsBasedonReferenceType")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entWorkPermitApplicationQuestionsList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadQuestionsBasedonReferenceType(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentApplicationServiceEndPoint"))
                {
                    var client1 = new WorkPermitApplicationService.WorkPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entWorkPermitApplicationQuestionsList lentlentWorkPermitApplicationQuestionsListPermitApplication = await client1.LoadQuestionsBasedonReferenceTypeAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentlentWorkPermitApplicationQuestionsListPermitApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region SaveQuestionspermitApplication

        [HttpPost]
        [Route("SaveQuestionspermitApplication")]
        [SwaggerOperation(Tags = new[] { "PermitApplication/Common" }, Summary = "SaveQuestionspermitApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveQuestionspermitApplication(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentApplicationServiceEndPoint"))
                {
                    var client1 = new WorkPermitApplicationService.WorkPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entPermitApplication lentPermitApplication = await client1.SaveQuestionspermitApplicationAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region LoadCharactorDeclarationBasedonReferenceType

        [HttpPost]
        [Route("LoadCharactorDeclarationBasedonReferenceType")]
        [SwaggerOperation(Tags = new[] { "PermitApplication/Common" }, Summary = "LoadCharactorDeclarationBasedonReferenceType")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entWorkPermitApplicationCharactorDeclarationList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadCharactorDeclarationBasedonReferenceType(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentApplicationServiceEndPoint"))
                {
                    var client1 = new WorkPermitApplicationService.WorkPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entWorkPermitApplicationCharactorDeclarationList lentWorkPermitApplicationCharactorDeclarationList = await client1.LoadCharactorDeclarationBasedonReferenceTypeAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentWorkPermitApplicationCharactorDeclarationList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region SaveCharactorDeclarationWithComments

        [HttpPost]
        [Route("SaveCharactorDeclarationWithComments")]
        [SwaggerOperation(Tags = new[] { "PermitApplication/Common" }, Summary = "SaveCharactorDeclarationWithComments")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveCharactorDeclarationWithComments(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentApplicationServiceEndPoint"))
                {
                    var client1 = new WorkPermitApplicationService.WorkPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entPermitApplication lentPermitApplication = await client1.SaveCharactorDeclarationWithCommentsAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region LoadApplicationDeclarationBasedonReferenceType

        [HttpPost]
        [Route("LoadApplicationDeclarationBasedonReferenceType")]
        [SwaggerOperation(Tags = new[] { "PermitApplication/Common" }, Summary = "LoadApplicationDeclarationBasedonReferenceType")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entWorkPermitApplicationDeclarationList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadApplicationDeclarationBasedonReferenceType(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentApplicationServiceEndPoint"))
                {
                    var client1 = new WorkPermitApplicationService.WorkPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entWorkPermitApplicationDeclarationList lentWorkPermitApplicationDeclarationList = await client1.LoadApplicationDeclarationBasedonReferenceTypeAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentWorkPermitApplicationDeclarationList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region SaveApplicationDeclarationWithComments

        [HttpPost]
        [Route("SaveApplicationDeclarationWithComments")]
        [SwaggerOperation(Tags = new[] { "PermitApplication/Common" }, Summary = "SaveApplicationDeclarationWithComments")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveApplicationDeclarationWithComments(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentApplicationServiceEndPoint"))
                {
                    var client1 = new WorkPermitApplicationService.WorkPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entPermitApplication lentPermitApplication = await client1.SaveApplicationDeclarationWithCommentsAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region LoadPermitApplicationforReview

        [HttpPost]
        [Route("LoadPermitApplicationforReview")]
        [SwaggerOperation(Tags = new[] { "PermitApplication/Common" }, Summary = "LoadPermitApplicationforReview")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadPermitApplicationforReview(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentApplicationServiceEndPoint"))
                {
                    var client1 = new WorkPermitApplicationService.WorkPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    //entPermitApplication lentPermitApplication = await client1.LoadPermitApplicationforReviewAsync(aentLongData, gRPCMetadata.metadata);
                    entPermitApplication lentPermitApplication = await client1.LoadPermitApplicationforPreviewAsync(aentLongData,this.gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region EmployerPersonEmployedPositionDetail

        #region CreateNewEmployerPersonEmployedPositionDetail

        [HttpGet]
        [Route("CreateNewEmployerPersonEmployedPositionDetail")]
        [SwaggerOperation(Tags = new[] { "PermitApplication/WorkPermit" }, Summary = "CreateNewEmployerPersonEmployedPositionDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmployerPersonEmployedPositionDetail))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewEmployerPersonEmployedPositionDetail()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentApplicationServiceEndPoint"))
                {
                    var client1 = new WorkPermitApplicationService.WorkPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entEmployerPersonEmployedPositionDetail lentEmployerPersonEmployedPositionDetail = new entEmployerPersonEmployedPositionDetail();
                    //entDDLData lentDDLData = await client1.GetPermitApplicationInitialDataAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmployerPersonEmployedPositionDetail));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region DeleteEmployerPersonEmployedPositionDetail

        [HttpPost]
        [Route("DeleteEmployerPersonEmployedPositionDetail")]
        [SwaggerOperation(Tags = new[] { "PermitApplication/WorkPermit" }, Summary = "DeleteEmployerPersonEmployedPositionDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmployerPersonEmployedPositionDetailList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> DeleteEmployerPersonEmployedPositionDetail(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentApplicationServiceEndPoint"))
                {
                    var client1 = new WorkPermitApplicationService.WorkPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entEmployerPersonEmployedPositionDetailList lentEmployerPersonEmployedPositionDetailList = await client1.DeleteEmployerPersonEmployedPositionDetailAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmployerPersonEmployedPositionDetailList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #endregion

        #endregion

        #region Print Permit and Rejection Letter

        #region Print Permit

        [HttpPost]
        [Route("PrintPermitLetter")]
        [SwaggerOperation(Tags = new[] { "PermitApplication/Common" }, Summary = "PrintPermitLetter")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> PrintPermitLetter(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentApplicationServiceEndPoint"))
                {
                    var client1 = new WorkPermitApplicationService.WorkPermitApplicationServiceClient(channel1);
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
        [SwaggerOperation(Tags = new[] { "PermitApplication/Common" }, Summary = "PrintRejectionLetter")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> PrintRejectionLetter(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentApplicationServiceEndPoint"))
                {
                    var client1 = new WorkPermitApplicationService.WorkPermitApplicationServiceClient(channel1);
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

        #region Print Applied Permit

        [HttpPost]
        [Route("PrintAppliedPermitApplication")]
        [SwaggerOperation(Tags = new[] { "PermitApplication/Common" }, Summary = "PrintAppliedPermitApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> PrintAppliedPermitApplication(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentApplicationServiceEndPoint"))
                {
                    var client1 = new WorkPermitApplicationService.WorkPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entByteData lentByteData = await client1.PrintAppliedPermitApplicationAsync(aentLongData, this.gRPCMetadata.metadata);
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

        #region Print Character Declaration Permit

        [HttpPost]
        [Route("PrintCharacterDeclaration")]
        [SwaggerOperation(Tags = new[] { "PermitApplication/Common" }, Summary = "PrintCharacterDeclaration")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> PrintCharacterDeclaration(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentApplicationServiceEndPoint"))
                {
                    var client1 = new WorkPermitApplicationService.WorkPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entByteData lentByteData = await client1.PrintCharacterDeclarationAsync(aentPermitApplication, this.gRPCMetadata.metadata);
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


        

        #endregion

        #region Dependent and Information Load

        [HttpPost]
        [Route("LoadDependentInformation")]
        [SwaggerOperation(Tags = new[] { "PermitApplication/Common" }, Summary = "LoadDependentInformation")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entWorkPermitApplicationPrimaryApplicantDependentsDetail))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadDependentInformation(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentApplicationServiceEndPoint"))
                {
                    var client1 = new WorkPermitApplicationService.WorkPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entWorkPermitApplicationPrimaryApplicantDependentsDetail lentWorkPermitApplicationPrimaryApplicantDependentsDetail = await client1.LoadDependentInformationAsync(aentPermitApplication, this.gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentWorkPermitApplicationPrimaryApplicantDependentsDetail));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("LoadDependentListByApplicantID")]
        [SwaggerOperation(Tags = new[] { "PermitApplication/Common" }, Summary = "LoadDependentListByApplicantID")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entWorkPermitApplicationPrimaryApplicantDependentsDetailList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadDependentListByApplicantID(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentApplicationServiceEndPoint"))
                {
                    var client1 = new WorkPermitApplicationService.WorkPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entWorkPermitApplicationPrimaryApplicantDependentsDetailList lentWorkPermitApplicationPrimaryApplicantDependentsDetailList = await client1.LoadDependentListByApplicantIDAsync(aentLongData, this.gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentWorkPermitApplicationPrimaryApplicantDependentsDetailList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region  Onhold

        [HttpPost]
        [Route("LoadReasonForOnHold")]
        [SwaggerOperation(Tags = new[] { "PermitApplication/Common" }, Summary = "LoadReasonForOnHold")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplicationRecommendation))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadReasonForOnHold(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentApplicationServiceEndPoint"))
                {
                    var client1 = new WorkPermitApplicationService.WorkPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entPermitApplicationRecommendation lentPermitApplicationRecommendation = await client1.LoadReasonForOnHoldAsync(aentPermitApplication, this.gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplicationRecommendation));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("SaveCustomerResponse")]
        [SwaggerOperation(Tags = new[] { "PermitApplication/Common" }, Summary = "SaveCustomerResponse")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveCustomerResponse(entPermitApplicationRecommendation aentPermitApplicationRecommendation)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentApplicationServiceEndPoint"))
                {
                    var client1 = new WorkPermitApplicationService.WorkPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entPermitApplication lentPermitApplication = await client1.SaveCustomerResponseAsync(aentPermitApplicationRecommendation, this.gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("ViewCustomerResponses")]
        [SwaggerOperation(Tags = new[] { "PermitApplication/Common" }, Summary = "ViewCustomerResponses")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplicationRecommendation))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ViewCustomerResponses(entLongData request)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentApplicationServiceEndPoint"))
                {
                    var client1 = new WorkPermitApplicationService.WorkPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entPermitApplicationRecommendation lentPermitApplicationRecommendation = await client1.ViewCustomerResponsesAsync(request, this.gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplicationRecommendation));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }



        #endregion

        #region  Conditional Approval

        [HttpPost]
        [Route("LoadReasonForConditionalApproval")]
        [SwaggerOperation(Tags = new[] { "PermitApplication/Common" }, Summary = "LoadReasonForConditionalApproval")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplicationRecommendation))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadReasonForConditionalApproval(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentApplicationServiceEndPoint"))
                {
                    var client1 = new WorkPermitApplicationService.WorkPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entPermitApplicationRecommendation lentPermitApplicationRecommendation = await client1.LoadReasonForConditionalApprovalAsync(aentPermitApplication, this.gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplicationRecommendation));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("SaveCustomerResponseForConditionalApproval")]
        [SwaggerOperation(Tags = new[] { "PermitApplication/Common" }, Summary = "SaveCustomerResponseForConditionalApproval")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveCustomerResponseForConditionalApproval(entPermitApplicationRecommendation aentPermitApplicationRecommendation)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentApplicationServiceEndPoint"))
                {
                    var client1 = new WorkPermitApplicationService.WorkPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entPermitApplication lentPermitApplication = await client1.SaveCustomerResponseForConditionalApprovalAsync(aentPermitApplicationRecommendation, this.gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("ViewCustomerResponsesForConditionalApproval")]
        [SwaggerOperation(Tags = new[] { "PermitApplication/Common" }, Summary = "ViewCustomerResponsesForConditionalApproval")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplicationRecommendation))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ViewCustomerResponsesForConditionalApproval(entLongData request)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentApplicationServiceEndPoint"))
                {
                    var client1 = new WorkPermitApplicationService.WorkPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entPermitApplicationRecommendation lentPermitApplicationRecommendation = await client1.ViewCustomerResponsesForConditionalApprovalAsync(request, this.gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplicationRecommendation));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }



        #endregion

        #endregion

        #region File Content Load

        [HttpPost]
        [Route("FileContentLoad")]
        [SwaggerOperation(Tags = new[] { "PermitApplication/Common" }, Summary = "FileContentLoad")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> FileContentLoad(entLongData aentLongData)
        {
            
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentApplicationServiceEndPoint"))
                {
                    var client1 = new WorkPermitApplicationService.WorkPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entStringData lentStringData = await client1.FileContentLoadAsync(aentLongData, this.gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStringData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }            
        }


        #endregion

        #region Payment 
        [HttpGet]
        [Route("CreatePermitApplicationPaymentSearch")]
        [SwaggerOperation(Tags = new[] { "PermitApplication/Common" }, Summary = "CreatePermitApplicationPaymentSearch")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entSearchPermitApplicationPayment))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreatePermitApplicationPaymentSearch()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentApplicationServiceEndPoint"))
                {
                    var client1 = new WorkPermitApplicationService.WorkPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entSearchPermitApplicationPayment lentSearchPermitApplicationPayment = new entSearchPermitApplicationPayment();
                    lentSearchPermitApplicationPayment = await client1.CreatePermitApplicationPaymentSearchAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentSearchPermitApplicationPayment));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("SearchPermitApplicationPayment")]
        [SwaggerOperation(Tags = new[] { "PermitApplication/Common" }, Summary = "SearchPermitApplicationPayment")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplicationPaymentResultSet))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SearchPermitApplicationPayment(entSearchPermitApplicationPayment aentSearchPermitApplicationPayment)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentApplicationServiceEndPoint"))
                {
                    var client1 = new WorkPermitApplicationService.WorkPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entPermitApplicationPaymentResultSet lentPermitApplicationPaymentResultSet = new entPermitApplicationPaymentResultSet();
                    lentPermitApplicationPaymentResultSet = await client1.SearchPermitApplicationPaymentAsync(aentSearchPermitApplicationPayment, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplicationPaymentResultSet));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        #endregion

        #region OpenPermit

        [HttpPost]
        [Route("OpenPermit")]
        [SwaggerOperation(Tags = new[] { "PermitApplication/Common" }, Summary = "OpenPermit")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermit))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenPermit(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentApplicationServiceEndPoint"))
                {
                    var client1 = new WorkPermitApplicationService.WorkPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    //entPermitApplication lentPermitApplication = new entPermitApplication();
                    entPermit lentPermit = await client1.OpenPermitAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermit));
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
        [SwaggerOperation(Tags = new[] { "PermitApplication/Common" }, Summary = "DeletePermitApplicationWithAllChilds")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> DeletePermitApplicationWithAllChilds(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentApplicationServiceEndPoint"))
                {
                    var client1 = new WorkPermitApplicationService.WorkPermitApplicationServiceClient(channel1);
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

        #region Dependent Validation

        [HttpPost]
        [Route("DependentValidation")]
        [SwaggerOperation(Tags = new[] { "PermitApplication/Common" }, Summary = "DependentValidation")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entWorkPermitApplicationPrimaryApplicantDetail))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> DependentValidation(entLongData3 aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentApplicationServiceEndPoint"))
                {
                    var client1 = new WorkPermitApplicationService.WorkPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entWorkPermitApplicationPrimaryApplicantDetail lentWorkPermitApplicationPrimaryApplicantDetail = await client1.DependentValidationAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentWorkPermitApplicationPrimaryApplicantDetail));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region Appplicant Qualification & Experience

        #region CreateWorkPermitApplicationPrimaryApplicantQualification

        [HttpGet]
        [Route("CreateWorkPermitApplicationPrimaryApplicantQualification")]
        [SwaggerOperation(Tags = new[] { "PermitApplication/Common" }, Summary = "CreateWorkPermitApplicationPrimaryApplicantQualification")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entWorkPermitApplicationPrimaryApplicantQualification))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateWorkPermitApplicationPrimaryApplicantQualification()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentApplicationServiceEndPoint"))
                {
                    var client1 = new WorkPermitApplicationService.WorkPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entWorkPermitApplicationPrimaryApplicantQualification lentWorkPermitApplicationPrimaryApplicantQualification = await client1.CreateWorkPermitApplicationPrimaryApplicantQualificationAsync(empty,  gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentWorkPermitApplicationPrimaryApplicantQualification));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region CreateWorkPermitApplicationPrimaryApplicantExperience

        [HttpGet]
        [Route("CreateWorkPermitApplicationPrimaryApplicantExperience")]
        [SwaggerOperation(Tags = new[] { "PermitApplication/Common" }, Summary = "CreateWorkPermitApplicationPrimaryApplicantExperience")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entWorkPermitApplicationPrimaryApplicantExperience))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateWorkPermitApplicationPrimaryApplicantExperience()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentApplicationServiceEndPoint"))
                {
                    var client1 = new WorkPermitApplicationService.WorkPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entWorkPermitApplicationPrimaryApplicantExperience lentWorkPermitApplicationPrimaryApplicantExperience = await client1.CreateWorkPermitApplicationPrimaryApplicantExperienceAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentWorkPermitApplicationPrimaryApplicantExperience));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion


        #region DeleteWorkPermitApplicationPrimaryApplicantQualification

        [HttpPost]
        [Route("DeleteWorkPermitApplicationPrimaryApplicantQualification")]
        [SwaggerOperation(Tags = new[] { "PermitApplication/Common" }, Summary = "DeleteWorkPermitApplicationPrimaryApplicantQualification")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entWorkPermitApplicationPrimaryApplicantQualificationList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> DeleteWorkPermitApplicationPrimaryApplicantQualification(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentApplicationServiceEndPoint"))
                {
                    var client1 = new WorkPermitApplicationService.WorkPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entWorkPermitApplicationPrimaryApplicantQualificationList lentWorkPermitApplicationPrimaryApplicantQualificationList = await client1.DeleteWorkPermitApplicationPrimaryApplicantQualificationAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentWorkPermitApplicationPrimaryApplicantQualificationList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }
        #endregion

        #region DeleteWorkPermitApplicationPrimaryApplicantExperience

        [HttpPost]
        [Route("DeleteWorkPermitApplicationPrimaryApplicantExperience")]
        [SwaggerOperation(Tags = new[] { "PermitApplication/Common" }, Summary = "DeleteWorkPermitApplicationPrimaryApplicantExperience")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entWorkPermitApplicationPrimaryApplicantExperienceList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> DeleteWorkPermitApplicationPrimaryApplicantExperience(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentApplicationServiceEndPoint"))
                {
                    var client1 = new WorkPermitApplicationService.WorkPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entWorkPermitApplicationPrimaryApplicantExperienceList lentWorkPermitApplicationPrimaryApplicantExperienceList = await client1.DeleteWorkPermitApplicationPrimaryApplicantExperienceAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentWorkPermitApplicationPrimaryApplicantExperienceList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }
        #endregion

        #endregion

        #region Required Qualification & Experience

        #region DeleteWorkPermitApplicationPrimaryApplicantQualification

        [HttpPost]
        [Route("DeleteWorkPermitApplicationRequiredQualification")]
        [SwaggerOperation(Tags = new[] { "PermitApplication/Common" }, Summary = "DeleteWorkPermitApplicationRequiredQualification")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entWorkPermitApplicationPrimaryApplicantQualificationList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> DeleteWorkPermitApplicationRequiredQualification(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentApplicationServiceEndPoint"))
                {
                    var client1 = new WorkPermitApplicationService.WorkPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entWorkPermitApplicationPrimaryApplicantQualificationList lentWorkPermitApplicationPrimaryApplicantQualificationList = await client1.DeleteWorkPermitApplicationRequiredQualificationAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentWorkPermitApplicationPrimaryApplicantQualificationList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }
        #endregion

        #region DeleteWorkPermitApplicationRequiredExperience

        [HttpPost]
        [Route("DeleteWorkPermitApplicationRequiredExperience")]
        [SwaggerOperation(Tags = new[] { "PermitApplication/Common" }, Summary = "DeleteWorkPermitApplicationRequiredExperience")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entWorkPermitApplicationPrimaryApplicantExperienceList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> DeleteWorkPermitApplicationRequiredExperience(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentApplicationServiceEndPoint"))
                {
                    var client1 = new WorkPermitApplicationService.WorkPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entWorkPermitApplicationPrimaryApplicantExperienceList lentWorkPermitApplicationPrimaryApplicantExperienceList = await client1.DeleteWorkPermitApplicationRequiredExperienceAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentWorkPermitApplicationPrimaryApplicantExperienceList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }
        #endregion

        #endregion

        #region CancelPermitApplication

        [HttpPost]
        [Route("CancelPermitApplication")]
        [SwaggerOperation(Tags = new[] { "PermitApplication/Common" }, Summary = "CancelPermitApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CancelPermitApplication(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentApplicationServiceEndPoint"))
                {
                    var client1 = new WorkPermitApplicationService.WorkPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entPermitApplication lentPermitApplication = await client1.CancelPermitApplicationAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }
        #endregion

        #region Additional Info and Document

        #region Save Additional Info and Document

        [HttpPost]
        [Route("SaveAdditionalInfoWorkPermit")]
        [SwaggerOperation(Tags = new[] { "PermitApplication" }, Summary = "SaveAdditionalInfoWorkPermit")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveAdditionalInfo(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentApplicationServiceEndPoint"))
                {
                    var client1 = new WorkPermitApplicationService.WorkPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entPermitApplication lentPermitApplication = await client1.SaveAdditionalInfoandDocumentAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region DeleteWorkPermitApplicationLocalPersonAndPositionDetailDocmunet

        [HttpPost]
        [Route("DeleteApplicationAdditonalInfoDocument")]
        [SwaggerOperation(Tags = new[] { "PermitApplication/WorkPermit" }, Summary = "DeleteApplicationAdditonalInfoDocument")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entWorkPermitApplicationDocuments))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> DeleteApplicationAdditonalInfoDocument(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentApplicationServiceEndPoint"))
                {
                    var client1 = new WorkPermitApplicationService.WorkPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entWorkPermitApplicationDocuments lentWorkPermitApplicationDocuments = await client1.DeleteApplicationAdditonalInfoDocumentAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentWorkPermitApplicationDocuments));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #endregion

        #region Employee Contract Benifit Detail

        [HttpPost]
        [Route("LoadContratcBenifitDetail")]
        [SwaggerOperation(Tags = new[] { "PermitApplication/Common" }, Summary = "LoadContratcBenifitDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entWorkPermitApplicationEmployeeContractDetail))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadContratcBenifitDetail(entWorkPermitApplicationEmployeeContractDetail aentWorkPermitApplicationEmployeeContractDetail)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentApplicationServiceEndPoint"))
                {
                    var client1 = new WorkPermitApplicationService.WorkPermitApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entWorkPermitApplicationEmployeeContractDetail lentPermitApplication = await client1.LoadContratcBenifitDetailAsync(aentWorkPermitApplicationEmployeeContractDetail, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }



        #endregion

        #region WorkPermitApplicationGroup

        [HttpGet]
        [Route("CreateWorkPermitGroup")]
        [SwaggerOperation(Tags = new[] { "WorkPermit" }, Summary = "CreateWorkPermitGroup")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entWorkPermitApplicationGroup))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateWorkPermitGroup()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentApplicationServiceEndPoint"))
                {
                    var client1 = new WorkPermitApplicationService.WorkPermitApplicationServiceClient(channel1);
                    Empty lempty = new Empty();
                    entWorkPermitApplicationGroup lentWorkPermitApplicationGroup = await client1.CreateWorkPermitApplicationGroupAsync(lempty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentWorkPermitApplicationGroup));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("OpenWorkPermitGroup")]
        [SwaggerOperation(Tags = new[] { "WorkPermit" }, Summary = "OpenWorkPermitGroup")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entWorkPermitApplicationGroup))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenWorkPermitGroup(entStringData aentStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentApplicationServiceEndPoint"))
                {
                    var client1 = new WorkPermitApplicationService.WorkPermitApplicationServiceClient(channel1);
                    Empty lempty = new Empty();
                    entWorkPermitApplicationGroup lentWorkPermitApplicationGroup = await client1.OpenWorkPermitApplicationGroupAsync(aentStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentWorkPermitApplicationGroup));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("SaveWorkPermitGroup")]
        [SwaggerOperation(Tags = new[] { "WorkPermit" }, Summary = "SaveWorkPermitGroup")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entWorkPermitApplicationGroup))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveWorkPermitGroup(entWorkPermitApplicationGroup aentWorkPermitApplicationGroup)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentApplicationServiceEndPoint"))
                {
                    var client1 = new WorkPermitApplicationService.WorkPermitApplicationServiceClient(channel1);
                    Empty lempty = new Empty();
                    entWorkPermitApplicationGroup lentWorkPermitApplicationGroup = await client1.SaveWorkPermitApplicationGroupAsync(aentWorkPermitApplicationGroup, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentWorkPermitApplicationGroup));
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

