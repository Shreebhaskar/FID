using ApplicationEntity;
using EmployerEntityService;
using Galaxy.APIUtility;
using Google.Protobuf.WellKnownTypes;
using ITGCommonServiceContract;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using static EmployerEntityService.EmployerProfileInternalService;

namespace InternalPortalAPI
{
    [ApiController]
    [Route("InternalPortal/Employer")]
    public class EmployerController : Controller
    {
        private readonly IHttpContextAccessor _context;
        private readonly string Token;
        private gRPCMetadata gRPCMetadata;
        public const string ADMINSERVICE_ENDPOINT = "";
        private EmployerProfileInternalService.EmployerProfileInternalServiceClient? _EmployerProfileInternalServiceClient = null;

        public EmployerController(IHttpContextAccessor context)
        {
            Token = context.HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            this.gRPCMetadata = new gRPCMetadata(Token);
        }

        #region Employer

        #region GetEmployerInitialData

        [HttpGet]
        [Route("GetEmployerInitialData")]
        [SwaggerOperation(Tags = new[] { "Employer" }, Summary = "GetEmployerInitialData")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDDLData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> GetEmployerInitialData()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerProfileEndPoint"))
                {
                    var client1 = new EmployerProfileInternalService.EmployerProfileInternalServiceClient(channel1);
                    Empty empty = new Empty();
                    entDDLData lentDDLData = await client1.GetEmployerInitialDataAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentDDLData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region CreateNewEmployerSearch

        [HttpGet]
        [Route("CreateNewEmployerSearch")]
        [SwaggerOperation(Tags = new[] { "Employer" }, Summary = "CreateNewEmployerSearch")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmployerSearch))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewEmployerSearch()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerProfileEndPoint"))
                {
                    var client1 = new EmployerProfileInternalService.EmployerProfileInternalServiceClient(channel1);
                    Empty empty = new Empty();
                    entEmployerSearch lentEmployerSearch = await client1.CreateNewEmployerSearchAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmployerSearch));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region SearchEmployer

        [HttpPost]
        [Route("SearchEmployer")]
        [SwaggerOperation(Tags = new[] { "Employer" }, Summary = "SearchEmployer")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmployerSearchResult))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SearchEmployer(entEmployerSearch aentEmployerSearch)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerProfileEndPoint"))
                {
                    var client1 = new EmployerProfileInternalService.EmployerProfileInternalServiceClient(channel1);
                    entEmployerSearchResult lentEmployerSearchResult = await client1.SearchEmployerAsync(aentEmployerSearch, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmployerSearchResult));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region OpenEmployerWithChilds

