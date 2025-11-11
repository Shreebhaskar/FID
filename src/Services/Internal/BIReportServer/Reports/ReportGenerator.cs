using ApplicationEntity;
using Azure.Core;
using DocumentFormat.OpenXml.Office2016.Excel;
using Galaxy.BaseObjects;
using Galaxy.Common;
using Google.Protobuf.Collections;
using Google.Protobuf.WellKnownTypes;
using Grpc.Core;
using ITGCommonServiceContract;
using ReportExecutionService;
using System.ServiceModel;

namespace ReportServerService
{
    public static class ReportGenerator
    {
        private static RenderRequest _renderRequest = null;
        private static TrustedUserHeader _trustedUserHeader = null;
        private static ReportExecutionServiceSoapClient _reportClient = null;

        public static async Task<busReportResponse> GenerateReport(busReportRequest request)
        {
            busReportResponse lbusBiReportResponse = new busReportResponse();
            if (!ValidateReportParams(ref lbusBiReportResponse, request))
                return lbusBiReportResponse;

            string reportPath = request.report_path;
            ParameterValue[] parameters = null;
            LoadReportResponse loadReportResponse = null;
            RenderResponse renderResponse = null;
            try
            {
                CreateSoapClient(request.report_server_url);
                parameters = BiReportConfig.PrepareParameters(request.ilstbusReportParameters);
                CreateTrustedUserHeader();
                loadReportResponse = await LoadReport(reportPath);
                if (loadReportResponse != null)
                {
                    await SetExecutionParameter(loadReportResponse.ExecutionHeader, parameters);
                    CreateRenderRequest(loadReportResponse.ExecutionHeader, request.file_format);
                    renderResponse = await Render();
                    if (renderResponse != null)
                    {
                        byte[] bytes = renderResponse.Result;
                        string file_name = GetFileNameFromPath(reportPath) + "." + renderResponse.Extension;
                        if (request.write_file_flag)
                        {
                            WriteFile(Path.Combine(request.file_path, file_name), bytes);
                        }
                        PrepareReportResponse(ref lbusBiReportResponse, file_name, renderResponse.MimeType, bytes);
                    }
                }
            }
            catch (Exception e)
            {
                lbusBiReportResponse.AddErrorMsg(e.Message);
            }
            finally
            {
                if (_reportClient != null)
                    _reportClient.Close();
            }
            return lbusBiReportResponse;
        }

        private static async Task<RenderResponse?> Render()
        {
            return await _reportClient.RenderAsync(_renderRequest);
        }

        private static async Task<LoadReportResponse?> LoadReport(string reportPath)
        {
            string historyID = null;
            return await _reportClient.LoadReportAsync(_trustedUserHeader, reportPath, historyID);
        }

        private static async void WriteFile(string file_path, byte[] bytes)
        {
            if (string.IsNullOrWhiteSpace(file_path) || bytes == null)
                return;

            await File.WriteAllBytesAsync(file_path, bytes);
        }

        private static void CreateTrustedUserHeader()
        {
            _trustedUserHeader = BiReportConfig.GetTrustedUserHeader();
        }

        private static void CreateRenderRequest(ExecutionHeader executionHeader, string file_format)
        {
            string deviceInfo = BiReportConfig.GetDeviceInfo();
            _renderRequest = new RenderRequest(executionHeader, _trustedUserHeader, file_format, "");
        }

        private static async Task SetExecutionParameter(ExecutionHeader executionHeader, ParameterValue[] parameters)
        {
            if (parameters != null && parameters.Length > 0)
                await _reportClient.SetExecutionParametersAsync(executionHeader, _trustedUserHeader, parameters, "en-US");
        }

        private static void CreateSoapClient(string report_server_url)
        {
            BasicHttpBinding basicHttpBinding = BiReportConfig.GetHttpConfigBinding();
            EndpointAddress endpointAddress = BiReportConfig.GetReportServerEndPoint(report_server_url);
            _reportClient = new ReportExecutionServiceSoapClient(basicHttpBinding, endpointAddress);
        }

