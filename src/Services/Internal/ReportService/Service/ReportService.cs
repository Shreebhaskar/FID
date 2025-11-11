using Galaxy.SecurityServices;
using Grpc.Core;
using ITGCommonServiceContract;
using InternalBusinessLogics;
using ApplicationUtility;
using ApplicationEntity;
using Google.Protobuf;
using Google.Protobuf.WellKnownTypes;
using ApplicationObjects;
using Galaxy.BaseObjects;
using Galaxy.BaseObjectLogics;
using AdminUtility;
using ApplicationConstants;
using ITGAdminServiceContract;
using Azure.Core;
using DocumentFormat.OpenXml.Wordprocessing;
using static ApplicationConstants.MasterConstants;


namespace ReportService
{
    public class ReportService : ReportEntityService.ReportServices.ReportServicesBase
    {
        public ReportService(IHttpContextAccessor context)
        {
            context.HttpContext.GetJWT();
        }

        #region OnlinePaymentReport

        #region GetSummaryReportInitialData

        public override Task<entDDLData> GetSummaryReportInitialData(Empty request, ServerCallContext context)
        {
            entDDLData lentDDLData = new entDDLData();
            try
            {
                string config_ids = Convert.ToString(PermitApplicationConstants.Payment.ProviderType.PROVIDER_TYPE_ID);

                entconfigValueList lentconfigValueList = AdminWrapper.GetAllConfigValueByConfigIDs(config_ids);

                entDDL lentDDL = new entDDL();
                lentDDL = new entDDL().GetConfigValuesfromlist("DDLProviderType", PermitApplicationConstants.Payment.ProviderType.PROVIDER_TYPE_ID, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
            return Task.FromResult(lentDDLData);
        }
        #endregion

        #region GetSummaryReportDetailForTransactionAmount

        public override Task<entDetailForProviderTypeAndDateList> GetSummaryReportDetailForTransactionAmount(entStringData3 request, ServerCallContext context)
        {
            entDetailForProviderTypeAndDateList lentDetailForProviderTypeAndDateList = new entDetailForProviderTypeAndDateList();
            try
            {
                if ((!string.IsNullOrWhiteSpace(request.Data1)) && (!string.IsNullOrWhiteSpace(request.Data2)))
                {
                    lentDetailForProviderTypeAndDateList = blDetailForProviderTypeAndDate.GetSummaryReportDetailForTransactionAmount(request);
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentDetailForProviderTypeAndDateList);
        }

        #endregion

        #region GetSummaryReportForTransactionAmount

        public override Task<entBasedOnBothProviderTypeAnddate> GetSummaryReportForTransactionAmount(entStringData3 request, ServerCallContext context)
        {
            entBasedOnBothProviderTypeAnddate lentBasedOnBothProviderTypeAnddate = new entBasedOnBothProviderTypeAnddate();
            try
            {
                if ((!string.IsNullOrWhiteSpace(request.Data1)) && (!string.IsNullOrWhiteSpace(request.Data2)))
                {
                    lentBasedOnBothProviderTypeAnddate = blDetailForProviderTypeAndDate.GetSummaryReportForTransactionAmount(request);
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentBasedOnBothProviderTypeAnddate);
        }

        #endregion

        #region DownloadSummaryReportDetailForTransactionAmount
        public override Task<entByteData> DownloadSummaryReportDetailForTransactionAmount(entDetailForProviderTypeAndDate aentDetailForProviderTypeAndDate, ServerCallContext context)
        {
            try
            {
                entByteData lentByteData = new entByteData();
                blDetailForProviderTypeAndDate.GenerateSummaryReportDetailForTransactionAmount(aentDetailForProviderTypeAndDate, out string lFileName, out byte[] lbyte);
                if (lbyte?.Length > 0)
                {
                    lentByteData.ByteData = ByteString.CopyFrom(lbyte);
                    lentByteData.ContentType = FileWrapper.file_type_excel;
                    lentByteData.FileName = lFileName;
                }

                return Task.FromResult(lentByteData);
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }

        }

        #endregion

        #region DownloadSummaryReportForTransactionAmount

        public override Task<entByteData> DownloadSummaryReportForTransactionAmount(entBasedOnProviderTypeAndDate aentBasedOnProviderTypeAndDate, ServerCallContext context)
        {
            try
            {
                entByteData lentByteData = new entByteData();
                blDetailForProviderTypeAndDate.GenerateSummaryReportForTransactionAmount(aentBasedOnProviderTypeAndDate, out string lFileName, out byte[] lbyte);
                if (lbyte?.Length > 0)
                {
                    lentByteData.ByteData = ByteString.CopyFrom(lbyte);
                    lentByteData.ContentType = FileWrapper.file_type_excel;
                    lentByteData.FileName = lFileName;
                }

                return Task.FromResult(lentByteData);
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }

        }

        #endregion

        #endregion

        #region Officer Task Report

        public override Task<entOfficerTaskReportDocumentSearch> CreateOfficerTaskReportDocumentSearch(Empty request, ServerCallContext context)
        {
            busOfficerTaskReportDocumentSearch lbusOfficerTaskReportDocumentSearch = new busOfficerTaskReportDocumentSearch();
            try
            {
                lbusOfficerTaskReportDocumentSearch.report_date_from = lbusOfficerTaskReportDocumentSearch.report_date_to = DateTime.Now.Date.ToString();

            }
            catch (Exception e)
            {
                e.ReThrowException();
            }
            return Task.FromResult(lbusOfficerTaskReportDocumentSearch.GetProto());
        }
        public override Task<entOfficerTaskReportDocumentSearchResult> SearchOfficerTaskReportDocument(entOfficerTaskReportDocumentSearch request, ServerCallContext context)
        {
            busOfficerTaskReportDocumentSearch lbusOfficerTaskReportDocumentSearch = new busOfficerTaskReportDocumentSearch();
            busSearchResultSet<busOfficerTaskReportDocumentSearchResultSet> searchResult = new busSearchResultSet<busOfficerTaskReportDocumentSearchResultSet>();
            try
            {
                lbusOfficerTaskReportDocumentSearch.GetBus(request);
                lbusOfficerTaskReportDocumentSearch.report_date_from = ApplicationWrapper.setFromDate(request.ReportDateFrom);
                lbusOfficerTaskReportDocumentSearch.report_date_to = ApplicationWrapper.SetToDate(request.ReportDateTo);
                searchResult = blBase.SearchResultSetByPage<busOfficerTaskReportDocumentSearchResultSet, busOfficerTaskReportDocumentSearch>(lbusOfficerTaskReportDocumentSearch);
            }
            catch (Exception e)
            {
                e.ReThrowException();
            }
            return Task.FromResult(new busOfficerTaskReportDocumentSearchResult().GetProto(searchResult));
        }
        public override Task<entByteData> DownloadOfficerTaskReportAsExcel(entLongData request, ServerCallContext context)
        {
            entByteData lentByteData = new entByteData();
            try
            {
                blOfficerTaskReportDocument lblOfficerTaskReportDocument = new blOfficerTaskReportDocument(new ApplicationObjects.busOfficerTaskReportDocument());
                lentByteData = lblOfficerTaskReportDocument.GenerateExcelForOfficerTaskReport(request.Data);
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentByteData);
        }

        #endregion

        #region ApprovedRejectedCountReport

        #region GetInitialDataApplicationApprovedRejectedCountReport
        public override Task<entDDLData> GetInitialDataApplicationApprovedRejectedCountReport(Empty request, ServerCallContext context)
        {
            entDDLData lentDDLData = new entDDLData();
            try
            {
                string config_ids = Convert.ToString(PermitApplicationConstants.PermitApplication.permit_application_status_id);

                entconfigValueList lentconfigValueList = AdminWrapper.GetAllConfigValueByConfigIDs(config_ids);

                entDDL lentDDL = new entDDL().GetConfigValuesfromlist("DDLApplicationStatus", PermitApplicationConstants.PermitApplication.permit_application_status_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentDDLData);
        }
        #endregion

        public override Task<entApplicationApprovedRejectedCountReport> GetApplicationApprovedRejectedCountReport(entApplicationApprovedRejectedCountReportSearch request, ServerCallContext context)
        {
            entApplicationApprovedRejectedCountReport lentApplicationApprovedRejectedCountReport = new entApplicationApprovedRejectedCountReport();

            busApplicationApprovedRejectedCountReportSearch lbusApplicationApprovedRejectedCountReportSearch = new busApplicationApprovedRejectedCountReportSearch();
            lbusApplicationApprovedRejectedCountReportSearch.GetBus(request);
            try
            {
                if (request != null)
                {
                    lentApplicationApprovedRejectedCountReport = blApplicationApprovedRejectedCountReportSearch.GetApplicationApprovedRejectedCountReport(lbusApplicationApprovedRejectedCountReportSearch);
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentApplicationApprovedRejectedCountReport);
        }

        #region DownloadExcelApplicationApprovedRejectedCountReport
        public override Task<entByteData> DownloadExcelApplicationApprovedRejectedCountReport(entApplicationApprovedRejectedCountReportSearch aentApplicationApprovedRejectedCountReportSearch, ServerCallContext context)
        {
            try
            {
                busApplicationApprovedRejectedCountReportSearch lbusApplicationApprovedRejectedCountReportSearch = new busApplicationApprovedRejectedCountReportSearch();
                lbusApplicationApprovedRejectedCountReportSearch.GetBus(aentApplicationApprovedRejectedCountReportSearch);

                entByteData lentByteData = new entByteData();
                blApplicationApprovedRejectedCountReportSearch.DownloadExcelApplicationApprovedRejectedCountReport(lbusApplicationApprovedRejectedCountReportSearch, out string lFileName, out byte[] lbyte);
                if (lbyte?.Length > 0)
                {
                    lentByteData.ByteData = ByteString.CopyFrom(lbyte);
                    lentByteData.ContentType = FileWrapper.file_type_excel;
                    lentByteData.FileName = lFileName;
                }

                return Task.FromResult(lentByteData);
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }

        }


        #endregion

        #endregion

        #region RDLC Report for ApprovedorRejecetdCountReport

        public override Task<entApplicationApprovedRejectedCountReportSearch> CreateReportForApplicationApprovedRejectedCountReport(Empty request, ServerCallContext context)
        {
            return Task.FromResult(new entApplicationApprovedRejectedCountReportSearch());
        }
        public override Task<entByteData> GenerateReportForApplicationApprovedRejectedCountReport(entApplicationApprovedRejectedCountReportSearch request, ServerCallContext context)
        {
            entByteData lentByteData = new entByteData();
            try
            {
                lentByteData = blApplicationApprovedRejectedCountReportSearch.GenerateReportForApplicationApprovedRejectedCountReport(request);
            }
            catch(Exception e)
            {
                e.ReThrowException();
            }
            return Task.FromResult(lentByteData);
        }

        #endregion

        #region RDLC Report for SummaryReport
        public override Task<entSummaryreportSearch> CreateReportforSummaryReport(Empty request, ServerCallContext context)
        {
            return Task.FromResult(new entSummaryreportSearch());
        }
        public override Task<entByteData> GenerateReportSummaryReport(entSummaryreportSearch request, ServerCallContext context)
        {
            entByteData lentByteData = new entByteData();
            try
            {
               lentByteData = blDetailForProviderTypeAndDate.GenerateReportSummaryReport(request);
            }
            catch (Exception e)
            {
                e.ReThrowException();
            }
            return Task.FromResult(lentByteData);
        }

        #endregion

        #region RDLC Report for Summary Detail Report
        public override Task<entSummaryDetailReportSearch> CreateReportforSummaryDetailReport(Empty request, ServerCallContext context)
        {
            return Task.FromResult(new entSummaryDetailReportSearch());
        }
        public override Task<entByteData> GenerateReportSummaryDetailReport(entSummaryDetailReportSearch request, ServerCallContext context)
        {
            entByteData lentByteData = new entByteData();
            try
            {
                lentByteData = blDetailForProviderTypeAndDate.GenerateReportSummaryDetailReport(request);
            }
            catch (Exception e)
            {
                e.ReThrowException();
            }
            return Task.FromResult(lentByteData);
        }

        #endregion

        #region RDLC Report for  Individual Officer Processing Report
        public override Task<entIndividualOfficerProcessingReport> CreateIndividualOfficerProcessingReport(Empty request, ServerCallContext context)
        {
            return Task.FromResult(new entIndividualOfficerProcessingReport());
        }
        public override Task<entByteData> GenerateIndividualOfficerProcessingReport(entIndividualOfficerProcessingReport request, ServerCallContext context)
        {
            entByteData lentByteData = new entByteData();
            try
            {
                lentByteData = blIndividualOfficerProcessingReport.GenerateIndividualOfficerProcessingReport(request);
            }
            catch (Exception e)
            {
                e.ReThrowException();
            }
            return Task.FromResult(lentByteData);
        }
        public override Task<entStringData> CheckIfRefusalCountIsThereOrNot(entIndividualOfficerProcessingReport request, ServerCallContext context)
        {
            entStringData lentStringData = new entStringData();
            try
            {
                lentStringData = blIndividualOfficerProcessingReport.CheckIfRefusalCountIsThereOrNot(request);
            }
            catch (Exception e)
            {
                e.ReThrowException();
            }
            return Task.FromResult(lentStringData);
        }

        #region GetInitialDataIndividualOfficerProcessingReport

        public override Task<entDDLData> GetInitialDataIndividualOfficerProcessingReport(Empty request, ServerCallContext context)
        {
            entDDLData lentDDLData = new entDDLData();
            try
            {
                string config_ids =  Convert.ToString( PermitApplicationConstants.PermitApplication.Load_permit_category_for_report_id);
                entconfigValueList lentconfigValueList = AdminWrapper.GetAllConfigValueByConfigIDs(config_ids);


                entDDL lentDDL = new entDDL().GetConfigValuesfromlist("DDLTypes", PermitApplicationConstants.PermitApplication.Load_permit_category_for_report_id, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

                lentDDL = new entDDL().GetAllUserDDL("DDLUser");
                lentDDLData.Data.Add(lentDDL);
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentDDLData);
        }

        #endregion

        #region DownloadSummaryReportForTransactionAmount

        public override Task<entByteData> DownloadExcelIndividualOfficerProcessingRefusalReport(entIndividualOfficerProcessingReport aentIndividualOfficerProcessingReport, ServerCallContext context)
        {
            try
            {
                entByteData lentByteData = new entByteData();
                blIndividualOfficerProcessingReport.GenerateIndividualOfficerProcessingRefusalReport(aentIndividualOfficerProcessingReport, out string lFileName, out byte[] lbyte);
                if (lbyte?.Length > 0)
                {
                    lentByteData.ByteData = ByteString.CopyFrom(lbyte);
                    lentByteData.ContentType = FileWrapper.file_type_excel;
                    lentByteData.FileName = lFileName;
                }

                return Task.FromResult(lentByteData);
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }

        }

        #endregion

        #endregion

        #region AppealApplicationReport

        public override Task<entAppealApplicationReport> CreateAppealApplicationReport(Empty request, ServerCallContext context)
        {
            return Task.FromResult(new entAppealApplicationReport());
        }
        public override Task<entByteData> GenerateAppealApplicationReport(entAppealApplicationReport request, ServerCallContext context)
        {
            entByteData lentByteData = new entByteData();
            try
            {
                lentByteData = blAppealApplicationReport.GenerateAppealApplicationReport(request);
            }
            catch (Exception e)
            {
                e.ReThrowException();
            }
            return Task.FromResult(lentByteData);
        }

        #region GetInitialDataIndividualOfficerProcessingReport

        public override Task<entDDLData> GetInitialDataAppealApplicationReport(Empty request, ServerCallContext context)
        {
            entDDLData lentDDLData = new entDDLData();
            try
            {
                string config_ids = Convert.ToString( PermitApplicationConstants.PermitApplication.ExternalApplication.permit_category_id_ec);
                entconfigValueList lentconfigValueList = AdminWrapper.GetAllConfigValueByConfigIDs(config_ids);


                entDDL lentDDL = new entDDL().GetConfigValuesfromlist("DDLTypesExpectExemptionANDCitizenship", PermitApplicationConstants.PermitApplication.ExternalApplication.permit_category_id_ec, lentconfigValueList);
                lentDDLData.Data.Add(lentDDL);

  
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentDDLData);
        }

        #endregion



        #endregion

        #region OfficerAssignedHistoryReport

        #region GetInitialDataForOfficerAssignedHistoryReport

        public override Task<entDDLData> GetInitialDataForOfficerAssignedHistoryReport(Empty request, ServerCallContext context)
        {
            entDDLData lentDDLData = new entDDLData();
            try
            {
                entDDL lentDDL = new entDDL().GetAllUserDDL("DDLUser");
                lentDDLData.Data.Add(lentDDL);
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentDDLData);
        }

        #endregion

        #region GetOfficerAssignedHistoryReport

        public override Task<entOfficerAssignedHistoryReport> GetOfficerAssignedHistoryReport(entOfficerAssignedHistoryReportSearch request, ServerCallContext context)
        {
            busOfficerAssignedHistoryReport lbusOfficerAssignedHistoryReport = new busOfficerAssignedHistoryReport();
            try
            {
                busOfficerAssignedHistoryReportSearch lbusOfficerAssignedHistoryReportSearch = new busOfficerAssignedHistoryReportSearch();
                lbusOfficerAssignedHistoryReportSearch.GetBus(request);
                lbusOfficerAssignedHistoryReport = blOfficerAssignedHistoryReport.GetOfficerAssignedHistoryReport(lbusOfficerAssignedHistoryReportSearch);
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lbusOfficerAssignedHistoryReport.GetProto());
        }

        #endregion

        #region DownloadExcelOfficerAssignedHistoryReport

        public override Task<entByteData> DownloadExcelOfficerAssignedHistoryReport(entOfficerAssignedHistoryReportSearch request, ServerCallContext context)
        {
            entByteData lentByteData = new entByteData();
            try
            {
                busOfficerAssignedHistoryReportSearch lbusOfficerAssignedHistoryReportSearch = new busOfficerAssignedHistoryReportSearch();
                lbusOfficerAssignedHistoryReportSearch.GetBus(request);
                blOfficerAssignedHistoryReport.DownloadExcelOfficerAssignedHistoryReport(lbusOfficerAssignedHistoryReportSearch, out string lFileName, out byte[] lbyte);
                if (lbyte?.Length > 0)
                {
                    lentByteData.ByteData = ByteString.CopyFrom(lbyte);
                    lentByteData.ContentType = FileWrapper.file_type_excel;
                    lentByteData.FileName = lFileName;
                }
            }
            catch (Exception ex)
            {
                ex.ReThrowException();
            }
            return Task.FromResult(lentByteData);
        }

        #endregion

        #endregion


        public override Task<entAppealApplicationReport> CreateMonthlyApplicationReport(Empty request, ServerCallContext context)
        {
            return Task.FromResult(new entAppealApplicationReport());
        }

        public override Task<entByteData> GenerateMonthlyApplicationReport(entAppealApplicationReport request, ServerCallContext context)
        {
            entByteData lentByteData = new entByteData();
            try
            {
                lentByteData = blAppealApplicationReport.GenerateMonthlyApplicationReport(request);
            }
            catch (Exception e)
            {
                e.ReThrowException();
            }
            return Task.FromResult(lentByteData);
        }

        public override Task<entByteData> DownloadExcelforMonthlyApplicationReport(entAppealApplicationReport request, ServerCallContext context)
        {
            try
            {
                entByteData lentByteData = new entByteData();
                blAppealApplicationReport.DownloadandGenerateMonthlyApplicationReport(request, out string lFileName, out byte[] lbyte);
                if (lbyte?.Length > 0)
                {
                    lentByteData.ByteData = ByteString.CopyFrom(lbyte);
                    lentByteData.ContentType = FileWrapper.file_type_excel;
                    lentByteData.FileName = lFileName;
                }

                return Task.FromResult(lentByteData);
            }
            catch (Exception ex)
            {
                throw ex.ReThrowException();
            }
        }
    }
}
