
using ApplicationEntity;
using ApplicationObjects;
using ApplicationServiceUtility;
using ApplicationUtility;
using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Drawing.Charts;
using Galaxy.BaseObjectLogics;
using Galaxy.Common;
using Galaxy.Workflow.Runtime;
using ITGCommonServiceContract;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace InternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public static class blAppealApplicationReport
    {
        public static entByteData GenerateAppealApplicationReport(entAppealApplicationReport request)
        {
            entByteData lentByteData = new entByteData();
            try
            {
                entReportRequest lentReportRequest = new entReportRequest();
                PrepareRequestReportAppealApplicationReport(ref lentReportRequest, request);
                entReportResponse lentBiReportResponse = new srvMasterServiceUtility().GenerateBiReports(lentReportRequest);
                if (lentBiReportResponse != null)
                {
                    lentByteData.FileName = lentBiReportResponse.FileName;
                    lentByteData.ContentType = lentBiReportResponse.ContentType;
                    lentByteData.ByteData = lentBiReportResponse.ByteData;
                    lentByteData.Msg = lentBiReportResponse.Msg;
                }
            }
            catch (Exception e)
            {
                throw e;
            }
            return lentByteData;
        }

        private static void PrepareRequestReportAppealApplicationReport(ref entReportRequest lentBiReportRequest, entAppealApplicationReport request)
        {
            lentBiReportRequest.ReportPath = "/FID/AppealApplicationReport";
            lentBiReportRequest.FilePath = @""; // 
            lentBiReportRequest.WriteFileFlag = false;
            lentBiReportRequest.FileFormat = request.FileFormat;
            lentBiReportRequest.Parameters.AddRange(GetAppealApplicationReportParameter(request));
        }

        private static List<entReportParameters> GetAppealApplicationReportParameter(entAppealApplicationReport request)
        {
            List<entReportParameters> parameters = new List<entReportParameters>();
            entReportParameters lentBiReportParameters = null;

            //START_DATE
            lentBiReportParameters = new entReportParameters();
            lentBiReportParameters.Name = "START_DATE";
            lentBiReportParameters.Value = request.StartDate;
            lentBiReportParameters.Type = entReportDataType.Datetime;
            parameters.Add(lentBiReportParameters);
            //END_DATE
            lentBiReportParameters = new entReportParameters();
            lentBiReportParameters.Name = "END_DATE";
            lentBiReportParameters.Value = request.EndDate;
            lentBiReportParameters.Type = entReportDataType.Datetime;
            parameters.Add(lentBiReportParameters);
            //APPLICATION_TYPE
            lentBiReportParameters = new entReportParameters();
            lentBiReportParameters.Name = "APPLICATION_TYPE";
            lentBiReportParameters.Value = request.ApplicationType;
            lentBiReportParameters.Type = entReportDataType.String;
            parameters.Add(lentBiReportParameters);



            return parameters;
        }

        public static entByteData GenerateMonthlyApplicationReport(entAppealApplicationReport request)
        {
            entByteData lentByteData = new entByteData();
            try
            {
                entReportRequest lentReportRequest = new entReportRequest();
                PrepareRequestMonthlyApplicationReport(ref lentReportRequest, request);
                entReportResponse lentBiReportResponse = new srvMasterServiceUtility().GenerateBiReports(lentReportRequest);
                if (lentBiReportResponse != null)
                {
                    lentByteData.FileName = lentBiReportResponse.FileName;
                    lentByteData.ContentType = lentBiReportResponse.ContentType;
                    lentByteData.ByteData = lentBiReportResponse.ByteData;
                    lentByteData.Msg = lentBiReportResponse.Msg;
                }
            }
            catch (Exception e)
            {
                throw e;
            }
            return lentByteData;
        }

        private static void PrepareRequestMonthlyApplicationReport(ref entReportRequest lentBiReportRequest, entAppealApplicationReport request)
        {
            lentBiReportRequest.ReportPath = "/FID/ApplicationSubmittedReport";
            lentBiReportRequest.FilePath = @""; // 
            lentBiReportRequest.WriteFileFlag = false;
            lentBiReportRequest.FileFormat = request.FileFormat;
            lentBiReportRequest.Parameters.AddRange(GetMonthlyApplicationReportParameter(request));
        }

        private static List<entReportParameters> GetMonthlyApplicationReportParameter(entAppealApplicationReport request)
        {
            List<entReportParameters> parameters = new List<entReportParameters>();
            entReportParameters lentBiReportParameters = null;

            //START_DATE
            lentBiReportParameters = new entReportParameters();
            lentBiReportParameters.Name = "RECEIPT_DATE_FROM";
            lentBiReportParameters.Value = request.StartDate;
            lentBiReportParameters.Type = entReportDataType.Datetime;
            parameters.Add(lentBiReportParameters);
            //END_DATE
            lentBiReportParameters = new entReportParameters();
            lentBiReportParameters.Name = "RECEIPT_DATE_TO";
            lentBiReportParameters.Value = request.EndDate;
            lentBiReportParameters.Type = entReportDataType.Datetime;
            parameters.Add(lentBiReportParameters);
            //APPLICATION_TYPE
            lentBiReportParameters = new entReportParameters();
            lentBiReportParameters.Name = "PERMIT_CATEGORY_VALUE";
            lentBiReportParameters.Value = request.ApplicationType;
            lentBiReportParameters.Type = entReportDataType.String;
            parameters.Add(lentBiReportParameters);



            return parameters;
        }

        public static void DownloadandGenerateMonthlyApplicationReport(entAppealApplicationReport aentAppealApplicationReport, out string file_name, out byte[] lbyte)
        {
            try
            {
                file_name = string.Empty;
                lbyte = null;
                Dictionary<string, string> lstColumnNames = new Dictionary<string, string>()
                  {
                      { "APPLICATION_NUMBER", "Application Number"},
                      { "NATIONALITY", "Nationality"},
                      { "MPAISA_CHARGES", "Mpaisa Charges"},
                      { "DATE_OF_BIRTH", "Date of Birth"},
                      { "GENDER", "Gender"},
                      { "ORGANIZATION_NAME", "Organization Name"},
                      { "POSITION", "Position"},
                      { "INDUSTRY", "Industry"},
                      { "APPLICATION_TYPE", "Application Type" },
                      { "REJECTION_REASONS", "Rejection Reasons" }

                  };



       //         DataSet ldataset = dlBase.SelectSP("APP_SP_REPORT_IndividualOfficerProcessingReportforbeforeAssignedForDownloads",
       //    new string[] { "@ASSIGNED_TO", "@ASSIGNED_DATE_FROM", "@ASSIGNED_DATE_TO", "@TAT", "@APPLICATION_TYPE" },
       //         new object[] { entAppealApplicationReport.OfficerName, aentIndividualOfficerProcessingReport.StartDate, aentIndividualOfficerProcessingReport.EndDate, aentIndividualOfficerProcessingReport.Tat, aentIndividualOfficerProcessingReport.ApplicationType });

       //         // ✅ Read the refusal count from the first table
       //         if (ldataset != null && ldataset.Tables != null && ldataset.Tables.Count > 0
       //&& ldataset.Tables[0] != null
       //&& ldataset.Tables[0].Rows.Count > 0)
       //         {
       //             System.Data.DataTable dt = ldataset.Tables[0];

       //             // Rename original column
       //             if (dt.Columns.Contains("DATE_OF_BIRTH"))
       //             {
       //                 dt.Columns["DATE_OF_BIRTH"].ColumnName = "DATE_OF_BIRTH_ORIG";

       //                 // Add new string column
       //                 DataColumn dobColumn = new DataColumn("DATE_OF_BIRTH", typeof(string));
       //                 dt.Columns.Add(dobColumn);

       //                 // Move it to the 3rd position (index 2 because it's zero-based)
       //                 dobColumn.SetOrdinal(2);  // 0 = first column, 2 = third column

       //                 foreach (DataRow row in dt.Rows)
       //                 {
       //                     if (row["DATE_OF_BIRTH_ORIG"] != DBNull.Value)
       //                     {
       //                         DateTime dob = Convert.ToDateTime(row["DATE_OF_BIRTH_ORIG"]);
       //                         row["DATE_OF_BIRTH"] = dob.ToString("dd-MM-yyyy");
       //                     }
       //                     else
       //                     {
       //                         row["DATE_OF_BIRTH"] = "";
       //                     }
       //                 }

       //                 // Optional: remove original column
       //                 dt.Columns.Remove("DATE_OF_BIRTH_ORIG");
       //             }

       //             FileWrapper.Excel.GenerateExcelFileForSearchResults(
       //                 "Individual Officer Processing Report",
       //                 "Individual Officer Processing Report Results",
       //                 lstColumnNames,
       //                 dt,
       //                 out file_name,
       //                 out lbyte
       //             );
       //         }



            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }
    }
}


