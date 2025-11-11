using ApplicationEntity;
using CitizenshipApplicationEntityService;
using CommonEntity;
using Galaxy.APIUtility;
using Google.Protobuf.WellKnownTypes;
using ITGCommonServiceContract;
using Microsoft.AspNetCore.Mvc;
using PermitApplicationEntityService;
using ResidencePermitEntityService;
using Swashbuckle.AspNetCore.Annotations;


namespace ExternalPortalAPI
{
    [ApiController]
    [Route("ExternalPortal/PIUplift")]
    public class PIUpliftController : ControllerBase
    {
        private readonly IHttpContextAccessor _context;
        private readonly string Token;
        private gRPCMetadata gRPCMetadata;
        public const string ADMINSERVICE_ENDPOINT = "";
        public PIUpliftController(IHttpContextAccessor context)
        {
            Token = context.HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            this.gRPCMetadata = new gRPCMetadata(Token);
        }


        [HttpGet]
        [Route("GetPIUpliftInitialData")]
        [SwaggerOperation(Tags = new[] { "PIUplift" }, Summary = "GetPIUpliftInitialData")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDDLData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> GetPIUpliftInitialData()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("PIUpliftServiceEndPoint"))
                {
                    var client1 = new PermitApplicationEntityService.PIUpliftService.PIUpliftServiceClient(channel1);
                    Empty empty = new Empty();
                    entDDLData lentDDLData = new entDDLData();
                    lentDDLData = await client1.GetPIUpliftInitialDataAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentDDLData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        [HttpGet]
        [Route("CreatePIUpliftApplicationSearch")]
        [SwaggerOperation(Tags = new[] { "PIUplift" }, Summary = "CreatePIUpliftApplicationSearch")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPIUpliftApplicationSearch))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreatePIUpliftApplicationSearch()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("PIUpliftServiceEndPoint"))
                {
                    var client1 = new PermitApplicationEntityService.PIUpliftService.PIUpliftServiceClient(channel1);
                    Empty empty = new Empty();
                    entPIUpliftApplicationSearch lentPIUpliftApplicationSearch = new entPIUpliftApplicationSearch();
                    lentPIUpliftApplicationSearch = await client1.CreatePIUpliftApplicationSearchAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPIUpliftApplicationSearch));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }



        [HttpPost]
        [Route("SearchPIUpliftApplication")]
        [SwaggerOperation(Tags = new[] { "PIUplift" }, Summary = "SearchPIUpliftApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPIUpliftApplicationSearchResult))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SearchPIUpliftApplication(entPIUpliftApplicationSearch aentPIUpliftApplicationSearch)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("PIUpliftServiceEndPoint"))
                {
                    var client1 = new PermitApplicationEntityService.PIUpliftService.PIUpliftServiceClient(channel1);
                    Empty empty = new Empty();
                    entPIUpliftApplicationSearchResult lentPIUpliftApplicationSearchResult = new entPIUpliftApplicationSearchResult();
                    lentPIUpliftApplicationSearchResult = await client1.SearchPIUpliftApplicationAsync(aentPIUpliftApplicationSearch, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPIUpliftApplicationSearchResult));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("CreatePIUpliftNewPermitApplication")]
        [SwaggerOperation(Tags = new[] { "PIUplift" }, Summary = "CreatePIUpliftNewPermitApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreatePIUpliftNewPermitApplication(entCreateApplicationBasedonQuestionaries aentCreateApplicationBasedonQuestionaries)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("PIUpliftServiceEndPoint"))
                {
                    var client1 = new PermitApplicationEntityService.PIUpliftService.PIUpliftServiceClient(channel1);
                    Empty empty = new Empty();
                    entPermitApplication lentPermitApplication = new entPermitApplication();
                    lentPermitApplication = await client1.CreateNewPermitApplicationAsync(aentCreateApplicationBasedonQuestionaries, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("SavePIUpliftApplicationBasedOnStepNumber")]
        [SwaggerOperation(Tags = new[] { "PIUplift" }, Summary = "SavePIUpliftApplicationBasedOnStepNumber")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SavePIUpliftApplicationBasedOnStepNumber(entPermitApplication aentCreateApplicationBasedonQuestionaries)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("PIUpliftServiceEndPoint"))
                {
                    var client1 = new PermitApplicationEntityService.PIUpliftService.PIUpliftServiceClient(channel1);
                    Empty empty = new Empty();
                    entPermitApplication lentPermitApplication = new entPermitApplication();
                    lentPermitApplication = await client1.SavePermitApplicationBasedOnStepNumberAsync(aentCreateApplicationBasedonQuestionaries, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        [HttpPost]
        [Route("OpenPIUpliftApplication")]
        [SwaggerOperation(Tags = new[] { "PIUplift" }, Summary = "OpenPIUpliftApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenPIUpliftApplication(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("PIUpliftServiceEndPoint"))
                {
                    var client1 = new PermitApplicationEntityService.PIUpliftService.PIUpliftServiceClient(channel1);
                    Empty empty = new Empty();
                    entPermitApplication lentPermitApplication = new entPermitApplication();
                    lentPermitApplication = await client1.OpenPermitApplicationAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        [HttpPost]
        [Route("SubmitPIUpliftApplication")]
        [SwaggerOperation(Tags = new[] { "PIUplift" }, Summary = "SubmitPIUpliftApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SubmitPIUpliftApplication(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("PIUpliftServiceEndPoint"))
                {
                    var client1 = new PermitApplicationEntityService.PIUpliftService.PIUpliftServiceClient(channel1);
                    Empty empty = new Empty();
                    entPermitApplication lentPermitApplication = new entPermitApplication();
                    lentPermitApplication = await client1.SubmitPIUpliftApplicationAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        [HttpPost]
        [Route("PrintPIUpliftApplication")]
        [SwaggerOperation(Tags = new[] { "PIUplift" }, Summary = "PrintPIUpliftApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> PrintPIUpliftApplication(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("PIUpliftServiceEndPoint"))
                {
                    var client1 = new PermitApplicationEntityService.PIUpliftService.PIUpliftServiceClient(channel1);
                    Empty empty = new Empty();
                    entByteData lentByteData = new entByteData();
                    lentByteData = await client1.PrintPIUpliftApplicationAsync(aentLongData, gRPCMetadata.metadata);
                    if (lentByteData.ByteData != null)
                    {
                        MemoryStream ms = new MemoryStream(lentByteData.ByteData.ToByteArray());
                        return await Task.FromResult(new FileStreamResult(ms, "application/pdf"));
                    }
                    return await Task.FromResult(this.GetResponse(lentByteData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("LoadPIUpliftDiclaimerDocumentList")]
        [SwaggerOperation(Tags = new[] { "PIUplift" }, Summary = "LoadPIUpliftDiclaimerDocumentList")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDDLData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadPIUpliftDiclaimerDocumentList(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("PIUpliftServiceEndPoint"))
                {
                    var client1 = new PermitApplicationEntityService.PIUpliftService.PIUpliftServiceClient(channel1);
                    Empty empty = new Empty();
                    entDDLData lentDDLData = new entDDLData();
                    lentDDLData = await client1.LoadPIUpliftDiclaimerDocumentListAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentDDLData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("LoadPIUpliftDocumentBasedonReferenceType")]
        [SwaggerOperation(Tags = new[] { "PIUplift" }, Summary = "LoadPIUpliftDocumentBasedonReferenceType")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPiUpliftApplicationDocumentsList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadPIUpliftDocumentBasedonReferenceType(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("PIUpliftServiceEndPoint"))
                {
                    var client1 = new PermitApplicationEntityService.PIUpliftService.PIUpliftServiceClient(channel1);
                    Empty empty = new Empty();
                    entPiUpliftApplicationDocumentsList lentPiUpliftApplicationDocumentsList = new entPiUpliftApplicationDocumentsList();
                    lentPiUpliftApplicationDocumentsList = await client1.LoadDocumentBasedonReferenceTypeAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPiUpliftApplicationDocumentsList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("LoadPIUpliftApplicationDeclarationBasedonReferenceType")]
        [SwaggerOperation(Tags = new[] { "PIUplift" }, Summary = "LoadPIUpliftApplicationDeclarationBasedonReferenceType")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPiUpliftApplicationDeclarationList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadPIUpliftApplicationDeclarationBasedonReferenceType(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("PIUpliftServiceEndPoint"))
                {
                    var client1 = new PermitApplicationEntityService.PIUpliftService.PIUpliftServiceClient(channel1);
                    Empty empty = new Empty();
                    entPiUpliftApplicationDeclarationList lentPiUpliftApplicationDeclarationList = new entPiUpliftApplicationDeclarationList();
                    lentPiUpliftApplicationDeclarationList = await client1.LoadApplicationDeclarationBasedonReferenceTypeAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPiUpliftApplicationDeclarationList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("UploadPIUpliftDocumentusingReferenceType")]
        [SwaggerOperation(Tags = new[] { "PIUplift" }, Summary = "UploadPIUpliftDocumentusingReferenceType")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPiUpliftApplicationDocuments))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> UploadPIUpliftDocumentusingReferenceType(entPiUpliftApplicationDocuments aentPiUpliftApplicationDocuments)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("PIUpliftServiceEndPoint"))
                {
                    var client1 = new PermitApplicationEntityService.PIUpliftService.PIUpliftServiceClient(channel1);
                    Empty empty = new Empty();
                    entPiUpliftApplicationDocuments lentPiUpliftApplicationDocuments = new entPiUpliftApplicationDocuments();
                    lentPiUpliftApplicationDocuments = await client1.UploadDocumentusingReferenceTypeAsync(aentPiUpliftApplicationDocuments, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPiUpliftApplicationDocuments));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("SavePIUpliftApplicationDeclaration")]
        [SwaggerOperation(Tags = new[] { "PIUplift" }, Summary = "SavePIUpliftApplicationDeclaration")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SavePIUpliftApplicationDeclaration(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("PIUpliftServiceEndPoint"))
                {
                    var client1 = new PermitApplicationEntityService.PIUpliftService.PIUpliftServiceClient(channel1);
                    Empty empty = new Empty();
                    entPermitApplication lentPermitApplication = new entPermitApplication();
                    lentPermitApplication = await client1.SaveApplicationDeclarationAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        [HttpPost]
        [Route("DeletePIupliftApplicationDocumentBasedOnParameter")]
        [SwaggerOperation(Tags = new[] { "PIUplift" }, Summary = "DeletePIupliftApplicationDocumentBasedOnParameter")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPiUpliftApplicationDocumentsList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> DeletePIupliftApplicationDocumentBasedOnParameter(entCitizenshipDocumentDelete aentCitizenshipDocumentDelete)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("PIUpliftServiceEndPoint"))
                {
                    var client1 = new PermitApplicationEntityService.PIUpliftService.PIUpliftServiceClient(channel1);
                    Empty empty = new Empty();
                    entPiUpliftApplicationDocumentsList lentPiUpliftApplicationDocumentsList = new entPiUpliftApplicationDocumentsList();
                    lentPiUpliftApplicationDocumentsList = await client1.DeleteApplicationDocumentBasedOnParameterAsync(aentCitizenshipDocumentDelete, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPiUpliftApplicationDocumentsList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("DeletePIupliftApplicationAdditonalInfoDocument")]
        [SwaggerOperation(Tags = new[] { "PIUplift" }, Summary = "DeletePIupliftApplicationAdditonalInfoDocument")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPiUpliftApplicationDocumentsList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> DeletePIupliftApplicationAdditonalInfoDocument(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("PIUpliftServiceEndPoint"))
                {
                    var client1 = new PermitApplicationEntityService.PIUpliftService.PIUpliftServiceClient(channel1);
                    Empty empty = new Empty();
                    entPiUpliftApplicationDocuments lentPiUpliftApplicationDocuments = new entPiUpliftApplicationDocuments();
                    lentPiUpliftApplicationDocuments = await client1.DeleteApplicationAdditonalInfoDocumentAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPiUpliftApplicationDocuments));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        [HttpPost]
        [Route("PrintPIUpliftRejectionLetter")]
        [SwaggerOperation(Tags = new[] { "PIUplift" }, Summary = "PrintPIUpliftRejectionLetter")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> PrintPIUpliftRejectionLetter(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("PIUpliftServiceEndPoint"))
                {
                    var client1 = new PermitApplicationEntityService.PIUpliftService.PIUpliftServiceClient(channel1);
                    Empty empty = new Empty();
                    entByteData lentByteData = new entByteData();
                    lentByteData = await client1.PrintPIUpliftRejectionLetterAsync(aentLongData, gRPCMetadata.metadata);
                    if (lentByteData.ByteData != null)
                    {
                        MemoryStream ms = new MemoryStream(lentByteData.ByteData.ToByteArray());
                        return await Task.FromResult(new FileStreamResult(ms, "application/pdf"));
                    }
                    return await Task.FromResult(this.GetResponse(lentByteData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("PrintPIUpliftApprovalLetter")]
        [SwaggerOperation(Tags = new[] { "PIUplift" }, Summary = "PrintPIUpliftApprovalLetter")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> PrintPIUpliftApprovalLetter(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("PIUpliftServiceEndPoint"))
                {
                    var client1 = new PermitApplicationEntityService.PIUpliftService.PIUpliftServiceClient(channel1);
                    Empty empty = new Empty();
                    entByteData lentByteData = new entByteData();
                    lentByteData = await client1.PrintPIUpliftApprovalLetterAsync(aentLongData, gRPCMetadata.metadata);
                    if (lentByteData.ByteData != null)
                    {
                        MemoryStream ms = new MemoryStream(lentByteData.ByteData.ToByteArray());
                        return await Task.FromResult(new FileStreamResult(ms, "application/pdf"));
                    }
                    return await Task.FromResult(this.GetResponse(lentByteData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        [HttpPost]
        [Route("checktheApplicantIsFromRegionalCountry")]
        [SwaggerOperation(Tags = new[] { "PIUplift" }, Summary = "checktheApplicantIsFromRegionalCountry")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> checktheApplicantIsFromRegionalCountry(entStringData aentStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("PIUpliftServiceEndPoint"))
                {
                    var client1 = new PermitApplicationEntityService.PIUpliftService.PIUpliftServiceClient(channel1);
                    Empty empty = new Empty();
                    entStringData lentStringData = new entStringData();
                    lentStringData = await client1.checktheApplicantIsFromRegionalCountryAsync(aentStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStringData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }
    }
}