        private static void PrepareReportResponse(ref busReportResponse lbusBiReportResponse, string file_name, string mime_type, byte[] bytes)
        {
            if (string.IsNullOrWhiteSpace(mime_type) || string.IsNullOrWhiteSpace(file_name) || bytes == null)
                return;

            lbusBiReportResponse.file_name = file_name;
            lbusBiReportResponse.byteData = bytes;
            lbusBiReportResponse.content_type = mime_type;
        }

        private static bool ValidateReportParams(ref busReportResponse response, busReportRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.report_path))
                response.AddErrorMsg("Report path should be mandatory.");
            if (string.IsNullOrWhiteSpace(request.file_format))
                response.AddErrorMsg("File Format should be mandatory.");
            if (request.write_file_flag && string.IsNullOrWhiteSpace(request.file_path))
                response.AddErrorMsg("File path should be mandatory to write file.");

            if (response.errorMsgList != null && response.errorMsgList.Count == 0)
                return true;

            return false;
        }

        internal static string GetFileNameFromPath(string reportPath)
        {
            string file_name = "RenderedFile";
            if (string.IsNullOrWhiteSpace(reportPath))
                return file_name;

            if (reportPath.Contains(@"\"))
            {
                string[] split = reportPath.Split(@"\");
                file_name = split.LastOrDefault();
            }
            else if (reportPath.Contains(@"/"))
            {
                string[] split = reportPath.Split(@"/");
                file_name = split.LastOrDefault();
            }

            return file_name + "_" + DateTime.Now.ToString("ddMMyyyyHHmmss");
        }

        public static void AddErrorMsg(this busBase busBase, string eMsg)
        {
            if (!string.IsNullOrWhiteSpace(eMsg))
            {
                if (busBase.errorMsgList == null)
                    busBase.errorMsgList = new List<Galaxy.Common.uMessage>();

                uMessage umsg = new uMessage();
                umsg.errorID = (int)messageType.Error;
                umsg.errorMsg = eMsg;
                umsg.errorMsgType = messageType.Error;
            }
        }

        private static readonly Dictionary<string, string> fileformat = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "pdf", "PDF" },
            { "pptx", "Power Point" },
            { "WORDOPENXML", "Word" },
            { "EXCELOPENXML", "Excel" }
        };

        #region GetInitialDataForReportFileFormat
        public static List<entDDLClass> GetInitialDataForReportFileFormat()
        {
            List<entDDLClass> llistentDDLClass = new List<entDDLClass>();
            try
            {

                if (fileformat != null && fileformat.Count > 0)
                {
                    foreach (var file in fileformat)
                    {
                        entDDLClass lentDDLClass = new entDDLClass();
                        lentDDLClass.Constant = file.Key;
                        lentDDLClass.Description = file.Value;
                        llistentDDLClass.Add(lentDDLClass);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }

            return llistentDDLClass;
        }
        #endregion
    }
    public static class BiReportConfig
    {
        private static readonly Dictionary<string, string> MimeTypes = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { ".pdf", "application/pdf" },
            { ".doc", "application/msword" },
            { ".docx", "application/vnd.openxmlformats-officedocumbus.wordprocessingml.documbus" },
            { ".xls", "application/vnd.ms-excel" },
            { ".xlsx", "application/vnd.openxmlformats-officedocumbus.spreadsheetml.sheet" },
            { ".ppt", "application/vnd.ms-powerpoint" },
            { ".pptx", "application/vnd.openxmlformats-officedocumbus.presbusationml.presbusation" },
            { ".txt", "text/plain" },
            { ".csv", "text/csv" },
            { ".html", "text/html" },
            { ".xml", "application/xml" },
            { ".json", "application/json" }
        };

        internal static BasicHttpBinding GetHttpConfigBinding()
        {
            return new BasicHttpBinding
            {
                Security = new BasicHttpSecurity
                {
                    Mode = BasicHttpSecurityMode.TransportCredentialOnly,
                    Transport = new HttpTransportSecurity
                    {
                        ClientCredentialType = HttpClientCredentialType.Windows
                    }
                },
                MaxReceivedMessageSize = 2147483647,
                ReaderQuotas = new System.Xml.XmlDictionaryReaderQuotas
                {
                    MaxDepth = 32,
                    MaxStringContentLength = 2147483647,
                    MaxArrayLength = 2147483647,
                    MaxBytesPerRead = 4096,
                    MaxNameTableCharCount = 2147483647
                }
            };
        }

        internal static EndpointAddress GetReportServerEndPoint(string reportServerUrl)
        {
            if (string.IsNullOrWhiteSpace(reportServerUrl))
            {
                reportServerUrl = GetAppSettingValue("ReportServer");
            }
            return new EndpointAddress(reportServerUrl);
        }
        internal static TrustedUserHeader GetTrustedUserHeader()
        {
            return new TrustedUserHeader() { };
        }
        internal static ExecutionHeader GetExecutionHeader()
        {
            return new ExecutionHeader()
            {
            };
        }
        internal static string GetDeviceInfo()
        {
            string deviceInfo = string.Empty;

            return deviceInfo = "<DeviceInfo>" +
                                    "<SimplePageHeaders>True</SimplePageHeaders>" +
                                    "<PageHeight>11in</PageHeight>" +
                                    "<PageWidth>8.5in</PageWidth>" +
                                    "<MarginTop>0.5in</MarginTop>" +
                                    "<MarginLeft>0.5in</MarginLeft>" +
                                    "<MarginRight>0.5in</MarginRight>" +
                                    "<MarginBottom>0.5in</MarginBottom>" +
                                    "</DeviceInfo>";
        }



        internal static string GetAppSettingValue(string key)
        {
            if (string.IsNullOrWhiteSpace(key))
                return string.Empty;

            try
            {
                if (Galaxy.Common.ConfigurationManager.AppSettings.Keys.Contains(key))
                {
                    return Galaxy.Common.ConfigurationManager.AppSettings[key];
                }
            }
            catch (Exception ex)
            {
                return string.Empty;
            }
            return string.Empty;
        }

        internal static ParameterValue[] GetParameters(MapField<string, string> parameters)
        {
            if (parameters == null)
                return new ParameterValue[0];

            ParameterValue[] parameterValues = new ParameterValue[parameters.Count];

            int i = 0;
            foreach (var obj in parameters)
            {
                ParameterValue parameterValue = new ParameterValue()
                {
                    Name = obj.Key,
                    Value = obj.Value,
                };

                parameterValues[0] = parameterValue;
                i++;
            }

            return parameterValues;
        }

        internal static string GetMimeType(string fileExtension)
        {
            if (string.IsNullOrWhiteSpace(fileExtension))
                return MimeTypes[".pdf"];

            MimeTypes.TryGetValue(fileExtension.StartsWith(".") ? fileExtension : $".{fileExtension}", out string mimeType);
            return mimeType ?? MimeTypes[".pdf"];
        }

        internal static ParameterValue[] PrepareParameters(List<busReportParameters> parameters)
        {
            if (parameters == null)
                return new ParameterValue[0];

            ParameterValue[] parameterValues = new ParameterValue[parameters.Count];

            int i = 0;
            foreach (var obj in parameters)
            {
                ParameterValue parameterValue = new ParameterValue()
                {
                    Name = obj.Name,
                    Value = GetParameterValue(obj.Value, obj.Type)
                };
                parameterValues[i] = parameterValue;
                i++;
            }

            return parameterValues;
        }



        private static string GetParameterValue(string value, ReportDataType type)
        {

            if (string.IsNullOrWhiteSpace(value) && (type == ReportDataType.DATE || type == ReportDataType.DATETIME ||
                type == ReportDataType.STRING))
            {
                return null;
            }
            if (type == ReportDataType.INTEGER && value == "0")
            {
                return null;
            }
            if ((type == ReportDataType.DATE || type == ReportDataType.DATETIME) && DateTime.TryParse(value, out var parsedDate))
            {
                return parsedDate.ToString("MM-dd-yyyy");
            }
            return value;
        }



    }
}
