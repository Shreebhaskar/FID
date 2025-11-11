
using Galaxy.APIUtility;
using Google.Protobuf.WellKnownTypes;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using ITGCommonServiceContract;
using ApplicationEntity;
using CommonEntity;
using AgentEntityService;


namespace ExternalPortalAPI
{
    [ApiController]
    [Route("ExternalPortal/AgentRegistration")]
    public class AgentRegistrationController : ControllerBase
    {
        private readonly IHttpContextAccessor _context;
        private readonly string Token;
        private gRPCMetadata gRPCMetadata;
        public const string ADMINSERVICE_ENDPOINT = "";
        public AgentRegistrationController(IHttpContextAccessor context)
        {
            Token = context.HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            this.gRPCMetadata = new gRPCMetadata(Token);
        }

        [HttpGet]
        [Route("GetInitialDataAgentRegistration")]
        [SwaggerOperation(Tags = new[] { "AgentRegistration" }, Summary = "GetInitialDataAgentRegistration")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDDLData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> GetInitialDataAgentRegistration()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("AgentRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new AgentRegistrastionLoginService.AgentRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entDDLData lentDDLData = await client1.GetInitialDataAgentRegistrationAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentDDLData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        [HttpGet]
        [Route("CreateNewAgentRegistrationApplication")]
        [SwaggerOperation(Tags = new[] { "AgentRegistration" }, Summary = "CreateNewAgentRegistrationApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entAgentRegistration))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewAgentRegistrationApplication()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("AgentRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new AgentRegistrastionLoginService.AgentRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entAgentRegistration lentAgentRegistration = await client1.CreateNewAgentRegistrationApplicationAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentAgentRegistration));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

       

        [HttpPost]
        [Route("SaveAgentRegistrationBasicInformation")]
        [SwaggerOperation(Tags = new[] { "AgentRegistration" }, Summary = "SaveAgentRegistrationBasicInformation")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entAgentRegistration))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveAgentRegistrationBasicInformation(entAgentRegistration aentAgentRegistration)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("AgentRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new AgentRegistrastionLoginService.AgentRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entAgentRegistration lentAgentRegistration = await client1.SaveAgentRegistrationBasicInformationAsync(aentAgentRegistration, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentAgentRegistration));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("SaveAgentRegistrationPrimaryContact")]
        [SwaggerOperation(Tags = new[] { "AgentRegistration" }, Summary = "SaveAgentRegistrationPrimaryContact")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entAgentRegistration))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveAgentRegistrationPrimaryContact(entAgentRegistrationContact aentAgentRegistrationContacts)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("AgentRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new AgentRegistrastionLoginService.AgentRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entAgentRegistration lentAgentRegistration = await client1.SaveAgentRegistrationPrimaryContactAsync(aentAgentRegistrationContacts, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentAgentRegistration));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("UploadSingleDocument")]
        [SwaggerOperation(Tags = new[] { "AgentRegistration" }, Summary = "UploadAgentRegSingleDocument")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entAgentRegistrationDocument))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> UploadSingleDocument(entAgentRegistrationDocument aentAgentRegistrationDocument)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("AgentRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new AgentRegistrastionLoginService.AgentRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entAgentRegistrationDocument lentAgentRegistration = await client1.UploadSingleDocumentAsync(aentAgentRegistrationDocument, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentAgentRegistration));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("UploadMultipleDocument")]
        [SwaggerOperation(Tags = new[] { "AgentRegistration" }, Summary = "UploadAgentRegMultipleDocument")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entAgentRegistration))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> UploadMultipleDocument(entListDocumentforMultipleUploadforAgent aentAgentRegistrationDocument)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("AgentRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new AgentRegistrastionLoginService.AgentRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entAgentRegistration lentAgentRegistration = await client1.UploadMultipleDocumentAsync(aentAgentRegistrationDocument, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentAgentRegistration));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("LoadAgentRegistrationApplicationforPreview")]
        [SwaggerOperation(Tags = new[] { "AgentRegistration" }, Summary = "LoadAgentRegistrationApplicationforPreview")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entAgentRegistration))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadAgentRegistrationApplicationforPreview(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("AgentRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new AgentRegistrastionLoginService.AgentRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entAgentRegistration lentAgentRegistration = await client1.LoadAgentRegistrationApplicationforPreviewAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentAgentRegistration));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        [HttpPost]
        [Route("PreviewAgentRegistrationDocument")]
        [SwaggerOperation(Tags = new[] { "AgentRegistration" }, Summary = "PreviewAgentRegistrationDocument")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> PreviewAgentRegistrationDocument(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("AgentRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new AgentRegistrastionLoginService.AgentRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entByteData Response = await client1.OpenDocumentAsync(lentBindDocument, gRPCMetadata.metadata);
                    entByteData Response = await client1.PreviewAgentRegistrationDocumentAsync(aentLongData, gRPCMetadata.metadata);
                    if (Response.ByteData != null)
                    {
                        MemoryStream ms = new MemoryStream(Response.ByteData.ToByteArray());
                        return await Task.FromResult(new FileStreamResult(ms, "application/pdf"));
                    }
                    return null;
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("PrintAgentRegistrationApplication")]
        [SwaggerOperation(Tags = new[] { "AgentRegistration" }, Summary = "PrintAgentRegistrationApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> PrintAgentRegistrationApplication(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("AgentRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new AgentRegistrastionLoginService.AgentRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entByteData Response = await client1.OpenDocumentAsync(lentBindDocument, gRPCMetadata.metadata);
                    entByteData Response = await client1.PrintAgentRegistrationApplicationAsync(aentLongData, gRPCMetadata.metadata);
                    if (Response.ByteData != null)
                    {
                        MemoryStream ms = new MemoryStream(Response.ByteData.ToByteArray());
                        return await Task.FromResult(new FileStreamResult(ms, "application/pdf"));
                    }
                    return null;
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("DownloadPreviewAgentRegistrationApplication")]
        [SwaggerOperation(Tags = new[] { "AgentRegistration" }, Summary = "DownloadPreviewAgentRegistrationApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDownloadDocumentResult))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> DownloadPreviewAgentRegistrationApplication(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("AgentRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new AgentRegistrastionLoginService.AgentRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entDownloadDocumentResult lDownloadDocumentResult = await client1.DownloadPreviewAgentRegistrationApplicationAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lDownloadDocumentResult));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("SubmitAgentRegistrationApplication")]
        [SwaggerOperation(Tags = new[] { "AgentRegistration" }, Summary = "SubmitAgentRegistrationApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entAgentRegistration))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SubmitAgentRegistrationApplication(entAgentRegistration aentAgentRegistration)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("AgentRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new AgentRegistrastionLoginService.AgentRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entAgentRegistration lentStringData3 = await client1.SubmitAgentRegistrationApplicationAsync(aentAgentRegistration, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStringData3));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("ValidateAgentRegistrationpasswordLinkExpiredorNot")]
        [SwaggerOperation(Tags = new[] { "AgentOTPPassword" }, Summary = "ValidateAgentRegistrationpasswordLinkExpiredorNot")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ValidateAgentRegistrationpasswordLinkExpiredorNot(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("AgentRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new AgentRegistrastionLoginService.AgentRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entStringData lentStringData = await client1.ValidateAgentRegistrationpasswordLinkExpiredorNotAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStringData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }
        [HttpPost]
        [Route("ValidateAgentRegistrationOTP")]
        [SwaggerOperation(Tags = new[] { "AgentOTPPassword" }, Summary = "ValidateAgentRegistrationOTP")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entAgentContact))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ValidateAgentRegistrationOTP(entLongStringData aentLongStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("AgentRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new AgentRegistrastionLoginService.AgentRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entAgentContact lentAgentContact = await client1.ValidateAgentRegistrationOTPAsync(aentLongStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentAgentContact));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }
        [HttpPost]
        [Route("VerifyOTPForAgentLogin")]
        [SwaggerOperation(Tags = new[] { "AgentOTPPassword" }, Summary = "VerifyOTPForAgentLogin")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData3))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> VerifyOTPForAgentLogin(entStringData3 aentStringData3)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("AgentRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new AgentRegistrastionLoginService.AgentRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entAgentContact lentAgentContact = await client1.VerifyOTPForAgentLoginAsync(aentStringData3, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentAgentContact));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        [HttpPost]
        [Route("AgentPasswordCreation")]
        [SwaggerOperation(Tags = new[] { "AgentOTPPassword" }, Summary = "AgentPasswordCreation")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entAgentContact))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> AgentPasswordCreation(entAgentContact aentAgentContact)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("AgentRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new AgentRegistrastionLoginService.AgentRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entAgentContact lentAgentContact = await client1.AgentPasswordCreationAsync(aentAgentContact, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentAgentContact));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        /////// Login
        ///

        [HttpPost]
        [Route("ValidateAgentNoforLogin")]
        [SwaggerOperation(Tags = new[] { "AgentLogin" }, Summary = "ValidateAgentNoforLogin")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ValidateAgentNoforLogin(entStringData aentStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("AgentRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new AgentRegistrastionLoginService.AgentRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entStringData lentStringData = await client1.ValidateAgentNoforLoginAsync(aentStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStringData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("ValidateAgentNoandUserNameforLogin")]
        [SwaggerOperation(Tags = new[] { "AgentLogin" }, Summary = "ValidateAgentNoandUserNameforLogin")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ValidateAgentNoandUserNameforLogin(entStringData3 aentStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("AgentRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new AgentRegistrastionLoginService.AgentRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entStringData lentStringData = await client1.ValidateAgentNoandMailforLoginAsync(aentStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStringData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("ValidateAgentNoandUserNamePasswordforLogin")]
        [SwaggerOperation(Tags = new[] { "AgentLogin" }, Summary = "ValidateAgentNoandUserNamePasswordforLogin")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entAgentContact))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ValidateAgentNoandUserNamePasswordforLogin(entPortalLogin aentStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("AgentRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new AgentRegistrastionLoginService.AgentRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entAgentContact LentAgentContact = await client1.ValidateAgentNoandMailPasswordforLoginAsync(aentStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(LentAgentContact));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("ValidateAgentCaptchaandLogin")]
        [SwaggerOperation(Tags = new[] { "AgentLogin" }, Summary = "ValidateAgentCaptchaandLogin")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ValidateAgentCaptchaandLogin(entStringData3 aentStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("AgentRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new AgentRegistrastionLoginService.AgentRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entStringData lentStringData3 = await client1.ValidateAgentCaptchaandLoginAsync(aentStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStringData3));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("LoadEmployersListforAgent")]
        [SwaggerOperation(Tags = new[] { "AgentLogin" }, Summary = "LoadEmployersListforAgent")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmployerList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadEmployersListforAgent(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("AgentRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new AgentRegistrastionLoginService.AgentRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entEmployerList lentEmployer = await client1.LoadEmployersListforAgentAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmployer));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("CheckAgentRegistrationStatusCheck")]
        [SwaggerOperation(Tags = new[] { "AgentRegistration" }, Summary = "CheckAgentRegistrationStatusCheck")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData3))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CheckAgentRegistrationStatusCheck(entStringData aentStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("AgentRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new AgentRegistrastionLoginService.AgentRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entStringData3 lentStringData3 = await client1.CheckAgentRegistrationStatusCheckAsync(aentStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStringData3));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }



        [HttpPost]
        [Route("AuthenticateAgent")]
        [SwaggerOperation(Tags = new[] { "AgentLogin" }, Summary = "AuthenticateAgent")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entAgentContact))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> AuthenticateAgent(entStringData aentStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("AgentRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new AgentRegistrastionLoginService.AgentRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entAgentContact lentAgentContact = await client1.AuthenticateAgentAsync(aentStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentAgentContact));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        [HttpPost]
        [Route("ValidateAgent2FAOTP")]
        [SwaggerOperation(Tags = new[] { "AgentLogin" }, Summary = "ValidateAgent2FAOTP")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entAgent))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ValidateAgent2FAOTP(entLongStringData aentStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("AgentRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new AgentRegistrastionLoginService.AgentRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entAgent lentAgent = await client1.ValidateAgent2FAOTPAsync(aentStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentAgent));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #region Login Agent

        #endregion

        [HttpPost]
        [Route("CheckIfAgentEmailAlreadyExists")]
        [SwaggerOperation(Tags = new[] { "AgentRegistration" }, Summary = "CheckIfAgentEmailAlreadyExists")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CheckIfAgentEmailAlreadyExists(entStringData aentStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("AgentRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new AgentRegistrastionLoginService.AgentRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entStringData lentStringData = await client1.CheckIfAgentEmailAlreadyExistsAsync(aentStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStringData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("CheckIfAgentMobileAlreadyExists")]
        [SwaggerOperation(Tags = new[] { "AgentRegistration" }, Summary = "CheckIfAgentMobileAlreadyExists")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CheckIfAgentMobileAlreadyExists(entStringData aentStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("AgentRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new AgentRegistrastionLoginService.AgentRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entStringData lentStringData = await client1.CheckIfAgentMobileAlreadyExistsAsync(aentStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStringData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpGet]
        [Route("LoadAllDocumentsForAgentRegistration")]
        [SwaggerOperation(Tags = new[] { "AgentRegistration" }, Summary = "LoadAllDocumentsForAgentRegistration")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDDL))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadAllDocumentsForAgentRegistration()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("AgentRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new AgentRegistrastionLoginService.AgentRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    // entListDocumentforMultipleUpload lentListDocumentforMultipleUpload = new entListDocumentforMultipleUpload();
                    entDDL lentDDL = await client1.LoadAllDocumentsForAgentRegistrationAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentDDL));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("CheckIfAgentPrimaryContactEmailAlreadyExists")]
        [SwaggerOperation(Tags = new[] { "AgentRegistration" }, Summary = "CheckIfAgentPrimaryContactEmailAlreadyExists")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CheckIfAgentPrimaryContactEmailAlreadyExists(entStringData aentStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("AgentRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new AgentRegistrastionLoginService.AgentRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entStringData lentStringData = await client1.CheckIfAgentPrimaryContactEmailAlreadyExistsAsync(aentStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStringData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("CheckIfAgentPrimaryContactMobileAlreadyExists")]
        [SwaggerOperation(Tags = new[] { "AgentRegistration" }, Summary = "CheckIfAgentPrimaryContactMobileAlreadyExists")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CheckIfAgentPrimaryContactMobileAlreadyExists(entStringData aentStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("AgentRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new AgentRegistrastionLoginService.AgentRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entStringData lentStringData = await client1.CheckIfAgentPrimaryContactMobileAlreadyExistsAsync(aentStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStringData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("ApplyForAgentRegistrationVerification")]
        [SwaggerOperation(Tags = new[] { "AgentRegistration" }, Summary = "ApplyForAgentRegistrationVerification")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmployerRegistration))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ApplyForAgentRegistrationVerification(entAgentRegistration aentAgentRegistration)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("AgentRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new AgentRegistrastionLoginService.AgentRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entAgentRegistration lentAgentRegistration = await client1.ApplyForAgentRegistrationVerificationAsync(aentAgentRegistration, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentAgentRegistration));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("PrintAppliedAgentRegistrationApplication")]
        [SwaggerOperation(Tags = new[] { "AgentRegistration" }, Summary = "PrintAppliedAgentRegistrationApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> PrintAppliedAgentRegistrationApplication(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("AgentRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new AgentRegistrastionLoginService.AgentRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entByteData Response = await client1.OpenDocumentAsync(lentBindDocument, gRPCMetadata.metadata);
                    entByteData Response = await client1.PrintAppliedAgentRegistrationApplicationAsync(aentLongData, gRPCMetadata.metadata);
                    if (Response.ByteData != null)
                    {
                        MemoryStream ms = new MemoryStream(Response.ByteData.ToByteArray());
                        return await Task.FromResult(new FileStreamResult(ms, "application/pdf"));
                    }
                    return null;
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("AuthenticateAgentwithCaptcha")]
        [SwaggerOperation(Tags = new[] { "AgentLogin" }, Summary = "AuthenticateAgentwithCaptcha")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entAgentContact))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> AuthenticateAgentwithCaptcha(entPortalLogin aentPortalLogin)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("AgentRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new AgentRegistrastionLoginService.AgentRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entAgentContact lentStringData3 = await client1.AuthenticateAgentwithCaptchaAsync(aentPortalLogin, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStringData3));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("ValidateOTPforAgentForgetPassword")]
        [SwaggerOperation(Tags = new[] { "AgentOTPPassword" }, Summary = "ValidateOTPforAgentForgetPassword")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entAgentContact))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ValidateOTPforAgentForgetPassword(entLongStringData aentEmployerContacts)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("AgentRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new AgentRegistrastionLoginService.AgentRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entAgentContact lentAgentContact = await client1.ValidateOTPforAgentForgetPasswordAsync(aentEmployerContacts, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentAgentContact));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("SentOTPforAgentForgetPassword")]
        [SwaggerOperation(Tags = new[] { "AgentOTPPassword" }, Summary = "SentOTPforAgentForgetPassword")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entLongData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SentOTPforAgentForgetPassword(entStringData3 aentStringData3)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("AgentRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new AgentRegistrastionLoginService.AgentRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entLongData lentLongData = await client1.SentOTPforAgentForgetPasswordAsync(aentStringData3, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentLongData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("AgentForgetPasswordCreation")]
        [SwaggerOperation(Tags = new[] { "AgentOTPPassword" }, Summary = "AgentForgetPasswordCreation")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entAgentContact))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> AgentForgetPasswordCreation(entAgentContact aentAgentContact)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("AgentRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new AgentRegistrastionLoginService.AgentRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entAgentContact lentAgentContact = await client1.AgentPasswordCreationAsync(aentAgentContact, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentAgentContact));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("ResentOTPforAgentLogin")]
        [SwaggerOperation(Tags = new[] { "AgentOTPPassword" }, Summary = "ResentOTPforAgentLogin")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entLongData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ResentOTPforAgentLogin(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("AgentRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new AgentRegistrastionLoginService.AgentRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entLongData lentLongData = await client1.ResentOTPforAgentLoginAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentLongData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }
        [HttpPost]
        [Route("ResentOTPforAgentContactLogin")]
        [SwaggerOperation(Tags = new[] { "AgentOTPPassword" }, Summary = "ResentOTPforAgentContactLogin")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData3))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ResentOTPforAgentContactLogin(entStringData3 aentStringData3)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("AgentRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new AgentRegistrastionLoginService.AgentRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entLongData lentLongData = await client1.ResentOTPforAgentContactLoginAsync(aentStringData3, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentLongData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("Resent2FACodeforAgentLogin")]
        [SwaggerOperation(Tags = new[] { "AgentLogin" }, Summary = "Resent2FACodeforAgentLogin")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entLongData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> Resent2FACodeforAgentLogin(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("AgentRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new AgentRegistrastionLoginService.AgentRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entLongData lentLongData = await client1.Resent2FACodeforAgentLoginAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentLongData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("CheckIfAgentTinNumberAlreadyExists")]
        [SwaggerOperation(Tags = new[] { "AgentRegistration" }, Summary = "CheckIfAgentTinNumberAlreadyExists")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CheckIfAgentTinNumberAlreadyExists(entStringData aentStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("AgentRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new AgentRegistrastionLoginService.AgentRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entStringData lentStringData = await client1.CheckIfAgentTinNumberAlreadyExistsAsync(aentStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStringData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("CheckIfAgentBRNNumberAlreadyExists")]
        [SwaggerOperation(Tags = new[] { "AgentRegistration" }, Summary = "CheckIfAgentBRNNumberAlreadyExists")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CheckIfAgentBRNNumberAlreadyExists(entStringData aentStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("AgentRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new AgentRegistrastionLoginService.AgentRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entStringData lentStringData = await client1.CheckIfAgentBRNNumberAlreadyExistsAsync(aentStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStringData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        #region ResendLinkForEmployerRegistrationPassword


        [HttpPost]
        [Route("Notes/ResendLinkForAgentRegistrationPassword")]
        [SwaggerOperation(Tags = new[] { "AgentLogin" }, Summary = "ResendLinkForAgentRegistrationPassword")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entAgentContact))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ResendLinkForAgentRegistrationPassword(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("AgentRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new AgentRegistrastionLoginService.AgentRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entAgentContact lentLongData = await client1.ResendLinkForAgentRegistrationPasswordAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentLongData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }
        #endregion
        #region SendMailForAgentForgotReferenceNUmber

        [HttpPost]
        [Route("SendMailForAgentForgotReferenceNUmber")]
        [SwaggerOperation(Tags = new[] { "EmployerOTPPassword" }, Summary = "SendMailForAgentForgotReferenceNUmber")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SendMailForAgentForgotReferenceNUmber(entStringData3 aentStringData3)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("AgentRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new AgentRegistrastionLoginService.AgentRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    entStringData lentStringData = await client1.SendMailForAgentForgotReferenceNUmberAsync(aentStringData3, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStringData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }
        #endregion

        #region LoadEmployerBasedonAgentID

        [HttpPost]
        [Route("LoadEmployerBasedonAgentID")]
        [SwaggerOperation(Tags = new[] { "Agent/Contact" }, Summary = "LoadEmployerBasedonAgentID")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmployerList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadEmployerBasedonAgentID(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("AgentRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new AgentRegistrastionLoginService.AgentRegistrastionLoginServiceClient(channel1);
                    entEmployerList lentEmployerList = await client1.LoadEmployerBasedonAgentIDAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmployerList));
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
