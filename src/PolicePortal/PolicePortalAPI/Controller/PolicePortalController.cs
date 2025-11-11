using CommonEntity;
using Galaxy.APIUtility;
using Google.Protobuf;
using Google.Protobuf.WellKnownTypes;
using ITGAdminServiceContract;
using ITGCommonServiceContract;
using Master.Entity;
using Microsoft.AspNetCore.Mvc;
using PolicePortal.Entity;
using Swashbuckle.AspNetCore.Annotations;

namespace InternalPortalAPI
{
    [ApiController]
    [Route("PolicePortal")]
    public class PolicePortalController : Controller
    {
        private readonly IHttpContextAccessor _context;
        private readonly string Token;
        private gRPCMetadata gRPCMetadata;
        public const string ADMINSERVICE_ENDPOINT = "";
        public PolicePortalController(IHttpContextAccessor context)
        {
            Token = context.HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            this.gRPCMetadata = new gRPCMetadata(Token);
        }

        #region PolicePortal

        #region Token
        [HttpPost]
        [Route("getjwt")]
        [SwaggerOperation(Tags = new[] { "PolicePortal" }, Summary = "Get JWT for User Authorization")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> GetJwt(entCredential lentEmployerCredentials)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel())
                {
                    var client1 = new PolicePortalService.PolicePortalServiceClient(channel1);
                    Empty empty = new Empty();
                    entStringData token = await client1.GetJwtAsync(lentEmployerCredentials, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(token));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }
        #endregion


        #region GetPolicePortalInitialData

