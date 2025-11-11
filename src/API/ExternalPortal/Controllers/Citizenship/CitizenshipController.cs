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
    [Route("ExternalPortal/Citizenship")]
    public class CitizenshipController : ControllerBase
    {
        private readonly IHttpContextAccessor _context;
        private readonly string Token;
        private gRPCMetadata gRPCMetadata;
        public const string ADMINSERVICE_ENDPOINT = "";
        public CitizenshipController(IHttpContextAccessor context)
        {
            Token = context.HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            this.gRPCMetadata = new gRPCMetadata(Token);
        }


        [HttpGet]
        [Route("GetCitizenshipApplicationInitialData")]
        [SwaggerOperation(Tags = new[] { "Citizenship" }, Summary = "GetCitizenshipApplicationInitialData")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDDLData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> GetCitizenshipApplicationInitialData()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("CitizenshipApplicationServiceEndPoint"))
                {
                    var client1 = new CitizenshipApplicationService.CitizenshipApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entDDLData lentDDLData = new entDDLData();
                    lentDDLData = await client1.GetCitizenshipApplicationInitialDataAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentDDLData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpGet]
        [Route("CreateNewCitizenshipApplicationSearch")]
        [SwaggerOperation(Tags = new[] { "Citizenship" }, Summary = "CreateNewCitizenshipApplicationSearch")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entCitizenshipApplicationSearch))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewCitizenshipApplicationSearch()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("CitizenshipApplicationServiceEndPoint"))
                {
                    var client1 = new CitizenshipApplicationService.CitizenshipApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entCitizenshipApplicationSearch lentCitizenshipApplicationSearch = await client1.CreateNewCitizenshipApplicationSearchAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentCitizenshipApplicationSearch));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("SearchCitizenshipApplication")]
        [SwaggerOperation(Tags = new[] { "Citizenship" }, Summary = "SearchCitizenshipApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entCitizenshipApplicationSearch))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SearchCitizenshipApplication(entCitizenshipApplicationSearch aentCitizenshipApplicationSearch)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("CitizenshipApplicationServiceEndPoint"))
                {
                    var client1 = new CitizenshipApplicationService.CitizenshipApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entCitizenshipApplicationSearchResult lentCitizenshipApplicationSearchResult = await client1.SearchCitizenshipApplicationAsync(aentCitizenshipApplicationSearch, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentCitizenshipApplicationSearchResult));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        [HttpPost]
        [Route("CreateNewCitizenshipApplication")]
        [SwaggerOperation(Tags = new[] { "Citizenship" }, Summary = "CreateNewCitizenshipApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewCitizenshipApplication(entCreateApplicationBasedonQuestionaries aentCreateApplicationBasedonQuestionaries)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("CitizenshipApplicationServiceEndPoint"))
                {
                    var client1 = new CitizenshipApplicationService.CitizenshipApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entPermitApplication lentPermitApplication = await client1.CreateNewPermitApplicationAsync(aentCreateApplicationBasedonQuestionaries, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        [HttpPost]
        [Route("SaveCitizenshipApplicationBasedOnStepNumber")]
        [SwaggerOperation(Tags = new[] { "Citizenship" }, Summary = "SaveCitizenshipApplicationBasedOnStepNumber")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveCitizenshipApplicationBasedOnStepNumber(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("CitizenshipApplicationServiceEndPoint"))
                {
                    var client1 = new CitizenshipApplicationService.CitizenshipApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entPermitApplication lentPermitApplication = await client1.SavePermitApplicationBasedOnStepNumberAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("OpenCitizenshipApplication")]
        [SwaggerOperation(Tags = new[] { "Citizenship" }, Summary = "OpenCitizenshipApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenCitizenshipApplication(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("CitizenshipApplicationServiceEndPoint"))
                {
                    var client1 = new CitizenshipApplicationService.CitizenshipApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entPermitApplication lentPermitApplication = await client1.OpenPermitApplicationAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("SubmitCitizenshipApplication")]
        [SwaggerOperation(Tags = new[] { "Citizenship" }, Summary = "SubmitCitizenshipApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SubmitCitizenshipApplication(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("CitizenshipApplicationServiceEndPoint"))
                {
                    var client1 = new CitizenshipApplicationService.CitizenshipApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entPermitApplication lentPermitApplication = await client1.SubmitCitizenshipApplicationAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("PrintCitizenshipApplication")]
        [SwaggerOperation(Tags = new[] { "Citizenship" }, Summary = "PrintCitizenshipApplication")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> PrintCitizenshipApplication(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("CitizenshipApplicationServiceEndPoint"))
                {
                    var client1 = new CitizenshipApplicationService.CitizenshipApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entByteData lentByteData = await client1.PrintCitizenshipApplicationAsync(aentLongData, gRPCMetadata.metadata);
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
        [Route("LoadCitizenshipDiclaimerDocumentList")]
        [SwaggerOperation(Tags = new[] { "Citizenship" }, Summary = "LoadCitizenshipDiclaimerDocumentList")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDDLData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadCitizenshipDiclaimerDocumentList(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("CitizenshipApplicationServiceEndPoint"))
                {
                    var client1 = new CitizenshipApplicationService.CitizenshipApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entDDLData lentDDLData = await client1.LoadCitizenshipDiclaimerDocumentListAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentDDLData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("LoadCitizenshipDiclaimerEligibilityList")]
        [SwaggerOperation(Tags = new[] { "Citizenship" }, Summary = "LoadCitizenshipDiclaimerEligibilityList")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDDLData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadCitizenshipDiclaimerEligibilityList(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("CitizenshipApplicationServiceEndPoint"))
                {
                    var client1 = new CitizenshipApplicationService.CitizenshipApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entDDLData lentDDLData = await client1.LoadCitizenshipDiclaimerEligibilityListAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentDDLData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpGet]
        [Route("CreatePrimaryApplicantGuardianDetailsInFiji")]
        [SwaggerOperation(Tags = new[] { "Citizenship" }, Summary = "CreatePrimaryApplicantGuardianDetailsInFiji")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreatePrimaryApplicantGuardianDetailsInFiji()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("CitizenshipApplicationServiceEndPoint"))
                {
                    var client1 = new CitizenshipApplicationService.CitizenshipApplicationServiceClient(channel1);
                    Empty lempty = new Empty();
                    entCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji lentCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji = await client1.CreatePrimaryApplicantGuardianDetailsInFijiAsync(lempty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("OpenPrimaryApplicantGuardianDetailsInFiji")]
        [SwaggerOperation(Tags = new[] { "Citizenship" }, Summary = "OpenPrimaryApplicantGuardianDetailsInFiji")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenPrimaryApplicantGuardianDetailsInFiji(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("CitizenshipApplicationServiceEndPoint"))
                {
                    var client1 = new CitizenshipApplicationService.CitizenshipApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji lentCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji = await client1.OpenPrimaryApplicantGuardianDetailsInFijiAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("SavePrimaryApplicantGuardianDetailsInFiji")]
        [SwaggerOperation(Tags = new[] { "Citizenship" }, Summary = "SavePrimaryApplicantGuardianDetailsInFiji")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SavePrimaryApplicantGuardianDetailsInFiji(entCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji aentCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("CitizenshipApplicationServiceEndPoint"))
                {
                    var client1 = new CitizenshipApplicationService.CitizenshipApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji lentCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji = await client1.SavePrimaryApplicantGuardianDetailsInFijiAsync(aentCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("DeletePrimaryApplicantGuardianDetailsInFiji")]
        [SwaggerOperation(Tags = new[] { "Citizenship" }, Summary = "DeletePrimaryApplicantGuardianDetailsInFiji")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> DeletePrimaryApplicantGuardianDetailsInFiji(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("CitizenshipApplicationServiceEndPoint"))
                {
                    var client1 = new CitizenshipApplicationService.CitizenshipApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entCitizenshipApplicationPrimaryApplicantGuardianDetailsInFijilist lentCitizenshipApplicationPrimaryApplicantGuardianDetailsInFijilist = await client1.DeletePrimaryApplicantGuardianDetailsInFijiAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentCitizenshipApplicationPrimaryApplicantGuardianDetailsInFijilist));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("LoadCitizenshipPrimaryApplicantGuardianDetails")]
        [SwaggerOperation(Tags = new[] { "Citizenship" }, Summary = "LoadCitizenshipPrimaryApplicantGuardianDetails")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entCitizenshipApplicationPrimaryApplicantGuardianDetailsInFijilist))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadCitizenshipPrimaryApplicantGuardianDetails(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("CitizenshipApplicationServiceEndPoint"))
                {
                    var client1 = new CitizenshipApplicationService.CitizenshipApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entCitizenshipApplicationPrimaryApplicantGuardianDetailsInFijilist lentCitizenshipApplicationPrimaryApplicantGuardianDetailsInFijilist = await client1.LoadPrimaryApplicantGuardianDetailsAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentCitizenshipApplicationPrimaryApplicantGuardianDetailsInFijilist));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpGet]
        [Route("CreateCitizenshipApplicantCriminalOffenceDetails")]
        [SwaggerOperation(Tags = new[] { "Citizenship" }, Summary = "CreateCitizenshipApplicantCriminalOffenceDetails")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateCitizenshipApplicantCriminalOffenceDetails()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("CitizenshipApplicationServiceEndPoint"))
                {
                    var client1 = new CitizenshipApplicationService.CitizenshipApplicationServiceClient(channel1);
                    Empty lempty = new Empty();
                    entCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails lentCitizenshipApplicationCitizenshipApplicantCriminalOffenceDetails = await client1.CreateCitizenshipApplicantCriminalOffenceDetailsAsync(lempty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentCitizenshipApplicationCitizenshipApplicantCriminalOffenceDetails));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("OpenCitizenshipApplicantCriminalOffenceDetails")]
        [SwaggerOperation(Tags = new[] { "Citizenship" }, Summary = "OpenCitizenshipApplicantCriminalOffenceDetails")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenCitizenshipApplicantCriminalOffenceDetails(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("CitizenshipApplicationServiceEndPoint"))
                {
                    var client1 = new CitizenshipApplicationService.CitizenshipApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails lentCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails = await client1.OpenCitizenshipApplicantCriminalOffenceDetailsAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("SaveCitizenshipApplicantCriminalOffenceDetails")]
        [SwaggerOperation(Tags = new[] { "Citizenship" }, Summary = "SaveCitizenshipApplicantCriminalOffenceDetails")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entCitizenshipApplicationPrimaryApplicantCriminalOffenceDetailslist))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveCitizenshipApplicantCriminalOffenceDetails(entCitizenshipApplicationPrimaryApplicantCriminalOffenceDetails aentCitizenshipApplicationCitizenshipApplicantCriminalOffenceDetails)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("CitizenshipApplicationServiceEndPoint"))
                {
                    var client1 = new CitizenshipApplicationService.CitizenshipApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entCitizenshipApplicationPrimaryApplicantCriminalOffenceDetailslist lentCitizenshipApplicationPrimaryApplicantCriminalOffenceDetailslist = await client1.SaveCitizenshipApplicantCriminalOffenceDetailsAsync(aentCitizenshipApplicationCitizenshipApplicantCriminalOffenceDetails, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentCitizenshipApplicationPrimaryApplicantCriminalOffenceDetailslist));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("DeleteCitizenshipApplicantCriminalOffenceDetails")]
        [SwaggerOperation(Tags = new[] { "Citizenship" }, Summary = "DeleteCitizenshipApplicantCriminalOffenceDetails")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entCitizenshipApplicationPrimaryApplicantCriminalOffenceDetailslist))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> DeleteCitizenshipApplicantCriminalOffenceDetails(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("CitizenshipApplicationServiceEndPoint"))
                {
                    var client1 = new CitizenshipApplicationService.CitizenshipApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entCitizenshipApplicationPrimaryApplicantCriminalOffenceDetailslist lentCitizenshipApplicationPrimaryApplicantCriminalOffenceDetailslist = await client1.DeleteCitizenshipApplicantCriminalOffenceDetailsAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentCitizenshipApplicationPrimaryApplicantCriminalOffenceDetailslist));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        [HttpGet]
        [Route("CreateCitizenshipApplicantLanguageDetails")]
        [SwaggerOperation(Tags = new[] { "Citizenship" }, Summary = "CreateCitizenshipApplicantLanguageDetails")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entCitizenshipApplicationPrimaryApplicantLanguageDetails))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateCitizenshipApplicantLanguageDetails()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("CitizenshipApplicationServiceEndPoint"))
                {
                    var client1 = new CitizenshipApplicationService.CitizenshipApplicationServiceClient(channel1);
                    Empty lempty = new Empty();
                    entCitizenshipApplicationPrimaryApplicantLanguageDetails lentCitizenshipApplicationPrimaryApplicantLanguageDetails = await client1.CreateCitizenshipApplicantLanguageDetailsAsync(lempty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentCitizenshipApplicationPrimaryApplicantLanguageDetails));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("OpenCitizenshipApplicantLanguageDetails")]
        [SwaggerOperation(Tags = new[] { "Citizenship" }, Summary = "OpenCitizenshipApplicantLanguageDetails")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entCitizenshipApplicationPrimaryApplicantLanguageDetails))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenCitizenshipApplicantLanguageDetails(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("CitizenshipApplicationServiceEndPoint"))
                {
                    var client1 = new CitizenshipApplicationService.CitizenshipApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entCitizenshipApplicationPrimaryApplicantLanguageDetails lentCitizenshipApplicationPrimaryApplicantLanguageDetails = await client1.OpenCitizenshipApplicantLanguageDetailsAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentCitizenshipApplicationPrimaryApplicantLanguageDetails));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("SaveCitizenshipApplicantLanguageDetails")]
        [SwaggerOperation(Tags = new[] { "Citizenship" }, Summary = "SaveCitizenshipApplicantLanguageDetails")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entCitizenshipApplicationPrimaryApplicantLanguageDetailslist))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveCitizenshipApplicantLanguageDetails(entCitizenshipApplicationPrimaryApplicantLanguageDetails aentCitizenshipApplicationPrimaryApplicantLanguageDetails)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("CitizenshipApplicationServiceEndPoint"))
                {
                    var client1 = new CitizenshipApplicationService.CitizenshipApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entCitizenshipApplicationPrimaryApplicantLanguageDetailslist lentCitizenshipApplicationPrimaryApplicantLanguageDetailslist = await client1.SaveCitizenshipApplicantLanguageDetailsAsync(aentCitizenshipApplicationPrimaryApplicantLanguageDetails, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentCitizenshipApplicationPrimaryApplicantLanguageDetailslist));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("DeleteCitizenshipApplicantLanguageDetails")]
        [SwaggerOperation(Tags = new[] { "Citizenship" }, Summary = "DeleteCitizenshipApplicantLanguageDetails")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entCitizenshipApplicationPrimaryApplicantLanguageDetailslist))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> DeleteCitizenshipApplicantLanguageDetails(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("CitizenshipApplicationServiceEndPoint"))
                {
                    var client1 = new CitizenshipApplicationService.CitizenshipApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entCitizenshipApplicationPrimaryApplicantLanguageDetailslist lentCitizenshipApplicationPrimaryApplicantLanguageDetailslist = await client1.DeleteCitizenshipApplicantLanguageDetailsAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentCitizenshipApplicationPrimaryApplicantLanguageDetailslist));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        [HttpGet]
        [Route("CreateCitizenshipApplicantPermitDetailsOfFiveYears")]
        [SwaggerOperation(Tags = new[] { "Citizenship" }, Summary = "CreateCitizenshipApplicantPermitDetailsOfFiveYears")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateCitizenshipApplicantPermitDetailsOfFiveYears()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("CitizenshipApplicationServiceEndPoint"))
                {
                    var client1 = new CitizenshipApplicationService.CitizenshipApplicationServiceClient(channel1);
                    Empty lempty = new Empty();
                    entCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears lentCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears = await client1.CreateCitizenshipApplicantPermitDetailsOfFiveYearsAsync(lempty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("OpenCitizenshipApplicantPermitDetailsOfFiveYears")]
        [SwaggerOperation(Tags = new[] { "Citizenship" }, Summary = "OpenCitizenshipApplicantPermitDetailsOfFiveYears")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenCitizenshipApplicantPermitDetailsOfFiveYears(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("CitizenshipApplicationServiceEndPoint"))
                {
                    var client1 = new CitizenshipApplicationService.CitizenshipApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears lentCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears = await client1.OpenCitizenshipApplicantPermitDetailsOfFiveYearsAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("SaveCitizenshipApplicantPermitDetailsOfFiveYears")]
        [SwaggerOperation(Tags = new[] { "Citizenship" }, Summary = "SaveCitizenshipApplicantPermitDetailsOfFiveYears")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYearsList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveCitizenshipApplicantPermitDetailsOfFiveYears(entCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears aentCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("CitizenshipApplicationServiceEndPoint"))
                {
                    var client1 = new CitizenshipApplicationService.CitizenshipApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYearsList lentCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYearsList = await client1.SaveCitizenshipApplicantPermitDetailsOfFiveYearsAsync(aentCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYearsList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("DeleteCitizenshipApplicantPermitDetailsOfFiveYears")]
        [SwaggerOperation(Tags = new[] { "Citizenship" }, Summary = "DeleteCitizenshipApplicantPermitDetailsOfFiveYears")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYearsList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> DeleteCitizenshipApplicantPermitDetailsOfFiveYears(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("CitizenshipApplicationServiceEndPoint"))
                {
                    var client1 = new CitizenshipApplicationService.CitizenshipApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYearsList lentCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYearsList = await client1.DeleteCitizenshipApplicantPermitDetailsOfFiveYearsAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYearsList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("LoadCitizenshipApplicationDeclarationBasedonReferenceType")]
        [SwaggerOperation(Tags = new[] { "Citizenship" }, Summary = "LoadCitizenshipApplicationDeclarationBasedonReferenceType")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entCitizenshipApplicationDeclarationList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadCitizenshipApplicationDeclarationBasedonReferenceType(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("CitizenshipApplicationServiceEndPoint"))
                {
                    var client1 = new CitizenshipApplicationService.CitizenshipApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entCitizenshipApplicationDeclarationList lentCitizenshipApplicationDeclarationList = await client1.LoadApplicationDeclarationBasedonReferenceTypeAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentCitizenshipApplicationDeclarationList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("LoadCitizenshipCharactorDeclarationBasedonReferenceType")]
        [SwaggerOperation(Tags = new[] { "Citizenship" }, Summary = "LoadCitizenshipCharactorDeclarationBasedonReferenceType")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entCitizenshipApplicationDeclarationList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadCitizenshipCharactorDeclarationBasedonReferenceType(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("CitizenshipApplicationServiceEndPoint"))
                {
                    var client1 = new CitizenshipApplicationService.CitizenshipApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entCitizenshipApplicationCharactorDeclarationlist lentCitizenshipApplicationCharactorDeclarationlist = await client1.LoadCharactorDeclarationBasedonReferenceTypeAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentCitizenshipApplicationCharactorDeclarationlist));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("LoadCitizenshipDocumentBasedonReferenceType")]
        [SwaggerOperation(Tags = new[] { "Citizenship" }, Summary = "LoadCitizenshipDocumentBasedonReferenceType")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entCitizenshipApplicationDocumentsList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadCitizenshipDocumentBasedonReferenceType(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("CitizenshipApplicationServiceEndPoint"))
                {
                    var client1 = new CitizenshipApplicationService.CitizenshipApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entCitizenshipApplicationDocumentsList lentCitizenshipApplicationDocumentsList = await client1.LoadDocumentBasedonReferenceTypeAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentCitizenshipApplicationDocumentsList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        [HttpPost]
        [Route("SaveCitizenshipApplicationDeclaration")]
        [SwaggerOperation(Tags = new[] { "Citizenship" }, Summary = "SaveCitizenshipApplicationDeclaration")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveCitizenshipApplicationDeclaration(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("CitizenshipApplicationServiceEndPoint"))
                {
                    var client1 = new CitizenshipApplicationService.CitizenshipApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entPermitApplication lentPermitApplication = await client1.SaveApplicationDeclarationAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        [HttpPost]
        [Route("SaveCitizenshipCharactorDeclarationWithComments")]
        [SwaggerOperation(Tags = new[] { "Citizenship" }, Summary = "SaveCitizenshipCharactorDeclarationWithComments")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveCitizenshipCharactorDeclarationWithComments(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("CitizenshipApplicationServiceEndPoint"))
                {
                    var client1 = new CitizenshipApplicationService.CitizenshipApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entPermitApplication lentPermitApplication = await client1.SaveCharactorDeclarationWithCommentsAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("UploadCitizenshipDocumentusingReferenceType")]
        [SwaggerOperation(Tags = new[] { "Citizenship" }, Summary = "UploadCitizenshipDocumentusingReferenceType")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entCitizenshipApplicationDocuments))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> UploadCitizenshipDocumentusingReferenceType(entCitizenshipApplicationDocuments aentCitizenshipApplicationDocuments)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("CitizenshipApplicationServiceEndPoint"))
                {
                    var client1 = new CitizenshipApplicationService.CitizenshipApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entCitizenshipApplicationDocuments lentCitizenshipApplicationDocuments = await client1.UploadDocumentusingReferenceTypeAsync(aentCitizenshipApplicationDocuments, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentCitizenshipApplicationDocuments));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        [HttpPost]
        [Route("DeleteCitizenshipApplicationDocumentBasedOnParameter")]
        [SwaggerOperation(Tags = new[] { "Citizenship" }, Summary = "DeleteCitizenshipApplicationDocumentBasedOnParameter")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entCitizenshipApplicationDocumentsList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> DeleteCitizenshipApplicationDocumentBasedOnParameter(entCitizenshipDocumentDelete aentCitizenshipDocumentDelete)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("CitizenshipApplicationServiceEndPoint"))
                {
                    var client1 = new CitizenshipApplicationService.CitizenshipApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entCitizenshipApplicationDocumentsList lentCitizenshipApplicationDocumentsList = await client1.DeleteApplicationDocumentBasedOnParameterAsync(aentCitizenshipDocumentDelete, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentCitizenshipApplicationDocumentsList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("DeleteCitizenshipApplicationAdditonalInfoDocument")]
        [SwaggerOperation(Tags = new[] { "Citizenship" }, Summary = "DeleteCitizenshipApplicationAdditonalInfoDocument")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entCitizenshipApplicationDocuments))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> DeleteCitizenshipApplicationAdditonalInfoDocument(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("CitizenshipApplicationServiceEndPoint"))
                {
                    var client1 = new CitizenshipApplicationService.CitizenshipApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entCitizenshipApplicationDocuments lentCitizenshipApplicationDocuments = await client1.DeleteApplicationAdditonalInfoDocumentAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentCitizenshipApplicationDocuments));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("SaveInterviewScheduleCustomerResponse")]
        [SwaggerOperation(Tags = new[] { "Citizenship" }, Summary = "SaveInterviewScheduleCustomerResponse")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplication))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveInterviewScheduleCustomerResponse(entPermitApplicationRecommendation aentPermitApplicationRecommendation)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("CitizenshipApplicationServiceEndPoint"))
                {
                    var client1 = new CitizenshipApplicationService.CitizenshipApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entPermitApplication lentPermitApplication = await client1.SaveInterviewScheduleCustomerResponseAsync(aentPermitApplicationRecommendation, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplication));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        [HttpPost]
        [Route("LoadInterviewScheduleDetails")]
        [SwaggerOperation(Tags = new[] { "Citizenship" }, Summary = "LoadInterviewScheduleDetails")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitApplicationRecommendation))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadInterviewScheduleDetails(entPermitApplication aentPermitApplication)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("CitizenshipApplicationServiceEndPoint"))
                {
                    var client1 = new CitizenshipApplicationService.CitizenshipApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entPermitApplicationRecommendation lentPermitApplicationRecommendation = await client1.LoadInterviewDetailsAsync(aentPermitApplication, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPermitApplicationRecommendation));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        [HttpPost]
        [Route("PrintCitizenshipRejectionLetter")]
        [SwaggerOperation(Tags = new[] { "Citizenship" }, Summary = "PrintCitizenshipRejectionLetter")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> PrintCitizenshipRejectionLetter(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("CitizenshipApplicationServiceEndPoint"))
                {
                    var client1 = new CitizenshipApplicationService.CitizenshipApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entByteData lentByteData = await client1.PrintcitizenshipRejectionLetterAsync(aentLongData, this.gRPCMetadata.metadata);
                    if (lentByteData.ByteData != null)
                    {
                        MemoryStream ms = new MemoryStream(lentByteData.ByteData.ToByteArray());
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
        #region DependentValidationForGuardianCitizenship

        [HttpPost]
        [Route("DependentValidationForGuardianCitizenship")]
        [SwaggerOperation(Tags = new[] { "Citizenship" }, Summary = "DependentValidationForGuardianCitizenship")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entCitizenshipApplicationPrimaryApplicantDetail))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> DependentValidationForGuardianCitizenship(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("CitizenshipApplicationServiceEndPoint"))
                {
                    var client1 = new CitizenshipApplicationService.CitizenshipApplicationServiceClient(channel1);
                    Empty empty = new Empty();
                    entCitizenshipApplicationPrimaryApplicantDetail lentCitizenshipApplicationPrimaryApplicantDetail = await client1.DependentValidationForGuardianAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentCitizenshipApplicationPrimaryApplicantDetail));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion


        [HttpGet]
        [Route("GetService")]
        [SwaggerOperation(Tags = new[] { "Citizenship" }, Summary = "GetService")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> GetService()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("CitizenshipApplicationServiceEndPoint"))
                {
                    var client1 = new CitizenshipApplicationService.CitizenshipApplicationServiceClient(channel1);
                    Empty lempty = new Empty();
                    entByteData lentByteData = await client1.GetServiceAsync(lempty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentByteData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

    }
}
