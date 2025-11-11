using AgentEntityService;
using ApplicationEntity;
using Galaxy.APIUtility;
using Google.Protobuf.WellKnownTypes;
using ITGCommonServiceContract;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using static AgentEntityService.AgentProfileInternalService;

namespace InternalPortalAPI
{
    [ApiController]
    [Route("InternalPortal/Agent")]
    public class AgentController : Controller
    {
        private readonly IHttpContextAccessor _context;
        private readonly string Token;
        private gRPCMetadata gRPCMetadata;
        public const string ADMINSERVICE_ENDPOINT = "";
        private AgentProfileInternalService.AgentProfileInternalServiceClient? _AgentProfileInternalServiceClient = null;

        public AgentController(IHttpContextAccessor context)
        {
            Token = context.HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            this.gRPCMetadata = new gRPCMetadata(Token);
        }

        #region Agent

        #region GetAgentInitialData

        [HttpGet]
        [Route("GetAgentInitialData")]
        [SwaggerOperation(Tags = new[] { "Agent" }, Summary = "GetAgentInitialData")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDDLData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> GetAgentInitialData()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("AgentProfileEndPoint"))
                {
                    var client1 = new AgentProfileInternalService.AgentProfileInternalServiceClient(channel1);
                    Empty empty = new Empty();
                    entDDLData lentDDLData = await client1.GetAgentInitialDataAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentDDLData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region CreateNewAgentSearch

        [HttpGet]
        [Route("CreateNewAgentSearch")]
        [SwaggerOperation(Tags = new[] { "Agent" }, Summary = "CreateNewAgentSearch")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entAgentSearch))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewAgentSearch()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("AgentProfileEndPoint"))
                {
                    var client1 = new AgentProfileInternalService.AgentProfileInternalServiceClient(channel1);
                    Empty empty = new Empty();
                    entAgentSearch lentAgentSearch = await client1.CreateNewAgentSearchAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentAgentSearch));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region SearchAgent

        [HttpPost]
        [Route("SearchAgent")]
        [SwaggerOperation(Tags = new[] { "Agent" }, Summary = "SearchAgent")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entAgentSearchResult))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SearchAgent(entAgentSearch aentAgentSearch)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("AgentProfileEndPoint"))
                {
                    var client1 = new AgentProfileInternalService.AgentProfileInternalServiceClient(channel1);
                    entAgentSearchResult lentAgentSearchResult = await client1.SearchAgentAsync(aentAgentSearch, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentAgentSearchResult));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region OpenAgentWithChilds

        [HttpPost]
        [Route("OpenAgentWithChilds")]
        [SwaggerOperation(Tags = new[] { "Agent" }, Summary = "OpenAgentWithChilds")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entAgent))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenAgentWithChilds(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("AgentProfileEndPoint"))
                {
                    var client1 = new AgentProfileInternalService.AgentProfileInternalServiceClient(channel1);
                    entAgent lentAgent = await client1.OpenAgentWithChildsAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentAgent));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region SaveAgentStatus

        [HttpPost]
        [Route("SaveAgentStatus")]
        [SwaggerOperation(Tags = new[] { "Agent" }, Summary = "SaveAgentStatus")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entAgent))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveAgentStatus(entLongStringData aentLongStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("AgentProfileEndPoint"))
                {
                    var client1 = new AgentProfileInternalService.AgentProfileInternalServiceClient(channel1);
                    entAgent lentAgent = await client1.SaveAgentStatusAsync(aentLongStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentAgent));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region OpenAgentWithChilds

        [HttpPost]
        [Route("LoadAgentWithChildsByRefNo")]
        [SwaggerOperation(Tags = new[] { "Agent" }, Summary = "LoadAgentWithChildsByRefNo")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entAgent))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadAgentWithChildsByRefNo(entStringData aentStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("AgentProfileEndPoint"))
                {
                    var client1 = new AgentProfileInternalService.AgentProfileInternalServiceClient(channel1);
                    entAgent lentAgent = await client1.LoadAgentWithChildsByRefNoAsync(aentStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentAgent));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region OpenAgentContact

        [HttpPost]
        [Route("OpenAgentContact")]
        [SwaggerOperation(Tags = new[] { "Agent" }, Summary = "OpenAgentContact")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entAgentContact))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenAgentContact(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("AgentProfileEndPoint"))
                {
                    var client1 = new AgentProfileInternalService.AgentProfileInternalServiceClient(channel1);
                    entAgentContact lentAgentContacts = new entAgentContact();
                    lentAgentContacts = await client1.OpenAgentContactAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentAgentContacts));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region ViewAgentDocuemnt

        [HttpPost]
        [Route("ViewAgentDocument")]
        [SwaggerOperation(Tags = new[] { "Agent" }, Summary = "ViewAgentDocument")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ViewAgentDocument(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("AgentProfileEndPoint"))
                {
                    var client1 = new AgentProfileInternalService.AgentProfileInternalServiceClient(channel1);
                    Empty empty = new Empty();
                    entByteData Response = await client1.ViewAgentDocumentAsync(aentLongData, gRPCMetadata.metadata);
                    if (Response.ByteData != null)
                    {
                        MemoryStream ms = new MemoryStream(Response.ByteData.ToByteArray());
                        return await Task.FromResult(new FileStreamResult(ms, Response.ContentType));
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

        #region Comments

        [HttpGet]
        [Route("CreateNewAgentComments")]
        [SwaggerOperation(Tags = new[] { "Agent" }, Summary = "CreateNewAgentComments")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entAgentComments))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewAgentComments()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("AgentProfileEndPoint"))
                {
                    var client1 = new AgentProfileInternalService.AgentProfileInternalServiceClient(channel1);
                    Empty empty = new Empty();
                    entAgentComments lentAgentComments = await client1.CreateNewAgentCommentsAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentAgentComments));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("SaveAgentComments")]
        [SwaggerOperation(Tags = new[] { "Agent" }, Summary = "SaveAgentComments")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entAgentComments))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveAgentComments(entAgentComments aentAgentComments)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("AgentProfileEndPoint"))
                {
                    var client1 = new AgentProfileInternalService.AgentProfileInternalServiceClient(channel1);
                    entAgentComments lentAgentComments = await client1.SaveAgentCommentsAsync(aentAgentComments, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentAgentComments));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region DownloadViewAgentScreenResultData 


        [HttpPost]
        [Route("DownloadViewAgentScreenResultData")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        [SwaggerOperation(Tags = new[] { "Agent" }, Summary = "DownloadViewAgentScreenResultData")]

        public async Task<IActionResult> DownloadViewAgentScreenResultData(entAgentSearch arequest)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("AgentProfileEndPoint"))
                {
                    _AgentProfileInternalServiceClient = new AgentProfileInternalService.AgentProfileInternalServiceClient(channel1);
                    entByteData lentByteData = await _AgentProfileInternalServiceClient.DownloadViewAgentScreenResultDataAsync(arequest, gRPCMetadata.metadata);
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

        #endregion

        #region CreateNewPermitApplicationSearch

        [HttpGet]
        [Route("CreateNewPermitApplicationSearch")]
        [SwaggerOperation(Tags = new[] { "Agent" }, Summary = "CreateAgentPermitApplicationSearch")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplicationSearch))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewPermitApplicationSearch()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("AgentProfileEndPoint"))
                {
                    var client1 = new AgentProfileInternalService.AgentProfileInternalServiceClient(channel1);
                    Empty empty = new Empty();
                    entPermitApplicationSearch lentPermitApplicationSearch = new entPermitApplicationSearch();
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
        [SwaggerOperation(Tags = new[] { "Agent" }, Summary = "SearchAgentPermitApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplicationSearchResult))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SearchPermitApplication(entPermitApplicationSearch aentPermitApplicationSearch)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("AgentProfileEndPoint"))
                {
                    var client1 = new AgentProfileInternalService.AgentProfileInternalServiceClient(channel1);
                    Empty empty = new Empty();
                    entPermitApplicationSearchResult lentPermitApplicationSearchResult = new entPermitApplicationSearchResult();
                    lentPermitApplicationSearchResult = await client1.SearchPermitApplicationAsync(aentPermitApplicationSearch, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplicationSearchResult));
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