        [HttpPost]
        [Route("OpenEmployerWithChilds")]
        [SwaggerOperation(Tags = new[] { "Employer" }, Summary = "OpenEmployerWithChilds")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmployer))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenEmployerWithChilds(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerProfileEndPoint"))
                {
                    var client1 = new EmployerProfileInternalService.EmployerProfileInternalServiceClient(channel1);
                    entEmployer lentEmployer = await client1.OpenEmployerWithChildsAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmployer));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region SaveEmployerStatus

        [HttpPost]
        [Route("SaveEmployerStatus")]
        [SwaggerOperation(Tags = new[] { "Employer" }, Summary = "SaveEmployerStatus")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmployer))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveEmployerStatus(entLongStringData aentLongStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerProfileEndPoint"))
                {
                    var client1 = new EmployerProfileInternalService.EmployerProfileInternalServiceClient(channel1);
                    entEmployer lentEmployer = await client1.SaveEmployerStatusAsync(aentLongStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmployer));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region LoadEmployerWithChildsByRefNo

        [HttpPost]
        [Route("LoadEmployerWithChildsByRefNo")]
        [SwaggerOperation(Tags = new[] { "Employer" }, Summary = "LoadEmployerWithChildsByRefNo")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmployer))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadEmployerWithChildsByRefNo(entStringData aentStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerProfileEndPoint"))
                {
                    var client1 = new EmployerProfileInternalService.EmployerProfileInternalServiceClient(channel1);
                    entEmployer lentEmployer = await client1.LoadEmployerWithChildsByRefNoAsync(aentStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmployer));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region OpenEmployerContact

        [HttpPost]
        [Route("OpenEmployerContact")]
        [SwaggerOperation(Tags = new[] { "Employer" }, Summary = "OpenEmployerContact")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmployerContacts))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenEmployerContact(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerProfileEndPoint"))
                {
                    var client1 = new EmployerProfileInternalService.EmployerProfileInternalServiceClient(channel1);
                    entEmployerContacts lentEmployerContacts = await client1.OpenEmployerContactAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmployerContacts));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region ViewEmployerDocuemnt

        [HttpPost]
        [Route("ViewEmployerDocument")]
        [SwaggerOperation(Tags = new[] { "Employer" }, Summary = "ViewEmployerDocument")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ViewEmployerDocument(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerProfileEndPoint"))
                {
                    var client1 = new EmployerProfileInternalService.EmployerProfileInternalServiceClient(channel1);
                    Empty empty = new Empty();
                    entByteData Response = await client1.ViewEmployerDocumentAsync(aentLongData, gRPCMetadata.metadata);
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
        [Route("CreateNewEmployerComments")]
        [SwaggerOperation(Tags = new[] { "Employer" }, Summary = "CreateNewEmployerComments")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmployerComments))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewEmployerComments()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerProfileEndPoint"))
                {
                    var client1 = new EmployerProfileInternalService.EmployerProfileInternalServiceClient(channel1);
                    Empty empty = new Empty();
                    entEmployerComments lentEmployerComments = await client1.CreateNewEmployerCommentsAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmployerComments));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("SaveEmployerComments")]
        [SwaggerOperation(Tags = new[] { "Employer" }, Summary = "SaveEmployerComments")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmployerComments))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveEmployerComments(entEmployerComments aentEmployerComments)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerProfileEndPoint"))
                {
                    var client1 = new EmployerProfileInternalService.EmployerProfileInternalServiceClient(channel1);
                    entEmployerComments lentEmployerComments = await client1.SaveEmployerCommentsAsync(aentEmployerComments, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmployerComments));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region Qualified Employer
        [HttpGet]
        [Route("CreateNewQualifiedEmployer")]
        [SwaggerOperation(Tags = new[] { "Employer" }, Summary = "CreateNewQualifiedEmployers")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entQualifiedEmployer))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewQualifiedEmployer()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerProfileEndPoint"))
                {
                    var client1 = new EmployerProfileInternalService.EmployerProfileInternalServiceClient(channel1);
                    Empty empty = new Empty();
                    entQualifiedEmployer lentQualifiedEmployer = await client1.CreateNewQualifiedEmployerAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentQualifiedEmployer));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("SaveQualifiedEmployer")]
        [SwaggerOperation(Tags = new[] { "Employer" }, Summary = "SaveQualifiedEmployers")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entQualifiedEmployer))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveQualifiedEmployer(entQualifiedEmployer aentQualifiedEmployer)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerProfileEndPoint"))
                {
                    var client1 = new EmployerProfileInternalService.EmployerProfileInternalServiceClient(channel1);
                    entQualifiedEmployer lentQualifiedEmployer = await client1.SaveQualifiedEmployerAsync(aentQualifiedEmployer, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentQualifiedEmployer));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        [HttpPost]
        [Route("OpenQualifiedEmployer")]
        [SwaggerOperation(Tags = new[] { "Employer" }, Summary = "OpenQualifiedEmployers")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entQualifiedEmployer))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenQualifiedEmployer(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerProfileEndPoint"))
                {
                   var client1 = new EmployerProfileInternalService.EmployerProfileInternalServiceClient(channel1);
                    entQualifiedEmployer lentQualifiedEmployer = await client1.OpenQualifiedEmployerAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentQualifiedEmployer));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }
        [HttpGet]
        [Route("CreateNewQualifiedEmployerSearch")]
        [SwaggerOperation(Tags = new[] { "Employer" }, Summary = "CreateNewQualifiedEmployerSearch")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entQualifiedEmployerSearch))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewQualifiedEmployerSearch()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerProfileEndPoint"))
                {
                    var client1 = new EmployerProfileInternalService.EmployerProfileInternalServiceClient(channel1);
                    Empty empty = new Empty();
                    entQualifiedEmployerSearch lentQualifiedEmployerSearch = await client1.CreateNewQualifiedEmployerSearchAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentQualifiedEmployerSearch));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("SearchQualifiedEmployer")]
        [SwaggerOperation(Tags = new[] { "Employer" }, Summary = "SearchQualifiedEmployer")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entQualifiedEmployerSearchResult))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SearchQualifiedEmployer(entQualifiedEmployerSearch aentQualifiedEmployerSearch)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerProfileEndPoint"))
                {
                    var client1 = new EmployerProfileInternalService.EmployerProfileInternalServiceClient(channel1);
                    entQualifiedEmployerSearchResult lentQualifiedEmployerSearchResult = await client1.SearchQualifiedEmployerAsync(aentQualifiedEmployerSearch, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentQualifiedEmployerSearchResult));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }
        #region DeleteQualifiedEmployer

        [HttpPost]
        [Route("DeleteQualifiedEmployer")]
        [SwaggerOperation(Tags = new[] { "Employer" }, Summary = "DeleteQualifiedEmployer")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entQualifiedEmployer))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> DeleteQualifiedEmployer(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerProfileEndPoint"))
                {
                    var client1 = new EmployerProfileInternalService.EmployerProfileInternalServiceClient(channel1);
                    entQualifiedEmployer lentQualifiedEmployer = await client1.DeleteQualifiedEmployerAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentQualifiedEmployer));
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

        #region DownloadViewEmployerScreenResultData 


        [HttpPost]
        [Route("DownloadViewEmployerScreenResultData")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        [SwaggerOperation(Tags = new[] { "Employer" }, Summary = "DownloadViewEmployerScreenResultData")]

        public async Task<IActionResult> DownloadViewEmployerScreenResultData(entEmployerSearch arequest)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerProfileEndPoint"))
                {
                    _EmployerProfileInternalServiceClient = new EmployerProfileInternalService.EmployerProfileInternalServiceClient(channel1);
                    entByteData lentByteData = await _EmployerProfileInternalServiceClient.DownloadViewEmployerScreenResultDataAsync(arequest, gRPCMetadata.metadata);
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

        #region CreateNewEmployerAgentLinkSearch

        [HttpGet]
        [Route("CreateNewEmployerAgentLinkSearch")]
        [SwaggerOperation(Tags = new[] { "Employer" }, Summary = "CreateNewEmployerAgentLinkSearch")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmployerAgentLinkSearch))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewEmployerAgentLinkSearch()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerProfileEndPoint"))
                {
                    var client1 = new EmployerProfileInternalService.EmployerProfileInternalServiceClient(channel1);
                    Empty empty = new Empty();
                    entEmployerAgentLinkSearch lentEmployerAgentLinkSearch = await client1.CreateNewEmployerAgentLinkSearchAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmployerAgentLinkSearch));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region SearchEmployerAgentLink

        [HttpPost]
        [Route("SearchEmployerAgentLink")]
        [SwaggerOperation(Tags = new[] { "Employer" }, Summary = "SearchEmployerAgentLink")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmployerAgentLinkSearchResult))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SearchEmployerAgentLink(entEmployerAgentLinkSearch aentEmployerAgentLinkSearch)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerProfileEndPoint"))
                {
                    var client1 = new EmployerProfileInternalService.EmployerProfileInternalServiceClient(channel1);
                    entEmployerAgentLinkSearchResult lentEmployerAgentLinkSearchResult = await client1.SearchEmployerAgentLinkAsync(aentEmployerAgentLinkSearch, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmployerAgentLinkSearchResult));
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
        [SwaggerOperation(Tags = new[] { "Employer" }, Summary = "CreateEmployerPermitApplicationSearch")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplicationSearch))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewPermitApplicationSearch()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerProfileEndPoint"))
                {
                    var client1 = new EmployerProfileInternalService.EmployerProfileInternalServiceClient(channel1);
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
        [SwaggerOperation(Tags = new[] { "Employer" }, Summary = "SearchEmployerPermitApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplicationSearchResult))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SearchPermitApplication(entPermitApplicationSearch aentPermitApplicationSearch)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerProfileEndPoint"))
                {
                    var client1 = new EmployerProfileInternalService.EmployerProfileInternalServiceClient(channel1);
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

        #region SaveEmployer

        [HttpPost]
        [Route("SaveEmployer")]
        [SwaggerOperation(Tags = new[] { "Employer" }, Summary = "SaveEmployer")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmployer))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveEmployer(entEmployer aentEmployer)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerProfileEndPoint"))
                {
                    var client1 = new EmployerProfileInternalService.EmployerProfileInternalServiceClient(channel1);
                    entEmployer lentEmployer = await client1.SaveEmployerAsync(aentEmployer, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmployer));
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
