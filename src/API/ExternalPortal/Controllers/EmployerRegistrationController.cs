
using Galaxy.APIUtility;
using Google.Protobuf.WellKnownTypes;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using ITGCommonServiceContract;
using CommonEntity;
using ApplicationEntity;
using ExternalEntity;
using EmployerEntityService;


namespace ExternalPortalAPI
{
    [ApiController]
    [Route("ExternalPortal/EmployerRegistration")]
    public class EmployerRegistrationController : ControllerBase
    {
        private readonly IHttpContextAccessor _context;
        private readonly string Token;
        private gRPCMetadata gRPCMetadata;
        public const string ADMINSERVICE_ENDPOINT = "";
        public EmployerRegistrationController(IHttpContextAccessor context)
        {
            Token = context.HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            this.gRPCMetadata = new gRPCMetadata(Token);
        }

        [HttpGet]
        [Route("GetInitialDataEmployerRegistration")]
        [SwaggerOperation(Tags = new[] { "EmployerRegistration" }, Summary = "GetInitialDataEmployerRegistration")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDDLData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> GetInitialDataEmployerRegistration()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new EmployerRegistrastionLoginService.EmployerRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entDDLData lentDDLData = await client1.GetInitialDataEmployerRegistrationAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentDDLData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        [HttpGet]
        [Route("CreateNewEmployerRegistrationApplication")]
        [SwaggerOperation(Tags = new[] { "EmployerRegistration" }, Summary = "CreateNewEmployerRegistrationApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmployerRegistration))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewEmployerRegistrationApplication()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new EmployerRegistrastionLoginService.EmployerRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entEmployerRegistration lentEmployerRegistration = await client1.CreateNewEmployerRegistrationApplicationAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmployerRegistration));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

       

        [HttpPost]
        [Route("SaveEmployerRegistrationBasicInformation")]
        [SwaggerOperation(Tags = new[] { "EmployerRegistration" }, Summary = "SaveEmployerRegistrationBasicInformation")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmployerRegistration))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveEmployerRegistrationBasicInformation(entEmployerRegistration aentEmployerRegistration)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new EmployerRegistrastionLoginService.EmployerRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entEmployerRegistration lentEmployerRegistration = await client1.SaveEmployerRegistrationBasicInformationAsync(aentEmployerRegistration, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmployerRegistration));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("SaveEmployerRegistrationPrimaryContact")]
        [SwaggerOperation(Tags = new[] { "EmployerRegistration" }, Summary = "SaveEmployerRegistrationPrimaryContact")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmployerRegistration))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveEmployerRegistrationPrimaryContact(entEmployerRegistrationContacts aentEmployerRegistrationContacts)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new EmployerRegistrastionLoginService.EmployerRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entEmployerRegistration lentEmployerRegistration =  await client1.SaveEmployerRegistrationPrimaryContactAsync(aentEmployerRegistrationContacts, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmployerRegistration));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("UploadSingleDocument")]
        [SwaggerOperation(Tags = new[] { "EmployerRegistration" }, Summary = "UploadEmployerRegSingleDocument")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmployerRegistrationDocument))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> UploadSingleDocument(entEmployerRegistrationDocument aentEmployerRegistrationDocument)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new EmployerRegistrastionLoginService.EmployerRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entEmployerRegistrationDocument lentEmployerRegistration = await client1.UploadSingleDocumentAsync(aentEmployerRegistrationDocument, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmployerRegistration));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("UploadMultipleDocument")]
        [SwaggerOperation(Tags = new[] { "EmployerRegistration" }, Summary = "UploadEmployerRegMultipleDocument")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmployerRegistration))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> UploadMultipleDocument(entListDocumentforMultipleUpload aentEmployerRegistrationDocument)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new EmployerRegistrastionLoginService.EmployerRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entEmployerRegistration lentEmployerRegistration = await client1.UploadMultipleDocumentAsync(aentEmployerRegistrationDocument, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmployerRegistration));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("LoadEmployerRegistrationApplicationforPreview")]
        [SwaggerOperation(Tags = new[] { "EmployerRegistration" }, Summary = "LoadEmployerRegistrationApplicationforPreview")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmployerRegistration))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadEmployerRegistrationApplicationforPreview(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new EmployerRegistrastionLoginService.EmployerRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entEmployerRegistration lentEmployerRegistration = await client1.LoadEmployerRegistrationApplicationforPreviewAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmployerRegistration));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        [HttpPost]
        [Route("PreviewEmployerRegistrationDocument")]
        [SwaggerOperation(Tags = new[] { "EmployerRegistration" }, Summary = "PreviewEmployerRegistrationDocument")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> PreviewEmployerRegistrationDocument(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new EmployerRegistrastionLoginService.EmployerRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entByteData Response = await client1.OpenDocumentAsync(lentBindDocument, gRPCMetadata.metadata);
                    entByteData Response = await client1.PreviewEmployerRegistrationDocumentAsync(aentLongData, gRPCMetadata.metadata);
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
        [Route("PrintEmployerRegistrationApplication")]
        [SwaggerOperation(Tags = new[] { "EmployerRegistration" }, Summary = "PrintEmployerRegistrationApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> PrintEmployerRegistrationApplication(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new EmployerRegistrastionLoginService.EmployerRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entByteData Response = await client1.OpenDocumentAsync(lentBindDocument, gRPCMetadata.metadata);
                    entByteData Response = await client1.PrintEmployerRegistrationApplicationAsync(aentLongData, gRPCMetadata.metadata);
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
        [Route("DownloadPreviewEmployerRegistrationApplication")]
        [SwaggerOperation(Tags = new[] { "EmployerRegistration" }, Summary = "DownloadPreviewEmployerRegistrationApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDownloadDocumentResult))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> DownloadPreviewEmployerRegistrationApplication(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new EmployerRegistrastionLoginService.EmployerRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entDownloadDocumentResult lDownloadDocumentResult = await client1.DownloadPreviewEmployerRegistrationApplicationAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lDownloadDocumentResult));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("SubmitEmployerRegistrationApplication")]
        [SwaggerOperation(Tags = new[] { "EmployerRegistration" }, Summary = "SubmitEmployerRegistrationApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmployerRegistration))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SubmitEmployerRegistrationApplication(entEmployerRegistration aentEmployerRegistration)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new EmployerRegistrastionLoginService.EmployerRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entEmployerRegistration lentStringData3 = await client1.SubmitEmployerRegistrationApplicationAsync(aentEmployerRegistration, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStringData3));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("ValidateEmployerRegistrationpasswordLinkExpiredorNot")]
        [SwaggerOperation(Tags = new[] { "EmployerOTPPassword" }, Summary = "ValidateEmployerRegistrationpasswordLinkExpiredorNot")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ValidateEmployerRegistrationpasswordLinkExpiredorNot(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new EmployerRegistrastionLoginService.EmployerRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entStringData lentStringData = await client1.ValidateEmployerRegistrationpasswordLinkExpiredorNotAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStringData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }
        [HttpPost]
        [Route("ValidateEmployerRegistrationOTP")]
        [SwaggerOperation(Tags = new[] { "EmployerOTPPassword" }, Summary = "ValidateEmployerRegistrationOTP")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmployerContacts))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ValidateEmployerRegistrationOTP(entLongStringData aentLongStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new EmployerRegistrastionLoginService.EmployerRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entEmployerContacts lentEmployerContacts = await client1.ValidateEmployerRegistrationOTPAsync(aentLongStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmployerContacts));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }
        [HttpPost]
        [Route("VerifyOTPForEmployerLogin")]
        [SwaggerOperation(Tags = new[] { "EmployerOTPPassword" }, Summary = "VerifyOTPForEmployerLogin")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData3))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> VerifyOTPForEmployerLogin(entStringData3 aentStringData3)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new EmployerRegistrastionLoginService.EmployerRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entEmployerContacts lentEmployerContacts = await client1.VerifyOTPForEmployerLoginAsync(aentStringData3, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmployerContacts));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("EmployerPasswordCreation")]
        [SwaggerOperation(Tags = new[] { "EmployerOTPPassword" }, Summary = "EmployerPasswordCreation")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> EmployerPasswordCreation(entEmployerContacts aentEmployerContacts)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new EmployerRegistrastionLoginService.EmployerRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entEmployerContacts lentEmployerContacts = await client1.EmployerPasswordCreationAsync(aentEmployerContacts, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmployerContacts));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        #region Login Page

        [HttpPost]
        [Route("ValidateEmployerNoforLogin")]
        [SwaggerOperation(Tags = new[] { "EmployerLogin" }, Summary = "ValidateEmployerNoforLogin")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ValidateEmployerNoforLogin(entStringData aentStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new EmployerRegistrastionLoginService.EmployerRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entStringData lentStringData = await client1.ValidateEmployerNoforLoginAsync(aentStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStringData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("ValidateEmployerNoandMailforLogin")]
        [SwaggerOperation(Tags = new[] { "EmployerLogin" }, Summary = "ValidateEmployerNoandMailforLogin")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ValidateEmployerNoandMailforLogin(entStringData3 aentStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new EmployerRegistrastionLoginService.EmployerRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entStringData lentStringData = await client1.ValidateEmployerNoandMailforLoginAsync(aentStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStringData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("ValidateEmployerNoandMailPasswordforLogin")]
        [SwaggerOperation(Tags = new[] { "EmployerLogin" }, Summary = "ValidateEmployerNoandMailPasswordforLogin")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ValidateEmployerNoandMailPasswordforLogin(entPortalLogin aentPortalLogin)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new EmployerRegistrastionLoginService.EmployerRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entStringData lentStringData = await client1.ValidateEmployerNoandMailPasswordforLoginAsync(aentPortalLogin, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStringData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("ValidateEmployerCaptchaandLogin")]
        [SwaggerOperation(Tags = new[] { "EmployerLogin" }, Summary = "ValidateEmployerCaptchaandLogin")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ValidateEmployerCaptchaandLogin(entStringData3 aentStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new EmployerRegistrastionLoginService.EmployerRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entStringData lentStringData3 = await client1.ValidateEmployerCaptchaandLoginAsync(aentStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStringData3));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("ValidateEmployer2FAOTP")]
        [SwaggerOperation(Tags = new[] { "EmployerLogin" }, Summary = "ValidateEmployer2FAOTP")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmployer))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ValidateEmployer2FAOTP(entLongStringData aentStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new EmployerRegistrastionLoginService.EmployerRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entEmployer lentEmployer = await client1.ValidateEmployer2FAOTPAsync(aentStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmployer));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }



        [HttpPost]
        [Route("CheckEmployerRegistrationStatusCheck")]
        [SwaggerOperation(Tags = new[] { "EmployerRegistration" }, Summary = "CheckEmployerRegistrationStatusCheck")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData3))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CheckEmployerRegistrationStatusCheck(entStringData aentStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new EmployerRegistrastionLoginService.EmployerRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entStringData3 lentStringData3 = await client1.CheckEmployerRegistrationStatusCheckAsync(aentStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStringData3));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("AuthenticateEmployer")]
        [SwaggerOperation(Tags = new[] { "EmployerLogin" }, Summary = "AuthenticateEmployer")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmployerContacts))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> AuthenticateEmployer(entStringData aentStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new EmployerRegistrastionLoginService.EmployerRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entEmployerContacts lentEmployerContacts = await client1.AuthenticateEmployerAsync(aentStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmployerContacts));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion



        [HttpPost]
        [Route("CheckIfEmployerEmailAlreadyExists")]
        [SwaggerOperation(Tags = new[] { "EmployerRegistration" }, Summary = "CheckIfEmployerEmailAlreadyExists")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CheckIfEmployerEmailAlreadyExists(entStringData aentStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new EmployerRegistrastionLoginService.EmployerRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entStringData lentStringData = await client1.CheckIfEmployerEmailAlreadyExistsAsync(aentStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStringData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("CheckIfEmployerMobileAlreadyExists")]
        [SwaggerOperation(Tags = new[] { "EmployerRegistration" }, Summary = "CheckIfEmployerMobileAlreadyExists")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CheckIfEmployerMobileAlreadyExists(entStringData aentStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new EmployerRegistrastionLoginService.EmployerRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entStringData lentStringData = await client1.CheckIfEmployerMobileAlreadyExistsAsync(aentStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStringData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpGet]
        [Route("LoadEmployerRegistrationDocument")]
        [SwaggerOperation(Tags = new[] { "EmployerRegistration" }, Summary = "LoadEmployerRegistrationDocument")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDDL))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadEmployerRegistrationDocument()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new EmployerRegistrastionLoginService.EmployerRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    // entListDocumentforMultipleUpload lentListDocumentforMultipleUpload = new entListDocumentforMultipleUpload();
                    entDDL lentDDL = await client1.LoadAllDocumentsForEmployerRegistrationAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentDDL));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("CheckIfEmployerPrimaryContactEmailAlreadyExists")]
        [SwaggerOperation(Tags = new[] { "EmployerRegistration" }, Summary = "CheckIfEmployerPrimaryContactEmailAlreadyExists")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CheckIfEmployerPrimaryContactEmailAlreadyExists(entStringData aentStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new EmployerRegistrastionLoginService.EmployerRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entStringData lentStringData = await client1.CheckIfEmployerPrimaryContactEmailAlreadyExistsAsync(aentStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStringData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("CheckIfEmployerPrimaryContactMobileAlreadyExists")]
        [SwaggerOperation(Tags = new[] { "EmployerRegistration" }, Summary = "CheckIfEmployerPrimaryContactMobileAlreadyExists")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CheckIfEmployerPrimaryContactMobileAlreadyExists(entStringData aentStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new EmployerRegistrastionLoginService.EmployerRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entStringData lentStringData = await client1.CheckIfEmployerPrimaryContactMobileAlreadyExistsAsync(aentStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStringData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("ApplyForEmployerRegistrationVerification")]
        [SwaggerOperation(Tags = new[] { "EmployerRegistration" }, Summary = "ApplyForEmployerRegistrationVerification")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmployerRegistration))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ApplyForEmployerRegistrationVerification(entEmployerRegistration aentEmployerRegistration)
        {
            try
             {
                using (var channel1 = gRPCChannel.GetChannel("EmployerRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new EmployerRegistrastionLoginService.EmployerRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entEmployerRegistration lentStringData3 = await client1.ApplyForEmployerRegistrationVerificationAsync(aentEmployerRegistration, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStringData3));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("PrintAppliedEmployerRegistrationApplication")]
        [SwaggerOperation(Tags = new[] { "EmployerRegistration" }, Summary = "PrintAppliedEmployerRegistrationApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> PrintAppliedEmployerRegistrationApplication(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new EmployerRegistrastionLoginService.EmployerRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entByteData Response = await client1.OpenDocumentAsync(lentBindDocument, gRPCMetadata.metadata);
                    entByteData Response = await client1.PrintAppliedEmployerRegistrationApplicationAsync(aentLongData, gRPCMetadata.metadata);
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
        [Route("AuthenticateEmployerwithCaptcha")]
        [SwaggerOperation(Tags = new[] { "EmployerLogin" }, Summary = "AuthenticateEmployerwithCaptcha")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmployerContacts))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> AuthenticateEmployerwithCaptcha(entPortalLogin aentPortalLogin)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new EmployerRegistrastionLoginService.EmployerRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entEmployerContacts lentStringData3 = await client1.AuthenticateEmployerwithCaptchaAsync(aentPortalLogin, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStringData3));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("SentOTPforEmployerForgetPassword")]
        [SwaggerOperation(Tags = new[] { "EmployerOTPPassword" }, Summary = "SentOTPforEmployerForgetPassword")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entLongData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SentOTPforEmployerForgetPassword(entStringData3 aentStringData3)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new EmployerRegistrastionLoginService.EmployerRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entLongData lentLongData = await client1.SentOTPforEmployerForgetPasswordAsync(aentStringData3, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentLongData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }
        [HttpPost]
        [Route("ValidateOTPforEmployerForgetPassword")]
        [SwaggerOperation(Tags = new[] { "EmployerOTPPassword" }, Summary = "ValidateOTPforEmployerForgetPassword")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmployerContacts))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ValidateOTPforEmployerForgetPassword(entLongStringData aentEmployerContacts)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new EmployerRegistrastionLoginService.EmployerRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entEmployerContacts lentEmployerContacts = await client1.ValidateOTPforEmployerForgetPasswordAsync(aentEmployerContacts, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmployerContacts));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("EmployerForgetPasswordCreation")]
        [SwaggerOperation(Tags = new[] { "EmployerOTPPassword" }, Summary = "EmployerForgetPasswordCreation")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmployerContacts))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> EmployerForgetPasswordCreation(entEmployerContacts aentEmployerContacts)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new EmployerRegistrastionLoginService.EmployerRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entEmployerContacts lentEmployerContacts = await client1.EmployerPasswordCreationAsync(aentEmployerContacts, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmployerContacts));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("ResentOTPforEmployerLogin")]
        [SwaggerOperation(Tags = new[] { "EmployerOTPPassword" }, Summary = "ResentOTPforEmployerLogin")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entLongData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ResentOTPforEmployerLogin(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new EmployerRegistrastionLoginService.EmployerRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entLongData lentLongData = await client1.ResentOTPforEmployerLoginAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentLongData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("ResentOTPforEmployerContactLogin")]
        [SwaggerOperation(Tags = new[] { "EmployerOTPPassword" }, Summary = "ResentOTPforEmployerContactLogin")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData3))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ResentOTPforEmployerContactLogin(entStringData3 aentStringData3)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new EmployerRegistrastionLoginService.EmployerRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entLongData lentLongData = await client1.ResentOTPforEmployerContactLoginAsync(aentStringData3, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentLongData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("Resent2FACodeforEmployerLogin")]
        [SwaggerOperation(Tags = new[] { "EmployerLogin" }, Summary = "Resent2FACodeforEmployerLogin")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entLongData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> Resent2FACodeforEmployerLogin(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new EmployerRegistrastionLoginService.EmployerRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entLongData lentLongData = await client1.Resent2FACodeforEmployerLoginAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentLongData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #region CheckIfEmployerTinNumberAlreadyExists
        [HttpPost]
        [Route("CheckIfEmployerTinNumberAlreadyExists")]
        [SwaggerOperation(Tags = new[] { "EmployerLogin" }, Summary = "CheckIfEmployerTinNumberAlreadyExists")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CheckIfEmployerTinNumberAlreadyExists(entStringData aentStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new EmployerRegistrastionLoginService.EmployerRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entStringData lentStringData = await client1.CheckIfEmployerTinNumberAlreadyExistsAsync(aentStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStringData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));

            }
        }

        #endregion

        #region CheckIfEmployerBRNNumberAlreadyExists
        [HttpPost]
        [Route("CheckIfEmployerBRNNumberAlreadyExists")]
        [SwaggerOperation(Tags = new[] { "EmployerLogin" }, Summary = "CheckIfEmployerBRNNumberAlreadyExists")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CheckIfEmployerBRNNumberAlreadyExists(entStringData aentStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new EmployerRegistrastionLoginService.EmployerRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entStringData lentStringData = await client1.CheckIfEmployerBRNNumberAlreadyExistsAsync(aentStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStringData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion
        #region ResendLinkForEmployerRegistrationPassword


        [HttpPost]
        [Route("Notes/ResendLinkForEmployerRegistrationPassword")]
        [SwaggerOperation(Tags = new[] { "Employer Registration / ResendLink" }, Summary = "ResendLinkForEmployerRegistrationPassword")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmployerContacts))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ResendLinkForEmployerRegistrationPassword(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new EmployerRegistrastionLoginService.EmployerRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entEmployerContacts lentEmployerContacts = await client1.ResendLinkForEmployerRegistrationPasswordAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmployerContacts));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }
        #endregion

        #region SendMailForEmployerForgetReferenceNUmber

        [HttpPost]
        [Route("SendMailForEmployerForgetReferenceNUmber")]
        [SwaggerOperation(Tags = new[] { "EmployerOTPPassword" }, Summary = "SendMailForEmployerForgetReferenceNUmber")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SendMailForEmployerForgetReferenceNUmber(entStringData3 aentStringData3)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new EmployerRegistrastionLoginService.EmployerRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    entStringData lentStringData = await client1.SendMailForEmployerForgetReferenceNUmberAsync(aentStringData3, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStringData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }
        #endregion

        [HttpGet]
        [Route("GetCaptchaforEmployer")]
        [SwaggerOperation(Tags = new[] { "EmployerLogin" }, Summary = "GetCaptchaforEmployer")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entCaptcha))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> GetCaptchaforEmployer()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmployerRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new EmployerRegistrastionLoginService.EmployerRegistrastionLoginServiceClient(channel1);
                    Empty lempty = new Empty();
                    entCaptcha lentCaptcha = await client1.GetCaptchaAsync(lempty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentCaptcha));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }
    }
}
