using ApplicationEntity;
using Galaxy.APIUtility;
using Google.Protobuf.WellKnownTypes;
using ITGCommonServiceContract;
using Master.Entity;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using EmbassyEntityService;

namespace ExternalPortalAPI
{
    [ApiController]
    [Route("ExternalPortal/Embassy")]
    public class EmbassyController : ControllerBase
    {
        private readonly IHttpContextAccessor _context;
        private readonly string Token;
        private gRPCMetadata gRPCMetadata;
        public const string ADMINSERVICE_ENDPOINT = "";
        public EmbassyController(IHttpContextAccessor context)
        {
            Token = context.HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            this.gRPCMetadata = new gRPCMetadata(Token);
        }

        #region EmbassyContact

        #region GetEmbassyContactInitialData

        [HttpGet]
        [Route("GetEmbassyContactInitialData")]
        [SwaggerOperation(Tags = new[] { "Embassy/Contact" }, Summary = "GetEmbassyContactInitialData")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDDLData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> GetEmbassyContactInitialData()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmbassyConatctServiceEndPoint"))
                {
                    var client1 = new EmbassyContactService.EmbassyContactServiceClient(channel1);
                    Empty empty = new Empty();
                    entDDLData lentDDLData = await client1.GetEmbassyContactInitialDataAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentDDLData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region CreateNewEmbassyContactSearch

        [HttpGet]
        [Route("CreateNewEmbassyContactSearch")]
        [SwaggerOperation(Tags = new[] { "Embassy/Contact" }, Summary = "CreateNewEmbassyContactSearch")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmbassyContactsSearch))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewEmbassyContactSearch()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmbassyConatctServiceEndPoint"))
                {
                    var client1 = new EmbassyContactService.EmbassyContactServiceClient(channel1);
                    Empty empty = new Empty();
                    entEmbassyContactsSearch lentEmbassyContactsSearch = await client1.CreateNewEmbassyContactSearchAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmbassyContactsSearch));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region SearchEmbassyContact

        [HttpPost]
        [Route("SearchEmbassyContact")]
        [SwaggerOperation(Tags = new[] { "Embassy/Contact" }, Summary = "SearchEmbassyContact")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmbassyContactsSearchResult))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SearchEmbassyContact(entEmbassyContactsSearch aentEmbassyContactsSearch)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmbassyConatctServiceEndPoint"))
                {
                    var client1 = new EmbassyContactService.EmbassyContactServiceClient(channel1);
                    entEmbassyContactsSearchResult lentEmbassyContactsSearchResult = await client1.SearchEmbassyContactAsync(aentEmbassyContactsSearch, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmbassyContactsSearchResult));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region CreateNewEmbassyContact

