using ApplicationEntity;
using Galaxy.APIUtility;
using ITGCommonServiceContract;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace InternalPortalAPI
{
    [ApiController]
    [Route("InternalPortal/PermitController")]
    public class PermitController : Controller
    {
        private readonly string Token;
        private gRPCMetadata _gRPCMetadata;

        public PermitController(IHttpContextAccessor context)
        {
            Token = context.HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            this._gRPCMetadata = new gRPCMetadata(Token);
        }

        #region Permit

        [HttpGet]
        [Route("LoadPermitInitialData")]
        [SwaggerOperation(Tags = new[] { "Permit" }, Summary = "LoadPermitInitialData")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDDLData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> LoadPermitInitialData()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("PermitService"))
                {
                    var client = new PermitEntityService.PermitService.PermitServiceClient(channel1);
                    entDDLData response = await client.LoadPermitInitialDataAsync(new Google.Protobuf.WellKnownTypes.Empty(), _gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(response));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpGet]
        [Route("CreateNewPermitSearch")]
        [SwaggerOperation(Tags = new[] { "Permit" }, Summary = "CreateNewPermitSearch")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitSearch))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewPermitSearch()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("PermitService"))
                {
                    var client = new PermitEntityService.PermitService.PermitServiceClient(channel1);
                    entPermitSearch response = await client.CreateNewPermitSearchAsync(new Google.Protobuf.WellKnownTypes.Empty(), _gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(response));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("SearchPermit")]
        [SwaggerOperation(Tags = new[] { "Permit" }, Summary = "SearchPermit")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitSearchResult))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SearchPermit(entPermitSearch request)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("PermitService"))
                {
                    var client = new PermitEntityService.PermitService.PermitServiceClient(channel1);
                    entPermitSearchResult response = await client.SearchPermitAsync(request, _gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(response));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("OpenPermit")]
        [SwaggerOperation(Tags = new[] { "Permit" }, Summary = "OpenPermit")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermit))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenPermit(entLongData request)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("PermitService"))
                {
                    var client = new PermitEntityService.PermitService.PermitServiceClient(channel1);
                    entPermit response = await client.OpenPermitAsync(request, _gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(response));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        [HttpPost]
        [Route("DownloadPermitSearchResultAsExcel")]
        [SwaggerOperation(Tags = new[] { "Permit" }, Summary = "DownloadPermitSearchResultAsExcel")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> DownloadPermitSearchResultAsExcel(entPermitSearch arequest)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("PermitService"))
                {
                    var client = new PermitEntityService.PermitService.PermitServiceClient(channel1);
                    entByteData lentByteData = await client.DownloadPermitSearchResultAsExcelAsync(arequest, _gRPCMetadata.metadata);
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


        #region Permit Change Request

        [HttpPost]
        [Route("CreateNewPermitChangeRequest")]
        [SwaggerOperation(Tags = new[] { "PermitChangeRequest" }, Summary = "CreateNewPermitChangeRequest")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitChangeRequest))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewPermitChangeRequest(entLongData request)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("PermitService"))
                {
                    var client = new PermitEntityService.PermitService.PermitServiceClient(channel1);
                    entPermitChangeRequest response = await client.CreateNewPermitChangeRequestAsync(request, _gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(response));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }
        [HttpPost]
        [Route("SavePermitChangeRequest")]
        [SwaggerOperation(Tags = new[] { "PermitChangeRequest" }, Summary = "SavePermitChangeRequest")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitChangeRequest))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SavePermitChangeRequest(entPermitChangeRequest request)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("PermitService"))
                {
                    var client = new PermitEntityService.PermitService.PermitServiceClient(channel1);
                    entPermitChangeRequest response = await client.SavePermitChangeRequestAsync(request, _gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(response));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("OpenPermitChangeRequest")]
        [SwaggerOperation(Tags = new[] { "PermitChangeRequest" }, Summary = "OpenPermitChangeRequest")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entPermitChangeRequest))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenPermitChangeRequest(entLongData request)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("PermitService"))
                {
                    var client = new PermitEntityService.PermitService.PermitServiceClient(channel1);
                    entPermitChangeRequest response = await client.OpenPermitChangeRequestAsync(request, _gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(response));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        #endregion

        #region AlertPopupForPermitStatusChanged

        [HttpPost]
        [Route("AlertPopupForPermitStatusChanged")]
        [SwaggerOperation(Tags = new[] { "PermitChangeRequest" }, Summary = "AlertPopupForPermitStatusChanged")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> AlertPopupForPermitStatusChanged(entString2Int1 request)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("PermitService"))
                {
                    var client = new PermitEntityService.PermitService.PermitServiceClient(channel1);
                    entStringData response = await client.AlertPopupForPermitStatusChangedAsync(request, _gRPCMetadata.metadata);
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
