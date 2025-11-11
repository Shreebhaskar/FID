using ApplicationEntity;
using Galaxy.APIUtility;
using Google.Protobuf.WellKnownTypes;
using ITGCommonServiceContract;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using IndividualEntityService;

namespace ExternalPortalAPI
{


    [ApiController]
    [Route("ExternalPortal/IndividualUser")]
    public class IndividualController : ControllerBase
    {
        private readonly IHttpContextAccessor _context;
        private readonly string Token;
        private gRPCMetadata gRPCMetadata;
        public const string ADMINSERVICE_ENDPOINT = "";
        public IndividualController(IHttpContextAccessor context)
        {
            Token = context.HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            this.gRPCMetadata = new gRPCMetadata(Token);
        }

        #region MyProfile

        #region GetIndividualUserInitialData

        [HttpGet]
        [Route("GetIndividualUserInitialData")]
        [SwaggerOperation(Tags = new[] { "IndividualUser" }, Summary = "GetIndividualUserInitialData")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDDLData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> GetIndividualUserInitialData()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("IndividualProfileServiceEndPoint"))
                {
                    var client1 = new IndividualProfileService.IndividualProfileServiceClient(channel1);
                    Empty empty = new Empty();
                   // entDDLData lentDDLData = new entDDLData();
                   entDDLData lentDDLData= await client1.GetIndividualUserInitialDataAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentDDLData));
                }
            }
            catch (Exception ex)    
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }
        #endregion

        #region OpenIndividualUser

        [HttpPost]
        [Route("OpenIndividualUser")]
        [SwaggerOperation(Tags = new[] { "IndividualUser" }, Summary = "OpenIndividualUser")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entIndividualUser))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenIndividualUser(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("IndividualProfileServiceEndPoint"))
                {
                    var client1 = new IndividualProfileService.IndividualProfileServiceClient(channel1);
                    // entIndividualUser lentEmployerAgentLink= new entIndividualUser();
                    entIndividualUser lentIndividualUser = await client1.OpenIndividualUserAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentIndividualUser));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region SaveIndividualUser
        [HttpPost]
        [Route("SaveIndividualUser")]
        [SwaggerOperation(Tags = new[] { "IndividualUser" }, Summary = "SaveIndividualUser")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entIndividualUser))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveIndividualUser(entIndividualUser aentIndividualUser)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("IndividualProfileServiceEndPoint"))
                {
                    var client1 = new IndividualProfileService.IndividualProfileServiceClient(channel1);
                    Empty empty = new Empty();
                   // entIndividualUser lentEmployerAgentLink = new entIndividualUser();
                     entIndividualUser lentIndividualUser = await client1.SaveIndividualUserAsync(aentIndividualUser, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentIndividualUser));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
               
            }
        }
        #endregion

        #region SaveIndividualUserProfile

        [HttpPost]
        [Route("SaveIndividualUserProfile")]
        [SwaggerOperation(Tags = new[] { "IndividualUser" }, Summary = "SaveIndividualUserProfile")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entIndividualUser))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveIndividualUserProfile(entIndividualUser aentIndividualUser)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("IndividualProfileServiceEndPoint"))
                {
                    var client1 = new IndividualProfileService.IndividualProfileServiceClient(channel1);
                    entIndividualUser lentIndividualUser = new entIndividualUser();
                    lentIndividualUser = await client1.SaveIndividualUserProfileAsync(aentIndividualUser, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentIndividualUser));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region SendOTPToIndividualUserContactNo
        [HttpPost]
        [Route("SendOTPToIndividualUserContactNo")]
        [SwaggerOperation(Tags = new[] { "IndividualUser" }, Summary = "SendOTPToIndividualUserContactNo")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entLongData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SendOTPToIndividualUserContactNo(entIndividualUser aentIndividualUser)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("IndividualProfileServiceEndPoint"))
                {
                    var client1 = new IndividualProfileService.IndividualProfileServiceClient(channel1);
                    Empty empty = new Empty();
                    // entIndividualUser lentIndividualUser = new entIndividualUser();
                    entLongData lentLongData = await client1.SendOTPToIndividualUserContactNoAsync(aentIndividualUser, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentLongData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));

            }
        }
        #endregion

        #region VerifyOTPforIndividualUserContactNO

        [HttpPost]
        [Route("VerifyOTPforIndividualUserContactNO")]
        [SwaggerOperation(Tags = new[] { "IndividualUser" }, Summary = "VerifyOTPforIndividualUserContactNO")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entIndividualUser))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> VerifyOTPforIndividualUserContactNO(entLongStringData aentLongStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("IndividualProfileServiceEndPoint"))
                {
                    var client1 = new IndividualProfileService.IndividualProfileServiceClient(channel1);
                    Empty empty = new Empty();
                    //entIndividualUser lentIndividualUser=new entIndividualUser();
                    entIndividualUser lentIndividualUser = await client1.VerifyOTPforIndividualUserContactNOAsync(aentLongStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentIndividualUser));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }
        #endregion

        #region ChangePasswordForIndividualUser
        [HttpPost]
        [Route("ChangePasswordForIndividualUser")]
        [SwaggerOperation(Tags = new[] { "IndividualUser" }, Summary = "ChangePasswordForIndividualUser")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entIndividualUser))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ChangePasswordForIndividualUser(entIndividualUser aentIndividualUser)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("IndividualProfileServiceEndPoint"))
                {
                    var client1 = new IndividualProfileService.IndividualProfileServiceClient(channel1);
                    Empty empty = new Empty();
                    // entIndividualUser lentIndividualUser = new entIndividualUser();
                    entIndividualUser lentIndividualUser = await client1.ChangePasswordForIndividualUserAsync(aentIndividualUser, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentIndividualUser));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));

            }
        }
        #endregion

        #region ResetPasswordForIndividualUser
        [HttpPost]
        [Route("ResetPasswordForIndividualUser")]
        [SwaggerOperation(Tags = new[] { "IndividualUser" }, Summary = "ResetPasswordForIndividualUser")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entIndividualUser))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ResetPasswordForIndividualUser(entIndividualUser aentIndividualUser)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("IndividualProfileServiceEndPoint"))
                {
                    var client1 = new IndividualProfileService.IndividualProfileServiceClient(channel1);
                    Empty empty = new Empty();
                    // entIndividualUser lentIndividualUser = new entIndividualUser();
                    entIndividualUser lentIndividualUser = await client1.ResetPasswordForIndividualUserAsync(aentIndividualUser, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentIndividualUser));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));

            }
        }
        #endregion

        #endregion









    }

}
