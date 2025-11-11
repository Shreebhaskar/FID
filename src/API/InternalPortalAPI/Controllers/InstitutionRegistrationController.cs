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

namespace InstitutionRegistration.API.Controllers
{
    [ApiController]
    [Route("institutionregistration")]

    public class InstitutionRegistrationController : ControllerBase
    {
        private readonly IHttpContextAccessor _context;
        private readonly string Token;
        private gRPCMetadata gRPCMetadata;
        public InstitutionRegistrationController(IHttpContextAccessor context)
        {
            Token = context.HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            this.gRPCMetadata = new gRPCMetadata(Token);
        }
        private InstitutionRegistrationApprovalService.InstitutionRegistrationApprovalServiceClient? _InstitutionRegistrationServiceClient = null;

       

        #region Institution Registration Search

        [HttpGet]
        [Route("GetInstitutionRegistrationSearchInitialData")]
        [SwaggerOperation(Tags = new[] { "Institution Registration" }, Summary = "getinstitutionregistrationsearchinitialdata")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDDLData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> GetInstitutionRegistrationSearchInitialData()
        {
            entDDLData lentDDLData;
            try
            {
                using (var lchannel = gRPCChannel.GetChannel("InstitutionRegistrationApprovalEndPoint"))
                {
                    InstitutionRegistrationApprovalService.InstitutionRegistrationApprovalServiceClient _InstitutionRegistrationServiceClient = new InstitutionRegistrationApprovalService.InstitutionRegistrationApprovalServiceClient(lchannel);
                    lentDDLData = await _InstitutionRegistrationServiceClient.GetInstitutionRegistrationSearchInitialDataAsync(new Empty(), gRPCMetadata.metadata);
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }

            return await Task.FromResult(this.GetResponse(lentDDLData));
        }

        [HttpGet]
        [Route("GetInstitutionRegistrationSearch")]
        [SwaggerOperation(Tags = new string[] { "Institution Registration" }, Summary = "getinstitutionregistrationsearch")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entInstitutionRegistrationSearchscreen))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> GetInstitutionRegistrationSearch()
        {
            entInstitutionRegistrationSearchscreen lentInstitutionRegistrationSearchscreen = new entInstitutionRegistrationSearchscreen();
            try
            {
                using (var lchannel = gRPCChannel.GetChannel("InstitutionRegistrationApprovalEndPoint"))
                {
                    _InstitutionRegistrationServiceClient = new InstitutionRegistrationApprovalService.InstitutionRegistrationApprovalServiceClient(lchannel);
                    lentInstitutionRegistrationSearchscreen = await _InstitutionRegistrationServiceClient.GetInstitutionRegistrationSearchAsync(new Empty(), gRPCMetadata.metadata);
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
            return await Task.FromResult(this.GetResponse(lentInstitutionRegistrationSearchscreen));
        }

        [HttpPost]
        [Route("SearchInstitutionRegistration")]
        [SwaggerOperation(Tags = new string[] { "Institution Registration" }, Summary = "searchinstitutionregistration")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entInstitutionRegistrationSearchResults))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SearchInstitutionRegistration(entInstitutionRegistrationSearchscreen aentInstitutionRegistrationSearchscreen)
        {
            entInstitutionRegistrationSearchResults lentInstitutionRegistrationSearchResults = new entInstitutionRegistrationSearchResults();
            try
            {
                using (var lchannel = gRPCChannel.GetChannel("InstitutionRegistrationApprovalEndPoint"))
                {
                    _InstitutionRegistrationServiceClient = new InstitutionRegistrationApprovalService.InstitutionRegistrationApprovalServiceClient(lchannel);
                    lentInstitutionRegistrationSearchResults = await _InstitutionRegistrationServiceClient.SearchInstitutionRegistrationAsync(aentInstitutionRegistrationSearchscreen, gRPCMetadata.metadata);
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
            return await Task.FromResult(this.GetResponse(lentInstitutionRegistrationSearchResults));
        }


        [HttpPost]
        [Route("LoadInstitutionRegistrationWithAllChilds")]
        [SwaggerOperation(Tags = new string[] { "Institution Registration" }, Summary = "loadinstitutionregistrationwithallchilds")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entInstitutionRegistration))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadInstitutionRegistrationWithAllChilds(entLongData aentLongData)
        {
            entInstitutionRegistration lentInstitutionRegistration = new entInstitutionRegistration();
            try
            {
                using (var lchannel = gRPCChannel.GetChannel("InstitutionRegistrationApprovalEndPoint"))
                {
                    _InstitutionRegistrationServiceClient = new InstitutionRegistrationApprovalService.InstitutionRegistrationApprovalServiceClient(lchannel);
                    lentInstitutionRegistration = await _InstitutionRegistrationServiceClient.LoadInstitutionRegistrationWithAllChildsAsync(aentLongData, gRPCMetadata.metadata);
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
            return await Task.FromResult(this.GetResponse(lentInstitutionRegistration));
        }

        #endregion

        #region Institution Registration Detail

        #region Save Institution Registration  

        [HttpPost]
        [Route("SaveInstitutionRegistration")]
        [SwaggerOperation(Tags = new[] { "Institution Registration" }, Summary = "saveinstitutionregistration")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entInstitutionRegistration))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveInstitutionRegistration(entInstitutionRegistration request)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionRegistrationApprovalEndPoint"))
                {
                    _InstitutionRegistrationServiceClient = new InstitutionRegistrationApprovalService.InstitutionRegistrationApprovalServiceClient(channel1);
                    entInstitutionRegistration lentInstitutionRegistration = await _InstitutionRegistrationServiceClient.SaveInstitutionRegistrationAsync(request, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentInstitutionRegistration));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #endregion

        #region Institution Registration Document

        #region Save Institution Registration  Document

        [HttpPost]
        [Route("Document/SaveInstitutionRegistrationDocument")]
        [SwaggerOperation(Tags = new[] { "Institution Registration / Document" }, Summary = "saveinstitutionregistrationdocument")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entInstitutionRegistrationDocumentList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveInstitutionRegistrationDocument(entInstitutionRegistrationDocument request)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionRegistrationApprovalEndPoint"))
                {
                    _InstitutionRegistrationServiceClient = new InstitutionRegistrationApprovalService.InstitutionRegistrationApprovalServiceClient(channel1);
                    entInstitutionRegistrationDocumentList lentInstitutionRegistrationDocumentList = await _InstitutionRegistrationServiceClient.SaveInstitutionRegistrationDocumentAsync(request, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentInstitutionRegistrationDocumentList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region View Institution Registration  Document

        [HttpPost]
        [Route("Document/ViewInstitutionRegistrationDocument")]
        [SwaggerOperation(Tags = new[] { "Institution Registration / Document" }, Summary = "viewinstitutionregistrationdocument")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ViewInstitutionRegistrationDocument(entLongData request)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionRegistrationApprovalEndPoint"))
                {
                    _InstitutionRegistrationServiceClient = new InstitutionRegistrationApprovalService.InstitutionRegistrationApprovalServiceClient(channel1);
                    entByteData lentByteData = await _InstitutionRegistrationServiceClient.ViewInstitutionRegistrationDocumentAsync(request, gRPCMetadata.metadata);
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

        #region OpenInstitutionRegistrationDocument

        [HttpPost]
        [Route("Document/OpenInstitutionRegistrationDocument")]
        [SwaggerOperation(Tags = new[] { "Institution Registration / Document" }, Summary = "OpenInstitutionRegistrationDocument")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entInstitutionRegistrationDocument))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenInstitutionRegistrationDocument(entLongData request)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionRegistrationApprovalEndPoint"))
                {
                    _InstitutionRegistrationServiceClient = new InstitutionRegistrationApprovalService.InstitutionRegistrationApprovalServiceClient(channel1);
                    entInstitutionRegistrationDocument lentInstitutionRegistrationDocument = await _InstitutionRegistrationServiceClient.OpenInstitutionRegistrationDocumentAsync(request, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentInstitutionRegistrationDocument));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #endregion

        #region Institution Registration Notes

        #region Create New Institution Registration Notes
        [HttpPost]
        [Route("Notes/CreateNewInstitutionRegistrationNotes")]
        [SwaggerOperation(Tags = new[] { "Institution Registration / Notes" }, Summary = "createnewinstitutionregistrationnotes")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entInstitutionRegistrationNotes))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewInstitutionRegistrationNotes(entLongStringData request)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionRegistrationApprovalEndPoint"))
                {
                    _InstitutionRegistrationServiceClient = new InstitutionRegistrationApprovalService.InstitutionRegistrationApprovalServiceClient(channel1);
                    entInstitutionRegistrationNotes lentMemberApplicationNotes = await _InstitutionRegistrationServiceClient.CreateNewInstitutionRegistrationNotesAsync(request, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentMemberApplicationNotes));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }



        #endregion

        #region Save Institution Registration Notes  

        [HttpPost]
        [Route("Notes/SaveInstitutionRegistrationNotes")]
        [SwaggerOperation(Tags = new[] { "Institution Registration / Notes" }, Summary = "saveinstitutionregistrationnotes")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entInstitutionRegistration))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveInstitutionRegistrationNotes(entInstitutionRegistrationNotes request)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionRegistrationApprovalEndPoint"))
                {
                    _InstitutionRegistrationServiceClient = new InstitutionRegistrationApprovalService.InstitutionRegistrationApprovalServiceClient(channel1);
                    entInstitutionRegistration lentInstitutionRegistration = await _InstitutionRegistrationServiceClient.SaveInstitutionRegistrationNotesAsync(request, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentInstitutionRegistration));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #endregion

        #region Institution Registration Assigned Officer

        #region Create Institution Registration Assigned Officer History

        [HttpPost]
        [Route("AssignedOfficer/CreateInstitutionRegistrationAssignedOfficerHistory")]
        [SwaggerOperation(Tags = new[] { "Institution Registration / Assigned Officer" }, Summary = "createinstitutionregistrationassignedofficerhistory")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entInstitutionRegistrationAssignedOfficerHistory))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateInstitutionRegistrationAssignedOfficerHistory(entInstitutionRegistrationAssignedOfficerHistory aentInstitutionRegistrationAssignedOfficerHistory)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionRegistrationApprovalEndPoint"))
                {
                    _InstitutionRegistrationServiceClient = new InstitutionRegistrationApprovalService.InstitutionRegistrationApprovalServiceClient(channel1);
                    entInstitutionRegistrationAssignedOfficerHistory lentInstitutionRegistrationAssignedOfficerHistory = await _InstitutionRegistrationServiceClient.CreateInstitutionRegistrationAssignedOfficerHistoryAsync(aentInstitutionRegistrationAssignedOfficerHistory, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentInstitutionRegistrationAssignedOfficerHistory));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region Save Institution Registration Assigned Officer Manual Assign

        [HttpPost]
        [Route("AssignedOfficer/SaveInstitutionRegistrationAssignedOfficerManualAssign")]
        [SwaggerOperation(Tags = new[] { "Institution Registration / Assigned Officer" }, Summary = "saveinstitutionregistrationassignedofficermanualassign")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entInstitutionRegistration))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveInstitutionRegistrationAssignedOfficerManualAssign(entInstitutionRegistrationAssignedOfficerHistory request)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionRegistrationApprovalEndPoint"))
                {
                    _InstitutionRegistrationServiceClient = new InstitutionRegistrationApprovalService.InstitutionRegistrationApprovalServiceClient(channel1);
                    entInstitutionRegistration lentInstitutionRegistration = await _InstitutionRegistrationServiceClient.SaveInstitutionRegistrationAssignedOfficerManualAssignAsync(request, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentInstitutionRegistration));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region Save Institution Registration Assigned Officer Self Assign

        [HttpPost]
        [Route("AssignedOfficer/SaveInstitutionRegistrationAssignedOfficerSelfAssign")]
        [SwaggerOperation(Tags = new[] { "Institution Registration / Assigned Officer" }, Summary = "saveinstitutionregistrationassignedofficerselfassign")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entInstitutionRegistration))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveInstitutionRegistrationAssignedOfficerSelfAssign(entInstitutionRegistrationAssignedOfficerHistory request)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionRegistrationApprovalEndPoint"))
                {
                    _InstitutionRegistrationServiceClient = new InstitutionRegistrationApprovalService.InstitutionRegistrationApprovalServiceClient(channel1);
                    entInstitutionRegistration lentInstitutionRegistration = await _InstitutionRegistrationServiceClient.SaveInstitutionRegistrationAssignedOfficerSelfAssignAsync(request, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentInstitutionRegistration));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #endregion

        #region Institution Registration EmailHistory

        [HttpPost]
        [Route("Email/LoadInstitutionRegistrationEmailHistoryByEmailHistoryId")]
        [SwaggerOperation(Tags = new[] { "Institution Registration / Email History" }, Summary = "loadinstitutionregistrationemailhistorybyemailhistoryid")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entInstitutionRegistrationEmailHistory))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadInstitutionRegistrationEmailHistoryByEmailHistoryId(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionRegistrationApprovalEndPoint"))
                {
                    _InstitutionRegistrationServiceClient = new InstitutionRegistrationApprovalService.InstitutionRegistrationApprovalServiceClient(channel1);
                    entInstitutionRegistrationEmailHistory lentInstitutionRegistrationEmailHistory = await _InstitutionRegistrationServiceClient.LoadInstitutionRegistrationEmailHistoryByEmailHistoryIdAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentInstitutionRegistrationEmailHistory));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region DownloadInstitutionregistrationSearchScreenResultData 


        [HttpPost]
        [Route("DownloadInstitutionregistrationSearchScreenResultData")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        [SwaggerOperation(Tags = new[] { "Institution Registration / DownloadInstitutionregistrationSearchScreenResultData " }, Summary = "DownloadInstitutionregistrationSearchScreenResultData")]

        public async Task<IActionResult> DownloadInstitutionregistrationSearchScreenResultData(entInstitutionRegistrationSearchscreen arequest)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionRegistrationApprovalEndPoint"))
                {
                    _InstitutionRegistrationServiceClient = new InstitutionRegistrationApprovalService.InstitutionRegistrationApprovalServiceClient(channel1);
                    entByteData lentByteData = await _InstitutionRegistrationServiceClient.DownloadInstitutionregistrationSearchScreenResultDataAsync(arequest, gRPCMetadata.metadata);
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
