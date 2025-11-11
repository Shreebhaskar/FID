using ApplicationEntity;
using EmbassyEntityService;
using Galaxy.APIUtility;
using Google.Protobuf.WellKnownTypes;
using ITGCommonServiceContract;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using static EmbassyEntityService.EmbassyProfileInternalService;

namespace InternalPortalAPI
{
    [ApiController]
    [Route("InternalPortal/Embassy")]
    public class EmbassyController : Controller
    {
        private readonly IHttpContextAccessor _context;
        private readonly string Token;
        private gRPCMetadata gRPCMetadata;
        public const string ADMINSERVICE_ENDPOINT = "";
        private EmbassyProfileInternalService.EmbassyProfileInternalServiceClient? _EmbassyProfileInternalServiceClient = null;

        public EmbassyController(IHttpContextAccessor context)
        {
            Token = context.HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            this.gRPCMetadata = new gRPCMetadata(Token);
        }

        #region Embassy

        #region GetEmbassyInitialData

        [HttpGet]
        [Route("GetEmbassyInitialData")]
        [SwaggerOperation(Tags = new[] { "Embassy" }, Summary = "GetEmbassyInitialData")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDDLData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> GetEmbassyInitialData()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmbassyProfileEndPoint"))
                {
                    var client1 = new EmbassyProfileInternalService.EmbassyProfileInternalServiceClient(channel1);
                    Empty empty = new Empty();
                    entDDLData lentDDLData = await client1.GetEmbassyInitialDataAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentDDLData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region CreateNewEmbassySearch

        [HttpGet]
        [Route("CreateNewEmbassySearch")]
        [SwaggerOperation(Tags = new[] { "Embassy" }, Summary = "CreateNewEmbassySearch")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmbassySearch))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewEmbassySearch()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmbassyProfileEndPoint"))
                {
                    var client1 = new EmbassyProfileInternalService.EmbassyProfileInternalServiceClient(channel1);
                    Empty empty = new Empty();
                    entEmbassySearch lentEmbassySearch = await client1.CreateNewEmbassySearchAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmbassySearch));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region SearchEmbassy

        [HttpPost]
        [Route("SearchEmbassy")]
        [SwaggerOperation(Tags = new[] { "Embassy" }, Summary = "SearchEmbassy")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmbassySearchResult))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SearchEmbassy(entEmbassySearch aentEmbassySearch)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmbassyProfileEndPoint"))
                {
                    var client1 = new EmbassyProfileInternalService.EmbassyProfileInternalServiceClient(channel1);
                    entEmbassySearchResult lentEmbassySearchResult = await client1.SearchEmbassyAsync(aentEmbassySearch, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmbassySearchResult));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region OpenEmbassyWithChilds

