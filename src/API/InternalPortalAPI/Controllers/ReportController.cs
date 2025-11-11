using ApplicationEntity;
using Galaxy.APIUtility;
using Google.Protobuf.WellKnownTypes;
using ITGCommonServiceContract;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace InternalPortalAPI
{
    [ApiController]
    [Route("InternalPortal/ReportController")]
    public class ReportController : ControllerBase
    {
        private readonly IHttpContextAccessor _context;
        private readonly string Token;
        private gRPCMetadata _gRPCMetadata;     
        private ReportEntityService.ReportServices.ReportServicesClient? _ReportServiceClient = null;

        public ReportController(IHttpContextAccessor context)
        {
            Token = context.HttpContext.Request.Headers["Authorization"].FirstOrDefault()?.Split(" ").Last();
            this._gRPCMetadata = new gRPCMetadata(Token);
        }
        public class OfficerReportResponse
        {
            public byte[] PdfData { get; set; }
            public Int64 RefusalCount { get; set; }
            public string FileName { get; set; }
            public string ContentType { get; set; }
        }


        #region GetAgentInitialData

        [HttpGet]
        [Route("GetSummaryReportInitialData")]
        [SwaggerOperation(Tags = new[] { "Agent" }, Summary = "GetSummaryReportInitialData")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDDLData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> GetSummaryReportInitialData()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ReportEndPoint"))
                {
                    var client1 = new ReportEntityService.ReportServices.ReportServicesClient(channel1);
                    Empty empty = new Empty();
                    entDDLData lentDDLData = await client1.GetSummaryReportInitialDataAsync(empty, _gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentDDLData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion


        [HttpPost]
        [Route("GetSummaryReportDetailForTransactionAmount")]
        [SwaggerOperation(Tags = new[] { "SummaryReport" }, Summary = "GetSummaryReportDetailForTransactionAmount")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDetailForProviderTypeAndDateList))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> GetSummaryReportDetailForTransactionAmount(entStringData3 aentStringData1)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ReportEndPoint"))
                {
                    var client1 = new ReportEntityService.ReportServices.ReportServicesClient(channel1);
                    Empty empty = new Empty();
                    entDetailForProviderTypeAndDateList lentDetailForProviderTypeAndDateList = new entDetailForProviderTypeAndDateList();
                    lentDetailForProviderTypeAndDateList = await client1.GetSummaryReportDetailForTransactionAmountAsync(aentStringData1, _gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentDetailForProviderTypeAndDateList));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }
        [HttpPost]
        [Route("GetSummaryReportForTransactionAmount")]
        [SwaggerOperation(Tags = new[] { "SummaryReport" }, Summary = "GetSummaryReportForTransactionAmount")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entBasedOnBothProviderTypeAnddate))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> GetSummaryReportForTransactionAmount(entStringData3 aentStringData1)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ReportEndPoint"))
                {
                    var client1 = new ReportEntityService.ReportServices.ReportServicesClient(channel1);
                    Empty empty = new Empty();
                    entBasedOnBothProviderTypeAnddate lentBasedOnBothProviderTypeAnddate = new entBasedOnBothProviderTypeAnddate();
                    lentBasedOnBothProviderTypeAnddate = await client1.GetSummaryReportForTransactionAmountAsync(aentStringData1, _gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentBasedOnBothProviderTypeAnddate));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #region DownloadSummaryReportDetailForTransactionAmount 


        [HttpPost]
        [Route("DownloadSummaryReportDetailForTransactionAmount")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        [SwaggerOperation(Tags = new[] { "SummaryReport / DownloadSummaryReportDetailForTransactionAmount " }, Summary = "DownloadSummaryReportDetailForTransactionAmount")]

        public async Task<IActionResult> DownloadSummaryReportDetailForTransactionAmount(entDetailForProviderTypeAndDate arequest)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ReportEndPoint"))
                {
                    _ReportServiceClient = new ReportEntityService.ReportServices.ReportServicesClient(channel1);
                    entByteData lentByteData = await _ReportServiceClient.DownloadSummaryReportDetailForTransactionAmountAsync(arequest, _gRPCMetadata.metadata);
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

        #region DownloadSummaryReportForTransactionAmount 


        [HttpPost]
        [Route("DownloadSummaryReportForTransactionAmount")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        [SwaggerOperation(Tags = new[] { "SummaryReport / DownloadSummaryReportForTransactionAmount " }, Summary = "DownloadSummaryReportForTransactionAmount")]

        public async Task<IActionResult> DownloadSummaryReportForTransactionAmount(entBasedOnProviderTypeAndDate arequest)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ReportEndPoint"))
                {
                    _ReportServiceClient = new ReportEntityService.ReportServices.ReportServicesClient(channel1);
                    entByteData lentByteData = await _ReportServiceClient.DownloadSummaryReportForTransactionAmountAsync(arequest, _gRPCMetadata.metadata);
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

        #region Officer Task Report

        [HttpGet]
        [Route("CreateOfficerTaskReportDocumentSearch")]
        [SwaggerOperation(Tags = new[] { "SummaryReport" }, Summary = "CreateOfficerTaskReportDocumentSearch")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entOfficerTaskReportDocumentSearch))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> CreateOfficerTaskReportDocumentSearch()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ReportEndPoint"))
                {
                    var client1 = new ReportEntityService.ReportServices.ReportServicesClient(channel1);
                    entOfficerTaskReportDocumentSearch response = await client1.CreateOfficerTaskReportDocumentSearchAsync(new Google.Protobuf.WellKnownTypes.Empty(), _gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(response));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("SearchOfficerTaskReportDocument")]
        [SwaggerOperation(Tags = new[] { "SummaryReport" }, Summary = "SearchOfficerTaskReportDocument")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entOfficerTaskReportDocumentSearchResult))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> SearchOfficerTaskReportDocument(entOfficerTaskReportDocumentSearch request)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ReportEndPoint"))
                {
                    var client1 = new ReportEntityService.ReportServices.ReportServicesClient(channel1);
                    entOfficerTaskReportDocumentSearchResult response = await client1.SearchOfficerTaskReportDocumentAsync(request, _gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(response));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }

        }

        [HttpPost]
        [Route("DownloadOfficerTaskReportAsExcel")]
        [SwaggerOperation(Tags = new[] { "SummaryReport" }, Summary = "DownloadOfficerTaskReportAsExcel")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> DownloadOfficerTaskReportAsExcel(entLongData request)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ReportEndPoint"))
                {
                    var client1 = new ReportEntityService.ReportServices.ReportServicesClient(channel1);
                    entByteData response = await client1.DownloadOfficerTaskReportAsExcelAsync(request, _gRPCMetadata.metadata);
                    //HttpContext.Response.Headers.Add("Content-Disposition", "attachment; filename=" + response.FileName);
                    //HttpContext.Response.Headers.Add("Access-Control-Expose-Headers", "Content-Disposition");
                    return await Task.FromResult(this.File(response.ByteData.ToArray(),response.ContentType,response.FileName));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }


        #endregion

        #region ApplicationApprovedRejectedCountReport

        #region GetInitialDataApplicationApprovedRejectedCountReport

        [HttpGet]
        [Route("GetInitialDataApplicationApprovedRejectedCountReport")]
        [SwaggerOperation(Tags = new[] { "InternalReport" }, Summary = "GetInitialDataApplicationApprovedRejectedCountReport")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDDLData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> GetInitialDataApplicationApprovedRejectedCountReport()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ReportEndPoint"))
                {
                    var client1 = new ReportEntityService.ReportServices.ReportServicesClient(channel1);
                    Empty empty = new Empty();
                    entDDLData lentDDLData = await client1.GetInitialDataApplicationApprovedRejectedCountReportAsync(empty, _gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentDDLData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region GetApplicationApprovedRejectedCountReport

        [HttpPost]
        [Route("GetApplicationApprovedRejectedCountReport")]
        [SwaggerOperation(Tags = new[] { "InternalReport" }, Summary = "GetApplicationApprovedRejectedCountReport")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entApplicationApprovedRejectedCountReport))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> GetApplicationApprovedRejectedCountReport(entApplicationApprovedRejectedCountReportSearch aentApplicationApprovedRejectedCountReportSearch)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ReportEndPoint"))
                {
                    var client1 = new ReportEntityService.ReportServices.ReportServicesClient(channel1);
                    entApplicationApprovedRejectedCountReport lentApplicationApprovedRejectedCountReport = await client1.GetApplicationApprovedRejectedCountReportAsync(aentApplicationApprovedRejectedCountReportSearch, _gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentApplicationApprovedRejectedCountReport));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region DownloadExcelApplicationApprovedRejectedCountReport 

        [HttpPost]
        [Route("DownloadExcelApplicationApprovedRejectedCountReport")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        [SwaggerOperation(Tags = new[] { "InternalReport" }, Summary = "DownloadExcelApplicationApprovedRejectedCountReport")]

        public async Task<IActionResult> DownloadExcelApplicationApprovedRejectedCountReport(entApplicationApprovedRejectedCountReportSearch aentApplicationApprovedRejectedCountReportSearch)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ReportEndPoint"))
                {
                    _ReportServiceClient = new ReportEntityService.ReportServices.ReportServicesClient(channel1);
                    entByteData lentByteData = await _ReportServiceClient.DownloadExcelApplicationApprovedRejectedCountReportAsync(aentApplicationApprovedRejectedCountReportSearch, _gRPCMetadata.metadata);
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

        #region   RDLC ApplicationApprovedRejectedCountReport

        [HttpGet]
        [Route("CreateBiReportForApplicationApprovedRejectedCountReport")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entApplicationApprovedRejectedCountReportSearch))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        [SwaggerOperation(Tags = new[] { "InternalBIReport" }, Summary = "CreateBiReportForApplicationApprovedRejectedCountReport")]
        public async Task<IActionResult> CreateBiReportForApplicationApprovedRejectedCountReport()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ReportEndPoint"))
                {
                    _ReportServiceClient = new ReportEntityService.ReportServices.ReportServicesClient(channel1);
                    entApplicationApprovedRejectedCountReportSearch response = await _ReportServiceClient.CreateReportForApplicationApprovedRejectedCountReportAsync(new Google.Protobuf.WellKnownTypes.Empty(), _gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(response));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("GenerateBiReportForApplicationApprovedRejectedCountReport")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        [SwaggerOperation(Tags = new[] { "InternalBIReport" }, Summary = "GenerateBiReportForApplicationApprovedRejectedCountReport")]
        public async Task<IActionResult> GenerateBiReportForApplicationApprovedRejectedCountReport(entApplicationApprovedRejectedCountReportSearch aentApplicationApprovedRejectedCountReportSearch)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ReportEndPoint"))
                {
                    _ReportServiceClient = new ReportEntityService.ReportServices.ReportServicesClient(channel1);
                    entByteData lentByteData = await _ReportServiceClient.GenerateReportForApplicationApprovedRejectedCountReportAsync(aentApplicationApprovedRejectedCountReportSearch, _gRPCMetadata.metadata);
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

        #region ReportforSummaryReport

        [HttpGet]
        [Route("CreateReportforSummaryReport")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entSummaryreportSearch))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        [SwaggerOperation(Tags = new[] { "InternalBIReport" }, Summary = "CreateReportforSummaryReport")]
        public async Task<IActionResult> CreateReportforSummaryReport()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ReportEndPoint"))
                {
                    _ReportServiceClient = new ReportEntityService.ReportServices.ReportServicesClient(channel1);
                    entSummaryreportSearch response = await _ReportServiceClient.CreateReportforSummaryReportAsync(new Google.Protobuf.WellKnownTypes.Empty(), _gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(response));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("GenerateReportSummaryReport")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        [SwaggerOperation(Tags = new[] { "InternalBIReport" }, Summary = "GenerateReportSummaryReport")]
        public async Task<IActionResult> GenerateReportSummaryReport(entSummaryreportSearch aentSummaryreportSearch)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ReportEndPoint"))
                {
                    _ReportServiceClient = new ReportEntityService.ReportServices.ReportServicesClient(channel1);
                    entByteData lentByteData = await _ReportServiceClient.GenerateReportSummaryReportAsync(aentSummaryreportSearch, _gRPCMetadata.metadata);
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

        #region ReportforSummaryDetailReport

        [HttpGet]
        [Route("CreateReportforSummaryDetailReport")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entSummaryDetailReportSearch))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        [SwaggerOperation(Tags = new[] { "InternalBIReport" }, Summary = "CreateReportforSummaryDetailReport")]
        public async Task<IActionResult> CreateReportforSummaryDetailReport()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ReportEndPoint"))
                {
                    _ReportServiceClient = new ReportEntityService.ReportServices.ReportServicesClient(channel1);
                    entSummaryDetailReportSearch response = await _ReportServiceClient.CreateReportforSummaryDetailReportAsync(new Google.Protobuf.WellKnownTypes.Empty(), _gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(response));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("GenerateReportSummaryDetailReport")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        [SwaggerOperation(Tags = new[] { "InternalBIReport" }, Summary = "GenerateReportSummaryDetailReport")]
        public async Task<IActionResult> GenerateReportSummaryDetailReport(entSummaryDetailReportSearch aentSummaryreportSearch)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ReportEndPoint"))
                {
                    _ReportServiceClient = new ReportEntityService.ReportServices.ReportServicesClient(channel1);
                    entByteData lentByteData = await _ReportServiceClient.GenerateReportSummaryDetailReportAsync(aentSummaryreportSearch, _gRPCMetadata.metadata);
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

        #region GetInitialDataForReportFileFormat

        [HttpGet]
        [Route("GetInitialDataForReportFileFormat")]
        [SwaggerOperation(Tags = new[] { "InternalReport" }, Summary = "GetInitialDataForReportFileFormat")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDDLData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> GetInitialDataForReportFileFormat()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("BiReportService"))
                {
                    var client1 = new BiReportEntityService.ReportServerService.ReportServerServiceClient(channel1);
                    Empty empty = new Empty();
                    entDDLData lentDDLData = await client1.GetInitialDataForReportFileFormatAsync(empty, _gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentDDLData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region OfficerAssignedHistoryReport

        #region GetInitialDataForOfficerAssignedHistoryReport

        [HttpGet]
        [Route("GetInitialDataForOfficerAssignedHistoryReport")]
        [SwaggerOperation(Tags = new[] { "InternalReport" }, Summary = "GetInitialDataForOfficerAssignedHistoryReport")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDDLData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> GetInitialDataForOfficerAssignedHistoryReport()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ReportEndPoint"))
                {
                    var client1 = new ReportEntityService.ReportServices.ReportServicesClient(channel1);
                    Empty empty = new Empty();
                    entDDLData lentDDLData = await client1.GetInitialDataForOfficerAssignedHistoryReportAsync(empty, _gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentDDLData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region GetOfficerAssignedHistoryReport

        [HttpPost]
        [Route("GetOfficerAssignedHistoryReport")]
        [SwaggerOperation(Tags = new[] { "InternalReport" }, Summary = "GetOfficerAssignedHistoryReport")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entOfficerAssignedHistoryReport))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> GetOfficerAssignedHistoryReport(entOfficerAssignedHistoryReportSearch aentOfficerAssignedHistoryReportSearch)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ReportEndPoint"))
                {
                    var client1 = new ReportEntityService.ReportServices.ReportServicesClient(channel1);
                    entOfficerAssignedHistoryReport lentOfficerAssignedHistoryReport = await client1.GetOfficerAssignedHistoryReportAsync(aentOfficerAssignedHistoryReportSearch, _gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentOfficerAssignedHistoryReport));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region DownloadExcelOfficerAssignedHistoryReport 

        [HttpPost]
        [Route("DownloadExcelOfficerAssignedHistoryReport")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        [SwaggerOperation(Tags = new[] { "InternalReport" }, Summary = "DownloadExcelOfficerAssignedHistoryReport")]

        public async Task<IActionResult> DownloadExcelOfficerAssignedHistoryReport(entOfficerAssignedHistoryReportSearch aentOfficerAssignedHistoryReportSearch)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ReportEndPoint"))
                {
                    _ReportServiceClient = new ReportEntityService.ReportServices.ReportServicesClient(channel1);
                    entByteData lentByteData = await _ReportServiceClient.DownloadExcelOfficerAssignedHistoryReportAsync(aentOfficerAssignedHistoryReportSearch, _gRPCMetadata.metadata);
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
        #region IndividualOfficerProcessingReport

        #region GetInitialDataIndividualOfficerProcessingReport

        [HttpGet]
        [Route("GetInitialDataIndividualOfficerProcessingReport")]
        [SwaggerOperation(Tags = new[] { "InternalBIReport" }, Summary = "GetInitialDataIndividualOfficerProcessingReport")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDDLData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> GetInitialDataIndividualOfficerProcessingReport()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ReportEndPoint"))
                {
                    var client1 = new ReportEntityService.ReportServices.ReportServicesClient(channel1);
                    Empty empty = new Empty();
                    entDDLData lentDDLData = await client1.GetInitialDataIndividualOfficerProcessingReportAsync(empty, _gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentDDLData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion

        #region   CreateIndividualOfficerProcessingReport

        [HttpGet]
        [Route("CreateIndividualOfficerProcessingReport")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entIndividualOfficerProcessingReport))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        [SwaggerOperation(Tags = new[] { "InternalBIReport" }, Summary = "CreateIndividualOfficerProcessingReport")]
        public async Task<IActionResult> CreateIndividualOfficerProcessingReport()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ReportEndPoint"))
                {
                    _ReportServiceClient = new ReportEntityService.ReportServices.ReportServicesClient(channel1);
                    entIndividualOfficerProcessingReport response = await _ReportServiceClient.CreateIndividualOfficerProcessingReportAsync(new Google.Protobuf.WellKnownTypes.Empty(), _gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(response));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }
        #endregion

        #region GenerateIndividualOfficerProcessingReport
        [HttpPost]
        [Route("GenerateIndividualOfficerProcessingReport")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        [SwaggerOperation(Tags = new[] { "InternalBIReport" }, Summary = "GenerateIndividualOfficerProcessingReport")]
        public async Task<IActionResult> GenerateIndividualOfficerProcessingReport(entIndividualOfficerProcessingReport aentIndividualOfficerProcessingReport)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ReportEndPoint"))
                {
                    _ReportServiceClient = new ReportEntityService.ReportServices.ReportServicesClient(channel1);
                    entByteData lentByteData = await _ReportServiceClient.GenerateIndividualOfficerProcessingReportAsync(aentIndividualOfficerProcessingReport, _gRPCMetadata.metadata);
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


        #region CheckIfRefusalCountIsThereOrNot
        [HttpPost]
        [Route("CheckIfRefusalCountIsThereOrNot")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entStringData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        [SwaggerOperation(Tags = new[] { "InternalBIReport" }, Summary = "CheckIfRefusalCountIsThereOrNot")]
        public async Task<IActionResult> CheckIfRefusalCountIsThereOrNot(entIndividualOfficerProcessingReport aentIndividualOfficerProcessingReport)
        {

            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ReportEndPoint"))
                {
                    var client1 = new ReportEntityService.ReportServices.ReportServicesClient(channel1);
                    Empty empty = new Empty();
                    entStringData lentStringData = await client1.CheckIfRefusalCountIsThereOrNotAsync(aentIndividualOfficerProcessingReport, _gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentStringData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }
        #endregion


        #region DownloadExcelIndividualOfficerProcessingRefusalReport 

        [HttpPost]
        [Route("DownloadExcelIndividualOfficerProcessingRefusalReport")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        [SwaggerOperation(Tags = new[] { "InternalBIReport" }, Summary = "DownloadExcelIndividualOfficerProcessingRefusalReport")]

        public async Task<IActionResult> DownloadExcelIndividualOfficerProcessingRefusalReport(entIndividualOfficerProcessingReport aentIndividualOfficerProcessingReport)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ReportEndPoint"))
                {
                    _ReportServiceClient = new ReportEntityService.ReportServices.ReportServicesClient(channel1);
                    entByteData lentByteData = await _ReportServiceClient.DownloadExcelIndividualOfficerProcessingRefusalReportAsync(aentIndividualOfficerProcessingReport, _gRPCMetadata.metadata);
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

        #region RDLC  Appeal Application Report


        #region GetInitialDataAppealApplicationReport

        [HttpGet]
        [Route("GetInitialDataAppealApplicationReport")]
        [SwaggerOperation(Tags = new[] { "InternalBIReport" }, Summary = "GetInitialDataAppealApplicationReport")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entDDLData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        public async Task<IActionResult> GetInitialDataAppealApplicationReport()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ReportEndPoint"))
                {
                    var client1 = new ReportEntityService.ReportServices.ReportServicesClient(channel1);
                    Empty empty = new Empty();
                    entDDLData lentDDLData = await client1.GetInitialDataAppealApplicationReportAsync(empty, _gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(lentDDLData));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        #endregion 

        #region   CreateAppealApplicationReport

        [HttpGet]
        [Route("CreateAppealApplicationReport")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entAppealApplicationReport))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        [SwaggerOperation(Tags = new[] { "InternalBIReport" }, Summary = "CreateAppealApplicationReport")]
        public async Task<IActionResult> CreateAppealApplicationReport()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ReportEndPoint"))
                {
                    _ReportServiceClient = new ReportEntityService.ReportServices.ReportServicesClient(channel1);
                    entAppealApplicationReport response = await _ReportServiceClient.CreateAppealApplicationReportAsync(new Google.Protobuf.WellKnownTypes.Empty(), _gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(response));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }
        #endregion

        #region GenerateAppealApplicationReport
        [HttpPost]
        [Route("GenerateAppealApplicationReport")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        [SwaggerOperation(Tags = new[] { "InternalBIReport" }, Summary = "GenerateAppealApplicationReport")]
        public async Task<IActionResult> GenerateAppealApplicationReport(entAppealApplicationReport aentAppealApplicationReport)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ReportEndPoint"))
                {
                    _ReportServiceClient = new ReportEntityService.ReportServices.ReportServicesClient(channel1);
                    entByteData lentByteData = await _ReportServiceClient.GenerateAppealApplicationReportAsync(aentAppealApplicationReport, _gRPCMetadata.metadata);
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


        [HttpGet]
        [Route("CreateMonthlyApplicationReport")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entAppealApplicationReport))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        [SwaggerOperation(Tags = new[] { "InternalBIReport" }, Summary = "CreateMonthlyApplicationReport")]
        public async Task<IActionResult> CreateMonthlyApplicationReport()
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ReportEndPoint"))
                {
                    _ReportServiceClient = new ReportEntityService.ReportServices.ReportServicesClient(channel1);
                    entAppealApplicationReport response = await _ReportServiceClient.CreateMonthlyApplicationReportAsync(new Google.Protobuf.WellKnownTypes.Empty(), _gRPCMetadata.metadata);
                    return await Task.FromResult(this.GetResponse(response));
                }
            }
            catch (Exception ex)
            {
                return await Task.FromResult(this.GetErrorMessage(ex));
            }
        }

        [HttpPost]
        [Route("GenerateMonthlyApplicationReport")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        [SwaggerOperation(Tags = new[] { "InternalBIReport" }, Summary = "GenerateMonthlyApplicationReport")]
        public async Task<IActionResult> GenerateMonthlyApplicationReport(entAppealApplicationReport aentAppealApplicationReport)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ReportEndPoint"))
                {
                    _ReportServiceClient = new ReportEntityService.ReportServices.ReportServicesClient(channel1);
                    entByteData lentByteData = await _ReportServiceClient.GenerateMonthlyApplicationReportAsync(aentAppealApplicationReport, _gRPCMetadata.metadata);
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

        [HttpPost]
        [Route("DownloadExcelforMonthlyApplicationReport")]
        [ProducesResponseType(StatusCodes.Status200OK, Type = typeof(entByteData))]
        [ProducesResponseType(StatusCodes.Status400BadRequest, Type = typeof(entIEMessage))]
        [SwaggerOperation(Tags = new[] { "InternalBIReport" }, Summary = "DownloadExcelforMonthlyApplicationReport")]

        public async Task<IActionResult> DownloadExcelforMonthlyApplicationReport(entAppealApplicationReport aentAppealApplicationReport)
        {
            try
            {
                using (var channel1 = gRPCChannel.GetChannel("ReportEndPoint"))
                {
                    _ReportServiceClient = new ReportEntityService.ReportServices.ReportServicesClient(channel1);
                    entByteData lentByteData = await _ReportServiceClient.DownloadExcelforMonthlyApplicationReportAsync(aentAppealApplicationReport, _gRPCMetadata.metadata);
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
    }
}
