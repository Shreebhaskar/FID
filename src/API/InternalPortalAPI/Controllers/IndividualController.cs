using ApplicationEntity;
using Galaxy.APIUtility;
using Google.Protobuf.WellKnownTypes;
using ITGCommonServiceContract;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace InternalPortalAPI
{
    [ApiController]
    [Route("InternalPortal/Individual")]
    public class IndividualController : Controller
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

        #region Individual

        #region GetIndividualUserInitialData

        [HttpGet]
        [Route("GetIndividualUserInitialData")]
        [SwaggerOperation(Tags = new[] { "Individual" }, Summary = "GetIndividualUserInitialData")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDDLData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> GetIndividualUserInitialData()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("IndividualProfileEndPoint"))
                {
                    var client1 = new IndividualEntityService.IndividualService.IndividualServiceClient(channel1);
                    Empty empty = new Empty();
                    entDDLData lentDDLData = await client1.GetIndividualUserInitialDataAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentDDLData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region CreateNewIndividualUserSearch

        [HttpGet]
        [Route("CreateNewIndividualUserSearch")]
        [SwaggerOperation(Tags = new[] { "Individual" }, Summary = "CreateNewIndividualUserSearch")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entAgentSearch))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateNewIndividualUserSearch()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("IndividualProfileEndPoint"))
                {
                    var client1 = new IndividualEntityService.IndividualService.IndividualServiceClient(channel1);
                    Empty empty = new Empty();
                    entIndividualUserSearch lentIndividualUserSearch = await client1.CreateNewIndividualUserSearchAsync(empty, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentIndividualUserSearch));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region SearchIndividualUser

        [HttpPost]
        [Route("SearchIndividualUser")]
        [SwaggerOperation(Tags = new[] { "Individual" }, Summary = "SearchIndividualUser")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entIndividualUserSearchResult))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SearchIndividualUser(entIndividualUserSearch aentIndividualUserSearch)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("IndividualProfileEndPoint"))
                {
                    var client1 = new IndividualEntityService.IndividualService.IndividualServiceClient(channel1);
                    entIndividualUserSearchResult lentIndividualUserSearchResult = await client1.SearchIndividualUserAsync(aentIndividualUserSearch, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentIndividualUserSearchResult));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region OpenIndividualUserWithChilds

        [HttpPost]
        [Route("OpenIndividualUserWithChilds")]
        [SwaggerOperation(Tags = new[] { "Individual" }, Summary = "OpenIndividualUserWithChilds")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entIndividualUser))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> OpenIndividualUserWithChilds(entLongData aentLongData)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("IndividualProfileEndPoint"))
                {
                    var client1 = new IndividualEntityService.IndividualService.IndividualServiceClient(channel1);
                    entIndividualUser lentIndividualUser = await client1.OpenIndividualUserWithChildsAsync(aentLongData, gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentIndividualUser));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region DownloadViewIndividualScreenResultData 


        [HttpPost]
        [Route("DownloadViewIndividualScreenResultData")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        [SwaggerOperation(Tags = new[] { "Individual" }, Summary = "DownloadViewIndividualScreenResultData")]

        public async Task<IActionResult> DownloadViewIndividualScreenResultData(entIndividualUserSearch arequest)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("IndividualProfileEndPoint"))
                {
                    var client1 = new IndividualEntityService.IndividualService.IndividualServiceClient(channel1);
                    entByteData lentByteData = await client1.DownloadViewIndividualScreenResultDataAsync(arequest, gRPCMetadata.metadata);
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

        #endregion
    }
}
