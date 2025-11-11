using ApplicationEntity;
using Galaxy.APIUtility;
using Google.Protobuf.WellKnownTypes;
using ITGCommonServiceContract;
using Master.Entity;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using InstitutionEntityService;

namespace ExternalPortalAPI
{
    [ApiController]
    [Route("ExternalPortal/Institution")]
    public class InstitutionController : ControllerBase
    {
        private readonly IHttpContextAccessor _context;
        private readonly string Token;
        private gRPCMetadata gRPCMetadata;
        public const string ADMINSERVICE_ENDPOINT = "";
        public InstitutionController(IHttpContextAccessor context)
        {
            Token = context.HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            this.gRPCMetadata = new gRPCMetadata(Token);
        }

        #region InstitutionContact

        #region GetInstitutionContactInitialData

        [HttpGet]
        [Route("GetInstitutionContactInitialData")]
        [SwaggerOperation(Tags = new[] { "Institution/Contact" }, Summary = "GetInstitutionContactInitialData")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDDLData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> GetInstitutionContactInitialData()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionConatctServiceEndPoint"))
                {
                    var client1 = new InstitutionContactService.InstitutionContactServiceClient(channel1);
                    Empty empty = new Empty();
                    entDDLData lentDDLData = await client1.GetInstitutionContactInitialDataAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentDDLData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region CreateNewInstitutionContactSearch

        [HttpGet]
        [Route("CreateNewInstitutionContactSearch")]
        [SwaggerOperation(Tags = new[] { "Institution/Contact" }, Summary = "CreateNewInstitutionContactSearch")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entInstitutionContactsSearch))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewInstitutionContactSearch()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionConatctServiceEndPoint"))
                {
                    var client1 = new InstitutionContactService.InstitutionContactServiceClient(channel1);
                    Empty empty = new Empty();
                    entInstitutionContactsSearch lentInstitutionContactsSearch = await client1.CreateNewInstitutionContactSearchAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentInstitutionContactsSearch));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region SearchInstitutionContact

        [HttpPost]
        [Route("SearchInstitutionContact")]
        [SwaggerOperation(Tags = new[] { "Institution/Contact" }, Summary = "SearchInstitutionContact")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entInstitutionContactsSearchResult))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SearchInstitutionContact(entInstitutionContactsSearch aentInstitutionContactsSearch)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionConatctServiceEndPoint"))
                {
                    var client1 = new InstitutionContactService.InstitutionContactServiceClient(channel1);
                    entInstitutionContactsSearchResult lentInstitutionContactsSearchResult = await client1.SearchInstitutionContactAsync(aentInstitutionContactsSearch, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentInstitutionContactsSearchResult));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region CreateNewInstitutionContact

