using ApplicationEntity;
using Galaxy.APIUtility;
using ITGCommonServiceContract;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace InternalPortalAPI
{
    [ApiController]
    [Route("InternalPortal/ExemptionController")]
    public class ExemptionController : Controller
    {
        private readonly string Token;
        private gRPCMetadata _gRPCMetadata;

        public ExemptionController(IHttpContextAccessor context)
        {
            Token = context.HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            this._gRPCMetadata = new gRPCMetadata(Token);
        }

        #region Exemption

        [HttpGet]
        [Route("LoadExemptionInitialData")]
        [SwaggerOperation(Tags = new[] { "Exemption" }, Summary = "LoadExemptionInitialData")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDDLData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadExemptionInitialData()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ExemptionService"))
                {
                    var client = new ExemptionEntityService.ExemptionService.ExemptionServiceClient(channel1);
                    entDDLData response = await client.LoadExemptionInitialDataAsync(new Google.Protobuf.WellKnownTypes.Empty(), _gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(response));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpGet]
        [Route("CreateNewExemptionSearch")]
        [SwaggerOperation(Tags = new[] { "Exemption" }, Summary = "CreateNewExemptionSearch")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entExemptionSearch))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewExemptionSearch()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ExemptionService"))
                {
                    var client = new ExemptionEntityService.ExemptionService.ExemptionServiceClient(channel1);
                    entExemptionSearch response = await client.CreateNewExemptionSearchAsync(new Google.Protobuf.WellKnownTypes.Empty(), _gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(response));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("SearchExemption")]
        [SwaggerOperation(Tags = new[] { "Exemption" }, Summary = "SearchExemption")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entExemptionSearchResult))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SearchExemption(entExemptionSearch request)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ExemptionService"))
                {
                    var client = new ExemptionEntityService.ExemptionService.ExemptionServiceClient(channel1);
                    entExemptionSearchResult response = await client.SearchExemptionAsync(request, _gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(response));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("OpenExemption")]
        [SwaggerOperation(Tags = new[] { "Exemption" }, Summary = "OpenExemption")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entExemption))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenExemption(entLongData request)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ExemptionService"))
                {
                    var client = new ExemptionEntityService.ExemptionService.ExemptionServiceClient(channel1);
                    entExemption response = await client.OpenExemptionAsync(request, _gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(response));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        [HttpPost]
        [Route("DownloadExemptionSearchResultAsExcel")]
        [SwaggerOperation(Tags = new[] { "Exemption" }, Summary = "DownloadExemptionSearchResultAsExcel")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> DownloadExemptionSearchResultAsExcel(entExemptionSearch arequest)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ExemptionService"))
                {
                    var client = new ExemptionEntityService.ExemptionService.ExemptionServiceClient(channel1);
                    entByteData lentByteData = await client.DownloadExemptionSearchResultAsExcelAsync(arequest, _gRPCMetadata.metadata);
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


        #region Exemption Change Request

        [HttpPost]
        [Route("CreateNewExemptionChangeRequest")]
        [SwaggerOperation(Tags = new[] { "ExemptionChangeRequest" }, Summary = "CreateNewExemptionChangeRequest")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entExemptionChangeRequest))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewExemptionChangeRequest(entLongData request)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ExemptionService"))
                {
                    var client = new ExemptionEntityService.ExemptionService.ExemptionServiceClient(channel1);
                    entExemptionChangeRequest response = await client.CreateNewExemptionChangeRequestAsync(request, _gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(response));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }
        [HttpPost]
        [Route("SaveExemptionChangeRequest")]
        [SwaggerOperation(Tags = new[] { "ExemptionChangeRequest" }, Summary = "SaveExemptionChangeRequest")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entExemptionChangeRequest))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SaveExemptionChangeRequest(entExemptionChangeRequest request)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ExemptionService"))
                {
                    var client = new ExemptionEntityService.ExemptionService.ExemptionServiceClient(channel1);
                    entExemptionChangeRequest response = await client.SaveExemptionChangeRequestAsync(request, _gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(response));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("OpenExemptionChangeRequest")]
        [SwaggerOperation(Tags = new[] { "ExemptionChangeRequest" }, Summary = "OpenExemptionChangeRequest")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entExemptionChangeRequest))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenExemptionChangeRequest(entLongData request)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ExemptionService"))
                {
                    var client = new ExemptionEntityService.ExemptionService.ExemptionServiceClient(channel1);
                    entExemptionChangeRequest response = await client.OpenExemptionChangeRequestAsync(request, _gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(response));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        #endregion

        #region AlertPopupForExemptionStatusChanged

        [HttpPost]
        [Route("AlertPopupForExemptionStatusChanged")]
        [SwaggerOperation(Tags = new[] { "ExemptionChangeRequest" }, Summary = "AlertPopupForExemptionStatusChanged")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> AlertPopupForExemptionStatusChanged(entLongStringData request)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ExemptionService"))
                {
                    var client = new ExemptionEntityService.ExemptionService.ExemptionServiceClient(channel1);
                    entStringData response = await client.AlertPopupForExemptionStatusChangedAsync(request, _gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(response));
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