        [HttpPost]
        [Route("OpenEmbassyWithChilds")]
        [SwaggerOperation(Tags = new[] { "Embassy" }, Summary = "OpenEmbassyWithChilds")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmbassy))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenEmbassyWithChilds(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmbassyProfileEndPoint"))
                {
                    var client1 = new EmbassyProfileInternalService.EmbassyProfileInternalServiceClient(channel1);
                    entEmbassy lentEmbassy = await client1.OpenEmbassyWithChildsAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmbassy));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region SaveEmbassyStatus

        [HttpPost]
        [Route("SaveEmbassyStatus")]
        [SwaggerOperation(Tags = new[] { "Embassy" }, Summary = "SaveEmbassyStatus")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmbassy))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveEmbassyStatus(entLongStringData aentLongStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmbassyProfileEndPoint"))
                {
                    var client1 = new EmbassyProfileInternalService.EmbassyProfileInternalServiceClient(channel1);
                    entEmbassy lentEmbassy = await client1.SaveEmbassyStatusAsync(aentLongStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmbassy));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region SaveEmbassy

        [HttpPost]
        [Route("SaveEmbassy")]
        [SwaggerOperation(Tags = new[] { "Embassy" }, Summary = "SaveEmbassy")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmbassy))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveEmbassy(entEmbassy aentEmbassy)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmbassyProfileEndPoint"))
                {
                    var client1 = new EmbassyProfileInternalService.EmbassyProfileInternalServiceClient(channel1);
                    entEmbassy lentEmbassy = await client1.SaveEmbassyAsync(aentEmbassy, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmbassy));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region LoadEmbassyWithChildsByRefNo

        [HttpPost]
        [Route("LoadEmbassyWithChildsByRefNo")]
        [SwaggerOperation(Tags = new[] { "Embassy" }, Summary = "LoadEmbassyWithChildsByRefNo")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmbassy))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadEmbassyWithChildsByRefNo(entStringData aentStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmbassyProfileEndPoint"))
                {
                    var client1 = new EmbassyProfileInternalService.EmbassyProfileInternalServiceClient(channel1);
                    entEmbassy lentEmbassy = await client1.LoadEmbassyWithChildsByRefNoAsync(aentStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmbassy));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region OpenEmbassyContact

        [HttpPost]
        [Route("OpenEmbassyContact")]
        [SwaggerOperation(Tags = new[] { "Embassy" }, Summary = "OpenEmbassyContact")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmbassyContacts))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenEmbassyContact(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmbassyProfileEndPoint"))
                {
                    var client1 = new EmbassyProfileInternalService.EmbassyProfileInternalServiceClient(channel1);
                    entEmbassyContacts lentEmbassyContacts = await client1.OpenEmbassyContactAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmbassyContacts));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region ViewEmbassyDocuemnt

        [HttpPost]
        [Route("ViewEmbassyDocument")]
        [SwaggerOperation(Tags = new[] { "Embassy" }, Summary = "ViewEmbassyDocument")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ViewEmbassyDocument(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmbassyProfileEndPoint"))
                {
                    var client1 = new EmbassyProfileInternalService.EmbassyProfileInternalServiceClient(channel1);
                    Empty empty = new Empty();
                    entByteData Response = await client1.ViewEmbassyDocumentAsync(aentLongData, gRPCMetadata.metadata);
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
        [Route("CreateNewEmbassyComments")]
        [SwaggerOperation(Tags = new[] { "Embassy" }, Summary = "CreateNewEmbassyComments")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmbassyComments))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewEmbassyComments()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmbassyProfileEndPoint"))
                {
                    var client1 = new EmbassyProfileInternalService.EmbassyProfileInternalServiceClient(channel1);
                    Empty empty = new Empty();
                    entEmbassyComments lentEmbassyComments = await client1.CreateNewEmbassyCommentsAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmbassyComments));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("SaveEmbassyComments")]
        [SwaggerOperation(Tags = new[] { "Embassy" }, Summary = "SaveEmbassyComments")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmbassyComments))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveEmbassyComments(entEmbassyComments aentEmbassyComments)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmbassyProfileEndPoint"))
                {
                    var client1 = new EmbassyProfileInternalService.EmbassyProfileInternalServiceClient(channel1);
                    entEmbassyComments lentEmbassyComments = await client1.SaveEmbassyCommentsAsync(aentEmbassyComments, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmbassyComments));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region Qualified Embassy
        [HttpGet]
        [Route("CreateNewQualifiedEmbassy")]
        [SwaggerOperation(Tags = new[] { "Embassy" }, Summary = "CreateNewQualifiedEmbassys")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entQualifiedEmbassy))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewQualifiedEmbassy()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmbassyProfileEndPoint"))
                {
                    var client1 = new EmbassyProfileInternalService.EmbassyProfileInternalServiceClient(channel1);
                    Empty empty = new Empty();
                    entQualifiedEmbassy lentQualifiedEmbassy = await client1.CreateNewQualifiedEmbassyAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentQualifiedEmbassy));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("SaveQualifiedEmbassy")]
        [SwaggerOperation(Tags = new[] { "Embassy" }, Summary = "SaveQualifiedEmbassys")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entQualifiedEmbassy))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveQualifiedEmbassy(entQualifiedEmbassy aentQualifiedEmbassy)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmbassyProfileEndPoint"))
                {
                    var client1 = new EmbassyProfileInternalService.EmbassyProfileInternalServiceClient(channel1);
                    entQualifiedEmbassy lentQualifiedEmbassy = await client1.SaveQualifiedEmbassyAsync(aentQualifiedEmbassy, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentQualifiedEmbassy));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        [HttpPost]
        [Route("OpenQualifiedEmbassy")]
        [SwaggerOperation(Tags = new[] { "Embassy" }, Summary = "OpenQualifiedEmbassys")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entQualifiedEmbassy))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenQualifiedEmbassy(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmbassyProfileEndPoint"))
                {
                   var client1 = new EmbassyProfileInternalService.EmbassyProfileInternalServiceClient(channel1);
                    entQualifiedEmbassy lentQualifiedEmbassy = await client1.OpenQualifiedEmbassyAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentQualifiedEmbassy));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }
        [HttpGet]
        [Route("CreateNewQualifiedEmbassySearch")]
        [SwaggerOperation(Tags = new[] { "Embassy" }, Summary = "CreateNewQualifiedEmbassySearch")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entQualifiedEmbassySearch))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewQualifiedEmbassySearch()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmbassyProfileEndPoint"))
                {
                    var client1 = new EmbassyProfileInternalService.EmbassyProfileInternalServiceClient(channel1);
                    Empty empty = new Empty();
                    entQualifiedEmbassySearch lentQualifiedEmbassySearch = await client1.CreateNewQualifiedEmbassySearchAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentQualifiedEmbassySearch));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("SearchQualifiedEmbassy")]
        [SwaggerOperation(Tags = new[] { "Embassy" }, Summary = "SearchQualifiedEmbassy")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entQualifiedEmbassySearchResult))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SearchQualifiedEmbassy(entQualifiedEmbassySearch aentQualifiedEmbassySearch)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmbassyProfileEndPoint"))
                {
                    var client1 = new EmbassyProfileInternalService.EmbassyProfileInternalServiceClient(channel1);
                    entQualifiedEmbassySearchResult lentQualifiedEmbassySearchResult = await client1.SearchQualifiedEmbassyAsync(aentQualifiedEmbassySearch, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentQualifiedEmbassySearchResult));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }
        #region DeleteQualifiedEmbassy

        [HttpPost]
        [Route("DeleteQualifiedEmbassy")]
        [SwaggerOperation(Tags = new[] { "Embassy" }, Summary = "DeleteQualifiedEmbassy")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entQualifiedEmbassy))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> DeleteQualifiedEmbassy(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmbassyProfileEndPoint"))
                {
                    var client1 = new EmbassyProfileInternalService.EmbassyProfileInternalServiceClient(channel1);
                    entQualifiedEmbassy lentQualifiedEmbassy = await client1.DeleteQualifiedEmbassyAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentQualifiedEmbassy));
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

        #region DownloadViewEmbassyScreenResultData 


        [HttpPost]
        [Route("DownloadViewEmbassyScreenResultData")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        [SwaggerOperation(Tags = new[] { "Embassy" }, Summary = "DownloadViewEmbassyScreenResultData")]

        public async Task<IActionResult> DownloadViewEmbassyScreenResultData(entEmbassySearch arequest)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmbassyProfileEndPoint"))
                {
                    _EmbassyProfileInternalServiceClient = new EmbassyProfileInternalService.EmbassyProfileInternalServiceClient(channel1);
                    entByteData lentByteData = await _EmbassyProfileInternalServiceClient.DownloadViewEmbassyScreenResultDataAsync(arequest, gRPCMetadata.metadata);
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

        #region CreateNewEmbassyAgentLinkSearch

        [HttpGet]
        [Route("CreateNewEmbassyAgentLinkSearch")]
        [SwaggerOperation(Tags = new[] { "Embassy" }, Summary = "CreateNewEmbassyAgentLinkSearch")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmbassyAgentLinkSearch))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewEmbassyAgentLinkSearch()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmbassyProfileEndPoint"))
                {
                    var client1 = new EmbassyProfileInternalService.EmbassyProfileInternalServiceClient(channel1);
                    Empty empty = new Empty();
                    entEmbassyAgentLinkSearch lentEmbassyAgentLinkSearch = await client1.CreateNewEmbassyAgentLinkSearchAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmbassyAgentLinkSearch));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region SearchEmbassyAgentLink

        [HttpPost]
        [Route("SearchEmbassyAgentLink")]
        [SwaggerOperation(Tags = new[] { "Embassy" }, Summary = "SearchEmbassyAgentLink")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmbassyAgentLinkSearchResult))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SearchEmbassyAgentLink(entEmbassyAgentLinkSearch aentEmbassyAgentLinkSearch)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmbassyProfileEndPoint"))
                {
                    var client1 = new EmbassyProfileInternalService.EmbassyProfileInternalServiceClient(channel1);
                    entEmbassyAgentLinkSearchResult lentEmbassyAgentLinkSearchResult = await client1.SearchEmbassyAgentLinkAsync(aentEmbassyAgentLinkSearch, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmbassyAgentLinkSearchResult));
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
        [SwaggerOperation(Tags = new[] { "Embassy" }, Summary = "CreateEmbassyPermitApplicationSearch")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplicationSearch))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewPermitApplicationSearch()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmbassyProfileEndPoint"))
                {
                    var client1 = new EmbassyProfileInternalService.EmbassyProfileInternalServiceClient(channel1);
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
        [SwaggerOperation(Tags = new[] { "Embassy" }, Summary = "SearchEmbassyPermitApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplicationSearchResult))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SearchPermitApplication(entPermitApplicationSearch aentPermitApplicationSearch)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmbassyProfileEndPoint"))
                {
                    var client1 = new EmbassyProfileInternalService.EmbassyProfileInternalServiceClient(channel1);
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
