using Galaxy.APIUtility;
using Google.Protobuf.WellKnownTypes;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using ITGCommonServiceContract;
using CommonEntity;
using ApplicationEntity;
using IndividualEntityService;

namespace ExternalPortalAPI
{
    [ApiController]
    [Route("ExternalPortal/IndividualUserRegistration")]
    public class IndividualUserController : ControllerBase
    {
        private readonly IHttpContextAccessor _context;
        private readonly string Token;
        private gRPCMetadata gRPCMetadata;
        public const string ADMINSERVICE_ENDPOINT = "";
        public IndividualUserController(IHttpContextAccessor context)
        {
            Token = context.HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            this.gRPCMetadata = new gRPCMetadata(Token);
        }

        [HttpGet]
        [Route("GetInitialDataIndividualUserRegistration")]
        [SwaggerOperation(Tags = new[] { "IndividualUserRegistration" }, Summary = "GetInitialDataIndividualUserRegistration")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDDLData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> GetInitialDataIndividualUserRegistration()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("IndividualRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new IndividualRegistrastionLoginService.IndividualRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entDDLData lentDDLData = await client1.GetInitialDataIndividualUserRegistrationAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentDDLData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpGet]
        [Route("CreateNewIndividualUserRegistration")]
        [SwaggerOperation(Tags = new[] { "IndividualUserRegistration" }, Summary = "CreateNewIndividualUserRegistration")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entIndividualUser))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewIndividualUserRegistration()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("IndividualRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new IndividualRegistrastionLoginService.IndividualRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entIndividualUser lentIndividualRegistration = await client1.CreateNewIndividualUserRegistrationAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentIndividualRegistration));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("SaveIndividualUserRegistrationBasicInfo")]
        [SwaggerOperation(Tags = new[] { "IndividualUserRegistration" }, Summary = "SaveIndividualUserRegistrationBasicInfo")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entIndividualRegistration))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveIndividualUserRegistrationBasicInfo(entIndividualRegistration aentIndividualRegistration)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("IndividualRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new IndividualRegistrastionLoginService.IndividualRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entIndividualRegistration lentIndividualRegistration = await client1.SaveIndividualUserRegistrationBasicInfoAsync(aentIndividualRegistration, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentIndividualRegistration));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("SaveIndividualUserRegistrationContactInfo")]
        [SwaggerOperation(Tags = new[] { "IndividualUserRegistration" }, Summary = "SaveIndividualUserRegistrationContactInfo")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entIndividualRegistration))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveIndividualUserRegistrationContactInfo(entIndividualRegistration aentIndividualRegistration)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("IndividualRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new IndividualRegistrastionLoginService.IndividualRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entIndividualRegistration lentIndividualRegistration = await client1.SaveIndividualUserRegistrationContactInfoAsync(aentIndividualRegistration, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentIndividualRegistration));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("LoadIndividualUserRegistration")]
        [SwaggerOperation(Tags = new[] { "IndividualUserRegistration" }, Summary = "LoadIndividualUserRegistration")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entIndividualRegistration))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadIndividualUserRegistration(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("IndividualRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new IndividualRegistrastionLoginService.IndividualRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entIndividualRegistration lentIndividualRegistration = await client1.LoadIndividualUserRegistrationAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentIndividualRegistration));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("ValidateIndividualUserRegistrationOTP")]
        [SwaggerOperation(Tags = new[] { "IndividualOTPPassword" }, Summary = "ValidateIndividualUserRegistrationOTP")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entIndividualUser))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ValidateIndividualUserRegistrationOTP(entLongStringData aentLongStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("IndividualRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new IndividualRegistrastionLoginService.IndividualRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entIndividualUser lentIndividualUser = await client1.ValidateIndividualUserRegistrationOTPAsync(aentLongStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentIndividualUser));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }
        [HttpPost]
        [Route("VerifyIndividualUserOTPForLogin")]
        [SwaggerOperation(Tags = new[] { "IndividualOTPPassword" }, Summary = "VerifyIndividualUserOTPForLogin")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData3))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> VerifyIndividualUserOTPForLogin(entStringData3 aentStringData3)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("IndividualRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new IndividualRegistrastionLoginService.IndividualRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entIndividualUser lentIndividualUser = await client1.VerifyIndividualUserOTPForLoginAsync(aentStringData3, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentIndividualUser));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("IndividualUserPasswordCreation")]
        [SwaggerOperation(Tags = new[] { "IndividualOTPPassword" }, Summary = "IndividualUserPasswordCreation")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> IndividualUserPasswordCreation(entPasswordCreation aentCommonparam)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("IndividualRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new IndividualRegistrastionLoginService.IndividualRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entStringData lentStringData = await client1.IndividualUserPasswordCreationAsync(aentCommonparam, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStringData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        ///// Login
        ///
        [HttpPost]
        [Route("ValidateIndividualUserNameforLogin")]
        [SwaggerOperation(Tags = new[] { "IndividualUserLogin" }, Summary = "ValidateIndividualUserNameforLogin")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ValidateIndividualUserNameforLogin(entStringData aentStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("IndividualRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new IndividualRegistrastionLoginService.IndividualRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entStringData lentStringData = await client1.ValidateIndividualUserNameforLoginAsync(aentStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStringData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        [HttpPost]
        [Route("ValidateIndividualUserNamePasswordforLogin")]
        [SwaggerOperation(Tags = new[] { "IndividualUserLogin" }, Summary = "ValidateIndividualUserNamePasswordforLogin")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ValidateIndividualUserNamePasswordforLogin(entStringData3 aentStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("IndividualRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new IndividualRegistrastionLoginService.IndividualRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entStringData lentStringData = await client1.ValidateIndividualUserNamePasswordforLoginAsync(aentStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStringData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("ValidateIndividualCaptchaandLogin")]
        [SwaggerOperation(Tags = new[] { "IndividualUserLogin" }, Summary = "ValidateIndividualCaptchaandLogin")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ValidateIndividualCaptchaandLogin(entStringData3 aentStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("IndividualRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new IndividualRegistrastionLoginService.IndividualRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entStringData lentStringData3 = await client1.ValidateIndividualCaptchaandLoginAsync(aentStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStringData3));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("AuthenticateIndividualUserwithCaptcha")]
        [SwaggerOperation(Tags = new[] { "IndividualUserLogin" }, Summary = "AuthenticateIndividualUserwithCaptcha")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entIndividualUser))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> AuthenticateIndividualUserwithCaptcha(entPortalLogin aentStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("IndividualRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new IndividualRegistrastionLoginService.IndividualRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entIndividualUser lentStringData3 = await client1.AuthenticateIndividualUserwithCaptchaAsync(aentStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStringData3));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("ValidateIndividual2FAOTP")]
        [SwaggerOperation(Tags = new[] { "IndividualUserLogin" }, Summary = "ValidateIndividual2FAOTP")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entIndividualUser))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ValidateIndividual2FAOTP(entLongStringData aentStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("IndividualRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new IndividualRegistrastionLoginService.IndividualRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entIndividualUser lentIndividualUser = await client1.ValidateIndividual2FAOTPAsync(aentStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentIndividualUser));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("CheckIfUserEmailAlreadyExists")]
        [SwaggerOperation(Tags = new[] { "IndividualUserLogin" }, Summary = "CheckIfUserEmailAlreadyExists")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CheckIfUserEmailAlreadyExists(entStringData aentStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("IndividualRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new IndividualRegistrastionLoginService.IndividualRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entStringData lentIndividualUser = await client1.CheckIfUserEmailAlreadyExistsAsync(aentStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentIndividualUser));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("CheckIfUserMobileAlreadyExists")]
        [SwaggerOperation(Tags = new[] { "IndividualUserLogin" }, Summary = "CheckIfUserMobileAlreadyExists")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CheckIfUserMobileAlreadyExists(entStringData aentStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("IndividualRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new IndividualRegistrastionLoginService.IndividualRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entStringData lentIndividualUser = await client1.CheckIfUserMobileAlreadyExistsAsync(aentStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentIndividualUser));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("SubmitIndividualUserRegistration")]
        [SwaggerOperation(Tags = new[] { "IndividualUserRegistration" }, Summary = "SubmitIndividualUserRegistration")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entIndividualUser))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SubmitIndividualUserRegistration(entIndividualUser aentIndividualUser)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("IndividualRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new IndividualRegistrastionLoginService.IndividualRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entIndividualUser lentIndividualUser = await client1.SubmitIndividualUserRegistrationAsync(aentIndividualUser, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentIndividualUser));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("SentForgetOTpforgetPassword")]
        [SwaggerOperation(Tags = new[] { "IndividualUserLogin" }, Summary = "SentForgetOTpforgetPassword")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entLongData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SentForgetOTpforgetPassword(entStringData aentStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("IndividualRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new IndividualRegistrastionLoginService.IndividualRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entLongData lentLongData = await client1.SentForgetOTpforgetPasswordAsync(aentStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentLongData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("ValidateIndividualUserLoginPassworsdOTP")]
        [SwaggerOperation(Tags = new[] { "IndividualUserLogin" }, Summary = "ValidateIndividualUserLoginPassworsdOTP")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entIndividualUser))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ValidateIndividualUserLoginPassworsdOTP(entLongStringData aentStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("IndividualRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new IndividualRegistrastionLoginService.IndividualRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entIndividualUser lentIndividualUser = await client1.ValidateIndividualUserRegistrationOTPAsync(aentStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentIndividualUser));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("IndividualUserResetPasswordCreation")]
        [SwaggerOperation(Tags = new[] { "IndividualUserLogin" }, Summary = "IndividualUserResetPasswordCreation")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> IndividualUserResetPasswordCreation(entPasswordCreation aentStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("IndividualRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new IndividualRegistrastionLoginService.IndividualRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entStringData lentStringData = await client1.IndividualUserPasswordCreationAsync(aentStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStringData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("ResentOTPforIndividualUser")]
        [SwaggerOperation(Tags = new[] { "IndividualOTPPassword" }, Summary = "ResentOTPforIndividualUser")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entLongData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ResentOTPforIndividualUser(entStringData aentStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("IndividualRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new IndividualRegistrastionLoginService.IndividualRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entLongData lentLongData = await client1.ResentOTPforIndividualUserAsync(aentStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentLongData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("Resent2FACodeforIndividualUser")]
        [SwaggerOperation(Tags = new[] { "IndividualUserLogin" }, Summary = "Resent2FACodeforIndividualUser")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entLongData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> Resent2FACodeforIndividualUser(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("IndividualRegistraionLoginServiceEndPoint"))
                {
                    var client1 = new IndividualRegistrastionLoginService.IndividualRegistrastionLoginServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entLongData lentLongData = await client1.Resent2FACodeforIndividualUserAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentLongData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }
    }
}