        [HttpGet]
        [Route("CreateNewEmbassyContact")]
        [SwaggerOperation(Tags = new[] { "Embassy/Contact" }, Summary = "CreateNewEmbassyContact")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmbassyContacts))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewEmbassyContact()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmbassyConatctServiceEndPoint"))
                {
                    var client1 = new EmbassyContactService.EmbassyContactServiceClient(channel1);
                    Empty empty = new Empty();
                    entEmbassyContacts lentEmbassyContacts = await client1.CreateNewEmbassyContactAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmbassyContacts));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region SaveEmbassyContact

        [HttpPost]
        [Route("SaveEmbassyContact")]
        [SwaggerOperation(Tags = new[] { "Embassy/Contact" }, Summary = "SaveEmbassyContact")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmbassyContacts))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveEmbassyContact(entEmbassyContacts aentEmbassyContacts)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmbassyConatctServiceEndPoint"))
                {
                    var client1 = new EmbassyContactService.EmbassyContactServiceClient(channel1);
                    entEmbassyContacts lentEmbassyContacts = await client1.SaveEmbassyContactAsync(aentEmbassyContacts, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmbassyContacts));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region SaveEmbassyContactProfile

        [HttpPost]
        [Route("SaveEmbassyContactProfile")]
        [SwaggerOperation(Tags = new[] { "Embassy/Contact" }, Summary = "SaveEmbassyContactProfile")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmbassyContacts))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveEmbassyContactProfile(entEmbassyContacts aentEmbassyContacts)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmbassyConatctServiceEndPoint"))
                {
                    var client1 = new EmbassyContactService.EmbassyContactServiceClient(channel1);
                    entEmbassyContacts lentEmbassyContacts = new entEmbassyContacts();
                    lentEmbassyContacts = await client1.SaveEmbassyContactProfileAsync(aentEmbassyContacts, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmbassyContacts));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region OpenEmbassyContact

        [HttpPost]
        [Route("OpenEmbassyContact")]
        [SwaggerOperation(Tags = new[] { "Embassy/Contact" }, Summary = "OpenEmbassyContact")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmbassyContacts))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenEmbassyContact(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmbassyConatctServiceEndPoint"))
                {
                    var client1 = new EmbassyContactService.EmbassyContactServiceClient(channel1);
                    entEmbassyContacts lentEmbassyContacts = await client1.OpenEmbassyContactAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmbassyContacts));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region DeleteEmbassyContact

        [HttpPost]
        [Route("DeleteEmbassyContact")]
        [SwaggerOperation(Tags = new[] { "Embassy/Contact" }, Summary = "DeleteEmbassyContact")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmbassyContacts))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> DeleteEmbassyContact(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmbassyConatctServiceEndPoint"))
                {
                    var client1 = new EmbassyContactService.EmbassyContactServiceClient(channel1);
                    entEmbassyContacts lentEmbassyContacts = await client1.DeleteEmbassyContactAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmbassyContacts));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region ChangeEmbassyContactPassword

        [HttpPost]
        [Route("ChangeEmbassyContactPassword")]
        [SwaggerOperation(Tags = new[] { "Embassy/Contact" }, Summary = "ChangeEmbassyContactPassword")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmbassyContacts))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ChangeEmbassyContactPassword(entEmbassyContacts aentEmbassyContacts)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmbassyConatctServiceEndPoint"))
                {
                    var client1 = new EmbassyContactService.EmbassyContactServiceClient(channel1);
                    entEmbassyContacts lentEmbassyContacts = new entEmbassyContacts();
                    //entDDLData lentDDLData = await client1.SaveEmbassyContact(aentEmbassyContacts, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmbassyContacts));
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
        [Route("EmbassySendOTPToContactNo")]
        [SwaggerOperation(Tags = new[] { "Embassy/Contact" }, Summary = "EmbassySendOTPToContactNo")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmbassyContacts))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SendOTPToContactNo(entEmbassyContacts aentEmbassyContacts)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmbassyConatctServiceEndPoint"))
                {
                    var client1 = new EmbassyContactService.EmbassyContactServiceClient(channel1);
                    entEmbassyContacts lentEmbassyContacts = new entEmbassyContacts();
                    //entDDLData lentDDLData = await client1.SaveEmbassyContact(aentEmbassyContacts, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmbassyContacts));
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
        [Route("EmbassyVerifyOTPforContactNO")]
        [SwaggerOperation(Tags = new[] { "Embassy/Contact" }, Summary = "EmbassyVerifyOTPforContactNO")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmbassyContacts))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> VerifyOTPforContactNO(entEmbassyContacts aentEmbassyContacts)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmbassyConatctServiceEndPoint"))
                {
                    var client1 = new EmbassyContactService.EmbassyContactServiceClient(channel1);
                    entEmbassyContacts lentEmbassyContacts = new entEmbassyContacts();
                    //entDDLData lentDDLData = await client1.SaveEmbassyContact(aentEmbassyContacts, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmbassyContacts));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #endregion

        #region Embassy Profile

        #region GetEmbassyInitialData

        [HttpGet]
        [Route("GetEmbassyInitialData")]
        [SwaggerOperation(Tags = new[] { "Embassy" }, Summary = "GetEmbassyInitialData")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDDLData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> GetEmbassyInitialData()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmbassyCompanyProfileServiceEndPoint"))
                {
                    var client1 = new EmbassyCompanyProfileService.EmbassyCompanyProfileServiceClient(channel1);
                    Empty empty = new Empty();
                    entDDLData lentDDLData = await client1.GetEmbassyInitialDataAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentDDLData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region SaveEmbassy

        [HttpPost]
        [Route("SaveEmbassy")]
        [SwaggerOperation(Tags = new[] { "Embassy" }, Summary = "SaveEmbassy")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmbassy))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveEmbassy(entEmbassy aentEmbassy)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmbassyCompanyProfileServiceEndPoint"))
                {
                    var client1 = new EmbassyCompanyProfileService.EmbassyCompanyProfileServiceClient(channel1);
                    entEmbassy lentEmbassy = await client1.SaveEmbassyAsync(aentEmbassy, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmbassy));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region OpenEmbassyWithChilds

        [HttpPost]
        [Route("OpenEmbassyWithChilds")]
        [SwaggerOperation(Tags = new[] { "Embassy" }, Summary = "OpenEmbassyWithChilds")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmbassy))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenEmbassyWithChilds(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmbassyCompanyProfileServiceEndPoint"))
                {
                    var client1 = new EmbassyCompanyProfileService.EmbassyCompanyProfileServiceClient(channel1);
                    entEmbassy lentEmbassy = await client1.OpenEmbassyWithChildsAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmbassy));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region ViewEmbassyDocuemnt

        [HttpPost]
        [Route("ViewEmbassyDocument")]
        [SwaggerOperation(Tags = new[] { "Embassy" }, Summary = "ViewEmbassyDocument")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ViewEmbassyDocument(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmbassyCompanyProfileServiceEndPoint"))
                {
                    var client1 = new EmbassyCompanyProfileService.EmbassyCompanyProfileServiceClient(channel1);
                    Empty empty = new Empty();
                    entByteData Response = await client1.ViewEmbassyDocumentAsync(aentLongData, gRPCMetadata.metadata);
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

        #region UploadEmbassyLogo

        [HttpPost]
        [Route("UploadEmbassyLogo")]
        [SwaggerOperation(Tags = new[] { "Embassy" }, Summary = "UploadEmbassyLogo")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmbassy))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> UploadEmbassyLogo(entEmbassy aentEmbassy)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmbassyCompanyProfileServiceEndPoint"))
                {
                    var client1 = new EmbassyCompanyProfileService.EmbassyCompanyProfileServiceClient(channel1);
                    entEmbassy lentEmbassy = await client1.UploadEmbassyLogoAsync(aentEmbassy, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmbassy));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region SaveEmbassyAddress

        [HttpPost]
        [Route("SaveEmbassyAddress")]
        [SwaggerOperation(Tags = new[] { "Embassy" }, Summary = "SaveEmbassyAddress")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmbassy))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveEmbassyAddress(entEmbassy aentEmbassy)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmbassyCompanyProfileServiceEndPoint"))
                {
                    var client1 = new EmbassyCompanyProfileService.EmbassyCompanyProfileServiceClient(channel1);
                    entEmbassy lentEmbassy = await client1.SaveEmbassyAddressAsync(aentEmbassy, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmbassy));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region LoadEmbassyDocuemnt

        [HttpPost]
        [Route("LoadEmbassyDocuemnt")]
        [SwaggerOperation(Tags = new[] { "Embassy" }, Summary = "LoadEmbassyDocuemnt")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmbassyDocuments))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadEmbassyDocuemnt(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmbassyCompanyProfileServiceEndPoint"))
                {
                    var client1 = new EmbassyCompanyProfileService.EmbassyCompanyProfileServiceClient(channel1);
                    Empty empty = new Empty();
                    entEmbassyDocuments Response = await client1.LoadEmbassyDocumentAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(Response));

                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region SaveEmbassyDocuemnt

        [HttpPost]
        [Route("SaveEmbassyDocuemnt")]
        [SwaggerOperation(Tags = new[] { "Embassy" }, Summary = "SaveEmbassyDocuemnt")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmbassyDocuments))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveEmbassyDocuemnt(entEmbassyDocuments aentEmbassyDocuments)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmbassyCompanyProfileServiceEndPoint"))
                {
                    var client1 = new EmbassyCompanyProfileService.EmbassyCompanyProfileServiceClient(channel1);
                    Empty empty = new Empty();
                    entEmbassyDocuments Response = await client1.UploadSingleDocumentAsync(aentEmbassyDocuments, gRPCMetadata.metadata);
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

        #region VerifyOTPforEmbassyContactNO

        [HttpPost]
        [Route("VerifyOTPforEmbassyContactNO")]
        [SwaggerOperation(Tags = new[] { "Embassy/Contact" }, Summary = "VerifyOTPforEmbassyContactNO")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmbassyContacts))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> VerifyOTPforEmbassyContactNO(entLongStringData aentLongStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmbassyProfileServiceEndPoint"))
                {
                    var client1 = new EmbassyProfileService.EmbassyProfileServiceClient(channel1);
                    Empty empty = new Empty();
                    entEmbassyContacts lentEmbassyContacts = await client1.VerifyOTPforEmbassyContactNOAsync(aentLongStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmbassyContacts));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region SendOTPToEmbassyConatctNo
        [HttpPost]
        [Route("SendOTPToEmbassyConatctNo")]
        [SwaggerOperation(Tags = new[] { "Embassy/Contact" }, Summary = "SendOTPToEmbassyConatctNo")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entLongData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SendOTPToEmbassyConatctNo(entEmbassyContacts aentEmbassyContacts)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmbassyProfileServiceEndPoint"))
                {
                    var client1 = new EmbassyProfileService.EmbassyProfileServiceClient(channel1);
                    entLongData lentLongData = await client1.SendOTPToEmbassyConatctNoAsync(aentEmbassyContacts, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentLongData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));

            }
        }

        #endregion

        #region ChangePasswordForEmbassyContact
        [HttpPost]
        [Route("ChangePasswordForEmbassyContact")]
        [SwaggerOperation(Tags = new[] { "Embassy/Contact" }, Summary = "ChangePasswordForEmbassyContact")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ChangePasswordForEmbassyContact(entEmbassyContacts aentEmbassyContacts)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmbassyProfileServiceEndPoint"))
                {
                    var client1 = new EmbassyProfileService.EmbassyProfileServiceClient(channel1);
                    entEmbassyContacts lentEmbassyContacts = await client1.ChangePasswordForEmbassyContactAsync(aentEmbassyContacts, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmbassyContacts));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region ResetPasswordForEmbassyContacts
        [HttpPost]
        [Route("ResetPasswordForEmbassyContacts")]
        [SwaggerOperation(Tags = new[] { "Embassy/Contact" }, Summary = "ResetPasswordForEmbassyContacts")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entEmbassyContacts))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ResetPasswordForEmbassyContacts(entEmbassyContacts aentEmbassyContacts)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("EmbassyProfileServiceEndPoint"))
                {
                    var client1 = new EmbassyProfileService.EmbassyProfileServiceClient(channel1);

                    entEmbassyContacts lentEmbassyContacts = await client1.ResetPasswordForEmbassyContactsAsync(aentEmbassyContacts, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentEmbassyContacts));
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
