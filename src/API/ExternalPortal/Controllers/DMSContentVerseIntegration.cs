using ExternalEntity;
using Galaxy.APIUtility;
using Google.Protobuf.WellKnownTypes;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace ExternalPortalAPI
{
    [ApiController]
    [Route("DMS")]
    public class DMSContentVerseIntegration : ControllerBase
    {
        private readonly IHttpContextAccessor _context;
        private readonly string Token;
        private gRPCMetadata gRPCMetadata;
        public const string ADMINSERVICE_ENDPOINT = "";
        public DMSContentVerseIntegration(IHttpContextAccessor context)
        {
            Token = context.HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            this.gRPCMetadata = new gRPCMetadata(Token);
        }

        [HttpGet]
        [Route("GetLoginSessionID")]
        [SwaggerOperation(Tags = new[] { "DMS" }, Summary = "GetLoginSessionID")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringDataDMS))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entMessageDMS))]
        public async Task<IActionResult> GetLoginSessionID()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("PortalRegistrastionEndPoint"))
                {
                    var client1 = new DMSService.DMSServiceClient(channel1);
                    Empty empty = new Empty();
                    entStringDataDMS lentStringData = await client1.GetLoginSessionIDAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStringData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("GetTheFolderDetailsByFolderName")]
        [SwaggerOperation(Tags = new[] { "DMS" }, Summary = "GetTheFolderDetailsByFolderName")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringDataDMS))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entMessageDMS))]
        public async Task<IActionResult> GetTheFolderDetailsByFolderName(entPassingParamsDMS aentPassingParams)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("PortalRegistrastionEndPoint"))
                {
                    var client1 = new DMSService.DMSServiceClient(channel1);
                    //Empty empty = new Empty();
                    entStringDataDMS lentStringData = await client1.GetTheFolderDetailsByFolderNameAsync(aentPassingParams, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStringData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("CheckWhetherPermissionsForUserInFolder")]
        [SwaggerOperation(Tags = new[] { "DMS" }, Summary = "CheckWhetherPermissionsForUserInFolder")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringDataDMS))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entMessageDMS))]
        public async Task<IActionResult> CheckWhetherPermissionsForUserInFolder(entPassingParamsDMS aentPassingParams)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("PortalRegistrastionEndPoint"))
                {
                    var client1 = new DMSService.DMSServiceClient(channel1);
                    //Empty empty = new Empty();
                    entStringDataDMS lentStringData = await client1.CheckWhetherPermissionsForUserInFolderAsync(aentPassingParams, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStringData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("GetAllDocumentTypes")]
        [SwaggerOperation(Tags = new[] { "DMS" }, Summary = "GetAllDocumentTypes")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringDataDMS))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entMessageDMS))]
        public async Task<IActionResult> GetAllDocumentTypes(entPassingParamsDMS aentPassingParams)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("PortalRegistrastionEndPoint"))
                {
                    var client1 = new DMSService.DMSServiceClient(channel1);
                    //Empty empty = new Empty();
                    entStringDataDMS lentStringData = await client1.GetAllDocumentTypesAsync(aentPassingParams, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStringData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("GetAllIndicesOfDocumentType")]
        [SwaggerOperation(Tags = new[] { "DMS" }, Summary = "GetAllIndicesOfDocumentType")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringDataDMS))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entMessageDMS))]
        public async Task<IActionResult> GetAllIndicesOfDocumentType(entPassingParamsDMS aentPassingParams)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("PortalRegistrastionEndPoint"))
                {
                    var client1 = new DMSService.DMSServiceClient(channel1);
                    //Empty empty = new Empty();
                    entStringDataDMS lentStringData = await client1.GetAllIndicesOfDocumentTypeAsync(aentPassingParams, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStringData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("LogOutTheLoggedInUserBySessionId")]
        [SwaggerOperation(Tags = new[] { "DMS" }, Summary = "LogOutTheLoggedInUserBySessionId")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringDataDMS))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entMessageDMS))]
        public async Task<IActionResult> LogOutTheLoggedInUserBySessionId(entPassingParamsDMS aentPassingParams)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("PortalRegistrastionEndPoint"))
                {
                    var client1 = new DMSService.DMSServiceClient(channel1);
                    //Empty empty = new Empty();
                    entStringDataDMS lentStringData = await client1.LogOutTheLoggedInUserBySessionIdAsync(aentPassingParams, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStringData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("SaveDocumentInContentVerse")]
        [SwaggerOperation(Tags = new[] { "DMS" }, Summary = "SaveDocumentInContentVerse")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringDataDMS))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entMessageDMS))]
        public async Task<IActionResult> SaveDocumentInContentVerse(entPassingParamsDMS aentPassingParams)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("PortalRegistrastionEndPoint"))
                {
                    var client1 = new DMSService.DMSServiceClient(channel1);
                    //Empty empty = new Empty();
                    entStringDataDMS lentStringData = await client1.SaveDocumentInContentVerseAsync(aentPassingParams, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStringData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("SaveDocumentInContentVerseInSingleMethod")]
        [SwaggerOperation(Tags = new[] { "DMS" }, Summary = "SaveDocumentInContentVerseInSingleMethod")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringDataDMS))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entMessageDMS))]
        public async Task<IActionResult> SaveDocumentInContentVerseInSingleMethod(entPassingParamsDMS aentPassingParams)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("PortalRegistrastionEndPoint"))
                {
                    var client1 = new DMSService.DMSServiceClient(channel1);
                    //Empty empty = new Empty();
                    entStringDataDMS lentStringData = await client1.SaveDocumentInContentVerseInSingleMethodAsync(aentPassingParams, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStringData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("DownloadDocumentFromContentVerse")]
        [SwaggerOperation(Tags = new[] { "DMS" }, Summary = "DownloadDocumentFromContentVerse")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringDataDMS))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entMessageDMS))]
        public async Task<IActionResult> DownloadDocumentFromContentVerse(entPassingParamsDMS aentPassingParams)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("PortalRegistrastionEndPoint"))
                {
                    var client1 = new DMSService.DMSServiceClient(channel1);
                    //Empty empty = new Empty();
                    entStringDataDMS lentStringData = await client1.DownloadDocumentFromContentVerseAsync(aentPassingParams, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStringData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("CreateNewNode")]
        [SwaggerOperation(Tags = new[] { "DMS" }, Summary = "CreateNewNode")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringDataDMS))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entMessageDMS))]
        public async Task<IActionResult> CreateNewNode(entPassingParamsDMS aentPassingParams)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("PortalRegistrastionEndPoint"))
                {
                    var client1 = new DMSService.DMSServiceClient(channel1);
                    //Empty empty = new Empty();
                    entStringDataDMS lentStringData = await client1.CreateNewNodeAsync(aentPassingParams, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStringData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("RenameNode")]
        [SwaggerOperation(Tags = new[] { "DMS" }, Summary = "RenameNode")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringDataDMS))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entMessageDMS))]
        public async Task<IActionResult> RenameNode(entPassingParamsDMS aentPassingParams)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("PortalRegistrastionEndPoint"))
                {
                    var client1 = new DMSService.DMSServiceClient(channel1);
                    //Empty empty = new Empty();
                    entStringDataDMS lentStringData = await client1.RenameNodeAsync(aentPassingParams, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStringData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("UpdateDocumentMetaDataValues")]
        [SwaggerOperation(Tags = new[] { "DMS" }, Summary = "UpdateDocumentMetaDataValues")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringDataDMS))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entMessageDMS))]
        public async Task<IActionResult> UpdateDocumentMetaDataValues(entPassingParamsDMS aentPassingParams)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("PortalRegistrastionEndPoint"))
                {
                    var client1 = new DMSService.DMSServiceClient(channel1);
                    //Empty empty = new Empty();
                    entStringDataDMS lentStringData = await client1.UpdateDocumentMetaDataValuesAsync(aentPassingParams, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStringData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("DeleteDocument")]
        [SwaggerOperation(Tags = new[] { "DMS" }, Summary = "DeleteDocument")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringDataDMS))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entMessageDMS))]
        public async Task<IActionResult> DeleteDocument(entPassingParamsDMS aentPassingParams)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("PortalRegistrastionEndPoint"))
                {
                    var client1 = new DMSService.DMSServiceClient(channel1);
                    //Empty empty = new Empty();
                    entStringDataDMS lentStringData = await client1.DeleteDocumentAsync(aentPassingParams, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStringData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("DeleteNode")]
        [SwaggerOperation(Tags = new[] { "DMS" }, Summary = "DeleteNode")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringDataDMS))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entMessageDMS))]
        public async Task<IActionResult> DeleteNode(entPassingParamsDMS aentPassingParams)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("PortalRegistrastionEndPoint"))
                {
                    var client1 = new DMSService.DMSServiceClient(channel1);
                    //Empty empty = new Empty();
                    entStringDataDMS lentStringData = await client1.DeleteNodeAsync(aentPassingParams, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStringData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("MoveDocumentToAnotherFolder")]
        [SwaggerOperation(Tags = new[] { "DMS" }, Summary = "MoveDocumentToAnotherFolder")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringDataDMS))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entMessageDMS))]
        public async Task<IActionResult> MoveDocumentToAnotherFolder(entPassingParamsDMS aentPassingParams)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("PortalRegistrastionEndPoint"))
                {
                    var client1 = new DMSService.DMSServiceClient(channel1);
                    //Empty empty = new Empty();
                    entStringDataDMS lentStringData = await client1.MoveDocumentToAnotherFolderAsync(aentPassingParams, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStringData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("CopyDocumentandFoldertoAnotherFolder")]
        [SwaggerOperation(Tags = new[] { "DMS" }, Summary = "CopyDocumentandFoldertoAnotherFolder")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringDataDMS))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entMessageDMS))]
        public async Task<IActionResult> CopyDocumentandFoldertoAnotherFolder(entPassingParamsDMS aentPassingParams)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("PortalRegistrastionEndPoint"))
                {
                    var client1 = new DMSService.DMSServiceClient(channel1);
                    //Empty empty = new Empty();
                    entStringDataDMS lentStringData = await client1.CopyDocumentandFoldertoAnotherFolderAsync(aentPassingParams, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStringData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("MoveFolderToAnotherFolder")]
        [SwaggerOperation(Tags = new[] { "DMS" }, Summary = "MoveFolderToAnotherFolder")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringDataDMS))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entMessageDMS))]
        public async Task<IActionResult> MoveFolderToAnotherFolder(entPassingParamsDMS aentPassingParams)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("PortalRegistrastionEndPoint"))
                {
                    var client1 = new DMSService.DMSServiceClient(channel1);
                    //Empty empty = new Empty();
                    entStringDataDMS lentStringData = await client1.MoveFolderToAnotherFolderAsync(aentPassingParams, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStringData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("GetNodeData")]
        [SwaggerOperation(Tags = new[] { "DMS" }, Summary = "GetNodeData")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringDataDMS))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entMessageDMS))]
        public async Task<IActionResult> GetNodeData(entPassingParamsDMS aentPassingParams)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("PortalRegistrastionEndPoint"))
                {
                    var client1 = new DMSService.DMSServiceClient(channel1);
                    //Empty empty = new Empty();
                    entStringDataDMS lentStringData = await client1.GetNodeDataAsync(aentPassingParams, gRPCMetadata.metadata);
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
