using ApplicationEntity;
using Galaxy.APIUtility;
using Google.Protobuf.WellKnownTypes;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using ITGCommonServiceContract;
using System.Threading.Channels;
using Grpc.Core;
using ITGAdminServiceContract;
using RegistrationApprovalEntity;

namespace EmbassyRegistration.API.Controllers
{
    [ApiController]
    [Route("embassyregistration")]

    public class EmbassyRegistrationController : ControllerBase
    {
        private readonly IHttpContextAccessor _context;
        private readonly string Token;
        private gRPCMetadata gRPCMetadata;
        public EmbassyRegistrationController(IHttpContextAccessor context)
        {
            Token = context.HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            this.gRPCMetadata = new gRPCMetadata(Token);
        }
        private EmbassyRegistrationApprovalService.EmbassyRegistrationApprovalServiceClient? _EmbassyRegistrationServiceClient = null;

      
        #region Embassy Registration Search

        [HttpGet]
        [Route("GetEmbassyRegistrationSearchInitialData")]
        [SwaggerOperation(Tags = new[] { "Embassy Registration" }, Summary = "getembassyregistrationsearchinitialdata")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDDLData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> GetEmbassyRegistrationSearchInitialData()
        {
            entDDLData lentDDLData;
            try
            {
                using (var lchannel = gRPCChannel.GetChannel("EmbassyRegistrationApprovalEndPoint"))
                {
                    EmbassyRegistrationApprovalService.EmbassyRegistrationApprovalServiceClient _EmbassyRegistrationServiceClient = new EmbassyRegistrationApprovalService.EmbassyRegistrationApprovalServiceClient(lchannel);
                    lentDDLData = await _EmbassyRegistrationServiceClient.GetEmbassyRegistrationSearchInitialDataAsync(new Empty(), gRPCMetadata.metadata);
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }

            return await Task.FromResult(this.GetResponse(lentDDLData));
        }

        [HttpGet]
        [Route("GetEmbassyRegistrationSearch")]
        [SwaggerOperation(Tags = new string[] { "Embassy Registration" }, Summary = "getembassyregistrationsearch")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmbassyRegistrationSearchscreen))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> GetEmbassyRegistrationSearch()
        {
            entEmbassyRegistrationSearchscreen lentEmbassyRegistrationSearchscreen = new entEmbassyRegistrationSearchscreen();
            try
            {
                using (var lchannel = gRPCChannel.GetChannel("EmbassyRegistrationApprovalEndPoint"))
                {
                    _EmbassyRegistrationServiceClient = new EmbassyRegistrationApprovalService.EmbassyRegistrationApprovalServiceClient(lchannel);
                    lentEmbassyRegistrationSearchscreen = await _EmbassyRegistrationServiceClient.GetEmbassyRegistrationSearchAsync(new Empty(), gRPCMetadata.metadata);
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
            return await Task.FromResult(this.GetResponse(lentEmbassyRegistrationSearchscreen));
        }

        [HttpPost]
        [Route("SearchEmbassyRegistration")]
        [SwaggerOperation(Tags = new string[] { "Embassy Registration" }, Summary = "searchembassyregistration")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmbassyRegistrationSearchResults))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SearchEmbassyRegistration(entEmbassyRegistrationSearchscreen aentEmbassyRegistrationSearchscreen)
        {
            entEmbassyRegistrationSearchResults lentEmbassyRegistrationSearchResults = new entEmbassyRegistrationSearchResults();
            try
            {
                using (var lchannel = gRPCChannel.GetChannel("EmbassyRegistrationApprovalEndPoint"))
                {
                    _EmbassyRegistrationServiceClient = new EmbassyRegistrationApprovalService.EmbassyRegistrationApprovalServiceClient(lchannel);
                    lentEmbassyRegistrationSearchResults = await _EmbassyRegistrationServiceClient.SearchEmbassyRegistrationAsync(aentEmbassyRegistrationSearchscreen, gRPCMetadata.metadata);
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
            return await Task.FromResult(this.GetResponse(lentEmbassyRegistrationSearchResults));
        }


        [HttpPost]
        [Route("LoadEmbassyRegistrationWithAllChilds")]
        [SwaggerOperation(Tags = new string[] { "Embassy Registration" }, Summary = "loadembassyregistrationwithallchilds")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmbassyRegistration))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadEmbassyRegistrationWithAllChilds(entLongData aentLongData)
        {
            entEmbassyRegistration lentEmbassyRegistration = new entEmbassyRegistration();
            try
            {
                using (var lchannel = gRPCChannel.GetChannel("EmbassyRegistrationApprovalEndPoint"))
                {
                    _EmbassyRegistrationServiceClient = new EmbassyRegistrationApprovalService.EmbassyRegistrationApprovalServiceClient(lchannel);
                    lentEmbassyRegistration = await _EmbassyRegistrationServiceClient.LoadEmbassyRegistrationWithAllChildsAsync(aentLongData, gRPCMetadata.metadata);
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
            return await Task.FromResult(this.GetResponse(lentEmbassyRegistration));
        }

        #endregion

        #region Embassy Registration Detail

        #region Save Embassy Registration  

        [HttpPost]
        [Route("SaveEmbassyRegistration")]
        [SwaggerOperation(Tags = new[] { "Embassy Registration" }, Summary = "saveembassyregistration")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmbassyRegistration))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveEmbassyRegistration(entEmbassyRegistration request)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmbassyRegistrationApprovalEndPoint"))
                {
                    _EmbassyRegistrationServiceClient = new EmbassyRegistrationApprovalService.EmbassyRegistrationApprovalServiceClient(channel1);
                    entEmbassyRegistration lentEmbassyRegistration = await _EmbassyRegistrationServiceClient.SaveEmbassyRegistrationAsync(request, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmbassyRegistration));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #endregion

        #region Embassy Registration Document

        #region Save Embassy Registration  Document

        [HttpPost]
        [Route("Document/SaveEmbassyRegistrationDocument")]
        [SwaggerOperation(Tags = new[] { "Embassy Registration / Document" }, Summary = "saveembassyregistrationdocument")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmbassyRegistrationDocumentList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveEmbassyRegistrationDocument(entEmbassyRegistrationDocument request)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmbassyRegistrationApprovalEndPoint"))
                {
                    _EmbassyRegistrationServiceClient = new EmbassyRegistrationApprovalService.EmbassyRegistrationApprovalServiceClient(channel1);
                    entEmbassyRegistrationDocumentList lentEmbassyRegistrationDocumentList = await _EmbassyRegistrationServiceClient.SaveEmbassyRegistrationDocumentAsync(request, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmbassyRegistrationDocumentList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region View Embassy Registration  Document

        [HttpPost]
        [Route("Document/ViewEmbassyRegistrationDocument")]
        [SwaggerOperation(Tags = new[] { "Embassy Registration / Document" }, Summary = "viewembassyregistrationdocument")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ViewEmbassyRegistrationDocument(entLongData request)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmbassyRegistrationApprovalEndPoint"))
                {
                    _EmbassyRegistrationServiceClient = new EmbassyRegistrationApprovalService.EmbassyRegistrationApprovalServiceClient(channel1);
                    entByteData lentByteData = await _EmbassyRegistrationServiceClient.ViewEmbassyRegistrationDocumentAsync(request, gRPCMetadata.metadata);
                    if (lentByteData.ByteData != null)
                    {
                        MemoryStream ms = new MemoryStream(lentByteData.ByteData.ToByteArray());
                        return await Task.FromResult(new FileStreamResult(ms, lentByteData.ContentType));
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

        #region OpenEmbassyRegistrationDocument

        [HttpPost]
        [Route("Document/OpenEmbassyRegistrationDocument")]
        [SwaggerOperation(Tags = new[] { "Embassy Registration / Document" }, Summary = "OpenEmbassyRegistrationDocument")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmbassyRegistrationDocument))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenEmbassyRegistrationDocument(entLongData request)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmbassyRegistrationApprovalEndPoint"))
                {
                    _EmbassyRegistrationServiceClient = new EmbassyRegistrationApprovalService.EmbassyRegistrationApprovalServiceClient(channel1);
                    entEmbassyRegistrationDocument lentEmbassyRegistrationDocument = await _EmbassyRegistrationServiceClient.OpenEmbassyRegistrationDocumentAsync(request, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmbassyRegistrationDocument));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #endregion

        #region Embassy Registration Notes

        #region Create New Embassy Registration Notes
        [HttpPost]
        [Route("Notes/CreateNewEmbassyRegistrationNotes")]
        [SwaggerOperation(Tags = new[] { "Embassy Registration / Notes" }, Summary = "createnewembassyregistrationnotes")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmbassyRegistrationNotes))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewEmbassyRegistrationNotes(entLongStringData request)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmbassyRegistrationApprovalEndPoint"))
                {
                    _EmbassyRegistrationServiceClient = new EmbassyRegistrationApprovalService.EmbassyRegistrationApprovalServiceClient(channel1);
                    entEmbassyRegistrationNotes lentMemberApplicationNotes = await _EmbassyRegistrationServiceClient.CreateNewEmbassyRegistrationNotesAsync(request, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentMemberApplicationNotes));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }



        #endregion

        #region Save Embassy Registration Notes  

        [HttpPost]
        [Route("Notes/SaveEmbassyRegistrationNotes")]
        [SwaggerOperation(Tags = new[] { "Embassy Registration / Notes" }, Summary = "saveembassyregistrationnotes")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmbassyRegistration))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveEmbassyRegistrationNotes(entEmbassyRegistrationNotes request)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmbassyRegistrationApprovalEndPoint"))
                {
                    _EmbassyRegistrationServiceClient = new EmbassyRegistrationApprovalService.EmbassyRegistrationApprovalServiceClient(channel1);
                    entEmbassyRegistration lentEmbassyRegistration = await _EmbassyRegistrationServiceClient.SaveEmbassyRegistrationNotesAsync(request, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmbassyRegistration));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #endregion

        #region Embassy Registration Assigned Officer

        #region Create Embassy Registration Assigned Officer History

        [HttpPost]
        [Route("AssignedOfficer/CreateEmbassyRegistrationAssignedOfficerHistory")]
        [SwaggerOperation(Tags = new[] { "Embassy Registration / Assigned Officer" }, Summary = "createembassyregistrationassignedofficerhistory")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmbassyRegistrationAssignedOfficerHistory))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateEmbassyRegistrationAssignedOfficerHistory(entEmbassyRegistrationAssignedOfficerHistory aentEmbassyRegistrationAssignedOfficerHistory)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmbassyRegistrationApprovalEndPoint"))
                {
                    _EmbassyRegistrationServiceClient = new EmbassyRegistrationApprovalService.EmbassyRegistrationApprovalServiceClient(channel1);
                    entEmbassyRegistrationAssignedOfficerHistory lentEmbassyRegistrationAssignedOfficerHistory = await _EmbassyRegistrationServiceClient.CreateEmbassyRegistrationAssignedOfficerHistoryAsync(aentEmbassyRegistrationAssignedOfficerHistory, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmbassyRegistrationAssignedOfficerHistory));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region Save Embassy Registration Assigned Officer Manual Assign

        [HttpPost]
        [Route("AssignedOfficer/SaveEmbassyRegistrationAssignedOfficerManualAssign")]
        [SwaggerOperation(Tags = new[] { "Embassy Registration / Assigned Officer" }, Summary = "saveembassyregistrationassignedofficermanualassign")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmbassyRegistration))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveEmbassyRegistrationAssignedOfficerManualAssign(entEmbassyRegistrationAssignedOfficerHistory request)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmbassyRegistrationApprovalEndPoint"))
                {
                    _EmbassyRegistrationServiceClient = new EmbassyRegistrationApprovalService.EmbassyRegistrationApprovalServiceClient(channel1);
                    entEmbassyRegistration lentEmbassyRegistration = await _EmbassyRegistrationServiceClient.SaveEmbassyRegistrationAssignedOfficerManualAssignAsync(request, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmbassyRegistration));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region Save Embassy Registration Assigned Officer Self Assign

        [HttpPost]
        [Route("AssignedOfficer/SaveEmbassyRegistrationAssignedOfficerSelfAssign")]
        [SwaggerOperation(Tags = new[] { "Embassy Registration / Assigned Officer" }, Summary = "saveembassyregistrationassignedofficerselfassign")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmbassyRegistration))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveEmbassyRegistrationAssignedOfficerSelfAssign(entEmbassyRegistrationAssignedOfficerHistory request)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmbassyRegistrationApprovalEndPoint"))
                {
                    _EmbassyRegistrationServiceClient = new EmbassyRegistrationApprovalService.EmbassyRegistrationApprovalServiceClient(channel1);
                    entEmbassyRegistration lentEmbassyRegistration = await _EmbassyRegistrationServiceClient.SaveEmbassyRegistrationAssignedOfficerSelfAssignAsync(request, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmbassyRegistration));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #endregion

        #region Embassy Registration EmailHistory

        [HttpPost]
        [Route("Email/LoadEmbassyRegistrationEmailHistoryByEmailHistoryId")]
        [SwaggerOperation(Tags = new[] { "Embassy Registration / Email History" }, Summary = "loadembassyregistrationemailhistorybyemailhistoryid")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmbassyRegistrationEmailHistory))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadEmbassyRegistrationEmailHistoryByEmailHistoryId(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmbassyRegistrationApprovalEndPoint"))
                {
                    _EmbassyRegistrationServiceClient = new EmbassyRegistrationApprovalService.EmbassyRegistrationApprovalServiceClient(channel1);
                    entEmbassyRegistrationEmailHistory lentEmbassyRegistrationEmailHistory = await _EmbassyRegistrationServiceClient.LoadEmbassyRegistrationEmailHistoryByEmailHistoryIdAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmbassyRegistrationEmailHistory));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region DownloadEmbassyregistrationSearchScreenResultData 


        [HttpPost]
        [Route("DownloadEmbassyregistrationSearchScreenResultData")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        [SwaggerOperation(Tags = new[] { "Embassy Registration / DownloadEmbassyregistrationSearchScreenResultData " }, Summary = "DownloadEmbassyregistrationSearchScreenResultData")]

        public async Task<IActionResult> DownloadEmbassyregistrationSearchScreenResultData(entEmbassyRegistrationSearchscreen arequest)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmbassyRegistrationApprovalEndPoint"))
                {
                    _EmbassyRegistrationServiceClient = new EmbassyRegistrationApprovalService.EmbassyRegistrationApprovalServiceClient(channel1);
                    entByteData lentByteData = await _EmbassyRegistrationServiceClient.DownloadEmbassyregistrationSearchScreenResultDataAsync(arequest, gRPCMetadata.metadata);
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

    }
}
