
using Galaxy.APIUtility;
using Google.Protobuf.WellKnownTypes;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using ITGCommonServiceContract;
using CommonEntity;
using ApplicationEntity;
using ExternalEntity;
using InstitutionEntityService;


namespace ExternalPortalAPI
{
    [ApiController]
    [Route("ExternalPortal/InstitutionRegistration")]
    public class InstitutionRegistrationController : ControllerBase
    {
        private readonly IHttpContextAccessor _context;
        private readonly string Token;
        private gRPCMetadata gRPCMetadata;
        public const string ADMINSERVICE_ENDPOINT = "";
        public InstitutionRegistrationController(IHttpContextAccessor context)
        {
            Token = context.HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            this.gRPCMetadata = new gRPCMetadata(Token);
        }

        [HttpGet]
        [Route("GetInitialDataInstitutionRegistration")]
        [SwaggerOperation(Tags = new[] { "InstitutionRegistration" }, Summary = "GetInitialDataInstitutionRegistration")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDDLData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> GetInitialDataInstitutionRegistration()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new InstitutionRegistrastionLoginService.InstitutionRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entDDLData lentDDLData = await client1.GetInitialDataInstitutionRegistrationAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentDDLData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        [HttpGet]
        [Route("CreateNewInstitutionRegistrationApplication")]
        [SwaggerOperation(Tags = new[] { "InstitutionRegistration" }, Summary = "CreateNewInstitutionRegistrationApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entInstitutionRegistration))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewInstitutionRegistrationApplication()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new InstitutionRegistrastionLoginService.InstitutionRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entInstitutionRegistration lentInstitutionRegistration = await client1.CreateNewInstitutionRegistrationApplicationAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentInstitutionRegistration));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

       

        [HttpPost]
        [Route("SaveInstitutionRegistrationBasicInformation")]
        [SwaggerOperation(Tags = new[] { "InstitutionRegistration" }, Summary = "SaveInstitutionRegistrationBasicInformation")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entInstitutionRegistration))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveInstitutionRegistrationBasicInformation(entInstitutionRegistration aentInstitutionRegistration)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new InstitutionRegistrastionLoginService.InstitutionRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entInstitutionRegistration lentInstitutionRegistration = await client1.SaveInstitutionRegistrationBasicInformationAsync(aentInstitutionRegistration, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentInstitutionRegistration));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("SaveInstitutionRegistrationPrimaryContact")]
        [SwaggerOperation(Tags = new[] { "InstitutionRegistration" }, Summary = "SaveInstitutionRegistrationPrimaryContact")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entInstitutionRegistration))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveInstitutionRegistrationPrimaryContact(entInstitutionRegistrationContacts aentInstitutionRegistrationContacts)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new InstitutionRegistrastionLoginService.InstitutionRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entInstitutionRegistration lentInstitutionRegistration =  await client1.SaveInstitutionRegistrationPrimaryContactAsync(aentInstitutionRegistrationContacts, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentInstitutionRegistration));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("UploadSingleDocument")]
        [SwaggerOperation(Tags = new[] { "InstitutionRegistration" }, Summary = "UploadInstitutionRegSingleDocument")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entInstitutionRegistrationDocument))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> UploadSingleDocument(entInstitutionRegistrationDocument aentInstitutionRegistrationDocument)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new InstitutionRegistrastionLoginService.InstitutionRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entInstitutionRegistrationDocument lentInstitutionRegistration = await client1.UploadSingleDocumentAsync(aentInstitutionRegistrationDocument, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentInstitutionRegistration));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("UploadMultipleDocument")]
        [SwaggerOperation(Tags = new[] { "InstitutionRegistration" }, Summary = "UploadInstitutionRegMultipleDocument")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entInstitutionRegistration))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> UploadMultipleDocument(entInstitutionListDocumentforMultipleUpload aentInstitutionRegistrationDocument)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new InstitutionRegistrastionLoginService.InstitutionRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entInstitutionRegistration lentInstitutionRegistration = await client1.UploadMultipleDocumentAsync(aentInstitutionRegistrationDocument, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentInstitutionRegistration));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("LoadInstitutionRegistrationApplicationforPreview")]
        [SwaggerOperation(Tags = new[] { "InstitutionRegistration" }, Summary = "LoadInstitutionRegistrationApplicationforPreview")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entInstitutionRegistration))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadInstitutionRegistrationApplicationforPreview(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new InstitutionRegistrastionLoginService.InstitutionRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entInstitutionRegistration lentInstitutionRegistration = await client1.LoadInstitutionRegistrationApplicationforPreviewAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentInstitutionRegistration));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        [HttpPost]
        [Route("PreviewInstitutionRegistrationDocument")]
        [SwaggerOperation(Tags = new[] { "InstitutionRegistration" }, Summary = "PreviewInstitutionRegistrationDocument")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> PreviewInstitutionRegistrationDocument(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new InstitutionRegistrastionLoginService.InstitutionRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entByteData Response = await client1.OpenDocumentAsync(lentBindDocument, gRPCMetadata.metadata);
                    entByteData Response = await client1.PreviewInstitutionRegistrationDocumentAsync(aentLongData, gRPCMetadata.metadata);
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
        [Route("PrintInstitutionRegistrationApplication")]
        [SwaggerOperation(Tags = new[] { "InstitutionRegistration" }, Summary = "PrintInstitutionRegistrationApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> PrintInstitutionRegistrationApplication(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new InstitutionRegistrastionLoginService.InstitutionRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entByteData Response = await client1.OpenDocumentAsync(lentBindDocument, gRPCMetadata.metadata);
                    entByteData Response = await client1.PrintInstitutionRegistrationApplicationAsync(aentLongData, gRPCMetadata.metadata);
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
        [Route("DownloadPreviewInstitutionRegistrationApplication")]
        [SwaggerOperation(Tags = new[] { "InstitutionRegistration" }, Summary = "DownloadPreviewInstitutionRegistrationApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDownloadDocumentResult))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> DownloadPreviewInstitutionRegistrationApplication(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new InstitutionRegistrastionLoginService.InstitutionRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entDownloadDocumentResult lDownloadDocumentResult = await client1.DownloadPreviewInstitutionRegistrationApplicationAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lDownloadDocumentResult));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("SubmitInstitutionRegistrationApplication")]
        [SwaggerOperation(Tags = new[] { "InstitutionRegistration" }, Summary = "SubmitInstitutionRegistrationApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entInstitutionRegistration))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SubmitInstitutionRegistrationApplication(entInstitutionRegistration aentInstitutionRegistration)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new InstitutionRegistrastionLoginService.InstitutionRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entInstitutionRegistration lentStringData3 = await client1.SubmitInstitutionRegistrationApplicationAsync(aentInstitutionRegistration, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStringData3));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("ValidateInstitutionRegistrationpasswordLinkExpiredorNot")]
        [SwaggerOperation(Tags = new[] { "InstitutionOTPPassword" }, Summary = "ValidateInstitutionRegistrationpasswordLinkExpiredorNot")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ValidateInstitutionRegistrationpasswordLinkExpiredorNot(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new InstitutionRegistrastionLoginService.InstitutionRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entStringData lentStringData = await client1.ValidateInstitutionRegistrationpasswordLinkExpiredorNotAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStringData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }
        [HttpPost]
        [Route("ValidateInstitutionRegistrationOTP")]
        [SwaggerOperation(Tags = new[] { "InstitutionOTPPassword" }, Summary = "ValidateInstitutionRegistrationOTP")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entInstitutionContacts))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ValidateInstitutionRegistrationOTP(entLongStringData aentLongStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new InstitutionRegistrastionLoginService.InstitutionRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entInstitutionContacts lentInstitutionContacts = await client1.ValidateInstitutionRegistrationOTPAsync(aentLongStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentInstitutionContacts));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }
        [HttpPost]
        [Route("VerifyOTPForInstitutionLogin")]
        [SwaggerOperation(Tags = new[] { "InstitutionOTPPassword" }, Summary = "VerifyOTPForInstitutionLogin")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData3))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> VerifyOTPForInstitutionLogin(entStringData3 aentStringData3)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new InstitutionRegistrastionLoginService.InstitutionRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entInstitutionContacts lentInstitutionContacts = await client1.VerifyOTPForInstitutionLoginAsync(aentStringData3, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentInstitutionContacts));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("InstitutionPasswordCreation")]
        [SwaggerOperation(Tags = new[] { "InstitutionOTPPassword" }, Summary = "InstitutionPasswordCreation")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> InstitutionPasswordCreation(entInstitutionContacts aentInstitutionContacts)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new InstitutionRegistrastionLoginService.InstitutionRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entInstitutionContacts lentInstitutionContacts = await client1.InstitutionPasswordCreationAsync(aentInstitutionContacts, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentInstitutionContacts));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        #region Login Page

        [HttpPost]
        [Route("ValidateInstitutionNoforLogin")]
        [SwaggerOperation(Tags = new[] { "InstitutionLogin" }, Summary = "ValidateInstitutionNoforLogin")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ValidateInstitutionNoforLogin(entStringData aentStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new InstitutionRegistrastionLoginService.InstitutionRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entStringData lentStringData = await client1.ValidateInstitutionNoforLoginAsync(aentStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStringData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("ValidateInstitutionNoandMailforLogin")]
        [SwaggerOperation(Tags = new[] { "InstitutionLogin" }, Summary = "ValidateInstitutionNoandMailforLogin")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ValidateInstitutionNoandMailforLogin(entStringData3 aentStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new InstitutionRegistrastionLoginService.InstitutionRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entStringData lentStringData = await client1.ValidateInstitutionNoandMailforLoginAsync(aentStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStringData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("ValidateInstitutionNoandMailPasswordforLogin")]
        [SwaggerOperation(Tags = new[] { "InstitutionLogin" }, Summary = "ValidateInstitutionNoandMailPasswordforLogin")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ValidateInstitutionNoandMailPasswordforLogin(entPortalLogin aentPortalLogin)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new InstitutionRegistrastionLoginService.InstitutionRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entStringData lentStringData = await client1.ValidateInstitutionNoandMailPasswordforLoginAsync(aentPortalLogin, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStringData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("ValidateInstitutionCaptchaandLogin")]
        [SwaggerOperation(Tags = new[] { "InstitutionLogin" }, Summary = "ValidateInstitutionCaptchaandLogin")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ValidateInstitutionCaptchaandLogin(entStringData3 aentStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new InstitutionRegistrastionLoginService.InstitutionRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entStringData lentStringData3 = await client1.ValidateInstitutionCaptchaandLoginAsync(aentStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStringData3));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("ValidateInstitution2FAOTP")]
        [SwaggerOperation(Tags = new[] { "InstitutionLogin" }, Summary = "ValidateInstitution2FAOTP")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entInstitution))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ValidateInstitution2FAOTP(entLongStringData aentStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new InstitutionRegistrastionLoginService.InstitutionRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entInstitution lentInstitution = await client1.ValidateInstitution2FAOTPAsync(aentStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentInstitution));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }



        [HttpPost]
        [Route("CheckInstitutionRegistrationStatusCheck")]
        [SwaggerOperation(Tags = new[] { "InstitutionRegistration" }, Summary = "CheckInstitutionRegistrationStatusCheck")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData3))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CheckInstitutionRegistrationStatusCheck(entStringData aentStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new InstitutionRegistrastionLoginService.InstitutionRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entStringData3 lentStringData3 = await client1.CheckInstitutionRegistrationStatusCheckAsync(aentStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStringData3));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("AuthenticateInstitution")]
        [SwaggerOperation(Tags = new[] { "InstitutionLogin" }, Summary = "AuthenticateInstitution")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entInstitutionContacts))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> AuthenticateInstitution(entStringData aentStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new InstitutionRegistrastionLoginService.InstitutionRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entInstitutionContacts lentInstitutionContacts = await client1.AuthenticateInstitutionAsync(aentStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentInstitutionContacts));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion



        [HttpPost]
        [Route("CheckIfInstitutionEmailAlreadyExists")]
        [SwaggerOperation(Tags = new[] { "InstitutionRegistration" }, Summary = "CheckIfInstitutionEmailAlreadyExists")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CheckIfInstitutionEmailAlreadyExists(entStringData aentStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new InstitutionRegistrastionLoginService.InstitutionRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entStringData lentStringData = await client1.CheckIfInstitutionEmailAlreadyExistsAsync(aentStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStringData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("CheckIfInstitutionMobileAlreadyExists")]
        [SwaggerOperation(Tags = new[] { "InstitutionRegistration" }, Summary = "CheckIfInstitutionMobileAlreadyExists")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CheckIfInstitutionMobileAlreadyExists(entStringData aentStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new InstitutionRegistrastionLoginService.InstitutionRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entStringData lentStringData = await client1.CheckIfInstitutionMobileAlreadyExistsAsync(aentStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStringData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpGet]
        [Route("LoadInstitutionRegistrationDocument")]
        [SwaggerOperation(Tags = new[] { "InstitutionRegistration" }, Summary = "LoadInstitutionRegistrationDocument")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDDL))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadInstitutionRegistrationDocument()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new InstitutionRegistrastionLoginService.InstitutionRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    // entListDocumentforMultipleUpload lentListDocumentforMultipleUpload = new entListDocumentforMultipleUpload();
                    entDDL lentDDL = await client1.LoadAllDocumentsForInstitutionRegistrationAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentDDL));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("CheckIfInstitutionPrimaryContactEmailAlreadyExists")]
        [SwaggerOperation(Tags = new[] { "InstitutionRegistration" }, Summary = "CheckIfInstitutionPrimaryContactEmailAlreadyExists")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CheckIfInstitutionPrimaryContactEmailAlreadyExists(entStringData aentStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new InstitutionRegistrastionLoginService.InstitutionRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entStringData lentStringData = await client1.CheckIfInstitutionPrimaryContactEmailAlreadyExistsAsync(aentStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStringData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("CheckIfInstitutionPrimaryContactMobileAlreadyExists")]
        [SwaggerOperation(Tags = new[] { "InstitutionRegistration" }, Summary = "CheckIfInstitutionPrimaryContactMobileAlreadyExists")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CheckIfInstitutionPrimaryContactMobileAlreadyExists(entStringData aentStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new InstitutionRegistrastionLoginService.InstitutionRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entStringData lentStringData = await client1.CheckIfInstitutionPrimaryContactMobileAlreadyExistsAsync(aentStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStringData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("ApplyForInstitutionRegistrationVerification")]
        [SwaggerOperation(Tags = new[] { "InstitutionRegistration" }, Summary = "ApplyForInstitutionRegistrationVerification")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entInstitutionRegistration))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ApplyForInstitutionRegistrationVerification(entInstitutionRegistration aentInstitutionRegistration)
        {
            try
             {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new InstitutionRegistrastionLoginService.InstitutionRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entInstitutionRegistration lentStringData3 = await client1.ApplyForInstitutionRegistrationVerificationAsync(aentInstitutionRegistration, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStringData3));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("PrintAppliedInstitutionRegistrationApplication")]
        [SwaggerOperation(Tags = new[] { "InstitutionRegistration" }, Summary = "PrintAppliedInstitutionRegistrationApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> PrintAppliedInstitutionRegistrationApplication(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new InstitutionRegistrastionLoginService.InstitutionRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entByteData Response = await client1.OpenDocumentAsync(lentBindDocument, gRPCMetadata.metadata);
                    entByteData Response = await client1.PrintAppliedInstitutionRegistrationApplicationAsync(aentLongData, gRPCMetadata.metadata);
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
        [Route("AuthenticateInstitutionwithCaptcha")]
        [SwaggerOperation(Tags = new[] { "InstitutionLogin" }, Summary = "AuthenticateInstitutionwithCaptcha")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entInstitutionContacts))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> AuthenticateInstitutionwithCaptcha(entPortalLogin aentPortalLogin)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new InstitutionRegistrastionLoginService.InstitutionRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entInstitutionContacts lentStringData3 = await client1.AuthenticateInstitutionwithCaptchaAsync(aentPortalLogin, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStringData3));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("SentOTPforInstitutionForgetPassword")]
        [SwaggerOperation(Tags = new[] { "InstitutionOTPPassword" }, Summary = "SentOTPforInstitutionForgetPassword")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entLongData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SentOTPforInstitutionForgetPassword(entStringData3 aentStringData3)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new InstitutionRegistrastionLoginService.InstitutionRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entLongData lentLongData = await client1.SentOTPforInstitutionForgetPasswordAsync(aentStringData3, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentLongData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }
        [HttpPost]
        [Route("ValidateOTPforInstitutionForgetPassword")]
        [SwaggerOperation(Tags = new[] { "InstitutionOTPPassword" }, Summary = "ValidateOTPforInstitutionForgetPassword")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entInstitutionContacts))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ValidateOTPforInstitutionForgetPassword(entLongStringData aentInstitutionContacts)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new InstitutionRegistrastionLoginService.InstitutionRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entInstitutionContacts lentInstitutionContacts = await client1.ValidateOTPforInstitutionForgetPasswordAsync(aentInstitutionContacts, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentInstitutionContacts));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("InstitutionForgetPasswordCreation")]
        [SwaggerOperation(Tags = new[] { "InstitutionOTPPassword" }, Summary = "InstitutionForgetPasswordCreation")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entInstitutionContacts))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> InstitutionForgetPasswordCreation(entInstitutionContacts aentInstitutionContacts)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new InstitutionRegistrastionLoginService.InstitutionRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entInstitutionContacts lentInstitutionContacts = await client1.InstitutionPasswordCreationAsync(aentInstitutionContacts, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentInstitutionContacts));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("ResentOTPforInstitutionLogin")]
        [SwaggerOperation(Tags = new[] { "InstitutionOTPPassword" }, Summary = "ResentOTPforInstitutionLogin")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entLongData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ResentOTPforInstitutionLogin(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new InstitutionRegistrastionLoginService.InstitutionRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entLongData lentLongData = await client1.ResentOTPforInstitutionLoginAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentLongData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("ResentOTPforInstitutionContactLogin")]
        [SwaggerOperation(Tags = new[] { "InstitutionOTPPassword" }, Summary = "ResentOTPforInstitutionContactLogin")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData3))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ResentOTPforInstitutionContactLogin(entStringData3 aentStringData3)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new InstitutionRegistrastionLoginService.InstitutionRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entLongData lentLongData = await client1.ResentOTPforInstitutionContactLoginAsync(aentStringData3, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentLongData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("Resent2FACodeforInstitutionLogin")]
        [SwaggerOperation(Tags = new[] { "InstitutionLogin" }, Summary = "Resent2FACodeforInstitutionLogin")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entLongData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> Resent2FACodeforInstitutionLogin(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new InstitutionRegistrastionLoginService.InstitutionRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entLongData lentLongData = await client1.Resent2FACodeforInstitutionLoginAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentLongData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #region CheckIfInstitutionTinNumberAlreadyExists
        [HttpPost]
        [Route("CheckIfInstitutionTinNumberAlreadyExists")]
        [SwaggerOperation(Tags = new[] { "InstitutionLogin" }, Summary = "CheckIfInstitutionTinNumberAlreadyExists")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CheckIfInstitutionTinNumberAlreadyExists(entStringData aentStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new InstitutionRegistrastionLoginService.InstitutionRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entStringData lentStringData = await client1.CheckIfInstitutionTinNumberAlreadyExistsAsync(aentStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStringData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));

            }
        }

        #endregion

        #region CheckIfInstitutionBRNNumberAlreadyExists
        [HttpPost]
        [Route("CheckIfInstitutionBRNNumberAlreadyExists")]
        [SwaggerOperation(Tags = new[] { "InstitutionLogin" }, Summary = "CheckIfInstitutionBRNNumberAlreadyExists")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CheckIfInstitutionBRNNumberAlreadyExists(entStringData aentStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new InstitutionRegistrastionLoginService.InstitutionRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entStringData lentStringData = await client1.CheckIfInstitutionBRNNumberAlreadyExistsAsync(aentStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStringData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion
        #region ResendLinkForInstitutionRegistrationPassword


        [HttpPost]
        [Route("Notes/ResendLinkForInstitutionRegistrationPassword")]
        [SwaggerOperation(Tags = new[] { "Institution Registration / ResendLink" }, Summary = "ResendLinkForInstitutionRegistrationPassword")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entInstitutionContacts))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ResendLinkForInstitutionRegistrationPassword(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new InstitutionRegistrastionLoginService.InstitutionRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entInstitutionContacts lentInstitutionContacts = await client1.ResendLinkForInstitutionRegistrationPasswordAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentInstitutionContacts));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }
        #endregion

        #region SendMailForInstitutionForgetReferenceNUmber

        [HttpPost]
        [Route("SendMailForInstitutionForgetReferenceNUmber")]
        [SwaggerOperation(Tags = new[] { "InstitutionOTPPassword" }, Summary = "SendMailForInstitutionForgetReferenceNUmber")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SendMailForInstitutionForgetReferenceNUmber(entStringData3 aentStringData3)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new InstitutionRegistrastionLoginService.InstitutionRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    entStringData lentStringData = await client1.SendMailForInstitutionForgetReferenceNUmberAsync(aentStringData3, gRPCMetadata.metadata);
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
