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

namespace EmployerRegistration.API.Controllers
{
    [ApiController]
    [Route("employerregistration")]

    public class EmployerRegistrationController : ControllerBase
    {
        private readonly IHttpContextAccessor _context;
        private readonly string Token;
        private gRPCMetadata gRPCMetadata;
        public EmployerRegistrationController(IHttpContextAccessor context)
        {
            Token = context.HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            this.gRPCMetadata = new gRPCMetadata(Token);
        }
        private EmployerRegistrationApprovalService.EmployerRegistrationApprovalServiceClient? _EmployerRegistrationServiceClient = null;

        #region Token
        [HttpPost]
        [Route("getjwt")]
        [SwaggerOperation(Tags = new[] { "Registration" }, Summary = "Get JWT for User Authorization")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> GetJwt(entCredential lentEmployerCredentials)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerRegistrationApprovalEndPoint"))
                {
                    _EmployerRegistrationServiceClient = new EmployerRegistrationApprovalService.EmployerRegistrationApprovalServiceClient(channel1);
                    Empty empty = new Empty();
                    entStringData token = await _EmployerRegistrationServiceClient.GetJwtAsync(lentEmployerCredentials, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(token));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }
        #endregion

        #region Employer Registration Search

        [HttpGet]
        [Route("GetEmployerRegistrationSearchInitialData")]
        [SwaggerOperation(Tags = new[] { "Employer Registration" }, Summary = "getemployerregistrationsearchinitialdata")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDDLData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> GetEmployerRegistrationSearchInitialData()
        {
            entDDLData lentDDLData;
            try
            {
                using (var lchannel = gRPCChannel.GetChannel("EmployerRegistrationApprovalEndPoint"))
                {
                    EmployerRegistrationApprovalService.EmployerRegistrationApprovalServiceClient _EmployerRegistrationServiceClient = new EmployerRegistrationApprovalService.EmployerRegistrationApprovalServiceClient(lchannel);
                    lentDDLData = await _EmployerRegistrationServiceClient.GetEmployerRegistrationSearchInitialDataAsync(new Empty(), gRPCMetadata.metadata);
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }

            return await Task.FromResult(this.GetResponse(lentDDLData));
        }

        [HttpGet]
        [Route("GetEmployerRegistrationSearch")]
        [SwaggerOperation(Tags = new string[] { "Employer Registration" }, Summary = "getemployerregistrationsearch")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmployerRegistrationSearchscreen))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> GetEmployerRegistrationSearch()
        {
            entEmployerRegistrationSearchscreen lentEmployerRegistrationSearchscreen = new entEmployerRegistrationSearchscreen();
            try
            {
                using (var lchannel = gRPCChannel.GetChannel("EmployerRegistrationApprovalEndPoint"))
                {
                    _EmployerRegistrationServiceClient = new EmployerRegistrationApprovalService.EmployerRegistrationApprovalServiceClient(lchannel);
                    lentEmployerRegistrationSearchscreen = await _EmployerRegistrationServiceClient.GetEmployerRegistrationSearchAsync(new Empty(), gRPCMetadata.metadata);
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
            return await Task.FromResult(this.GetResponse(lentEmployerRegistrationSearchscreen));
        }

        [HttpPost]
        [Route("SearchEmployerRegistration")]
        [SwaggerOperation(Tags = new string[] { "Employer Registration" }, Summary = "searchemployerregistration")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmployerRegistrationSearchResults))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SearchEmployerRegistration(entEmployerRegistrationSearchscreen aentEmployerRegistrationSearchscreen)
        {
            entEmployerRegistrationSearchResults lentEmployerRegistrationSearchResults = new entEmployerRegistrationSearchResults();
            try
            {
                using (var lchannel = gRPCChannel.GetChannel("EmployerRegistrationApprovalEndPoint"))
                {
                    _EmployerRegistrationServiceClient = new EmployerRegistrationApprovalService.EmployerRegistrationApprovalServiceClient(lchannel);
                    lentEmployerRegistrationSearchResults = await _EmployerRegistrationServiceClient.SearchEmployerRegistrationAsync(aentEmployerRegistrationSearchscreen, gRPCMetadata.metadata);
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
            return await Task.FromResult(this.GetResponse(lentEmployerRegistrationSearchResults));
        }


        [HttpPost]
        [Route("LoadEmployerRegistrationWithAllChilds")]
        [SwaggerOperation(Tags = new string[] { "Employer Registration" }, Summary = "loademployerregistrationwithallchilds")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmployerRegistration))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadEmployerRegistrationWithAllChilds(entLongData aentLongData)
        {
            entEmployerRegistration lentEmployerRegistration = new entEmployerRegistration();
            try
            {
                using (var lchannel = gRPCChannel.GetChannel("EmployerRegistrationApprovalEndPoint"))
                {
                    _EmployerRegistrationServiceClient = new EmployerRegistrationApprovalService.EmployerRegistrationApprovalServiceClient(lchannel);
                    lentEmployerRegistration = await _EmployerRegistrationServiceClient.LoadEmployerRegistrationWithAllChildsAsync(aentLongData, gRPCMetadata.metadata);
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
            return await Task.FromResult(this.GetResponse(lentEmployerRegistration));
        }

        #endregion

        #region Employer Registration Detail

        #region Save Employer Registration  

        [HttpPost]
        [Route("SaveEmployerRegistration")]
        [SwaggerOperation(Tags = new[] { "Employer Registration" }, Summary = "saveemployerregistration")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmployerRegistration))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveEmployerRegistration(entEmployerRegistration request)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerRegistrationApprovalEndPoint"))
                {
                    _EmployerRegistrationServiceClient = new EmployerRegistrationApprovalService.EmployerRegistrationApprovalServiceClient(channel1);
                    entEmployerRegistration lentEmployerRegistration = await _EmployerRegistrationServiceClient.SaveEmployerRegistrationAsync(request, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmployerRegistration));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #endregion

        #region Employer Registration Document

        #region Save Employer Registration  Document

        [HttpPost]
        [Route("Document/SaveEmployerRegistrationDocument")]
        [SwaggerOperation(Tags = new[] { "Employer Registration / Document" }, Summary = "saveemployerregistrationdocument")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmployerRegistrationDocumentList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveEmployerRegistrationDocument(entEmployerRegistrationDocument request)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerRegistrationApprovalEndPoint"))
                {
                    _EmployerRegistrationServiceClient = new EmployerRegistrationApprovalService.EmployerRegistrationApprovalServiceClient(channel1);
                    entEmployerRegistrationDocumentList lentEmployerRegistrationDocumentList = await _EmployerRegistrationServiceClient.SaveEmployerRegistrationDocumentAsync(request, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmployerRegistrationDocumentList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region View Employer Registration  Document

        [HttpPost]
        [Route("Document/ViewEmployerRegistrationDocument")]
        [SwaggerOperation(Tags = new[] { "Employer Registration / Document" }, Summary = "viewemployerregistrationdocument")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ViewEmployerRegistrationDocument(entLongData request)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerRegistrationApprovalEndPoint"))
                {
                    _EmployerRegistrationServiceClient = new EmployerRegistrationApprovalService.EmployerRegistrationApprovalServiceClient(channel1);
                    entByteData lentByteData = await _EmployerRegistrationServiceClient.ViewEmployerRegistrationDocumentAsync(request, gRPCMetadata.metadata);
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

        #region OpenEmployerRegistrationDocument

        [HttpPost]
        [Route("Document/OpenEmployerRegistrationDocument")]
        [SwaggerOperation(Tags = new[] { "Employer Registration / Document" }, Summary = "OpenEmployerRegistrationDocument")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmployerRegistrationDocument))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenEmployerRegistrationDocument(entLongData request)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerRegistrationApprovalEndPoint"))
                {
                    _EmployerRegistrationServiceClient = new EmployerRegistrationApprovalService.EmployerRegistrationApprovalServiceClient(channel1);
                    entEmployerRegistrationDocument lentEmployerRegistrationDocument = await _EmployerRegistrationServiceClient.OpenEmployerRegistrationDocumentAsync(request, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmployerRegistrationDocument));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #endregion

        #region Employer Registration Notes

        #region Create New Employer Registration Notes
        [HttpPost]
        [Route("Notes/CreateNewEmployerRegistrationNotes")]
        [SwaggerOperation(Tags = new[] { "Employer Registration / Notes" }, Summary = "createnewemployerregistrationnotes")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmployerRegistrationNotes))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewEmployerRegistrationNotes(entLongStringData request)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerRegistrationApprovalEndPoint"))
                {
                    _EmployerRegistrationServiceClient = new EmployerRegistrationApprovalService.EmployerRegistrationApprovalServiceClient(channel1);
                    entEmployerRegistrationNotes lentMemberApplicationNotes = await _EmployerRegistrationServiceClient.CreateNewEmployerRegistrationNotesAsync(request, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentMemberApplicationNotes));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }



        #endregion

        #region Save Employer Registration Notes  

        [HttpPost]
        [Route("Notes/SaveEmployerRegistrationNotes")]
        [SwaggerOperation(Tags = new[] { "Employer Registration / Notes" }, Summary = "saveemployerregistrationnotes")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmployerRegistration))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveEmployerRegistrationNotes(entEmployerRegistrationNotes request)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerRegistrationApprovalEndPoint"))
                {
                    _EmployerRegistrationServiceClient = new EmployerRegistrationApprovalService.EmployerRegistrationApprovalServiceClient(channel1);
                    entEmployerRegistration lentEmployerRegistration = await _EmployerRegistrationServiceClient.SaveEmployerRegistrationNotesAsync(request, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmployerRegistration));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #endregion

        #region Employer Registration Assigned Officer

        #region Create Employer Registration Assigned Officer History

        [HttpPost]
        [Route("AssignedOfficer/CreateEmployerRegistrationAssignedOfficerHistory")]
        [SwaggerOperation(Tags = new[] { "Employer Registration / Assigned Officer" }, Summary = "createemployerregistrationassignedofficerhistory")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmployerRegistrationAssignedOfficerHistory))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateEmployerRegistrationAssignedOfficerHistory(entEmployerRegistrationAssignedOfficerHistory aentEmployerRegistrationAssignedOfficerHistory)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerRegistrationApprovalEndPoint"))
                {
                    _EmployerRegistrationServiceClient = new EmployerRegistrationApprovalService.EmployerRegistrationApprovalServiceClient(channel1);
                    entEmployerRegistrationAssignedOfficerHistory lentEmployerRegistrationAssignedOfficerHistory = await _EmployerRegistrationServiceClient.CreateEmployerRegistrationAssignedOfficerHistoryAsync(aentEmployerRegistrationAssignedOfficerHistory, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmployerRegistrationAssignedOfficerHistory));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region Save Employer Registration Assigned Officer Manual Assign

        [HttpPost]
        [Route("AssignedOfficer/SaveEmployerRegistrationAssignedOfficerManualAssign")]
        [SwaggerOperation(Tags = new[] { "Employer Registration / Assigned Officer" }, Summary = "saveemployerregistrationassignedofficermanualassign")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmployerRegistration))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveEmployerRegistrationAssignedOfficerManualAssign(entEmployerRegistrationAssignedOfficerHistory request)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerRegistrationApprovalEndPoint"))
                {
                    _EmployerRegistrationServiceClient = new EmployerRegistrationApprovalService.EmployerRegistrationApprovalServiceClient(channel1);
                    entEmployerRegistration lentEmployerRegistration = await _EmployerRegistrationServiceClient.SaveEmployerRegistrationAssignedOfficerManualAssignAsync(request, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmployerRegistration));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region Save Employer Registration Assigned Officer Self Assign

        [HttpPost]
        [Route("AssignedOfficer/SaveEmployerRegistrationAssignedOfficerSelfAssign")]
        [SwaggerOperation(Tags = new[] { "Employer Registration / Assigned Officer" }, Summary = "saveemployerregistrationassignedofficerselfassign")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmployerRegistration))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveEmployerRegistrationAssignedOfficerSelfAssign(entEmployerRegistrationAssignedOfficerHistory request)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerRegistrationApprovalEndPoint"))
                {
                    _EmployerRegistrationServiceClient = new EmployerRegistrationApprovalService.EmployerRegistrationApprovalServiceClient(channel1);
                    entEmployerRegistration lentEmployerRegistration = await _EmployerRegistrationServiceClient.SaveEmployerRegistrationAssignedOfficerSelfAssignAsync(request, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmployerRegistration));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #endregion

        #region Employer Registration EmailHistory

        [HttpPost]
        [Route("Email/LoadEmployerRegistrationEmailHistoryByEmailHistoryId")]
        [SwaggerOperation(Tags = new[] { "Employer Registration / Email History" }, Summary = "loademployerregistrationemailhistorybyemailhistoryid")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmployerRegistrationEmailHistory))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadEmployerRegistrationEmailHistoryByEmailHistoryId(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerRegistrationApprovalEndPoint"))
                {
                    _EmployerRegistrationServiceClient = new EmployerRegistrationApprovalService.EmployerRegistrationApprovalServiceClient(channel1);
                    entEmployerRegistrationEmailHistory lentEmployerRegistrationEmailHistory = await _EmployerRegistrationServiceClient.LoadEmployerRegistrationEmailHistoryByEmailHistoryIdAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmployerRegistrationEmailHistory));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region DownloadEmployerregistrationSearchScreenResultData 


        [HttpPost]
        [Route("DownloadEmployerregistrationSearchScreenResultData")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        [SwaggerOperation(Tags = new[] { "Employer Registration / DownloadEmployerregistrationSearchScreenResultData " }, Summary = "DownloadEmployerregistrationSearchScreenResultData")]

        public async Task<IActionResult> DownloadEmployerregistrationSearchScreenResultData(entEmployerRegistrationSearchscreen arequest)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerRegistrationApprovalEndPoint"))
                {
                    _EmployerRegistrationServiceClient = new EmployerRegistrationApprovalService.EmployerRegistrationApprovalServiceClient(channel1);
                    entByteData lentByteData = await _EmployerRegistrationServiceClient.DownloadEmployerregistrationSearchScreenResultDataAsync(arequest, gRPCMetadata.metadata);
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
