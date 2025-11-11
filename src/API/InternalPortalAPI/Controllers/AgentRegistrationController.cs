using ExternalEntity;
using Galaxy.APIUtility;
using Google.Protobuf.WellKnownTypes;
using ITGCommonServiceContract;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using ApplicationEntity;
using RegistrationApprovalEntity;

namespace AgentRegistration.API.Controllers
{
    [ApiController]
    [Route("agentregistration")]

    public class AgentRegistrationController : ControllerBase
    {

        private readonly IHttpContextAccessor _context;
        private readonly string Token;
        private gRPCMetadata gRPCMetadata;
        public AgentRegistrationController(IHttpContextAccessor context)
        {
            Token = context.HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            this.gRPCMetadata = new gRPCMetadata(Token);
        }
        private AgentRegistrationApprovalService.AgentRegistrationApprovalServiceClient? _AgentRegistrationServiceClient = null;

        #region Agent Registration Search

        [HttpGet]
        [Route("GetAgentRegistrationSearchInitialData")]
        [SwaggerOperation(Tags = new[] { "Agent Registration" }, Summary = "getagentregistrationsearchinitialdata")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDDLData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> GetAgentRegistrationSearchInitialData()
        {
            entDDLData lentDDLData;
            try
            {
                using (var lchannel = gRPCChannel.GetChannel("AgentRegistrationApprovalEndPoint"))
                {
                    _AgentRegistrationServiceClient = new AgentRegistrationApprovalService.AgentRegistrationApprovalServiceClient(lchannel);
                    Empty empty = new Empty();
                    lentDDLData = await _AgentRegistrationServiceClient.GetAgentRegistrationSearchInitialDataAsync(empty, gRPCMetadata.metadata);
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }

            return await Task.FromResult(this.GetResponse(lentDDLData));
        }

        [HttpGet]
        [Route("GetAgentRegistrationSearch")]
        [SwaggerOperation(Tags = new string[] { "Agent Registration" }, Summary = "getagentregistrationsearch")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entAgentRegistrationSearchscreen))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> GetAgentRegistrationSearch()
        {
            entAgentRegistrationSearchscreen lentAgentRegistrationSearchscreen = new entAgentRegistrationSearchscreen();
            try
            {
                using (var lchannel = gRPCChannel.GetChannel("AgentRegistrationApprovalEndPoint"))
                {
                    _AgentRegistrationServiceClient = new AgentRegistrationApprovalService.AgentRegistrationApprovalServiceClient(lchannel);
                    lentAgentRegistrationSearchscreen = await _AgentRegistrationServiceClient.GetAgentRegistrationSearchAsync(new Empty(), gRPCMetadata.metadata);
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
            return await Task.FromResult(this.GetResponse(lentAgentRegistrationSearchscreen));
        }

        [HttpPost]
        [Route("SearchAgentRegistration")]
        [SwaggerOperation(Tags = new string[] { "Agent Registration" }, Summary = "searchagentregistration")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entAgentRegistrationSearchResults))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SearchAgentRegistration(entAgentRegistrationSearchscreen aentAgentRegistrationSearchscreen)
        {
            entAgentRegistrationSearchResults lentAgentRegistrationSearchResults = new entAgentRegistrationSearchResults();
            try
            {
                using (var lchannel = gRPCChannel.GetChannel("AgentRegistrationApprovalEndPoint"))
                {
                    _AgentRegistrationServiceClient = new AgentRegistrationApprovalService.AgentRegistrationApprovalServiceClient(lchannel);
                    lentAgentRegistrationSearchResults = await _AgentRegistrationServiceClient.SearchAgentRegistrationAsync(aentAgentRegistrationSearchscreen, gRPCMetadata.metadata);
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
            return await Task.FromResult(this.GetResponse(lentAgentRegistrationSearchResults));
        }


        [HttpPost]
        [Route("LoadAgentRegistrationWithAllChilds")]
        [SwaggerOperation(Tags = new string[] { "Agent Registration" }, Summary = "loadagentregistrationwithallchilds")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entAgentRegistration))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadAgentRegistrationWithAllChilds(entLongData aentLongData)
        {
            entAgentRegistration lentAgentRegistration = new entAgentRegistration();
            try
            {
                using (var lchannel = gRPCChannel.GetChannel("AgentRegistrationApprovalEndPoint"))
                {
                    _AgentRegistrationServiceClient = new AgentRegistrationApprovalService.AgentRegistrationApprovalServiceClient(lchannel);
                    lentAgentRegistration = await _AgentRegistrationServiceClient.LoadAgentRegistrationWithAllChildsAsync(aentLongData, gRPCMetadata.metadata);
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
            return await Task.FromResult(this.GetResponse(lentAgentRegistration));
        }

        #endregion

        #region Agent Registration Detail

        #region Save Agent Registration  

        [HttpPost]
        [Route("SaveAgentRegistration")]
        [SwaggerOperation(Tags = new[] { "Agent Registration" }, Summary = "saveagentregistration")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entAgentRegistration))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveAgentRegistration(entAgentRegistration request)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("AgentRegistrationApprovalEndPoint"))
                {
                    _AgentRegistrationServiceClient = new AgentRegistrationApprovalService.AgentRegistrationApprovalServiceClient(channel1);
                    entAgentRegistration lentAgentRegistration = await _AgentRegistrationServiceClient.SaveAgentRegistrationAsync(request, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentAgentRegistration));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #endregion

        #region Agent Registration Document

        #region Save Agent Registration  Document

        [HttpPost]
        [Route("Document/SaveAgentRegistrationDocument")]
        [SwaggerOperation(Tags = new[] { "Agent Registration / Document" }, Summary = "saveagentregistrationdocument")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entAgentRegistrationDocumentList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveAgentRegistrationDocument(entAgentRegistrationDocument request)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("AgentRegistrationApprovalEndPoint"))
                {
                    _AgentRegistrationServiceClient = new AgentRegistrationApprovalService.AgentRegistrationApprovalServiceClient(channel1);
                    entAgentRegistrationDocumentList lentAgentRegistrationDocumentList = await _AgentRegistrationServiceClient.SaveAgentRegistrationDocumentAsync(request, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentAgentRegistrationDocumentList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region View Agent Registration  Document

        [HttpPost]
        [Route("Document/ViewAgentRegistrationDocument")]
        [SwaggerOperation(Tags = new[] { "Agent Registration / Document" }, Summary = "viewagentregistrationdocument")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ViewAgentRegistrationDocument(entLongData request)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("AgentRegistrationApprovalEndPoint"))
                {
                    _AgentRegistrationServiceClient = new AgentRegistrationApprovalService.AgentRegistrationApprovalServiceClient(channel1);
                    entByteData lentByteData = await _AgentRegistrationServiceClient.ViewAgentRegistrationDocumentAsync(request, gRPCMetadata.metadata);
                    if (lentByteData.ByteData != null)
                    {
                        MemoryStream ms = new MemoryStream(lentByteData.ByteData.ToByteArray());
                        return await Task.FromResult(new FileStreamResult(ms, lentByteData.ContentType));
                    }
                    return null;
                    //return await Task.FromResult(this.GetResponse(lentByteData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region OpenAgentRegistrationDocument

        [HttpPost]
        [Route("Document/OpenAgentRegistrationDocument")]
        [SwaggerOperation(Tags = new[] { "Agent Registration / Document" }, Summary = "OpenAgentRegistrationDocument")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entAgentRegistrationDocument))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenAgentRegistrationDocument(entLongData request)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("AgentRegistrationApprovalEndPoint"))
                {
                    _AgentRegistrationServiceClient = new AgentRegistrationApprovalService.AgentRegistrationApprovalServiceClient(channel1);
                    entAgentRegistrationDocument lentAgentRegistrationDocument = await _AgentRegistrationServiceClient.OpenAgentRegistrationDocumentAsync(request, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentAgentRegistrationDocument));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #endregion

        #region Agent Registration Notes

        #region Create New Agent Registration Notes
        [HttpPost]
        [Route("Notes/CreateNewAgentRegistrationNotes")]
        [SwaggerOperation(Tags = new[] { "Agent Registration / Notes" }, Summary = "createnewagentregistrationnotes")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entAgentRegistrationNotes))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewAgentRegistrationNotes(entLongStringData request)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("AgentRegistrationApprovalEndPoint"))
                {
                    _AgentRegistrationServiceClient = new AgentRegistrationApprovalService.AgentRegistrationApprovalServiceClient(channel1);
                    entAgentRegistrationNotes lentMemberApplicationNotes = await _AgentRegistrationServiceClient.CreateNewAgentRegistrationNotesAsync(request, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentMemberApplicationNotes));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }



        #endregion

        #region Save Agent Registration Notes  

        [HttpPost]
        [Route("Notes/SaveAgentRegistrationNotes")]
        [SwaggerOperation(Tags = new[] { "Agent Registration / Notes" }, Summary = "saveagentregistrationnotes")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entAgentRegistration))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveAgentRegistrationNotes(entAgentRegistrationNotes request)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("AgentRegistrationApprovalEndPoint"))
                {
                    _AgentRegistrationServiceClient = new AgentRegistrationApprovalService.AgentRegistrationApprovalServiceClient(channel1);
                    entAgentRegistration lentAgentRegistration = await _AgentRegistrationServiceClient.SaveAgentRegistrationNotesAsync(request, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentAgentRegistration));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #endregion