        [HttpGet]
        [Route("CreateNewInstitutionContact")]
        [SwaggerOperation(Tags = new[] { "Institution/Contact" }, Summary = "CreateNewInstitutionContact")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entInstitutionContacts))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewInstitutionContact()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionConatctServiceEndPoint"))
                {
                    var client1 = new InstitutionContactService.InstitutionContactServiceClient(channel1);
                    Empty empty = new Empty();
                    entInstitutionContacts lentInstitutionContacts = await client1.CreateNewInstitutionContactAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentInstitutionContacts));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region SaveInstitutionContact

        [HttpPost]
        [Route("SaveInstitutionContact")]
        [SwaggerOperation(Tags = new[] { "Institution/Contact" }, Summary = "SaveInstitutionContact")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entInstitutionContacts))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveInstitutionContact(entInstitutionContacts aentInstitutionContacts)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionConatctServiceEndPoint"))
                {
                    var client1 = new InstitutionContactService.InstitutionContactServiceClient(channel1);
                    entInstitutionContacts lentInstitutionContacts = await client1.SaveInstitutionContactAsync(aentInstitutionContacts, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentInstitutionContacts));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region SaveInstitutionContactProfile

        [HttpPost]
        [Route("SaveInstitutionContactProfile")]
        [SwaggerOperation(Tags = new[] { "Institution/Contact" }, Summary = "SaveInstitutionContactProfile")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entInstitutionContacts))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveInstitutionContactProfile(entInstitutionContacts aentInstitutionContacts)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionConatctServiceEndPoint"))
                {
                    var client1 = new InstitutionContactService.InstitutionContactServiceClient(channel1);
                    entInstitutionContacts lentInstitutionContacts = new entInstitutionContacts();
                    lentInstitutionContacts = await client1.SaveInstitutionContactProfileAsync(aentInstitutionContacts, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentInstitutionContacts));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region OpenInstitutionContact

        [HttpPost]
        [Route("OpenInstitutionContact")]
        [SwaggerOperation(Tags = new[] { "Institution/Contact" }, Summary = "OpenInstitutionContact")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entInstitutionContacts))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenInstitutionContact(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionConatctServiceEndPoint"))
                {
                    var client1 = new InstitutionContactService.InstitutionContactServiceClient(channel1);
                    entInstitutionContacts lentInstitutionContacts = await client1.OpenInstitutionContactAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentInstitutionContacts));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region DeleteInstitutionContact

        [HttpPost]
        [Route("DeleteInstitutionContact")]
        [SwaggerOperation(Tags = new[] { "Institution/Contact" }, Summary = "DeleteInstitutionContact")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entInstitutionContacts))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> DeleteInstitutionContact(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionConatctServiceEndPoint"))
                {
                    var client1 = new InstitutionContactService.InstitutionContactServiceClient(channel1);
                    entInstitutionContacts lentInstitutionContacts = await client1.DeleteInstitutionContactAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentInstitutionContacts));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region ChangeInstitutionContactPassword

        [HttpPost]
        [Route("ChangeInstitutionContactPassword")]
        [SwaggerOperation(Tags = new[] { "Institution/Contact" }, Summary = "ChangeInstitutionContactPassword")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entInstitutionContacts))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ChangeInstitutionContactPassword(entInstitutionContacts aentInstitutionContacts)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionConatctServiceEndPoint"))
                {
                    var client1 = new InstitutionContactService.InstitutionContactServiceClient(channel1);
                    entInstitutionContacts lentInstitutionContacts = new entInstitutionContacts();
                    //entDDLData lentDDLData = await client1.SaveInstitutionContact(aentInstitutionContacts, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentInstitutionContacts));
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
        [Route("InstitutionSendOTPToContactNo")]
        [SwaggerOperation(Tags = new[] { "Institution/Contact" }, Summary = "InstitutionSendOTPToContactNo")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entInstitutionContacts))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SendOTPToContactNo(entInstitutionContacts aentInstitutionContacts)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionConatctServiceEndPoint"))
                {
                    var client1 = new InstitutionContactService.InstitutionContactServiceClient(channel1);
                    entInstitutionContacts lentInstitutionContacts = new entInstitutionContacts();
                    //entDDLData lentDDLData = await client1.SaveInstitutionContact(aentInstitutionContacts, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentInstitutionContacts));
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
        [Route("InstitutionVerifyOTPforContactNO")]
        [SwaggerOperation(Tags = new[] { "Institution/Contact" }, Summary = "InstitutionVerifyOTPforContactNO")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entInstitutionContacts))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> VerifyOTPforContactNO(entInstitutionContacts aentInstitutionContacts)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionConatctServiceEndPoint"))
                {
                    var client1 = new InstitutionContactService.InstitutionContactServiceClient(channel1);
                    entInstitutionContacts lentInstitutionContacts = new entInstitutionContacts();
                    //entDDLData lentDDLData = await client1.SaveInstitutionContact(aentInstitutionContacts, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentInstitutionContacts));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #endregion

        #region Institution Profile

        #region GetInstitutionInitialData

        [HttpGet]
        [Route("GetInstitutionInitialData")]
        [SwaggerOperation(Tags = new[] { "Institution" }, Summary = "GetInstitutionInitialData")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDDLData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> GetInstitutionInitialData()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionCompanyProfileServiceEndPoint"))
                {
                    var client1 = new InstitutionCompanyProfileService.InstitutionCompanyProfileServiceClient(channel1);
                    Empty empty = new Empty();
                    entDDLData lentDDLData = await client1.GetInstitutionInitialDataAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentDDLData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region SaveInstitution

        [HttpPost]
        [Route("SaveInstitution")]
        [SwaggerOperation(Tags = new[] { "Institution" }, Summary = "SaveInstitution")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entInstitution))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveInstitution(entInstitution aentInstitution)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionCompanyProfileServiceEndPoint"))
                {
                    var client1 = new InstitutionCompanyProfileService.InstitutionCompanyProfileServiceClient(channel1);
                    entInstitution lentInstitution = await client1.SaveInstitutionAsync(aentInstitution, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentInstitution));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region OpenInstitutionWithChilds

        [HttpPost]
        [Route("OpenInstitutionWithChilds")]
        [SwaggerOperation(Tags = new[] { "Institution" }, Summary = "OpenInstitutionWithChilds")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entInstitution))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenInstitutionWithChilds(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionCompanyProfileServiceEndPoint"))
                {
                    var client1 = new InstitutionCompanyProfileService.InstitutionCompanyProfileServiceClient(channel1);
                    entInstitution lentInstitution = await client1.OpenInstitutionWithChildsAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentInstitution));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region ViewInstitutionDocuemnt

        [HttpPost]
        [Route("ViewInstitutionDocument")]
        [SwaggerOperation(Tags = new[] { "Institution" }, Summary = "ViewInstitutionDocument")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ViewInstitutionDocument(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionCompanyProfileServiceEndPoint"))
                {
                    var client1 = new InstitutionCompanyProfileService.InstitutionCompanyProfileServiceClient(channel1);
                    Empty empty = new Empty();
                    entByteData Response = await client1.ViewInstitutionDocumentAsync(aentLongData, gRPCMetadata.metadata);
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

        #region UploadInstitutionLogo

        [HttpPost]
        [Route("UploadInstitutionLogo")]
        [SwaggerOperation(Tags = new[] { "Institution" }, Summary = "UploadInstitutionLogo")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entInstitution))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> UploadInstitutionLogo(entInstitution aentInstitution)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionCompanyProfileServiceEndPoint"))
                {
                    var client1 = new InstitutionCompanyProfileService.InstitutionCompanyProfileServiceClient(channel1);
                    entInstitution lentInstitution = await client1.UploadInstitutionLogoAsync(aentInstitution, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentInstitution));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region SaveInstitutionAddress

        [HttpPost]
        [Route("SaveInstitutionAddress")]
        [SwaggerOperation(Tags = new[] { "Institution" }, Summary = "SaveInstitutionAddress")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entInstitution))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveInstitutionAddress(entInstitution aentInstitution)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionCompanyProfileServiceEndPoint"))
                {
                    var client1 = new InstitutionCompanyProfileService.InstitutionCompanyProfileServiceClient(channel1);
                    entInstitution lentInstitution = await client1.SaveInstitutionAddressAsync(aentInstitution, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentInstitution));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region LoadInstitutionDocuemnt

        [HttpPost]
        [Route("LoadInstitutionDocuemnt")]
        [SwaggerOperation(Tags = new[] { "Institution" }, Summary = "LoadInstitutionDocuemnt")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entInstitutionDocuments))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadInstitutionDocuemnt(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionCompanyProfileServiceEndPoint"))
                {
                    var client1 = new InstitutionCompanyProfileService.InstitutionCompanyProfileServiceClient(channel1);
                    Empty empty = new Empty();
                    entInstitutionDocuments Response = await client1.LoadInstitutionDocumentAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(Response));

                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region SaveInstitutionDocuemnt

        [HttpPost]
        [Route("SaveInstitutionDocuemnt")]
        [SwaggerOperation(Tags = new[] { "Institution" }, Summary = "SaveInstitutionDocuemnt")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entInstitutionDocuments))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveInstitutionDocuemnt(entInstitutionDocuments aentInstitutionDocuments)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionCompanyProfileServiceEndPoint"))
                {
                    var client1 = new InstitutionCompanyProfileService.InstitutionCompanyProfileServiceClient(channel1);
                    Empty empty = new Empty();
                    entInstitutionDocuments Response = await client1.UploadSingleDocumentAsync(aentInstitutionDocuments, gRPCMetadata.metadata);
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

        #region VerifyOTPforInstitutionContactNO

        [HttpPost]
        [Route("VerifyOTPforInstitutionContactNO")]
        [SwaggerOperation(Tags = new[] { "Institution/Contact" }, Summary = "VerifyOTPforInstitutionContactNO")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entInstitutionContacts))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> VerifyOTPforInstitutionContactNO(entLongStringData aentLongStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionProfileServiceEndPoint"))
                {
                    var client1 = new InstitutionProfileService.InstitutionProfileServiceClient(channel1);
                    Empty empty = new Empty();
                    entInstitutionContacts lentInstitutionContacts = await client1.VerifyOTPforInstitutionContactNOAsync(aentLongStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentInstitutionContacts));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region SendOTPToInstitutionConatctNo
        [HttpPost]
        [Route("SendOTPToInstitutionConatctNo")]
        [SwaggerOperation(Tags = new[] { "Institution/Contact" }, Summary = "SendOTPToInstitutionConatctNo")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entLongData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SendOTPToInstitutionConatctNo(entInstitutionContacts aentInstitutionContacts)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionProfileServiceEndPoint"))
                {
                    var client1 = new InstitutionProfileService.InstitutionProfileServiceClient(channel1);
                    entLongData lentLongData = await client1.SendOTPToInstitutionConatctNoAsync(aentInstitutionContacts, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentLongData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));

            }
        }

        #endregion

        #region ChangePasswordForInstitutionContact
        [HttpPost]
        [Route("ChangePasswordForInstitutionContact")]
        [SwaggerOperation(Tags = new[] { "Institution/Contact" }, Summary = "ChangePasswordForInstitutionContact")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ChangePasswordForInstitutionContact(entInstitutionContacts aentInstitutionContacts)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionProfileServiceEndPoint"))
                {
                    var client1 = new InstitutionProfileService.InstitutionProfileServiceClient(channel1);
                    entInstitutionContacts lentInstitutionContacts = await client1.ChangePasswordForInstitutionContactAsync(aentInstitutionContacts, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentInstitutionContacts));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region ResetPasswordForInstitutionContacts
        [HttpPost]
        [Route("ResetPasswordForInstitutionContacts")]
        [SwaggerOperation(Tags = new[] { "Institution/Contact" }, Summary = "ResetPasswordForInstitutionContacts")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entInstitutionContacts))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ResetPasswordForInstitutionContacts(entInstitutionContacts aentInstitutionContacts)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionProfileServiceEndPoint"))
                {
                    var client1 = new InstitutionProfileService.InstitutionProfileServiceClient(channel1);

                    entInstitutionContacts lentInstitutionContacts = await client1.ResetPasswordForInstitutionContactsAsync(aentInstitutionContacts, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentInstitutionContacts));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region CreateStudyPermitStatus

        [HttpPost]
        [Route("CreateStudyPermitStatus")]
        [SwaggerOperation(Tags = new[] { "Institution" }, Summary = "CreateStudyPermitStatus")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStudentPermitStatus))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateStudyPermitStatus(entStringData aentStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionConatctServiceEndPoint"))
                {
                    var client1 = new InstitutionContactService.InstitutionContactServiceClient(channel1);
                    Empty empty = new Empty();
                    entStudentPermitStatus lentStudentPermitStatus = await client1.CreateStudyPermitStatusAsync(aentStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStudentPermitStatus));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region SaveStudyPermitStatus

        [HttpPost]
        [Route("SaveStudyPermitStatus")]
        [SwaggerOperation(Tags = new[] { "Institution" }, Summary = "SaveStudyPermitStatus")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStudentPermitStatus))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveStudyPermitStatus(entStudentPermitStatus aentStudentPermitStatus)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionConatctServiceEndPoint"))
                {
                    var client1 = new InstitutionContactService.InstitutionContactServiceClient(channel1);
                    entStudentPermitStatus lentStudentPermitStatus = await client1.SaveStudyPermitStatusAsync(aentStudentPermitStatus, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStudentPermitStatus));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region OpenStudyPermitStatus

        [HttpPost]
        [Route("OpenStudyPermitStatus")]
        [SwaggerOperation(Tags = new[] { "Institution" }, Summary = "OpenStudyPermitStatus")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStudentPermitStatus))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenStudyPermitStatus(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("InstitutionConatctServiceEndPoint"))
                {
                    var client1 = new InstitutionContactService.InstitutionContactServiceClient(channel1);
                    entStudentPermitStatus lentStudentPermitStatus = await client1.OpenStudyPermitStatusAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStudentPermitStatus));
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
