using ApplicationEntity;
using Galaxy.APIUtility;
using Google.Protobuf.WellKnownTypes;
using ITGCommonServiceContract;
using Master.Entity;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using EmployerEntityService;

namespace ExternalPortalAPI
{
    [ApiController]
    [Route("ExternalPortal/Employer")]
    public class EmployerController : ControllerBase
    {
        private readonly IHttpContextAccessor _context;
        private readonly string Token;
        private gRPCMetadata gRPCMetadata;
        public const string ADMINSERVICE_ENDPOINT = "";
        public EmployerController(IHttpContextAccessor context)
        {
            Token = context.HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            this.gRPCMetadata = new gRPCMetadata(Token);
        }

        #region EmployerAgentLink

        #region GetEmployerAgentLinkInitialData

        [HttpGet]
        [Route("GetEmployerAgentLinkInitialData")]
        [SwaggerOperation(Tags = new[] { "EmployerAgentLink" }, Summary = "GetEmployerAgentLinkInitialData")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDDLData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> GetEmployerAgentLinkInitialData()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentLinkServiceEndPoint"))
                {
                    var client1 = new EmployerAgentLinkService.EmployerAgentLinkServiceClient(channel1);
                    Empty empty = new Empty();
                    entDDLData lentDDLData = await client1.GetEmployerAgentLinkInitialDataAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentDDLData));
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
        [SwaggerOperation(Tags = new[] { "EmployerAgentLink" }, Summary = "CreateNewEmployerAgentLinkSearch")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmployerAgentLinkSearch))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewEmployerAgentLinkSearch()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentLinkServiceEndPoint"))
                {
                    var client1 = new EmployerAgentLinkService.EmployerAgentLinkServiceClient(channel1);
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
        [SwaggerOperation(Tags = new[] { "EmployerAgentLink" }, Summary = "SearchEmployerAgentLink")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmployerAgentLinkSearchResult))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SearchEmployerAgentLink(entEmployerAgentLinkSearch aentEmployerAgentLinkSearch)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentLinkServiceEndPoint"))
                {
                    var client1 = new EmployerAgentLinkService.EmployerAgentLinkServiceClient(channel1);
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

        #region CreateNewEmployerAgentLink

        [HttpPost]
        [Route("CreateNewEmployerAgentLink")]
        [SwaggerOperation(Tags = new[] { "EmployerAgentLink" }, Summary = "CreateNewEmployerAgentLink")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmployerAgentLink))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewEmployerAgentLink(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentLinkServiceEndPoint"))
                {
                    var client1 = new EmployerAgentLinkService.EmployerAgentLinkServiceClient(channel1);
                    entEmployerAgentLink lentEmployerAgentLink = await client1.CreateNewEmployerAgentLinkAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmployerAgentLink));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region GetAgentByAgentRefoNo