        #region Agent Registration Assigned Officer

        #region Create Agent Registration Assigned Officer History

        [HttpPost]
        [Route("AssignedOfficer/CreateAgentRegistrationAssignedOfficerHistory")]
        [SwaggerOperation(Tags = new[] { "Agent Registration / Assigned Officer" }, Summary = "createagentregistrationassignedofficerhistory")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entAgentRegistrationAssignedOfficerHistory))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateAgentRegistrationAssignedOfficerHistory(entAgentRegistrationAssignedOfficerHistory aentAgentRegistrationAssignedOfficerHistory)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("AgentRegistrationApprovalEndPoint"))
                {
                    _AgentRegistrationServiceClient = new AgentRegistrationApprovalService.AgentRegistrationApprovalServiceClient(channel1);
                    entAgentRegistrationAssignedOfficerHistory lentAgentRegistrationAssignedOfficerHistory = await _AgentRegistrationServiceClient.CreateAgentRegistrationAssignedOfficerHistoryAsync(aentAgentRegistrationAssignedOfficerHistory, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentAgentRegistrationAssignedOfficerHistory));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region Save Agent Registration Assigned Officer Manual Assign

        [HttpPost]
        [Route("AssignedOfficer/SaveAgentRegistrationAssignedOfficerManualAssign")]
        [SwaggerOperation(Tags = new[] { "Agent Registration / Assigned Officer" }, Summary = "saveagentregistrationassignedofficermanualassign")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entAgentRegistration))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveAgentRegistrationAssignedOfficerManualAssign(entAgentRegistrationAssignedOfficerHistory request)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("AgentRegistrationApprovalEndPoint"))
                {
                    _AgentRegistrationServiceClient = new AgentRegistrationApprovalService.AgentRegistrationApprovalServiceClient(channel1);
                    entAgentRegistration lentAgentRegistration = await _AgentRegistrationServiceClient.SaveAgentRegistrationAssignedOfficerManualAssignAsync(request, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentAgentRegistration));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region Save Agent Registration Assigned Officer Self Assign

        [HttpPost]
        [Route("AssignedOfficer/SaveAgentRegistrationAssignedOfficerSelfAssign")]
        [SwaggerOperation(Tags = new[] { "Agent Registration / Assigned Officer" }, Summary = "saveagentregistrationassignedofficerselfassign")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entAgentRegistration))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveAgentRegistrationAssignedOfficerSelfAssign(entAgentRegistrationAssignedOfficerHistory request)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("AgentRegistrationApprovalEndPoint"))
                {
                    _AgentRegistrationServiceClient = new AgentRegistrationApprovalService.AgentRegistrationApprovalServiceClient(channel1);
                    entAgentRegistration lentAgentRegistration = await _AgentRegistrationServiceClient.SaveAgentRegistrationAssignedOfficerSelfAssignAsync(request, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentAgentRegistration));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #endregion

        #region Agent Registration EmailHistory

        [HttpPost]
        [Route("Email/LoadAgentRegistrationEmailHistoryByEmailHistoryId")]
        [SwaggerOperation(Tags = new[] { "Agent Registration / Email History" }, Summary = "loadagentregistrationemailhistorybyemailhistoryid")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entAgentRegistrationEmailHistory))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadAgentRegistrationEmailHistoryByEmailHistoryId(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("AgentRegistrationApprovalEndPoint"))
                {
                    _AgentRegistrationServiceClient = new AgentRegistrationApprovalService.AgentRegistrationApprovalServiceClient(channel1);
                    entAgentRegistrationEmailHistory lentAgentRegistrationEmailHistory = await _AgentRegistrationServiceClient.LoadAgentRegistrationEmailHistoryByEmailHistoryIdAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentAgentRegistrationEmailHistory));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region DownloadAgentregistrationSearchScreenResultData 


        [HttpPost]
        [Route("DownloadAgentregistrationSearchScreenResultData")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        [SwaggerOperation(Tags = new[] { "Agent Registration / DownloadAgentregistrationSearchScreenResultData " }, Summary = "DownloadAgentregistrationSearchScreenResultData")]

        public async Task<IActionResult> DownloadAgentregistrationSearchScreenResultData(entAgentRegistrationSearchscreen arequest)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("AgentRegistrationApprovalEndPoint"))
                {
                    _AgentRegistrationServiceClient = new AgentRegistrationApprovalService.AgentRegistrationApprovalServiceClient(channel1);
                    entByteData lentByteData = await _AgentRegistrationServiceClient.DownloadAgentregistrationSearchScreenResultDataAsync(arequest, gRPCMetadata.metadata);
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
