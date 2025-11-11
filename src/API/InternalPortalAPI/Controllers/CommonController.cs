using ExternalEntity;
using Galaxy.APIUtility;
using Google.Protobuf.WellKnownTypes;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using ITGCommonServiceContract;
using Google.Protobuf;
using Master.Entity;



namespace ExternalPortalAPI
{
    [ApiController]
    [Route("InternalPortal/Common")]
    public class CommonController : ControllerBase
    {
        private readonly IHttpContextAccessor _context;
        private readonly string Token;
        private gRPCMetadata gRPCMetadata;
        public const string ADMINSERVICE_ENDPOINT = "";
        public CommonController(IHttpContextAccessor context)
        {
            Token = context.HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            this.gRPCMetadata = new gRPCMetadata(Token);
        }

        [HttpPost]
        [Route("GetIslandndandTikinabyProvince")]
        [SwaggerOperation(Tags = new[] { "Common" }, Summary = "GetIslandndandTikinabyProvince")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDDLData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> GetIslandndandTikinabyProvince(entStringData Province)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("MasterServiceEndPoint"))
                {
                    var client1 = new MasterService.MasterServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entDDLData lentDDLData = new entDDLData();
                    entDDL lentDDL = await client1.GetIslandByProvinceAsync(Province, gRPCMetadata.metadata);
                    if (lentDDL != null && lentDDL.Value != null && lentDDL.Value.Count > 0)
                    {
                        lentDDLData.Count1 = lentDDL.Value[0].Constant;
                        lentDDLData.Count2 = lentDDL.Value[0].Description;
                    }
                    lentDDL = await client1.GetTikinabyProvinceAsync(Province, gRPCMetadata.metadata);
                    lentDDLData.Data.Add(lentDDL);

                    return await Task.FromResult(this.GetResponse(lentDDLData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("GetCityorVillagebyTikina")]
        [SwaggerOperation(Tags = new[] { "Common" }, Summary = "GetCityorVillagebyTikina")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDDL))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> GetCityorVillagebyTikina(entStringData tikina)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("MasterServiceEndPoint"))
                {
                    var client1 = new MasterService.MasterServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entDDL lentDDLData = await client1.GetCityorVillagebyTikinaAsync(tikina, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentDDLData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("GetDataFromURLforOTPandPassword")]
        [SwaggerOperation(Tags = new[] { "Common" }, Summary = "GetDataFromURLforOTPandPassword")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData3))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> GetDataFromURLforOTPandPassword(entStringData3 aentStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("MasterServiceEndPoint"))
                {
                    var client1 = new MasterService.MasterServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entStringData3 lentStringData3 = await client1.GetDataFromURLforOTPandPasswordAsync(aentStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStringData3));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("ValidateCaptcha")]
        [SwaggerOperation(Tags = new[] { "Common" }, Summary = "ValidateCaptcha")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ValidateCaptcha(entStringData3 aentStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("MasterServiceEndPoint"))
                {
                    var client1 = new MasterService.MasterServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entStringData lentStringData3 = await client1.ValidateCaptchaAsync(aentStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStringData3));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("SentLoginResetPasswordLink")]
        [SwaggerOperation(Tags = new[] { "Common" }, Summary = "SentLoginResetPasswordLink")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(Empty))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SentLoginResetPasswordLink(entStringData3 aentStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("MasterServiceEndPoint"))
                {
                    var client1 = new MasterService.MasterServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    //entEmployer lentEmployer = new entEmployer();
                    await client1.SentLoginResetPasswordLinkAsync(aentStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(empty));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("ResendOTP")]
        [SwaggerOperation(Tags = new[] { "Common" }, Summary = "ResendOTP")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(Empty))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ResendOTP(entStringData3 aentStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("MasterServiceEndPoint"))
                {
                    var client1 = new MasterService.MasterServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    //entEmployer lentEmployer = new entEmployer();
                    await client1.ResendOTPAsync(aentStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(empty));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("Resend2FACode")]
        [SwaggerOperation(Tags = new[] { "Common" }, Summary = "Resend2FACode")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(Empty))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> Resend2FACode(entStringData3 aentStringData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("MasterServiceEndPoint"))
                {
                    var client1 = new MasterService.MasterServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    await client1.Resend2FACodeAsync(aentStringData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(empty));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("ConverttoMemoryStreamfromBase64")]
        [SwaggerOperation(Tags = new[] { "Common" }, Summary = "ConverttoMemoryStreamfromBase64")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(Empty))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ConverttoMemoryStreamfromBase64(entStringData3 aentStringData)
        {
            try
            {
                if (aentStringData != null && !string.IsNullOrWhiteSpace(aentStringData.Data1))
                {
                    string base64 = "";
                    if (aentStringData.Data1.Split(',').Count() >= 2)
                    {
                        base64 = aentStringData.Data1.Split(',')[1];
                    }
                    else
                    {
                        base64 = aentStringData.Data1.Split(',')[0];
                    }

                    byte[] byteArr = Convert.FromBase64String(base64);

                    entByteData Response = new entByteData();
                    Response.ByteData = ByteString.CopyFrom(byteArr);

                    if (Response.ByteData != null)
                    {
                        MemoryStream ms = new MemoryStream(Response.ByteData.ToByteArray());
                        return await Task.FromResult(new FileStreamResult(ms, aentStringData.Data2));
                    }
                }
                return null;
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("ViewDocumentFile")]
        [SwaggerOperation(Tags = new[] { "Common" }, Summary = "CommonViewDocumentFile")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ViewDocumentFile(entLongData aentlongdata)
        {
            try
            {
                entByteData Response = new entByteData();
                using (var channel1 = gRPCChannel.GetChannel("MasterServiceEndPoint"))
                {
                    var client1 = new MasterService.MasterServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    Response = await client1.ViewDocumentFileAsync(aentlongdata, gRPCMetadata.metadata);
                    if (Response.ByteData != null)
                    {
                        MemoryStream ms = new MemoryStream(Response.ByteData.ToByteArray());
                        return await Task.FromResult(new FileStreamResult(ms, Response.ContentType));
                    }
                    return await Task.FromResult(this.GetResponse(Response));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("ValidateDocumentExpiryDate")]
        [SwaggerOperation(Tags = new[] { "Common" }, Summary = "ValidateDocumentExpiryDate")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(Empty))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ValidateDocumentExpiryDate(entStringData3 aentStringData3)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("MasterServiceEndPoint"))
                {
                    var client1 = new MasterService.MasterServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    entStringData aentStringData = await client1.ValidateDocumentExpiryDateAsync(aentStringData3, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(aentStringData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #region SavePortalEmployerAddress

        [HttpPost]
        [Route("SavePortalAddress")]
        [SwaggerOperation(Tags = new[] { "Common" }, Summary = "SavePortalAddress")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entAddress))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SavePortalAddress(entAddress aentAddress)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("MasterServiceEndPoint"))
                {
                    var client1 = new MasterService.MasterServiceClient(channel1);
                    entAddress lentAddress = await client1.SavePortalAddressAsync(aentAddress, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentAddress));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion
        #region OpenPortalEmployerAddress

        [HttpPost]
        [Route("OpenPortalAddress")]
        [SwaggerOperation(Tags = new[] { "Common" }, Summary = "OpenPortalAddress")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entAddress))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenPortalAddress(entLongData aentAddressId)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("MasterServiceEndPoint"))
                {
                    var client1 = new MasterService.MasterServiceClient(channel1);
                    entAddress lentAddress = await client1.OpenPortalAddressAsync(aentAddressId, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentAddress));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion


        # region LoadAllMProvince
        [HttpPost]
        [Route("Province/LoadAllMProvince")]
        [SwaggerOperation(Tags = new[] { "Common" }, Summary = "LoadAllMProvince")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDDL))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadAllMProvince(entLongData request)
        {
            try
            {
                using var channel1 = gRPCChannel.GetChannel("MasterServiceEndPoint");
                var client1 = new MasterService.MasterServiceClient(channel1);
                entDDL response = await client1.LoadAllMProvinceAsync(request, gRPCMetadata.metadata);
                return await Task.FromResult(this.GetResponse(response));
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }
        #endregion


        #region LoadAllMIslandswithProvince
        [HttpPost]
        [Route("MIsland/LoadAllMIslandswithProvince")]
        [SwaggerOperation(Tags = new[] { "Common" }, Summary = "LoadAllMIslandswithProvince")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entIslanddetailsList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadAllMIslandswithProvince(entLongData request)
        {
            try
            {
                using var channel1 = gRPCChannel.GetChannel("MasterServiceEndPoint");
                var client1 = new MasterService.MasterServiceClient(channel1);
                entIslanddetailsList response = await client1.LoadAllMIslandswithProvinceAsync(request, gRPCMetadata.metadata);
                return await Task.FromResult(this.GetResponse(response));
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }
        #endregion

        #region LoadAllMVillageAddress
        [HttpPost]
        [Route("MVillage/LoadAllMVillageAddress")]
        [SwaggerOperation(Tags = new[] { "Common" }, Summary = "LoadAllMVillageAddress")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDDL))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadAllMVillageAddress(entLongData request)
        {
            try
            {
                using var channel1 = gRPCChannel.GetChannel("MasterServiceEndPoint");
                var client1 = new MasterService.MasterServiceClient(channel1);
                entDDL response = await client1.LoadAllMVillageAddressAsync(request, gRPCMetadata.metadata);
                return await Task.FromResult(this.GetResponse(response));
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }
        #endregion

        #region LoadTikinaDetailsbasedonProvinceIslandAddress
        [HttpPost]
        [Route("Province/LoadTikinaDetailsbasedonProvinceIslandAddress")]
        [SwaggerOperation(Tags = new[] { "Common" }, Summary = "LoadTikinaDetailsbasedonProvinceIslandAddress")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entTikinadetailsList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadTikinaDetailsbasedonProvinceIslandAddress(entLongData1 request)
        {
            try
            {
                using var channel1 = gRPCChannel.GetChannel("MasterServiceEndPoint");
                var client1 = new MasterService.MasterServiceClient(channel1);
                entTikinadetailsList response = await client1.LoadTikinaDetailsbasedonProvinceIslandAddressAsync(request, gRPCMetadata.metadata);
                return await Task.FromResult(this.GetResponse(response));
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }
        #endregion



        [HttpGet]
        [Route("CheckAPI")]
        [SwaggerOperation(Tags = new[] { "buildcheck" }, Summary = "CheckAPI")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CheckAPI()
        {
            try
            {
                entStringData lstr = new entStringData();
                lstr.Data = "Y";
                return await Task.FromResult(this.GetResponse(lstr));
            }
            catch (Exception exe) { return await Task.FromResult(this.GetErrorMessage(exe)); }
        }

        [HttpPost]
        [Route("CheckDbConnectivity")]
        [SwaggerOperation(Tags = new[] { "buildcheck" }, Summary = "CheckDbConnectivity")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entAddress))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CheckDbConnectivity(entLongData lentLongData)
        {
            try
            {
                using var channel1 = gRPCChannel.GetChannel("MasterServiceEndPoint");
                var client1 = new MasterService.MasterServiceClient(channel1);
                entAddress lentUpdateManagement = await client1.OpenAddressAsync(lentLongData, gRPCMetadata.metadata);
                return await Task.FromResult(this.GetResponse(lentUpdateManagement));
            }
            catch (Exception exe) { return await Task.FromResult(this.GetErrorMessage(exe)); }
        }

        [HttpGet]
        [Route("CheckService")]
        [SwaggerOperation(Tags = new[] { "buildcheck" }, Summary = "CheckService")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CheckService()
        {
            try
            {
                using var channel1 = gRPCChannel.GetChannel("MasterServiceEndPoint");
                var client1 = new MasterService.MasterServiceClient(channel1);
                Empty lEmpty = new Empty();
                entStringData lentUpdateManagement = await client1.CheckServiceAsync(lEmpty, gRPCMetadata.metadata);
                return await Task.FromResult(this.GetResponse(lentUpdateManagement));
            }
            catch (Exception exe) { return await Task.FromResult(this.GetErrorMessage(exe)); }
        }



        [HttpGet("images/{DocumentFileID}")]
        [SwaggerOperation(Tags = new[] { "Common" }, Summary = "openDocumentImage")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenFileContentByDocumentFileId(long DocumentFileID)
        {
            try
            {
                using var channel1 = gRPCChannel.GetChannel("MasterServiceEndPoint");
                var client1 = new MasterService.MasterServiceClient(channel1);
                entLongData entLongData = new entLongData();
                entLongData.Data = DocumentFileID;
                entByteData lentByteData = await client1.OpenFileContentByDocumentFileIdAsync(entLongData, gRPCMetadata.metadata);

                if (lentByteData.ByteData != null)
                {
                    MemoryStream ms = new MemoryStream(lentByteData.ByteData.ToByteArray());
                    return await Task.FromResult(new FileStreamResult(ms, lentByteData.ContentType));
                }
                return null;
                //return File(lentUpdateManagement.Data1, lentUpdateManagement.Data2);
                //return await Task.FromResult(this.GetResponse(lentUpdateManagement));
            }
            catch (Exception exe) { return await Task.FromResult(this.GetErrorMessage(exe)); }
        }



        #region Master Address

        [HttpGet]
        [Route("GetDivisioniInitialData")]
        [SwaggerOperation(Tags = new[] { "Common" }, Summary = "GetDivisioniInitialData")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDDLData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> GetDivisioniInitialData()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("MasterServiceEndPoint"))
                {
                    var client1 = new MasterService.MasterServiceClient(channel1);
                    Empty empty = new Empty();
                    entDDLData lentDDLData = await client1.GetDivisionInitialDataAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentDDLData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        [HttpGet]
        [Route("GetProvinceInitialData")]
        [SwaggerOperation(Tags = new[] { "Common" }, Summary = "GetProvinceInitialData")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDDLData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> GetProvinceInitialData()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("MasterServiceEndPoint"))
                {
                    var client1 = new MasterService.MasterServiceClient(channel1);
                    Empty empty = new Empty();
                    entDDLData lentDDLData = await client1.GetProvinceInitialDataAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentDDLData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpGet]
        [Route("GetTikinaInitialData")]
        [SwaggerOperation(Tags = new[] { "Common" }, Summary = "GetTikinaInitialData")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDDLData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> GetTikinaInitialData()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("MasterServiceEndPoint"))
                {
                    var client1 = new MasterService.MasterServiceClient(channel1);
                    Empty empty = new Empty();
                    entDDLData lentDDLData = await client1.GetTikinaInitialDataAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentDDLData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpGet]
        [Route("GetcityInitialData")]
        [SwaggerOperation(Tags = new[] { "Common" }, Summary = "GetcityInitialData")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDDLData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> GetcityInitialData()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("MasterServiceEndPoint"))
                {
                    var client1 = new MasterService.MasterServiceClient(channel1);
                    Empty empty = new Empty();
                    entDDLData lentDDLData = await client1.GetCityInitialDataAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentDDLData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }
        #endregion

        #region TAT Compute from Workflow

        [HttpPost]
        [Route("ComputeTat")]
        [SwaggerOperation(Tags = new[] { "Common" }, Summary = "ComputeTat")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData3))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ComputeTat(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("MasterServiceEndPoint"))
                {
                    var client1 = new MasterService.MasterServiceClient(channel1);
                    entStringData3 lentStringData3 = await client1.ComputeTatAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStringData3));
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
