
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
    [Route("InternalPortal/ExemptionApproval")]
    public class ExemptionApprovalController : ControllerBase
    {
        private readonly IHttpContextAccessor _context;
        private readonly string Token;
        private gRPCMetadata gRPCMetadata;
        private ExemptionApprovalService.ExemptionApprovalServiceClient? _ExemptionApprovalServiceClient = null;
        public ExemptionApprovalController(IHttpContextAccessor context)
        {
            Token = context.HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            this.gRPCMetadata = new gRPCMetadata(Token);
        }

        #region GetExemptionApplicationInitialData
        [HttpGet]
        [Route("GetExemptionApplicationInitialData")]
        [SwaggerOperation(Tags = new[] { "ExemptionApproval" }, Summary = "GetExemptionApplicationInitialData")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDDLData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> GetExemptionApplicationInitialData()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ExemptionApprovalEndPoint"))
                {
                    var client1 = new ExemptionApprovalService.ExemptionApprovalServiceClient(channel1);
                    Empty empty = new Empty();
                    entDDLData lentDDLData = new entDDLData();
                    lentDDLData = await client1.GetExemptionApplicationInitialDataAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentDDLData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }
        #endregion

        #region CreateNewExemptionApplicationSearch

        [HttpGet]
        [Route("CreateNewExemptionApplicationSearch")]
        [SwaggerOperation(Tags = new[] { "ExemptionApproval" }, Summary = "CreateNewExemptionApplicationSearch")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entExemptionApplicationSearch))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewExemptionApplicationSearch()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ExemptionApprovalEndPoint"))
                {
                    var client1 = new ExemptionApprovalService.ExemptionApprovalServiceClient(channel1);
                    Empty empty = new Empty();
                    entExemptionApplicationSearch lentPermitApplicationSearch = new entExemptionApplicationSearch();
                    lentPermitApplicationSearch = await client1.CreateNewExemptionApplicationSearchAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplicationSearch));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region SearchExemptionApplication

        [HttpPost]
        [Route("SearchExemptionApplication")]
        [SwaggerOperation(Tags = new[] { "ExemptionApproval" }, Summary = "SearchExemptionApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entExemptionApplicationSearchResult))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SearchExemptionApplication(entExemptionApplicationSearch aentExemptionApplicationSearch)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ExemptionApprovalEndPoint"))
                {
                    var client1 = new ExemptionApprovalService.ExemptionApprovalServiceClient(channel1);
                    entExemptionApplicationSearchResult lentExemptionApplicationSearchResult = new entExemptionApplicationSearchResult();
                    lentExemptionApplicationSearchResult = await client1.SearchExemptionApplicationAsync(aentExemptionApplicationSearch, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentExemptionApplicationSearchResult));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region CreateNewExemptionApplication

        [HttpPost]
        [Route("CreateNewExemptionApplication")]
        [SwaggerOperation(Tags = new[] { "ExemptionApproval" }, Summary = "CreateNewExemptionApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewExemptionApplication(entCreateApplicationBasedonQuestionaries aentPassingParam)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ExemptionApprovalEndPoint"))
                {
                    var client1 = new ExemptionApprovalService.ExemptionApprovalServiceClient(channel1);
                    Empty empty = new Empty();
                    entPermitApplication lentPermitApplication = new entPermitApplication();
                    lentPermitApplication = await client1.CreateNewPermitApplicationAsync(aentPassingParam, gRPCMetadata.metadata);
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
        [Route("OpenExemptionApplication")]
        [SwaggerOperation(Tags = new[] { "ExemptionApproval" }, Summary = "OpenExemptionApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenExemptionApplication(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ExemptionApprovalEndPoint"))
                {
                    var client1 = new ExemptionApprovalService.ExemptionApprovalServiceClient(channel1);
                    Empty empty = new Empty();
                    entPermitApplication lentPermitApplication = new entPermitApplication();
                    lentPermitApplication = await client1.OpenExemptionApplicationAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region LoadExemptionApplicationPrimaryApplicantDetails
        [HttpPost]
        [Route("LoadExemptionApplicationPrimaryApplicantDetails")]
        [SwaggerOperation(Tags = new string[] { "ExemptionApproval" }, Summary = "LoadExemptionApplicationPrimaryApplicantDetails")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadExemptionApplicationPrimaryApplicantDetails(entPermitApplication aentPermitApplication)
        {
            try
            {
                using var channel = gRPCChannel.GetChannel("ExemptionApprovalEndPoint");
                Empty empty = new Empty();
                var client = new ExemptionApprovalService.ExemptionApprovalServiceClient(channel);
                entPermitApplication response = await client.LoadExemptionApplicationPrimaryApplicantDetailsAsync(aentPermitApplication, gRPCMetadata.metadata);
                return await Task.FromResult(this.GetResponse(response));
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }
        #endregion

        [HttpPost]
        [Route("SaveExemptionApplicationPrimaryApplicantDetail")]
        [SwaggerOperation(Tags = new string[] { "Exemption" }, Summary = "SaveExemptionApplicationPrimaryApplicantDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entExemptionApplicationPrimaryApplicantDetail))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveExemptionApplicationPrimaryApplicantDetail(entExemptionApplicationPrimaryApplicantDetail aentExemptionApplicationPrimaryApplicantDetail)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ExemptionApprovalEndPoint"))
                {
                    Empty empty = new Empty();
                    var client = new ExemptionApprovalService.ExemptionApprovalServiceClient(channel1);
                    entExemptionApplicationPrimaryApplicantDetail response = await client.SaveExemptionApplicationPrimaryApplicantDetailAsync(aentExemptionApplicationPrimaryApplicantDetail, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(response));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }

        #region LoadExemptionApplicationPrimaryApplicantDocuments
        [HttpPost]
        [Route("LoadExemptionApplicationPrimaryApplicantDocuments")]
        [SwaggerOperation(Tags = new string[] { "ExemptionApproval" }, Summary = "LoadExemptionApplicationPrimaryApplicantDocuments")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadExemptionApplicationPrimaryApplicantDocuments(entPermitApplication aentPermitApplication)
        {
            try
            {
                using var channel = gRPCChannel.GetChannel("ExemptionApprovalEndPoint");
                Empty empty = new Empty();
                var client = new ExemptionApprovalService.ExemptionApprovalServiceClient(channel);
                entPermitApplication response = await client.LoadExemptionApplicationPrimaryApplicantDocumentsAsync(aentPermitApplication, gRPCMetadata.metadata);
                return await Task.FromResult(this.GetResponse(response));
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }
        #endregion

        #region LoadExemptionApplicationDependentDetails
        [HttpPost]
        [Route("LoadExemptionApplicationDependentDetails")]
        [SwaggerOperation(Tags = new string[] { "ExemptionApproval" }, Summary = "LoadExemptionApplicationDependentDetails")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadExemptionApplicationDependentDetails(entPermitApplication aentPermitApplication)
        {
            try
            {
                using var channel = gRPCChannel.GetChannel("ExemptionApprovalEndPoint");
                Empty empty = new Empty();
                var client = new ExemptionApprovalService.ExemptionApprovalServiceClient(channel);
                entPermitApplication response = await client.LoadExemptionApplicationDependentDetailsAsync(aentPermitApplication, gRPCMetadata.metadata);
                return await Task.FromResult(this.GetResponse(response));
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }
        #endregion

        #region LoadExemptionApplicationGuardianDetails
        [HttpPost]
        [Route("LoadExemptionApplicationGuardianDetails")]
        [SwaggerOperation(Tags = new string[] { "ExemptionApproval" }, Summary = "LoadExemptionApplicationGuardianDetails")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadExemptionApplicationGuardianDetails(entPermitApplication aentPermitApplication)
        {
            try
            {
                using var channel = gRPCChannel.GetChannel("ExemptionApprovalEndPoint");
                Empty empty = new Empty();
                var client = new ExemptionApprovalService.ExemptionApprovalServiceClient(channel);
                entPermitApplication response = await client.LoadExemptionApplicationGuardianDetailsAsync(aentPermitApplication, gRPCMetadata.metadata);
                return await Task.FromResult(this.GetResponse(response));
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }
        #endregion

        #region LoadPermitApplicationFijiCitizenFamilyMemberParentDetails
        [HttpPost]
        [Route("LoadExemptionApplicationFamilymenberFijiCitizenDetails")]
        [SwaggerOperation(Tags = new string[] { "ExemptionApproval" }, Summary = "LoadPermitApplicationFijiCitizenFamilyMemberParentDetails")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadPermitApplicationFijiCitizenFamilyMemberParentDetails(entPermitApplication aentPermitApplication)
        {
            try
            {
                using var channel = gRPCChannel.GetChannel("ExemptionApprovalEndPoint");
                Empty empty = new Empty();
                var client = new ExemptionApprovalService.ExemptionApprovalServiceClient(channel);
                entPermitApplication response = await client.LoadPermitApplicationFijiCitizenFamilyMemberParentDetailsAsync(aentPermitApplication, gRPCMetadata.metadata);
                return await Task.FromResult(this.GetResponse(response));
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }
        #endregion

        #region LoadPermitApplicationFijiCitizenFamilyMemberParentDocuments
        [HttpPost]
        [Route("LoadPermitApplicationFijiCitizenFamilyMemberParentDocuments")]
        [SwaggerOperation(Tags = new string[] { "ExemptionApproval" }, Summary = "LoadPermitApplicationFijiCitizenFamilyMemberParentDocuments")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadPermitApplicationFijiCitizenFamilyMemberParentDocuments(entPermitApplication aentPermitApplication)
        {
            try
            {
                using var channel = gRPCChannel.GetChannel("ExemptionApprovalEndPoint");
                Empty empty = new Empty();
                var client = new ExemptionApprovalService.ExemptionApprovalServiceClient(channel);
                entPermitApplication response = await client.LoadPermitApplicationFijiCitizenFamilyMemberParentDocumentsAsync(aentPermitApplication, gRPCMetadata.metadata);
                return await Task.FromResult(this.GetResponse(response));
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }
        #endregion

        #region LoadExemptionApplicationImediadteFamilyMemberDetails
        [HttpPost]
        [Route("LoadExemptionApplicationImediadteFamilyMemberDetails")]
        [SwaggerOperation(Tags = new string[] { "ExemptionApproval" }, Summary = "LoadExemptionApplicationImediadteFamilyMemberDetails")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadExemptionApplicationImediadteFamilyMemberDetails(entPermitApplication aentPermitApplication)
        {
            try
            {
                using var channel = gRPCChannel.GetChannel("ExemptionApprovalEndPoint");
                Empty empty = new Empty();
                var client = new ExemptionApprovalService.ExemptionApprovalServiceClient(channel);
                entPermitApplication response = await client.LoadExemptionApplicationImediadteFamilyMemberDetailsAsync(aentPermitApplication, gRPCMetadata.metadata);
                return await Task.FromResult(this.GetResponse(response));
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }
        #endregion

        #region LoadExemptionApplicationEmploymentDetails
        [HttpPost]
        [Route("LoadExemptionApplicationEmploymentDetails")]
        [SwaggerOperation(Tags = new string[] { "ExemptionApproval" }, Summary = "LoadExemptionApplicationEmploymentDetails")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadExemptionApplicationEmploymentDetails(entPermitApplication aentPermitApplication)
        {
            try
            {
                using var channel = gRPCChannel.GetChannel("ExemptionApprovalEndPoint");
                Empty empty = new Empty();
                var client = new ExemptionApprovalService.ExemptionApprovalServiceClient(channel);
                entPermitApplication response = await client.LoadExemptionApplicationEmploymentDetailsAsync(aentPermitApplication, gRPCMetadata.metadata);
                return await Task.FromResult(this.GetResponse(response));
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }
        #endregion

        #region LoadExemptionApplicationExemptedPersonDetails
        [HttpPost]
        [Route("LoadExemptionApplicationExemptedPersonDetails")]
        [SwaggerOperation(Tags = new string[] { "ExemptionApproval" }, Summary = "LoadExemptionApplicationExemptedPersonDetails")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadExemptionApplicationExemptedPersonDetails(entPermitApplication aentPermitApplication)
        {
            try
            {
                using var channel = gRPCChannel.GetChannel("ExemptionApprovalEndPoint");
                Empty empty = new Empty();
                var client = new ExemptionApprovalService.ExemptionApprovalServiceClient(channel);
                entPermitApplication response = await client.LoadExemptionApplicationExemptedPersonDetailsAsync(aentPermitApplication, gRPCMetadata.metadata);
                return await Task.FromResult(this.GetResponse(response));
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }
        #endregion

        #region LoadExemptionApplicationAuthorizedPersonDetails
        [HttpPost]
        [Route("LoadExemptionApplicationAuthorizedPersonDetails")]
        [SwaggerOperation(Tags = new string[] { "ExemptionApproval" }, Summary = "LoadExemptionApplicationAuthorizedPersonDetails")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadExemptionApplicationAuthorizedPersonDetails(entPermitApplication aentPermitApplication)
        {
            try
            {
                using var channel = gRPCChannel.GetChannel("ExemptionApprovalEndPoint");
                Empty empty = new Empty();
                var client = new ExemptionApprovalService.ExemptionApprovalServiceClient(channel);
                entPermitApplication response = await client.LoadExemptionApplicationAuthorizedPersonDetailsAsync(aentPermitApplication, gRPCMetadata.metadata);
                return await Task.FromResult(this.GetResponse(response));
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }
        #endregion

        #region LoadExemptionApplicationAssistingPersonDetails
        [HttpPost]
        [Route("LoadExemptionApplicationAssistingPersonDetails")]
        [SwaggerOperation(Tags = new string[] { "ExemptionApproval" }, Summary = "LoadExemptionApplicationAssistingPersonDetails")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadExemptionApplicationAssistingPersonDetails(entPermitApplication aentPermitApplication)
        {
            try
            {
                using var channel = gRPCChannel.GetChannel("ExemptionApprovalEndPoint");
                Empty empty = new Empty();
                var client = new ExemptionApprovalService.ExemptionApprovalServiceClient(channel);
                entPermitApplication response = await client.LoadExemptionApplicationAssistingPersonDetailsAsync(aentPermitApplication, gRPCMetadata.metadata);
                return await Task.FromResult(this.GetResponse(response));
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }
        #endregion

        #region LoadExemptionApplicationRecommendationDetails
        [HttpPost]
        [Route("LoadExemptionApplicationRecommendationDetails")]
        [SwaggerOperation(Tags = new string[] { "ExemptionApproval" }, Summary = "LoadExemptionApplicationRecommendationDetails")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadExemptionApplicationRecommendationDetails(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ExemptionApprovalEndPoint"))
                {
                    Empty lempty = new Empty();
                    var client = new ExemptionApprovalService.ExemptionApprovalServiceClient(channel1);
                    entPermitApplication response = await client.LoadExemptionApplicationRecommendationDetailsAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(response));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }
        #endregion

        #region OpenExemptionApplicationDocumentsDetail
        [HttpPost]
        [Route("OpenExemptionApplicationDocumentsDetail")]
        [SwaggerOperation(Tags = new string[] { "ExemptionApproval" }, Summary = "OpenExemptionApplicationDocumentsDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entExemptionApplicationDocumentDetail))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenExemptionApplicationDocumentsDetail(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ExemptionApprovalEndPoint"))
                {
                    Empty lempty = new Empty();
                    var client = new ExemptionApprovalService.ExemptionApprovalServiceClient(channel1);
                    entExemptionApplicationDocumentDetail response = await client.OpenExemptionApplicationDocumentsDetailAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(response));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }

        #endregion

        #region SaveExemptionApplicationDocumentsDetail
        [HttpPost]
        [Route("SaveExemptionApplicationDocumentsDetail")]
        [SwaggerOperation(Tags = new string[] { "ExemptionApproval" }, Summary = "SaveExemptionApplicationDocumentsDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entExemptionApplicationDocumentDetailList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveExemptionApplicationDocumentsDetail(entExemptionApplicationDocumentDetail aentExemptionApplicationDocumentDetail)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ExemptionApprovalEndPoint"))
                {
                    Empty lempty = new Empty();
                    var client = new ExemptionApprovalService.ExemptionApprovalServiceClient(channel1);
                    entExemptionApplicationDocumentDetailList response = await client.SaveExemptionApplicationDocumentsDetailAsync(aentExemptionApplicationDocumentDetail, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(response));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }
        #endregion

        #region DownloadExemptionApplicationSearch
        [HttpPost]
        [Route("DownloadExemptionApplicationSearch")]
        [SwaggerOperation(Tags = new string[] { "ExemptionApproval" }, Summary = "DownloadExemptionApplicationSearch")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> DownloadExemptionApplicationSearch(entExemptionApplicationSearch aentExemptionApplicationSearch)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ExemptionApprovalEndPoint"))
                {
                    Empty lempty = new Empty();
                    var client = new ExemptionApprovalService.ExemptionApprovalServiceClient (channel1);
                    entByteData lentByteData = await client.DownloadExemptionApplicationSearchAsync(aentExemptionApplicationSearch, gRPCMetadata.metadata);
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
        #endregion

        #region SaveExemptionApplicationPrimaryApplicantDependentsDetail

        [HttpPost]
        [Route("SaveExemptionApplicationPrimaryApplicantDependentsDetail")]
        [SwaggerOperation(Tags = new string[] { "ExemptionApproval" }, Summary = "SaveExemptionApplicationPrimaryApplicantDependentsDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entExemptionApplicationPrimaryApplicantDependentsDetailList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveExemptionApplicationPrimaryApplicantDependentsDetail(entExemptionApplicationPrimaryApplicantDependentsDetail aentExemptionApplicationPrimaryApplicantDependentDetails)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ExemptionApprovalEndPoint"))
                {
                    Empty empty = new Empty();
                    var client = new ExemptionApprovalService.ExemptionApprovalServiceClient(channel1);
                    entExemptionApplicationPrimaryApplicantDependentsDetailList response = await client.SaveExemptionApplicationPrimaryApplicantDependentsDetailAsync(aentExemptionApplicationPrimaryApplicantDependentDetails, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(response));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }

        #endregion

        #region OpenExemptionApplicationPrimaryApplicantDependentsDetail

        [HttpPost]
        [Route("OpenExemptionApplicationPrimaryApplicantDependentsDetail")]
        [SwaggerOperation(Tags = new string[] { "ExemptionApproval" }, Summary = "OpenExemptionApplicationPrimaryApplicantDependentsDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entExemptionApplicationPrimaryApplicantDependentsDetail))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenExemptionApplicationPrimaryApplicantDependentsDetail(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ExemptionApprovalEndPoint"))
                {
                    Empty empty = new Empty();
                    var client = new ExemptionApprovalService.ExemptionApprovalServiceClient(channel1);
                    entExemptionApplicationPrimaryApplicantDependentsDetail response = await client.OpenExemptionApplicationPrimaryApplicantDependentsDetailAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(response));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }
        #endregion

        #region Print Exemption

        [HttpPost]
        [Route("PrintExemptionLetterForExemption")]
        [SwaggerOperation(Tags = new[] { "ExemptionApproval" }, Summary = "PrintExemptionLetterForExemption")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> PrintExemptionLetterForExemption(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ExemptionApprovalEndPoint"))
                {
                    var client1 = new  ExemptionApprovalService.ExemptionApprovalServiceClient(channel1);
                    Empty empty = new Empty();
                    entByteData lentByteData = await client1.PrintExemptionLetterForExemptionAsync(aentLongData, this.gRPCMetadata.metadata);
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
        [Route("PrintRejectionExemption")]
        [SwaggerOperation(Tags = new[] { "ExemptionApproval" }, Summary = "PrintRejectionExemption")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> PrintRejectionExemption(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ExemptionApprovalEndPoint"))
                {
                    var client1 = new  ExemptionApprovalService.ExemptionApprovalServiceClient(channel1);
                    Empty empty = new Empty();
                    entByteData lentByteData = await client1.PrintRejectionExemptionAsync(aentLongData, this.gRPCMetadata.metadata);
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

        #region CheckWhetherLoggedinUserisHigherOfficerforExemption
        [HttpPost]
        [Route("CheckWhetherLoggedinUserisHigherOfficerforExemption")]
        [SwaggerOperation(Tags = new string[] { "ExemptionApproval" }, Summary = "CheckWhetherLoggedinUserisHigherOfficerforExemption")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplicationAssignedOfficerHistory))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CheckWhetherLoggedinUserisHigherOfficerforExemption(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ExemptionApprovalEndPoint"))
                {
                    Empty lempty = new Empty();
                    var client = new ExemptionApprovalService.ExemptionApprovalServiceClient (channel1);
                    entPermitApplicationAssignedOfficerHistory response = await client.CheckWhetherLoggedinUserisHigherOfficerforExemptionAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(response));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }
        #endregion

        #region CheckWhetherLoggedinUserisHigherOfficerforExemption
        [HttpPost]
        [Route("LoadExemptionNextActionAndOfficerByRecommendationValue")]
        [SwaggerOperation(Tags = new string[] { "ExemptionApproval" }, Summary = "LoadExemptionNextActionAndOfficerByRecommendationValue")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPassingParam))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadExemptionNextActionAndOfficerByRecommendationValue(entStringData aentStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ExemptionApprovalEndPoint"))
                {
                    Empty lempty = new Empty();
                    var client = new ExemptionApprovalService.ExemptionApprovalServiceClient (channel1);
                    entPassingParam response = await client.LoadNextActionAndOfficerByRecommendationValueAsync(aentStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(response));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }
        #endregion

        #region SaveExemptionApplicationAssignedOfficerSelfAssign
        [HttpPost]
        [Route("SaveExemptionApplicationAssignedOfficerSelfAssign")]
        [SwaggerOperation(Tags = new string[] { "ExemptionApproval" }, Summary = "SaveExemptionApplicationAssignedOfficerSelfAssign")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveExemptionApplicationAssignedOfficerSelfAssign(entPermitApplicationAssignedOfficerHistory aentPermitApplicationAssignedOfficerHistory)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ExemptionApprovalEndPoint"))
                {
                    Empty lempty = new Empty();
                    var client = new ExemptionApprovalService.ExemptionApprovalServiceClient (channel1);
                    entPermitApplication response = await client.SaveExemptionApplicationAssignedOfficerSelfAssignAsync(aentPermitApplicationAssignedOfficerHistory, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(response));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }
        #endregion

        #region SaveExemptionApplicationHigherOfficerManualAssign
        [HttpPost]
        [Route("SaveExemptionApplicationHigherOfficerManualAssign")]
        [SwaggerOperation(Tags = new string[] { "ExemptionApproval" }, Summary = "SaveExemptionApplicationHigherOfficerManualAssign")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveExemptionApplicationHigherOfficerManualAssign(entPermitApplicationAssignedOfficerHistory aentPermitApplicationAssignedOfficerHistory)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ExemptionApprovalEndPoint"))
                {
                    Empty lempty = new Empty();
                    var client = new ExemptionApprovalService.ExemptionApprovalServiceClient (channel1);
                    entPermitApplication response = await client.SaveExemptionApplicationHigherOfficerManualAssignAsync(aentPermitApplicationAssignedOfficerHistory, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(response));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }
        #endregion

        #region SaveExemptionApplicationRecommendation

        [HttpPost]
        [Route("SaveExemptionApplicationRecommendation")]
        [SwaggerOperation(Tags = new string[] { "ExemptionApproval" }, Summary = "SaveExemptionApplicationRecommendation")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveExemptionApplicationRecommendation(entPermitApplicationRecommendation aentPermitApplicationRecommendation)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ExemptionApprovalEndPoint"))
                {
                    Empty lempty = new Empty();
                    var client = new ExemptionApprovalService.ExemptionApprovalServiceClient (channel1);
                    entPermitApplication response = await client.SaveExemptionApplicationRecommendationAsync(aentPermitApplicationRecommendation, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(response));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }
        #endregion

        #region CreateNewExemptionPermitApplicationRecommendationOnhold
        [HttpGet]
        [Route("CreateNewExemptionPermitApplicationRecommendationOnhold")]
        [SwaggerOperation(Tags = new string[] { "ExemptionApproval" }, Summary = "CreateNewExemptionPermitApplicationRecommendationOnhold")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplicationRecommendationOnhold))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewExemptionPermitApplicationRecommendationOnhold()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ExemptionApprovalEndPoint"))
                {
                    Empty lempty = new Empty();
                    var client = new ExemptionApprovalService.ExemptionApprovalServiceClient(channel1);
                    entPermitApplicationRecommendationOnhold response = await client.CreateNewExemptionPermitApplicationRecommendationOnholdAsync(lempty, gRPCMetadata.metadata);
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
        [Route("OpenExemptionRecommendationCustomerResponseDocumentDetail")]
        [SwaggerOperation(Tags = new string[] { "Exemption" }, Summary = "OpenExemptionRecommendationCustomerResponseDocumentDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplicationRecommendationCustomerResponseDocumentDetail))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenExemptionRecommendationCustomerResponseDocumentDetail(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ExemptionApprovalEndPoint"))
                {
                    Empty lempty = new Empty();
                    var client = new ExemptionApprovalService.ExemptionApprovalServiceClient(channel1);
                    entPermitApplicationRecommendationCustomerResponseDocumentDetail response = await client.OpenExemptionRecommendationCustomerResponseDocumentDetailAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(response));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }

        [HttpPost]
        [Route("SaveExemptionRecommendationCustomerResponseDocumentDetail")]
        [SwaggerOperation(Tags = new string[] { "Exemption" }, Summary = "SaveExemptionRecommendationCustomerResponseDocumentDetail")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplicationRecommendationCustomerResponseDocumentDetailList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveExemptionRecommendationCustomerResponseDocumentDetail(entPermitApplicationRecommendationCustomerResponseDocumentDetail aentPermitApplicationRecommendationCustomerResponseDocumentDetail)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ExemptionApprovalEndPoint"))
                {
                    Empty lempty = new Empty();
                    var client = new ExemptionApprovalService.ExemptionApprovalServiceClient(channel1);
                    entPermitApplicationRecommendationCustomerResponseDocumentDetailList response = await client.SaveExemptionRecommendationCustomerResponseDocumentDetailAsync(aentPermitApplicationRecommendationCustomerResponseDocumentDetail, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(response));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }

        [HttpPost]
        [Route("CancelExemptionExistingPermitApplication")]
        [SwaggerOperation(Tags = new string[] { "Exemption" }, Summary = "CancelExemptionExistingPermitApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entExemptionExistingPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CancelExemptionExistingPermitApplication(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ExemptionApprovalEndPoint"))
                {
                    Empty lempty = new Empty();
                    var client = new ExemptionApprovalService.ExemptionApprovalServiceClient(channel1);
                    entExemptionExistingPermitApplication response = await client.CancelExemptionExistingPermitApplicationAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(response));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }

        #region AlertPopupForExemptionInternalOfficer
        [HttpPost]
        [Route("AlertPopupForExemptionInternalOfficer")]
        [SwaggerOperation(Tags = new[] { "Exemption" }, Summary = "AlertPopupForExemptionInternalOfficer")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> AlertPopupForExemptionInternalOfficer(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ExemptionApprovalEndPoint"))
                {
                    Empty lempty = new Empty();
                    var client = new ExemptionApprovalService.ExemptionApprovalServiceClient(channel1);
                    entPermitApplication response = await client.AlertPopupForExemptionInternalOfficerAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(response));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetResponse(ex.Message));
            }
        }

        #endregion

    }
}
