using ApplicationEntity;
using InstitutionEntityService;
using Galaxy.APIUtility;
using Google.Protobuf.WellKnownTypes;
using ITGCommonServiceContract;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using static InstitutionEntityService.InstitutionProfileInternalService;

namespace InternalPortalAPI
{
    [ApiController]
    [Route("InternalPortal/Institution")]
    public class InstitutionController : Controller
    {
        private readonly IHttpContextAccessor _context;
        private readonly string Token;
        private gRPCMetadata gRPCMetadata;
        public const string ADMINSERVICE_ENDPOINT = "";
        private InstitutionProfileInternalService.InstitutionProfileInternalServiceClient? _InstitutionProfileInternalServiceClient = null;

        public InstitutionController(IHttpContextAccessor context)
        {
            Token = context.HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            this.gRPCMetadata = new gRPCMetadata(Token);
        }

        #region Institution

        #region GetInstitutionInitialData

        [HttpGet]
        [Route("GetInstitutionInitialData")]
        [SwaggerOperation(Tags = new[] { "Institution" }, Summary = "GetInstitutionInitialData")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDDLData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> GetInstitutionInitialData()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionProfileEndPoint"))
                {
                    var client1 = new InstitutionProfileInternalService.InstitutionProfileInternalServiceClient(channel1);
                    Empty empty = new Empty();
                    entDDLData lentDDLData = await client1.GetInstitutionInitialDataAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentDDLData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region CreateNewInstitutionSearch

        [HttpGet]
        [Route("CreateNewInstitutionSearch")]
        [SwaggerOperation(Tags = new[] { "Institution" }, Summary = "CreateNewInstitutionSearch")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entInstitutionSearch))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewInstitutionSearch()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionProfileEndPoint"))
                {
                    var client1 = new InstitutionProfileInternalService.InstitutionProfileInternalServiceClient(channel1);
                    Empty empty = new Empty();
                    entInstitutionSearch lentInstitutionSearch = await client1.CreateNewInstitutionSearchAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentInstitutionSearch));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region SearchInstitution

        [HttpPost]
        [Route("SearchInstitution")]
        [SwaggerOperation(Tags = new[] { "Institution" }, Summary = "SearchInstitution")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entInstitutionSearchResult))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SearchInstitution(entInstitutionSearch aentInstitutionSearch)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionProfileEndPoint"))
                {
                    var client1 = new InstitutionProfileInternalService.InstitutionProfileInternalServiceClient(channel1);
                    entInstitutionSearchResult lentInstitutionSearchResult = await client1.SearchInstitutionAsync(aentInstitutionSearch, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentInstitutionSearchResult));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region OpenInstitutionWithChilds

