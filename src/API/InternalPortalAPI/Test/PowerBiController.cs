using ApplicationEntity;
using BiReportEntityService;
using Galaxy.APIUtility;
using Google.Protobuf.WellKnownTypes;
using ITGCommonServiceContract;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace InternalPortalAPI.Test
{
    [ApiController]
    [Route("api/report")]
    public class PowerBiController : Controller
    {
        private readonly IHttpContextAccessor _context;
        private readonly string Token;
        private gRPCMetadata _gRPCMetadata;
        //private ReportEntityService.ReportServices.ReportServicesClient? _ReportServiceClient = null;

        public PowerBiController(IHttpContextAccessor context)
        {
            Token = context.HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            this._gRPCMetadata = new gRPCMetadata(Token);
            _httpClient = new HttpClient();
        }
        private readonly HttpClient _httpClient;


        [HttpGet]
        [Route("CreateGenerateReportRequest")]
        [SwaggerOperation(Tags = new[] { "BiReport" }, Summary = "CreateGenerateReportRequest")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entReportRequest))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateGenerateReportRequest()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("BiReportService"))
                {
                    var client = new ReportServerService.ReportServerServiceClient(channel1);
                    entReportRequest response = await client.CreateGenerateReportRequestAsync(new Empty(), _gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(response));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("GenerateReport")]
        [SwaggerOperation(Tags = new[] { "BiReport" }, Summary = "GenerateReport")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entReportResponse))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> GenerateReport(entReportRequest request)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("BiReportService"))
                {
                    var client = new ReportServerService.ReportServerServiceClient(channel1);
                    entReportResponse response = await client.GenerateReportAsync(request, _gRPCMetadata.metadata);
                    return await Task.FromResult(this.File(response.ByteData.ToArray(), response.ContentType, response.FileName));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }





        //[HttpGet("list")]
        //[SwaggerOperation(Tags = new[] { "Power Bi" }, Summary = "powerbireport")]
        //[ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData))]
        //[ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        //public async Task<IActionResult> GetReports()
        //{
        //    try
        //    {
        //        using var handler = new HttpClientHandler
        //        {
        //            UseDefaultCredentials = true
        //        };
        //        var client = new HttpClient(handler);
        //        var url = "http://192.168.0.165/Reports/api/v2.0/PowerBIReports";

        //        try
        //        {
        //            var response = await client.GetAsync(url);
        //            if (response.IsSuccessStatusCode)
        //            {
        //                var content = await response.Content.ReadAsStringAsync();
        //                return Ok(content);
        //            }
        //            else
        //            {
        //                return StatusCode((int)response.StatusCode, response.ReasonPhrase);
        //            }
        //        }
        //        catch (Exception ex)
        //        {
        //            Console.WriteLine($"Exception occurred: {ex.Message}");
        //        }

        //        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue(
        //            "Basic", Convert.ToBase64String(Encoding.UTF8.GetBytes("welcome:12345")));

        //        var response = await _httpClient.GetAsync(reportServerUrl);

        //        if (response.IsSuccessStatusCode)
        //        {
        //            var reports = await response.Content.ReadFromJsonAsync<IEnumerable<dynamic>>();
        //            return Ok(reports);
        //        }
        //        else
        //        {
        //            return StatusCode((int)response.StatusCode, response.ReasonPhrase);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(500, $"Internal server error: {ex.Message}");
        //    }
        //}


        //[HttpPost]
        //[Route("powerbireport")]
        //[SwaggerOperation(Tags = new[] { "Power Bi" }, Summary = "powerbireport")]
        //[ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData))]
        //[ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        //public IActionResult GetPowerBiReportApi()
        //{
        //    Build the report URL
        //    string reportUrl = $"{reportServerUrl}?%2f{reportPath}&rs:embed=true";

        //    Return the URL
        //    return Ok(new { });
        //}
    }
}
