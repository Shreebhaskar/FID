
using Galaxy.APIUtility;
using Google.Protobuf.WellKnownTypes;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using ITGCommonServiceContract;
using CommonEntity;
using ApplicationEntity;
using ExternalEntity;
using EmbassyEntityService;


namespace ExternalPortalAPI
{
    [ApiController]
    [Route("ExternalPortal/EmbassyRegistration")]
    public class EmbassyRegistrationController : ControllerBase
    {
        private readonly IHttpContextAccessor _context;
        private readonly string Token;
        private gRPCMetadata gRPCMetadata;
        public const string ADMINSERVICE_ENDPOINT = "";
        public EmbassyRegistrationController(IHttpContextAccessor context)
        {
            Token = context.HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            this.gRPCMetadata = new gRPCMetadata(Token);
        }

        [HttpGet]
        [Route("GetInitialDataEmbassyRegistration")]
        [SwaggerOperation(Tags = new[] { "EmbassyRegistration" }, Summary = "GetInitialDataEmbassyRegistration")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDDLData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> GetInitialDataEmbassyRegistration()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmbassyRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new EmbassyRegistrastionLoginService.EmbassyRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entDDLData lentDDLData = await client1.GetInitialDataEmbassyRegistrationAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentDDLData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        [HttpGet]
        [Route("CreateNewEmbassyRegistrationApplication")]
        [SwaggerOperation(Tags = new[] { "EmbassyRegistration" }, Summary = "CreateNewEmbassyRegistrationApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmbassyRegistration))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewEmbassyRegistrationApplication()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmbassyRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new EmbassyRegistrastionLoginService.EmbassyRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entEmbassyRegistration lentEmbassyRegistration = await client1.CreateNewEmbassyRegistrationApplicationAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmbassyRegistration));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

       

        [HttpPost]
        [Route("SaveEmbassyRegistrationBasicInformation")]
        [SwaggerOperation(Tags = new[] { "EmbassyRegistration" }, Summary = "SaveEmbassyRegistrationBasicInformation")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmbassyRegistration))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveEmbassyRegistrationBasicInformation(entEmbassyRegistration aentEmbassyRegistration)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmbassyRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new EmbassyRegistrastionLoginService.EmbassyRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entEmbassyRegistration lentEmbassyRegistration = await client1.SaveEmbassyRegistrationBasicInformationAsync(aentEmbassyRegistration, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmbassyRegistration));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("SaveEmbassyRegistrationPrimaryContact")]
        [SwaggerOperation(Tags = new[] { "EmbassyRegistration" }, Summary = "SaveEmbassyRegistrationPrimaryContact")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmbassyRegistration))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveEmbassyRegistrationPrimaryContact(entEmbassyRegistrationContacts aentEmbassyRegistrationContacts)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmbassyRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new EmbassyRegistrastionLoginService.EmbassyRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entEmbassyRegistration lentEmbassyRegistration =  await client1.SaveEmbassyRegistrationPrimaryContactAsync(aentEmbassyRegistrationContacts, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmbassyRegistration));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("UploadSingleDocument")]
        [SwaggerOperation(Tags = new[] { "EmbassyRegistration" }, Summary = "UploadEmbassyRegSingleDocument")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmbassyRegistrationDocument))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> UploadSingleDocument(entEmbassyRegistrationDocument aentEmbassyRegistrationDocument)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmbassyRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new EmbassyRegistrastionLoginService.EmbassyRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entEmbassyRegistrationDocument lentEmbassyRegistration = await client1.UploadSingleDocumentAsync(aentEmbassyRegistrationDocument, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmbassyRegistration));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("UploadMultipleDocument")]
        [SwaggerOperation(Tags = new[] { "EmbassyRegistration" }, Summary = "UploadEmbassyRegMultipleDocument")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmbassyRegistration))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> UploadMultipleDocument(entEmbassyListDocumentforMultipleUpload aentEmbassyRegistrationDocument)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmbassyRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new EmbassyRegistrastionLoginService.EmbassyRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entEmbassyRegistration lentEmbassyRegistration = await client1.UploadMultipleDocumentAsync(aentEmbassyRegistrationDocument, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmbassyRegistration));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("LoadEmbassyRegistrationApplicationforPreview")]
        [SwaggerOperation(Tags = new[] { "EmbassyRegistration" }, Summary = "LoadEmbassyRegistrationApplicationforPreview")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmbassyRegistration))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadEmbassyRegistrationApplicationforPreview(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmbassyRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new EmbassyRegistrastionLoginService.EmbassyRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entEmbassyRegistration lentEmbassyRegistration = await client1.LoadEmbassyRegistrationApplicationforPreviewAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmbassyRegistration));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        [HttpPost]
        [Route("PreviewEmbassyRegistrationDocument")]
        [SwaggerOperation(Tags = new[] { "EmbassyRegistration" }, Summary = "PreviewEmbassyRegistrationDocument")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> PreviewEmbassyRegistrationDocument(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmbassyRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new EmbassyRegistrastionLoginService.EmbassyRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entByteData Response = await client1.OpenDocumentAsync(lentBindDocument, gRPCMetadata.metadata);
                    entByteData Response = await client1.PreviewEmbassyRegistrationDocumentAsync(aentLongData, gRPCMetadata.metadata);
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
        [Route("PrintEmbassyRegistrationApplication")]
        [SwaggerOperation(Tags = new[] { "EmbassyRegistration" }, Summary = "PrintEmbassyRegistrationApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> PrintEmbassyRegistrationApplication(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmbassyRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new EmbassyRegistrastionLoginService.EmbassyRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entByteData Response = await client1.OpenDocumentAsync(lentBindDocument, gRPCMetadata.metadata);
                    entByteData Response = await client1.PrintEmbassyRegistrationApplicationAsync(aentLongData, gRPCMetadata.metadata);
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
        [Route("DownloadPreviewEmbassyRegistrationApplication")]
        [SwaggerOperation(Tags = new[] { "EmbassyRegistration" }, Summary = "DownloadPreviewEmbassyRegistrationApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDownloadDocumentResult))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> DownloadPreviewEmbassyRegistrationApplication(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmbassyRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new EmbassyRegistrastionLoginService.EmbassyRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entDownloadDocumentResult lDownloadDocumentResult = await client1.DownloadPreviewEmbassyRegistrationApplicationAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lDownloadDocumentResult));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("SubmitEmbassyRegistrationApplication")]
        [SwaggerOperation(Tags = new[] { "EmbassyRegistration" }, Summary = "SubmitEmbassyRegistrationApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmbassyRegistration))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SubmitEmbassyRegistrationApplication(entEmbassyRegistration aentEmbassyRegistration)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmbassyRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new EmbassyRegistrastionLoginService.EmbassyRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entEmbassyRegistration lentStringData3 = await client1.SubmitEmbassyRegistrationApplicationAsync(aentEmbassyRegistration, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStringData3));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("ValidateEmbassyRegistrationpasswordLinkExpiredorNot")]
        [SwaggerOperation(Tags = new[] { "EmbassyOTPPassword" }, Summary = "ValidateEmbassyRegistrationpasswordLinkExpiredorNot")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ValidateEmbassyRegistrationpasswordLinkExpiredorNot(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmbassyRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new EmbassyRegistrastionLoginService.EmbassyRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entStringData lentStringData = await client1.ValidateEmbassyRegistrationpasswordLinkExpiredorNotAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStringData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }
        [HttpPost]
        [Route("ValidateEmbassyRegistrationOTP")]
        [SwaggerOperation(Tags = new[] { "EmbassyOTPPassword" }, Summary = "ValidateEmbassyRegistrationOTP")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmbassyContacts))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ValidateEmbassyRegistrationOTP(entLongStringData aentLongStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmbassyRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new EmbassyRegistrastionLoginService.EmbassyRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entEmbassyContacts lentEmbassyContacts = await client1.ValidateEmbassyRegistrationOTPAsync(aentLongStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmbassyContacts));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }
        [HttpPost]
        [Route("VerifyOTPForEmbassyLogin")]
        [SwaggerOperation(Tags = new[] { "EmbassyOTPPassword" }, Summary = "VerifyOTPForEmbassyLogin")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData3))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> VerifyOTPForEmbassyLogin(entStringData3 aentStringData3)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmbassyRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new EmbassyRegistrastionLoginService.EmbassyRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entEmbassyContacts lentEmbassyContacts = await client1.VerifyOTPForEmbassyLoginAsync(aentStringData3, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmbassyContacts));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("EmbassyPasswordCreation")]
        [SwaggerOperation(Tags = new[] { "EmbassyOTPPassword" }, Summary = "EmbassyPasswordCreation")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> EmbassyPasswordCreation(entEmbassyContacts aentEmbassyContacts)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmbassyRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new EmbassyRegistrastionLoginService.EmbassyRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entEmbassyContacts lentEmbassyContacts = await client1.EmbassyPasswordCreationAsync(aentEmbassyContacts, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmbassyContacts));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        #region Login Page

        [HttpPost]
        [Route("ValidateEmbassyNoforLogin")]
        [SwaggerOperation(Tags = new[] { "EmbassyLogin" }, Summary = "ValidateEmbassyNoforLogin")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ValidateEmbassyNoforLogin(entStringData aentStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmbassyRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new EmbassyRegistrastionLoginService.EmbassyRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entStringData lentStringData = await client1.ValidateEmbassyNoforLoginAsync(aentStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStringData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("ValidateEmbassyNoandMailforLogin")]
        [SwaggerOperation(Tags = new[] { "EmbassyLogin" }, Summary = "ValidateEmbassyNoandMailforLogin")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ValidateEmbassyNoandMailforLogin(entStringData3 aentStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmbassyRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new EmbassyRegistrastionLoginService.EmbassyRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entStringData lentStringData = await client1.ValidateEmbassyNoandMailforLoginAsync(aentStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStringData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("ValidateEmbassyNoandMailPasswordforLogin")]
        [SwaggerOperation(Tags = new[] { "EmbassyLogin" }, Summary = "ValidateEmbassyNoandMailPasswordforLogin")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ValidateEmbassyNoandMailPasswordforLogin(entPortalLogin aentPortalLogin)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmbassyRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new EmbassyRegistrastionLoginService.EmbassyRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entStringData lentStringData = await client1.ValidateEmbassyNoandMailPasswordforLoginAsync(aentPortalLogin, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStringData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("ValidateEmbassyCaptchaandLogin")]
        [SwaggerOperation(Tags = new[] { "EmbassyLogin" }, Summary = "ValidateEmbassyCaptchaandLogin")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ValidateEmbassyCaptchaandLogin(entStringData3 aentStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmbassyRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new EmbassyRegistrastionLoginService.EmbassyRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entStringData lentStringData3 = await client1.ValidateEmbassyCaptchaandLoginAsync(aentStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStringData3));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("ValidateEmbassy2FAOTP")]
        [SwaggerOperation(Tags = new[] { "EmbassyLogin" }, Summary = "ValidateEmbassy2FAOTP")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmbassy))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ValidateEmbassy2FAOTP(entLongStringData aentStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmbassyRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new EmbassyRegistrastionLoginService.EmbassyRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entEmbassy lentEmbassy = await client1.ValidateEmbassy2FAOTPAsync(aentStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmbassy));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }



        [HttpPost]
        [Route("CheckEmbassyRegistrationStatusCheck")]
        [SwaggerOperation(Tags = new[] { "EmbassyRegistration" }, Summary = "CheckEmbassyRegistrationStatusCheck")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData3))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CheckEmbassyRegistrationStatusCheck(entStringData aentStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmbassyRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new EmbassyRegistrastionLoginService.EmbassyRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entStringData3 lentStringData3 = await client1.CheckEmbassyRegistrationStatusCheckAsync(aentStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStringData3));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("AuthenticateEmbassy")]
        [SwaggerOperation(Tags = new[] { "EmbassyLogin" }, Summary = "AuthenticateEmbassy")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmbassyContacts))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> AuthenticateEmbassy(entStringData aentStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmbassyRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new EmbassyRegistrastionLoginService.EmbassyRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entEmbassyContacts lentEmbassyContacts = await client1.AuthenticateEmbassyAsync(aentStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmbassyContacts));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion



        [HttpPost]
        [Route("CheckIfEmbassyEmailAlreadyExists")]
        [SwaggerOperation(Tags = new[] { "EmbassyRegistration" }, Summary = "CheckIfEmbassyEmailAlreadyExists")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CheckIfEmbassyEmailAlreadyExists(entStringData aentStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmbassyRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new EmbassyRegistrastionLoginService.EmbassyRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entStringData lentStringData = await client1.CheckIfEmbassyEmailAlreadyExistsAsync(aentStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStringData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("CheckIfEmbassyMobileAlreadyExists")]
        [SwaggerOperation(Tags = new[] { "EmbassyRegistration" }, Summary = "CheckIfEmbassyMobileAlreadyExists")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CheckIfEmbassyMobileAlreadyExists(entStringData aentStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmbassyRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new EmbassyRegistrastionLoginService.EmbassyRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entStringData lentStringData = await client1.CheckIfEmbassyMobileAlreadyExistsAsync(aentStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStringData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpGet]
        [Route("LoadEmbassyRegistrationDocument")]
        [SwaggerOperation(Tags = new[] { "EmbassyRegistration" }, Summary = "LoadEmbassyRegistrationDocument")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDDL))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadEmbassyRegistrationDocument()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmbassyRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new EmbassyRegistrastionLoginService.EmbassyRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    // entListDocumentforMultipleUpload lentListDocumentforMultipleUpload = new entListDocumentforMultipleUpload();
                    entDDL lentDDL = await client1.LoadAllDocumentsForEmbassyRegistrationAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentDDL));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("CheckIfEmbassyPrimaryContactEmailAlreadyExists")]
        [SwaggerOperation(Tags = new[] { "EmbassyRegistration" }, Summary = "CheckIfEmbassyPrimaryContactEmailAlreadyExists")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CheckIfEmbassyPrimaryContactEmailAlreadyExists(entStringData aentStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmbassyRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new EmbassyRegistrastionLoginService.EmbassyRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entStringData lentStringData = await client1.CheckIfEmbassyPrimaryContactEmailAlreadyExistsAsync(aentStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStringData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("CheckIfEmbassyPrimaryContactMobileAlreadyExists")]
        [SwaggerOperation(Tags = new[] { "EmbassyRegistration" }, Summary = "CheckIfEmbassyPrimaryContactMobileAlreadyExists")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CheckIfEmbassyPrimaryContactMobileAlreadyExists(entStringData aentStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmbassyRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new EmbassyRegistrastionLoginService.EmbassyRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entStringData lentStringData = await client1.CheckIfEmbassyPrimaryContactMobileAlreadyExistsAsync(aentStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStringData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("ApplyForEmbassyRegistrationVerification")]
        [SwaggerOperation(Tags = new[] { "EmbassyRegistration" }, Summary = "ApplyForEmbassyRegistrationVerification")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmbassyRegistration))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ApplyForEmbassyRegistrationVerification(entEmbassyRegistration aentEmbassyRegistration)
        {
            try
             {
                using (var channel1 = gRPCChannel.GetChannel("EmbassyRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new EmbassyRegistrastionLoginService.EmbassyRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entEmbassyRegistration lentStringData3 = await client1.ApplyForEmbassyRegistrationVerificationAsync(aentEmbassyRegistration, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStringData3));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("PrintAppliedEmbassyRegistrationApplication")]
        [SwaggerOperation(Tags = new[] { "EmbassyRegistration" }, Summary = "PrintAppliedEmbassyRegistrationApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> PrintAppliedEmbassyRegistrationApplication(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmbassyRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new EmbassyRegistrastionLoginService.EmbassyRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entByteData Response = await client1.OpenDocumentAsync(lentBindDocument, gRPCMetadata.metadata);
                    entByteData Response = await client1.PrintAppliedEmbassyRegistrationApplicationAsync(aentLongData, gRPCMetadata.metadata);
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
        [Route("AuthenticateEmbassywithCaptcha")]
        [SwaggerOperation(Tags = new[] { "EmbassyLogin" }, Summary = "AuthenticateEmbassywithCaptcha")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmbassyContacts))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> AuthenticateEmbassywithCaptcha(entPortalLogin aentPortalLogin)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmbassyRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new EmbassyRegistrastionLoginService.EmbassyRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entEmbassyContacts lentStringData3 = await client1.AuthenticateEmbassywithCaptchaAsync(aentPortalLogin, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStringData3));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("SentOTPforEmbassyForgetPassword")]
        [SwaggerOperation(Tags = new[] { "EmbassyOTPPassword" }, Summary = "SentOTPforEmbassyForgetPassword")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entLongData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SentOTPforEmbassyForgetPassword(entStringData3 aentStringData3)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmbassyRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new EmbassyRegistrastionLoginService.EmbassyRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entLongData lentLongData = await client1.SentOTPforEmbassyForgetPasswordAsync(aentStringData3, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentLongData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }
        [HttpPost]
        [Route("ValidateOTPforEmbassyForgetPassword")]
        [SwaggerOperation(Tags = new[] { "EmbassyOTPPassword" }, Summary = "ValidateOTPforEmbassyForgetPassword")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmbassyContacts))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ValidateOTPforEmbassyForgetPassword(entLongStringData aentEmbassyContacts)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmbassyRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new EmbassyRegistrastionLoginService.EmbassyRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entEmbassyContacts lentEmbassyContacts = await client1.ValidateOTPforEmbassyForgetPasswordAsync(aentEmbassyContacts, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmbassyContacts));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("EmbassyForgetPasswordCreation")]
        [SwaggerOperation(Tags = new[] { "EmbassyOTPPassword" }, Summary = "EmbassyForgetPasswordCreation")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmbassyContacts))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> EmbassyForgetPasswordCreation(entEmbassyContacts aentEmbassyContacts)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmbassyRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new EmbassyRegistrastionLoginService.EmbassyRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entEmbassyContacts lentEmbassyContacts = await client1.EmbassyPasswordCreationAsync(aentEmbassyContacts, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmbassyContacts));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("ResentOTPforEmbassyLogin")]
        [SwaggerOperation(Tags = new[] { "EmbassyOTPPassword" }, Summary = "ResentOTPforEmbassyLogin")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entLongData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ResentOTPforEmbassyLogin(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmbassyRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new EmbassyRegistrastionLoginService.EmbassyRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entLongData lentLongData = await client1.ResentOTPforEmbassyLoginAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentLongData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("ResentOTPforEmbassyContactLogin")]
        [SwaggerOperation(Tags = new[] { "EmbassyOTPPassword" }, Summary = "ResentOTPforEmbassyContactLogin")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData3))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ResentOTPforEmbassyContactLogin(entStringData3 aentStringData3)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmbassyRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new EmbassyRegistrastionLoginService.EmbassyRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entLongData lentLongData = await client1.ResentOTPforEmbassyContactLoginAsync(aentStringData3, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentLongData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("Resent2FACodeforEmbassyLogin")]
        [SwaggerOperation(Tags = new[] { "EmbassyLogin" }, Summary = "Resent2FACodeforEmbassyLogin")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entLongData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> Resent2FACodeforEmbassyLogin(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmbassyRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new EmbassyRegistrastionLoginService.EmbassyRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entLongData lentLongData = await client1.Resent2FACodeforEmbassyLoginAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentLongData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #region CheckIfEmbassyTinNumberAlreadyExists
        [HttpPost]
        [Route("CheckIfEmbassyTinNumberAlreadyExists")]
        [SwaggerOperation(Tags = new[] { "EmbassyLogin" }, Summary = "CheckIfEmbassyTinNumberAlreadyExists")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CheckIfEmbassyTinNumberAlreadyExists(entStringData aentStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmbassyRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new EmbassyRegistrastionLoginService.EmbassyRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entStringData lentStringData = await client1.CheckIfEmbassyTinNumberAlreadyExistsAsync(aentStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStringData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));

            }
        }

        #endregion

        #region CheckIfEmbassyBRNNumberAlreadyExists
        [HttpPost]
        [Route("CheckIfEmbassyBRNNumberAlreadyExists")]
        [SwaggerOperation(Tags = new[] { "EmbassyLogin" }, Summary = "CheckIfEmbassyBRNNumberAlreadyExists")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CheckIfEmbassyBRNNumberAlreadyExists(entStringData aentStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmbassyRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new EmbassyRegistrastionLoginService.EmbassyRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entStringData lentStringData = await client1.CheckIfEmbassyBRNNumberAlreadyExistsAsync(aentStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStringData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion
        #region ResendLinkForEmbassyRegistrationPassword


        [HttpPost]
        [Route("Notes/ResendLinkForEmbassyRegistrationPassword")]
        [SwaggerOperation(Tags = new[] { "Embassy Registration / ResendLink" }, Summary = "ResendLinkForEmbassyRegistrationPassword")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmbassyContacts))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ResendLinkForEmbassyRegistrationPassword(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmbassyRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new EmbassyRegistrastionLoginService.EmbassyRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entEmbassyContacts lentEmbassyContacts = await client1.ResendLinkForEmbassyRegistrationPasswordAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmbassyContacts));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }
        #endregion

        #region SendMailForEmbassyForgetReferenceNUmber

        [HttpPost]
        [Route("SendMailForEmbassyForgetReferenceNUmber")]
        [SwaggerOperation(Tags = new[] { "EmbassyOTPPassword" }, Summary = "SendMailForEmbassyForgetReferenceNUmber")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SendMailForEmbassyForgetReferenceNUmber(entStringData3 aentStringData3)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmbassyRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new EmbassyRegistrastionLoginService.EmbassyRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    entStringData lentStringData = await client1.SendMailForEmbassyForgetReferenceNUmberAsync(aentStringData3, gRPCMetadata.metadata);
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