        [HttpPost]
        [Route("OpenInstitutionWithChilds")]
        [SwaggerOperation(Tags = new[] { "Institution" }, Summary = "OpenInstitutionWithChilds")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entInstitution))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenInstitutionWithChilds(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionProfileEndPoint"))
                {
                    var client1 = new InstitutionProfileInternalService.InstitutionProfileInternalServiceClient(channel1);
                    entInstitution lentInstitution = await client1.OpenInstitutionWithChildsAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentInstitution));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region SaveInstitutionStatus

        [HttpPost]
        [Route("SaveInstitutionStatus")]
        [SwaggerOperation(Tags = new[] { "Institution" }, Summary = "SaveInstitutionStatus")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entInstitution))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveInstitutionStatus(entLongStringData aentLongStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionProfileEndPoint"))
                {
                    var client1 = new InstitutionProfileInternalService.InstitutionProfileInternalServiceClient(channel1);
                    entInstitution lentInstitution = await client1.SaveInstitutionStatusAsync(aentLongStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentInstitution));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region SaveInstitution

        [HttpPost]
        [Route("SaveInstitution")]
        [SwaggerOperation(Tags = new[] { "Institution" }, Summary = "SaveInstitution")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entInstitution))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveInstitution(entInstitution aentInstitution)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionProfileEndPoint"))
                {
                    var client1 = new InstitutionProfileInternalService.InstitutionProfileInternalServiceClient(channel1);
                    entInstitution lentInstitution = await client1.SaveInstitutionAsync(aentInstitution, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentInstitution));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region LoadInstitutionWithChildsByRefNo

        [HttpPost]
        [Route("LoadInstitutionWithChildsByRefNo")]
        [SwaggerOperation(Tags = new[] { "Institution" }, Summary = "LoadInstitutionWithChildsByRefNo")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entInstitution))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadInstitutionWithChildsByRefNo(entStringData aentStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionProfileEndPoint"))
                {
                    var client1 = new InstitutionProfileInternalService.InstitutionProfileInternalServiceClient(channel1);
                    entInstitution lentInstitution = await client1.LoadInstitutionWithChildsByRefNoAsync(aentStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentInstitution));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region OpenInstitutionContact

        [HttpPost]
        [Route("OpenInstitutionContact")]
        [SwaggerOperation(Tags = new[] { "Institution" }, Summary = "OpenInstitutionContact")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entInstitutionContacts))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenInstitutionContact(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionProfileEndPoint"))
                {
                    var client1 = new InstitutionProfileInternalService.InstitutionProfileInternalServiceClient(channel1);
                    entInstitutionContacts lentInstitutionContacts = await client1.OpenInstitutionContactAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentInstitutionContacts));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region ViewInstitutionDocuemnt

        [HttpPost]
        [Route("ViewInstitutionDocument")]
        [SwaggerOperation(Tags = new[] { "Institution" }, Summary = "ViewInstitutionDocument")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ViewInstitutionDocument(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionProfileEndPoint"))
                {
                    var client1 = new InstitutionProfileInternalService.InstitutionProfileInternalServiceClient(channel1);
                    Empty empty = new Empty();
                    entByteData Response = await client1.ViewInstitutionDocumentAsync(aentLongData, gRPCMetadata.metadata);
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
        [Route("CreateNewInstitutionComments")]
        [SwaggerOperation(Tags = new[] { "Institution" }, Summary = "CreateNewInstitutionComments")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entInstitutionComments))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewInstitutionComments()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionProfileEndPoint"))
                {
                    var client1 = new InstitutionProfileInternalService.InstitutionProfileInternalServiceClient(channel1);
                    Empty empty = new Empty();
                    entInstitutionComments lentInstitutionComments = await client1.CreateNewInstitutionCommentsAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentInstitutionComments));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("SaveInstitutionComments")]
        [SwaggerOperation(Tags = new[] { "Institution" }, Summary = "SaveInstitutionComments")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entInstitutionComments))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveInstitutionComments(entInstitutionComments aentInstitutionComments)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionProfileEndPoint"))
                {
                    var client1 = new InstitutionProfileInternalService.InstitutionProfileInternalServiceClient(channel1);
                    entInstitutionComments lentInstitutionComments = await client1.SaveInstitutionCommentsAsync(aentInstitutionComments, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentInstitutionComments));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region Qualified Institution
        [HttpGet]
        [Route("CreateNewQualifiedInstitution")]
        [SwaggerOperation(Tags = new[] { "Institution" }, Summary = "CreateNewQualifiedInstitutions")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entQualifiedInstitution))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewQualifiedInstitution()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionProfileEndPoint"))
                {
                    var client1 = new InstitutionProfileInternalService.InstitutionProfileInternalServiceClient(channel1);
                    Empty empty = new Empty();
                    entQualifiedInstitution lentQualifiedInstitution = await client1.CreateNewQualifiedInstitutionAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentQualifiedInstitution));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("SaveQualifiedInstitution")]
        [SwaggerOperation(Tags = new[] { "Institution" }, Summary = "SaveQualifiedInstitutions")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entQualifiedInstitution))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveQualifiedInstitution(entQualifiedInstitution aentQualifiedInstitution)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionProfileEndPoint"))
                {
                    var client1 = new InstitutionProfileInternalService.InstitutionProfileInternalServiceClient(channel1);
                    entQualifiedInstitution lentQualifiedInstitution = await client1.SaveQualifiedInstitutionAsync(aentQualifiedInstitution, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentQualifiedInstitution));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        [HttpPost]
        [Route("OpenQualifiedInstitution")]
        [SwaggerOperation(Tags = new[] { "Institution" }, Summary = "OpenQualifiedInstitutions")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entQualifiedInstitution))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenQualifiedInstitution(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionProfileEndPoint"))
                {
                   var client1 = new InstitutionProfileInternalService.InstitutionProfileInternalServiceClient(channel1);
                    entQualifiedInstitution lentQualifiedInstitution = await client1.OpenQualifiedInstitutionAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentQualifiedInstitution));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }
        [HttpGet]
        [Route("CreateNewQualifiedInstitutionSearch")]
        [SwaggerOperation(Tags = new[] { "Institution" }, Summary = "CreateNewQualifiedInstitutionSearch")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entQualifiedInstitutionSearch))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewQualifiedInstitutionSearch()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionProfileEndPoint"))
                {
                    var client1 = new InstitutionProfileInternalService.InstitutionProfileInternalServiceClient(channel1);
                    Empty empty = new Empty();
                    entQualifiedInstitutionSearch lentQualifiedInstitutionSearch = await client1.CreateNewQualifiedInstitutionSearchAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentQualifiedInstitutionSearch));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("SearchQualifiedInstitution")]
        [SwaggerOperation(Tags = new[] { "Institution" }, Summary = "SearchQualifiedInstitution")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entQualifiedInstitutionSearchResult))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SearchQualifiedInstitution(entQualifiedInstitutionSearch aentQualifiedInstitutionSearch)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionProfileEndPoint"))
                {
                    var client1 = new InstitutionProfileInternalService.InstitutionProfileInternalServiceClient(channel1);
                    entQualifiedInstitutionSearchResult lentQualifiedInstitutionSearchResult = await client1.SearchQualifiedInstitutionAsync(aentQualifiedInstitutionSearch, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentQualifiedInstitutionSearchResult));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }
        #region DeleteQualifiedInstitution

        [HttpPost]
        [Route("DeleteQualifiedInstitution")]
        [SwaggerOperation(Tags = new[] { "Institution" }, Summary = "DeleteQualifiedInstitution")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entQualifiedInstitution))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> DeleteQualifiedInstitution(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionProfileEndPoint"))
                {
                    var client1 = new InstitutionProfileInternalService.InstitutionProfileInternalServiceClient(channel1);
                    entQualifiedInstitution lentQualifiedInstitution = await client1.DeleteQualifiedInstitutionAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentQualifiedInstitution));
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

        #region DownloadViewInstitutionScreenResultData 


        [HttpPost]
        [Route("DownloadViewInstitutionScreenResultData")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        [SwaggerOperation(Tags = new[] { "Institution" }, Summary = "DownloadViewInstitutionScreenResultData")]

        public async Task<IActionResult> DownloadViewInstitutionScreenResultData(entInstitutionSearch arequest)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionProfileEndPoint"))
                {
                    _InstitutionProfileInternalServiceClient = new InstitutionProfileInternalService.InstitutionProfileInternalServiceClient(channel1);
                    entByteData lentByteData = await _InstitutionProfileInternalServiceClient.DownloadViewInstitutionScreenResultDataAsync(arequest, gRPCMetadata.metadata);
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

        #region CreateNewInstitutionAgentLinkSearch

        [HttpGet]
        [Route("CreateNewInstitutionAgentLinkSearch")]
        [SwaggerOperation(Tags = new[] { "Institution" }, Summary = "CreateNewInstitutionAgentLinkSearch")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entInstitutionAgentLinkSearch))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewInstitutionAgentLinkSearch()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionProfileEndPoint"))
                {
                    var client1 = new InstitutionProfileInternalService.InstitutionProfileInternalServiceClient(channel1);
                    Empty empty = new Empty();
                    entInstitutionAgentLinkSearch lentInstitutionAgentLinkSearch = await client1.CreateNewInstitutionAgentLinkSearchAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentInstitutionAgentLinkSearch));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region SearchInstitutionAgentLink

        [HttpPost]
        [Route("SearchInstitutionAgentLink")]
        [SwaggerOperation(Tags = new[] { "Institution" }, Summary = "SearchInstitutionAgentLink")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entInstitutionAgentLinkSearchResult))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SearchInstitutionAgentLink(entInstitutionAgentLinkSearch aentInstitutionAgentLinkSearch)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionProfileEndPoint"))
                {
                    var client1 = new InstitutionProfileInternalService.InstitutionProfileInternalServiceClient(channel1);
                    entInstitutionAgentLinkSearchResult lentInstitutionAgentLinkSearchResult = await client1.SearchInstitutionAgentLinkAsync(aentInstitutionAgentLinkSearch, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentInstitutionAgentLinkSearchResult));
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
        [SwaggerOperation(Tags = new[] { "Institution" }, Summary = "CreateInstitutionPermitApplicationSearch")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplicationSearch))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewPermitApplicationSearch()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionProfileEndPoint"))
                {
                    var client1 = new InstitutionProfileInternalService.InstitutionProfileInternalServiceClient(channel1);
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
        [SwaggerOperation(Tags = new[] { "Institution" }, Summary = "SearchInstitutionPermitApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplicationSearchResult))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SearchPermitApplication(entPermitApplicationSearch aentPermitApplicationSearch)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionProfileEndPoint"))
                {
                    var client1 = new InstitutionProfileInternalService.InstitutionProfileInternalServiceClient(channel1);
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
