using ApplicationEntity;
using Galaxy.APIUtility;
using Galaxy.Common;
using Google.Protobuf.WellKnownTypes;
using ITGCommonServiceContract;
using Master.Entity;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using AgentEntityService;

namespace ExternalPortalAPI
{
    [ApiController]
    [Route("ExternalPortal/Agent")]
    public class AgentController : ControllerBase
    {
        private readonly IHttpContextAccessor _context;
        private readonly string Token;
        private gRPCMetadata gRPCMetadata;
        public const string ADMINSERVICE_ENDPOINT = "";
        public AgentController(IHttpContextAccessor context)
        {
            Token = context.HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            this.gRPCMetadata = new gRPCMetadata(Token);
        }

       

        #region AgentContact

        #region GetAgentContactInitialData

        [HttpGet]
        [Route("GetAgentContactInitialData")]
        [SwaggerOperation(Tags = new[] { "Agent/Contact" }, Summary = "GetAgentContactInitialData")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDDLData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> GetAgentContactInitialData()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentConatctServiceEndPoint"))
                {
                    var client1 = new AgentContactService.AgentContactServiceClient(channel1);
                    Empty empty = new Empty();
                    entDDLData lentDDLData = await client1.GetAgentContactInitialDataAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentDDLData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region CreateNewAgentContactSearch

        [HttpGet]
        [Route("CreateNewAgentContactSearch")]
        [SwaggerOperation(Tags = new[] { "Agent/Contact" }, Summary = "CreateNewAgentContactSearch")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entAgentContactSearch))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewAgentContactSearch()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentConatctServiceEndPoint"))
                {
                    var client1 = new AgentContactService.AgentContactServiceClient(channel1);
                    Empty empty = new Empty();
                    entAgentContactSearch lentAgentContactSearch = await client1.CreateNewAgentContactSearchAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentAgentContactSearch));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region SearchAgentContact

        [HttpPost]
        [Route("SearchAgentContact")]
        [SwaggerOperation(Tags = new[] { "Agent/Contact" }, Summary = "SearchAgentContact")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entAgentContactSearchResult))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SearchAgentContact(entAgentContactSearch aentAgentContactSearch)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentConatctServiceEndPoint"))
                {
                    var client1 = new AgentContactService.AgentContactServiceClient(channel1);
                    entAgentContactSearchResult lentAgentContactSearchResult = await client1.SearchAgentContactAsync(aentAgentContactSearch, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentAgentContactSearchResult));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region CreateNewAgentContact