        [HttpPost]
        [Route("GetAgentByAgentRefoNo")]
        [SwaggerOperation(Tags = new[] { "EmployerAgentLink" }, Summary = "GetAgentByAgentRefoNo")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entAgent))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> GetAgentByAgentRefoNo(entStringData aentStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentLinkServiceEndPoint"))
                {
                    var client1 = new EmployerAgentLinkService.EmployerAgentLinkServiceClient(channel1);
                    entAgent lentAgent = await client1.GetAgentByAgentRefNoAsync(aentStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentAgent));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region SaveEmployerAgentLink

        [HttpPost]
        [Route("SaveEmployerAgentLink")]
        [SwaggerOperation(Tags = new[] { "EmployerAgentLink" }, Summary = "SaveEmployerAgentLink")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmployerAgentLink))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveEmployerAgentLink(entEmployerAgentLink aentEmployerAgentLink)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentLinkServiceEndPoint"))
                {
                    var client1 = new EmployerAgentLinkService.EmployerAgentLinkServiceClient(channel1);
                    entEmployerAgentLink lentEmployerAgentLink = await client1.SaveEmployerAgentLinkAsync(aentEmployerAgentLink, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmployerAgentLink));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region OpenEmployerAgentLink

        [HttpPost]
        [Route("OpenEmployerAgentLink")]
        [SwaggerOperation(Tags = new[] { "EmployerAgentLink" }, Summary = "OpenEmployerAgentLink")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmployerAgentLink))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenEmployerAgentLink(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentLinkServiceEndPoint"))
                {
                    var client1 = new EmployerAgentLinkService.EmployerAgentLinkServiceClient(channel1);
                    entEmployerAgentLink lentEmployerAgentLink = await client1.OpenEmployerAgentLinkAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmployerAgentLink));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region DeleteEmployerAgentLink

        [HttpPost]
        [Route("DeleteEmployerAgentLink")]
        [SwaggerOperation(Tags = new[] { "EmployerAgentLink" }, Summary = "DeleteEmployerAgentLink")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmployerAgentLink))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> DeleteEmployerAgentLink(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentLinkServiceEndPoint"))
                {
                    var client1 = new EmployerAgentLinkService.EmployerAgentLinkServiceClient(channel1);
                    entEmployerAgentLink lentEmployerAgentLink = await client1.DeleteEmployerAgentLinkAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmployerAgentLink));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #endregion

        #region EmployerContact

        #region GetEmployerContactInitialData

        [HttpGet]
        [Route("GetEmployerContactInitialData")]
        [SwaggerOperation(Tags = new[] { "Employer/Contact" }, Summary = "GetEmployerContactInitialData")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDDLData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> GetEmployerContactInitialData()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentConatctServiceEndPoint"))
                {
                    var client1 = new EmployerContactService.EmployerContactServiceClient(channel1);
                    Empty empty = new Empty();
                    entDDLData lentDDLData = await client1.GetEmployerContactInitialDataAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentDDLData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region CreateNewEmployerContactSearch

        [HttpGet]
        [Route("CreateNewEmployerContactSearch")]
        [SwaggerOperation(Tags = new[] { "Employer/Contact" }, Summary = "CreateNewEmployerContactSearch")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmployerContactsSearch))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewEmployerContactSearch()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentConatctServiceEndPoint"))
                {
                    var client1 = new EmployerContactService.EmployerContactServiceClient(channel1);
                    Empty empty = new Empty();
                    entEmployerContactsSearch lentEmployerContactsSearch = await client1.CreateNewEmployerContactSearchAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmployerContactsSearch));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region SearchEmployerContact

        [HttpPost]
        [Route("SearchEmployerContact")]
        [SwaggerOperation(Tags = new[] { "Employer/Contact" }, Summary = "SearchEmployerContact")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmployerContactsSearchResult))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SearchEmployerContact(entEmployerContactsSearch aentEmployerContactsSearch)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentConatctServiceEndPoint"))
                {
                    var client1 = new EmployerContactService.EmployerContactServiceClient(channel1);
                    entEmployerContactsSearchResult lentEmployerContactsSearchResult = await client1.SearchEmployerContactAsync(aentEmployerContactsSearch, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmployerContactsSearchResult));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region CreateNewEmployerContact

        [HttpPost]
        [Route("CreateNewEmployerContact")]
        [SwaggerOperation(Tags = new[] { "Employer/Contact" }, Summary = "CreateNewEmployerContact")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmployerContacts))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewEmployerContact(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentConatctServiceEndPoint"))
                {
                    var client1 = new EmployerContactService.EmployerContactServiceClient(channel1);
                    Empty empty = new Empty();
                    entEmployerContacts lentEmployerContacts = await client1.CreateNewEmployerContactAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmployerContacts));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region SaveEmployerContact

        [HttpPost]
        [Route("SaveEmployerContact")]
        [SwaggerOperation(Tags = new[] { "Employer/Contact" }, Summary = "SaveEmployerContact")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmployerContacts))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveEmployerContact(entEmployerContacts aentEmployerContacts)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentConatctServiceEndPoint"))
                {
                    var client1 = new EmployerContactService.EmployerContactServiceClient(channel1);
                    entEmployerContacts lentEmployerContacts = await client1.SaveEmployerContactAsync(aentEmployerContacts, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmployerContacts));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region SaveEmployerContactProfile

        [HttpPost]
        [Route("SaveEmployerContactProfile")]
        [SwaggerOperation(Tags = new[] { "Employer/Contact" }, Summary = "SaveEmployerContactProfile")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmployerContacts))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveEmployerContactProfile(entEmployerContacts aentEmployerContacts)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentConatctServiceEndPoint"))
                {
                    var client1 = new EmployerContactService.EmployerContactServiceClient(channel1);
                    entEmployerContacts lentEmployerContacts = new entEmployerContacts();
                    lentEmployerContacts = await client1.SaveEmployerContactProfileAsync(aentEmployerContacts, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmployerContacts));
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
        [SwaggerOperation(Tags = new[] { "Employer/Contact" }, Summary = "OpenEmployerContact")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmployerContacts))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenEmployerContact(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentConatctServiceEndPoint"))
                {
                    var client1 = new EmployerContactService.EmployerContactServiceClient(channel1);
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

        #region DeleteEmployerContact

        [HttpPost]
        [Route("DeleteEmployerContact")]
        [SwaggerOperation(Tags = new[] { "Employer/Contact" }, Summary = "DeleteEmployerContact")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmployerContacts))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> DeleteEmployerContact(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentConatctServiceEndPoint"))
                {
                    var client1 = new EmployerContactService.EmployerContactServiceClient(channel1);
                    entEmployerContacts lentEmployerContacts = await client1.DeleteEmployerContactAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmployerContacts));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region ChangeEmployerContactPassword

        [HttpPost]
        [Route("ChangeEmployerContactPassword")]
        [SwaggerOperation(Tags = new[] { "Employer/Contact" }, Summary = "ChangeEmployerContactPassword")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmployerContacts))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ChangeEmployerContactPassword(entEmployerContacts aentEmployerContacts)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentConatctServiceEndPoint"))
                {
                    var client1 = new EmployerContactService.EmployerContactServiceClient(channel1);
                    entEmployerContacts lentEmployerContacts = new entEmployerContacts();
                    //entDDLData lentDDLData = await client1.SaveEmployerContact(aentEmployerContacts, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmployerContacts));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region SendOTPToContactNo

        [HttpPost]
        [Route("SendOTPToContactNo")]
        [SwaggerOperation(Tags = new[] { "Employer/Contact" }, Summary = "SendOTPToContactNo")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmployerContacts))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SendOTPToContactNo(entEmployerContacts aentEmployerContacts)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentConatctServiceEndPoint"))
                {
                    var client1 = new EmployerContactService.EmployerContactServiceClient(channel1);
                    entEmployerContacts lentEmployerContacts = new entEmployerContacts();
                    //entDDLData lentDDLData = await client1.SaveEmployerContact(aentEmployerContacts, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmployerContacts));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region VerifyOTPforContactNO

        [HttpPost]
        [Route("VerifyOTPforContactNO")]
        [SwaggerOperation(Tags = new[] { "Employer/Contact" }, Summary = "VerifyOTPforContactNO")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmployerContacts))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> VerifyOTPforContactNO(entEmployerContacts aentEmployerContacts)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentConatctServiceEndPoint"))
                {
                    var client1 = new EmployerContactService.EmployerContactServiceClient(channel1);
                    entEmployerContacts lentEmployerContacts = new entEmployerContacts();
                    //entDDLData lentDDLData = await client1.SaveEmployerContact(aentEmployerContacts, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmployerContacts));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #endregion

        #region Employer Profile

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
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentCompanyProfileServiceEndPoint"))
                {
                    var client1 = new EmployerCompanyProfileService.EmployerCompanyProfileServiceClient(channel1);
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
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentCompanyProfileServiceEndPoint"))
                {
                    var client1 = new EmployerCompanyProfileService.EmployerCompanyProfileServiceClient(channel1);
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
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentCompanyProfileServiceEndPoint"))
                {
                    var client1 = new EmployerCompanyProfileService.EmployerCompanyProfileServiceClient(channel1);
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
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentCompanyProfileServiceEndPoint"))
                {
                    var client1 = new EmployerCompanyProfileService.EmployerCompanyProfileServiceClient(channel1);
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

        #region UploadEmployerLogo

        [HttpPost]
        [Route("UploadEmployerLogo")]
        [SwaggerOperation(Tags = new[] { "Employer" }, Summary = "UploadEmployerLogo")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmployer))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> UploadEmployerLogo(entEmployer aentEmployer)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentCompanyProfileServiceEndPoint"))
                {
                    var client1 = new EmployerCompanyProfileService.EmployerCompanyProfileServiceClient(channel1);
                    entEmployer lentEmployer = await client1.UploadEmployerLogoAsync(aentEmployer, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmployer));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region SaveEmployerAddress

        [HttpPost]
        [Route("SaveEmployerAddress")]
        [SwaggerOperation(Tags = new[] { "Employer" }, Summary = "SaveEmployerAddress")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmployer))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveEmployerAddress(entEmployer aentEmployer)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentCompanyProfileServiceEndPoint"))
                {
                    var client1 = new EmployerCompanyProfileService.EmployerCompanyProfileServiceClient(channel1);
                    entEmployer lentEmployer = await client1.SaveEmployerAddressAsync(aentEmployer, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmployer));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region LoadEmployerDocuemnt

        [HttpPost]
        [Route("LoadEmployerDocuemnt")]
        [SwaggerOperation(Tags = new[] { "Employer" }, Summary = "LoadEmployerDocuemnt")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmployerDocuments))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadEmployerDocuemnt(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentCompanyProfileServiceEndPoint"))
                {
                    var client1 = new EmployerCompanyProfileService.EmployerCompanyProfileServiceClient(channel1);
                    Empty empty = new Empty();
                    entEmployerDocuments Response = await client1.LoadEmployerDocumentAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(Response));

                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region SaveEmployerDocuemnt

        [HttpPost]
        [Route("SaveEmployerDocuemnt")]
        [SwaggerOperation(Tags = new[] { "Employer" }, Summary = "SaveEmployerDocuemnt")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmployerDocuments))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveEmployerDocuemnt(entEmployerDocuments aentEmployerDocuments)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentCompanyProfileServiceEndPoint"))
                {
                    var client1 = new EmployerCompanyProfileService.EmployerCompanyProfileServiceClient(channel1);
                    Empty empty = new Empty();
                    entEmployerDocuments Response = await client1.UploadSingleDocumentAsync(aentEmployerDocuments, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(Response));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #endregion

        #region VerifyOTPforEmployerContactNO

        [HttpPost]
        [Route("VerifyOTPforEmployerContactNO")]
        [SwaggerOperation(Tags = new[] { "Employer/Contact" }, Summary = "VerifyOTPforEmployerContactNO")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmployerContacts))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> VerifyOTPforEmployerContactNO(entLongStringData aentLongStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentProfileServiceEndPoint"))
                {
                    var client1 = new EmployerProfileService.EmployerProfileServiceClient(channel1);
                    Empty empty = new Empty();
                    entEmployerContacts lentEmployerContacts = await client1.VerifyOTPforEmployerContactNOAsync(aentLongStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmployerContacts));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region SendOTPToEmployerConatctNo
        [HttpPost]
        [Route("SendOTPToEmployerConatctNo")]
        [SwaggerOperation(Tags = new[] { "Employer/Contact" }, Summary = "SendOTPToEmployerConatctNo")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entLongData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SendOTPToEmployerConatctNo(entEmployerContacts aentEmployerContacts)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentProfileServiceEndPoint"))
                {
                    var client1 = new EmployerProfileService.EmployerProfileServiceClient(channel1);
                    entLongData lentLongData = await client1.SendOTPToEmployerConatctNoAsync(aentEmployerContacts, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentLongData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));

            }
        }

        #endregion

        #region ChangePasswordForempolyercontact
        [HttpPost]
        [Route("ChangePasswordForempolyercontact")]
        [SwaggerOperation(Tags = new[] { "Employer/Contact" }, Summary = "ChangePasswordForempolyercontact")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ChangePasswordForempolyercontact(entEmployerContacts aentEmployerContacts)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentProfileServiceEndPoint"))
                {
                    var client1 = new EmployerProfileService.EmployerProfileServiceClient(channel1);
                    entEmployerContacts lentEmployerContacts = await client1.ChangePasswordForempolyercontactAsync(aentEmployerContacts, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmployerContacts));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region ResetPasswordForEmployerContacts
        [HttpPost]
        [Route("ResetPasswordForEmployerContacts")]
        [SwaggerOperation(Tags = new[] { "Employer/Contact" }, Summary = "ResetPasswordForEmployerContacts")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmployerContacts))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ResetPasswordForEmployerContacts(entEmployerContacts aentEmployerContacts)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentProfileServiceEndPoint"))
                {
                    var client1 = new EmployerProfileService.EmployerProfileServiceClient(channel1);

                    entEmployerContacts lentEmployerContacts = await client1.ResetPasswordForEmployerContactsAsync(aentEmployerContacts, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmployerContacts));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region CreateNewEmployerAgentSearch
        [HttpGet]
        [Route("CreateNewEmployerAgentSearch")]
        [SwaggerOperation(Tags = new[] { "EmployerAgentLink" }, Summary = "CreateNewEmployerAgentSearch")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmployerAgentSearch))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewEmployerAgentSearch()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentLinkServiceEndPoint"))
                {
                    var client1 = new EmployerAgentLinkService.EmployerAgentLinkServiceClient(channel1);
                    Empty empty = new Empty();
                    entEmployerAgentSearch lentEmployerAgentSearch = await client1.CreateNewEmployerAgentSearchAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmployerAgentSearch));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }
        #endregion

        #region SearchEmployerAgent

        [HttpPost]
        [Route("SearchEmployerAgent")]
        [SwaggerOperation(Tags = new[] { "EmployerAgentLink" }, Summary = "SearchEmployerAgent")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmployerAgentSearchResult))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SearchEmployerAgent(entEmployerAgentSearch aentEmployerAgentSearch)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentLinkServiceEndPoint"))
                {
                    var client1 = new EmployerAgentLinkService.EmployerAgentLinkServiceClient(channel1);
                    entEmployerAgentSearchResult lentEmployerAgentSearchResult = await client1.SearchEmployerAgentAsync(aentEmployerAgentSearch, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmployerAgentSearchResult));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region OpenEmployer

        [HttpPost]
        [Route("OpenEmployer")]
        [SwaggerOperation(Tags = new[] { "Employer/Contact" }, Summary = "OpenEmployer")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenEmployer(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentConatctServiceEndPoint"))
                {
                    var client1 = new EmployerContactService.EmployerContactServiceClient(channel1);
                    entStringData lentStringData = await client1.OpenEmployerAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStringData));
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