        [HttpGet]
        [Route("GetPolicePortalInitialData")]
        [SwaggerOperation(Tags = new[] { "PolicePortal" }, Summary = "GetPolicePortalInitialData")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDDLData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> GetPolicePortalInitialData()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel())
                {
                    var client1 = new PolicePortalService.PolicePortalServiceClient(channel1);
                    Empty empty = new Empty();
                    entDDLData lentDDLData = await client1.GetPolicePortalInitialDataAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentDDLData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region CreateNewPolicePortalSearch

        [HttpGet]
        [Route("CreateNewPolicePortalSearch")]
        [SwaggerOperation(Tags = new[] { "PolicePortal" }, Summary = "CreateNewPolicePortalSearch")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPolicePortalSearch))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewPolicePortalSearch()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel())
                {
                    var client1 = new PolicePortalService.PolicePortalServiceClient(channel1);
                    Empty empty = new Empty();
                    entPolicePortalSearch lentPolicePortalSearch = await client1.CreateNewPolicePortalSearchAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPolicePortalSearch));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region SearchPolicePortal

        [HttpPost]
        [Route("SearchPolicePortal")]
        [SwaggerOperation(Tags = new[] { "PolicePortal" }, Summary = "SearchPolicePortal")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPolicePortalSearchResult))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SearchPolicePortal(entPolicePortalSearch aentPolicePortalSearch)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel())
                {
                    var client1 = new PolicePortalService.PolicePortalServiceClient(channel1);
                    entPolicePortalSearchResult lentPolicePortalSearchResult = await client1.SearchPolicePortalAsync(aentPolicePortalSearch, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPolicePortalSearchResult));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region Download Police Report

        [HttpPost]
        [Route("DownloadPolicePortalSearchResultData")]
        [SwaggerOperation(Tags = new[] { "PolicePortal" }, Summary = "DownloadPolicePortalSearchResultData")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> DownloadPolicePortalSearchResultData(entPolicePortalSearch aentPolicePortalSearch)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel())
                {
                    var client1 = new PolicePortalService.PolicePortalServiceClient(channel1);
                    entByteData lentByteData = await client1.DownloadPolicePortalSearchResultDataAsync(aentPolicePortalSearch, gRPCMetadata.metadata);
                    if ((lentByteData?.Msg?.ErrorMessage == null || lentByteData?.Msg?.ErrorMessage?.Count == 0) && lentByteData.ByteData.Length > 0)
                    {
                        HttpContext.Response.Headers.Add("Content-Disposition", "attachment; filename=" + lentByteData.FileName);
                        HttpContext.Response.Headers.Add("Access-Control-Expose-Headers", "Content-Disposition");
                        return await Task.FromResult(File(lentByteData.ByteData.ToArray(), lentByteData.ContentType));
                    }
                    return await Task.FromResult(this.GetResponse(lentByteData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        #endregion

        #region Create Police Report

        [HttpGet]
        [Route("CreatePoliceReport")]
        [SwaggerOperation(Tags = new[] { "PolicePortal" }, Summary = "CreatePoliceReport")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPolicePortalUploadDocument))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreatePoliceReport()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel())
                {
                    var client1 = new PolicePortalService.PolicePortalServiceClient(channel1);
                    Empty empty = new Empty();
                    entPolicePortalUploadDocument lentPolicePortalUploadDocument = await client1.CreatePoliceReportAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPolicePortalUploadDocument));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region Upload Police Report

        [HttpPost]
        [Route("UploadPoliceReport")]
        [SwaggerOperation(Tags = new[] { "PolicePortal" }, Summary = "UploadPoliceReport")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPolicePortalUploadDocument))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> UploadPoliceReport(entPolicePortalUploadDocument aentPolicePortalUploadDocument)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel())
                {
                    var client1 = new PolicePortalService.PolicePortalServiceClient(channel1);
                    entPolicePortalUploadDocument lentPolicePortalUploadDocument = await client1.UploadPoliceReportAsync(aentPolicePortalUploadDocument, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPolicePortalUploadDocument));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region Open Police Report

        [HttpPost]
        [Route("OpenPoliceReport")]
        [SwaggerOperation(Tags = new[] { "PolicePortal" }, Summary = "OpenPoliceReport")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPolicePortalUploadDocument))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenPoliceReport(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel())
                {
                    var client1 = new PolicePortalService.PolicePortalServiceClient(channel1);
                    entPolicePortalUploadDocument lentPolicePortalUploadDocument = await client1.OpenPoliceReportAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPolicePortalUploadDocument));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion        

        #region View Police Report

        [HttpPost]
        [Route("ViewPoliceReport")]
        [SwaggerOperation(Tags = new[] { "PolicePortal" }, Summary = "ViewPoliceReport")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> ViewPoliceReport(entLongData request)
        {
            try
            {
                entByteData Response = new entByteData();
                using (var channel1 = gRPCChannel.GetChannel("MasterServiceEndPoint"))
                {
                    var client1 = new MasterService.MasterServiceClient(channel1);
                    Empty empty = new Empty();
                    //entStringData lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    Response = await client1.ViewDocumentFileAsync(request, gRPCMetadata.metadata);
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

        #endregion

        #region Delete Police Report

        [HttpPost]
        [Route("DeletePoliceReport")]
        [SwaggerOperation(Tags = new[] { "PolicePortal" }, Summary = "DeletePoliceReport")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPolicePortalUploadDocument))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> DeletePoliceReport(entLongData request)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel())
                {
                    var client1 = new PolicePortalService.PolicePortalServiceClient(channel1);
                    entPolicePortalUploadDocument lentPolicePortalUploadDocument = await client1.DeletePoliceReportAsync(request, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentPolicePortalUploadDocument));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion


        [HttpPost]
        [Route("AuthenticatePolicePortalUserwithCaptcha")]
        [SwaggerOperation(Tags = new[] { "PolicePortal" }, Summary = "AuthenticatePolicePortalUserwithCaptcha")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entUser))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> AuthenticatePolicePortalUserwithCaptcha(entCredential aentCredential)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel())
                {
                    var client1 = new PolicePortalService.PolicePortalServiceClient(channel1);
                    Empty empty = new Empty();
                    entUser lentUser = await client1.AuthenticatePolicePortalUserwithCaptchaAsync(aentCredential, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentUser));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }
        [HttpPost]
        [Route("ConverttoMemoryStreamfromBase64")]
        [SwaggerOperation(Tags = new[] { "PolicePortal" }, Summary = "ConverttoMemoryStreamfromBase64")]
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


        #endregion
    }
}