        [HttpGet]
        [Route("CreateNewAgentContact")]
        [SwaggerOperation(Tags = new[] { "Agent/Contact" }, Summary = "CreateNewAgentContact")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entAgentContact))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewAgentContact()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentConatctServiceEndPoint"))
                {
                    var client1 = new AgentContactService.AgentContactServiceClient(channel1);
                    Empty empty = new Empty();
                    entAgentContact lentAgentContact = await client1.CreateNewAgentContactAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentAgentContact));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region SaveAgentContact

        [HttpPost]
        [Route("SaveAgentContact")]
        [SwaggerOperation(Tags = new[] { "Agent/Contact" }, Summary = "SaveAgentContact")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entAgentContact))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveAgentContact(entAgentContact aentAgentContact)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentConatctServiceEndPoint"))
                {
                    var client1 = new AgentContactService.AgentContactServiceClient(channel1);
                    entAgentContact lentAgentContact = await client1.SaveAgentContactAsync(aentAgentContact, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentAgentContact));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region SaveAgentContactProfile

        [HttpPost]
        [Route("SaveAgentContactProfile")]
        [SwaggerOperation(Tags = new[] { "Agent/Contact" }, Summary = "SaveAgentContactProfile")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entAgentContact))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveAgentContactProfile(entAgentContact aentAgentContact)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentConatctServiceEndPoint"))
                {
                    var client1 = new AgentContactService.AgentContactServiceClient(channel1);
                    entAgentContact lentAgentContact = new entAgentContact();
                    lentAgentContact = await client1.SaveAgentContactProfileAsync(aentAgentContact, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentAgentContact));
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
        [SwaggerOperation(Tags = new[] { "Agent/Contact" }, Summary = "OpenAgentContact")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entAgentContact))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenAgentContact(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentConatctServiceEndPoint"))
                {
                    var client1 = new AgentContactService.AgentContactServiceClient(channel1);
                    entAgentContact lentAgentContact = await client1.OpenAgentContactAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentAgentContact));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region DeleteAgentContact

        [HttpPost]
        [Route("DeleteAgentContact")]
        [SwaggerOperation(Tags = new[] { "Agent/Contact" }, Summary = "DeleteAgentContact")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entAgentContact))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> DeleteAgentContact(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentConatctServiceEndPoint"))
                {
                    var client1 = new AgentContactService.AgentContactServiceClient(channel1);
                    entAgentContact lentAgentContact = await client1.DeleteAgentContactAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentAgentContact));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region ChangeAgentContactPassword

        [HttpPost]
        [Route("ChangeAgentContactPassword")]
        [SwaggerOperation(Tags = new[] { "Agent/Contact" }, Summary = "ChangeAgentContactPassword")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entAgentContact))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ChangeAgentContactPassword(entAgentContact aentAgentContact)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentConatctServiceEndPoint"))
                {
                    var client1 = new AgentContactService.AgentContactServiceClient(channel1);
                    entAgentContact lentAgentContact = new entAgentContact();
                    //entDDLData lentDDLData = await client1.SaveAgentContact(aentAgentContact, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentAgentContact));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #endregion

        #region Agent Profile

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
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentCompanyProfileServiceEndPoint"))
                {
                    var client1 = new AgentCompanyProfileService.AgentCompanyProfileServiceClient(channel1);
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

        #region SaveAgent

        [HttpPost]
        [Route("SaveAgent")]
        [SwaggerOperation(Tags = new[] { "Agent" }, Summary = "SaveAgent")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entAgent))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveAgent(entAgent aentAgent)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentCompanyProfileServiceEndPoint"))
                {
                    var client1 = new AgentCompanyProfileService.AgentCompanyProfileServiceClient(channel1);
                    entAgent lentAgent = await client1.SaveAgentAsync(aentAgent, gRPCMetadata.metadata);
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
        [Route("OpenAgentWithChilds")]
        [SwaggerOperation(Tags = new[] { "Agent" }, Summary = "OpenAgentWithChilds")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entAgent))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenAgentWithChilds(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentCompanyProfileServiceEndPoint"))
                {
                    var client1 = new AgentCompanyProfileService.AgentCompanyProfileServiceClient(channel1);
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
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentCompanyProfileServiceEndPoint"))
                {
                    var client1 = new AgentCompanyProfileService.AgentCompanyProfileServiceClient(channel1);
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

        #region LoadAgentDocuemnt

        [HttpPost]
        [Route("LoadAgentDocuemnt")]
        [SwaggerOperation(Tags = new[] { "Agent" }, Summary = "LoadAgentDocuemnt")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entAgentDocuments))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadAgentDocuemnt(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentCompanyProfileServiceEndPoint"))
                {
                    var client1 = new AgentCompanyProfileService.AgentCompanyProfileServiceClient(channel1);
                    Empty empty = new Empty();
                    entAgentDocuments Response = await client1.LoadAgentDocumentAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(Response));

                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region SaveAgentDocuemnt

        [HttpPost]
        [Route("SaveAgentDocuemnt")]
        [SwaggerOperation(Tags = new[] { "Agent" }, Summary = "SaveAgentDocuemnt")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entAgentDocuments))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveAgentDocuemnt(entAgentDocuments aentAgentDocuments)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentCompanyProfileServiceEndPoint"))
                {
                    var client1 = new AgentCompanyProfileService.AgentCompanyProfileServiceClient(channel1);
                    Empty empty = new Empty();
                    entAgentDocuments Response = await client1.UploadSingleDocumentAsync(aentAgentDocuments, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(Response));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region UploadAgentLogo

        [HttpPost]
        [Route("UploadAgentLogo")]
        [SwaggerOperation(Tags = new[] { "Agent" }, Summary = "UploadAgentLogo")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entAgent))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> UploadAgentLogo(entAgent aentAgent)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentCompanyProfileServiceEndPoint"))
                {
                    var client1 = new AgentCompanyProfileService.AgentCompanyProfileServiceClient(channel1);
                    entAgent lentAgent = await client1.UploadAgentLogoAsync(aentAgent, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentAgent));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region SaveAgentAddress

        [HttpPost]
        [Route("SaveAgentAddress")]
        [SwaggerOperation(Tags = new[] { "Agent" }, Summary = "SaveAgentAddress")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entAgent))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveAgentAddress(entAgent aentAgent)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentCompanyProfileServiceEndPoint"))
                {
                    var client1 = new AgentCompanyProfileService.AgentCompanyProfileServiceClient(channel1);
                    entAgent lentAgent = await client1.SaveAgentAddressAsync(aentAgent, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentAgent));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #endregion

        #region VerifyOTPforAgentContactNO

        [HttpPost]
        [Route("VerifyOTPforAgentContactNO")]
        [SwaggerOperation(Tags = new[] { "Agent/Contact" }, Summary = "VerifyOTPforAgentContactNO")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entAgentContact))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> VerifyOTPforAgentContactNO(entLongStringData aentLongStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentProfileServiceEndPoint"))
                {
                    var client1 = new AgentProfileService.AgentProfileServiceClient(channel1);
                    Empty empty = new Empty();
                    entAgentContact lentAgentContact = await client1.VerifyOTPforAgentContactNOAsync(aentLongStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentAgentContact));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region SendOTPToAgentConatctNo
        [HttpPost]
        [Route("SendOTPToAgentConatctNo")]
        [SwaggerOperation(Tags = new[] { "Agent/Contact" }, Summary = "SendOTPToAgentConatctNo")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entLongData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SendOTPToAgentConatctNo(entAgentContact aentAgentContact)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentProfileServiceEndPoint"))
                {
                    var client1 = new AgentProfileService.AgentProfileServiceClient(channel1);
                    entLongData lentLongData = await client1.SendOTPToAgentConatctNoAsync(aentAgentContact, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentLongData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));

            }
        }

        #endregion

        #region ChangePasswordForAgentContact
        [HttpPost]
        [Route("ChangePasswordForAgentContact")]
        [SwaggerOperation(Tags = new[] { "Agent/Contact" }, Summary = "ChangePasswordForAgentContact")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ChangePasswordForAgentContact(entAgentContact aentAgentContact)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentProfileServiceEndPoint"))
                {
                    var client1 = new AgentProfileService.AgentProfileServiceClient(channel1);
                    entAgentContact lentAgentContact = await client1.ChangePasswordForAgentContactAsync(aentAgentContact, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentAgentContact));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion
		
		#region ResetPasswordForAgentContacts
        [HttpPost]
        [Route("ResetPasswordForAgentContact")]
        [SwaggerOperation(Tags = new[] { "Agent/Contact" }, Summary = "ResetPasswordForAgentContacts")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entAgentContact))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ResetPasswordForAgentContacts(entAgentContact aentAgentContact)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerAgentProfileServiceEndPoint"))
                {
                    var client1 = new AgentProfileService.AgentProfileServiceClient(channel1);

                    entAgentContact lentAgentContact = await client1.ResetPasswordForAgentContactAsync(aentAgentContact, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentAgentContact));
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
