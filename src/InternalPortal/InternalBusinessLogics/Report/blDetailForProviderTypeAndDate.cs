using ApplicationEntity;
using ApplicationObjects;
using ApplicationServiceUtility;
using ApplicationUtility;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using Google.Protobuf;
using ITGCommonServiceContract;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace InternalBusinessLogics
{

    [DataContract]
    [Serializable]
    public static class blDetailForProviderTypeAndDate
    {

        public static entDetailForProviderTypeAndDateList GetSummaryReportDetailForTransactionAmount(entStringData3 aentStringData1)
        {
            entDetailForProviderTypeAndDateList lentDetailForProviderTypeAndDateList = new entDetailForProviderTypeAndDateList();

            try
            {
                DataSet ldataset = dlBase.SelectSP("APP_SP_REPORT_GetDetailTransactionAmountBasedonProviderTypeAndDate",
                   new string[] { "@START_DATE", "@END_DATE", "@PROVIDER_TYPE_VALUE" }, new object[] { aentStringData1.Data1, aentStringData1.Data2 , aentStringData1.Data3 });

                if (ldataset != null && ldataset.Tables != null && ldataset.Tables.Count > 0
                    && ldataset.Tables[0] != null
                    && ldataset.Tables[0].Rows.Count > 0)
                {

                    foreach (DataRow ldatarow in ldataset.Tables[0].Rows)
                    {

                         entDetailForProviderTypeAndDate lentDetailForProviderTypeAndDate=new entDetailForProviderTypeAndDate();
                        if (ldatarow["PERMIT_APPLICATION_NO"] != DBNull.Value)
                            lentDetailForProviderTypeAndDate.PermitApplicationNo = Convert.ToString(ldatarow["PERMIT_APPLICATION_NO"]);

                        if (ldatarow["APPLICANT_NAME"] != DBNull.Value)
                            lentDetailForProviderTypeAndDate.ApplicantName = Convert.ToString(ldatarow["APPLICANT_NAME"]);

                        if (ldatarow["EMPLOYER_INDIVIDUAL_NAME"] != DBNull.Value)
                            lentDetailForProviderTypeAndDate.EmployerIndividualName = Convert.ToString(ldatarow["EMPLOYER_INDIVIDUAL_NAME"]);

                        if (ldatarow["PAYMENT_TRANSACTION_NO"] != DBNull.Value)
                            lentDetailForProviderTypeAndDate.PaymentTransactionNo = Convert.ToString(ldatarow["PAYMENT_TRANSACTION_NO"]);

                        if (ldatarow["WALLET_BANK"] != DBNull.Value)
                            lentDetailForProviderTypeAndDate.WalletBank = Convert.ToString(ldatarow["WALLET_BANK"]);

                        if (ldatarow["PROVIDER"] != DBNull.Value)
                            lentDetailForProviderTypeAndDate.Provider = Convert.ToString(ldatarow["PROVIDER"]);

                        if (ldatarow["TRANSACTION_AMOUNT"] != DBNull.Value)
                            lentDetailForProviderTypeAndDate.TransactionAmount = Convert.ToDecimal(ldatarow["TRANSACTION_AMOUNT"]).ToString("#,##0.00");
                        if (ldatarow["TRANSACTION_FEES"] != DBNull.Value)
                            lentDetailForProviderTypeAndDate.TransactionFees = Convert.ToDecimal(ldatarow["TRANSACTION_FEES"]).ToString("#,##0.00");
                        if (ldatarow["TOTAL_TRANSACTION_AMOUNT"] != DBNull.Value)
                            lentDetailForProviderTypeAndDate.TotalTransactionAmount = Convert.ToDecimal(ldatarow["TOTAL_TRANSACTION_AMOUNT"]).ToString("#,##0.00");

                        if (ldatarow["TRANSACTION_INITIATION_TIME"] != DBNull.Value)
                            lentDetailForProviderTypeAndDate.TransactionInitiationTime = Convert.ToDateTime(ldatarow["TRANSACTION_INITIATION_TIME"]).ToString("dd/MM/yyyy HH:mm");

                        lentDetailForProviderTypeAndDateList.IlstentDetailForProviderTypeAndDate.Add(lentDetailForProviderTypeAndDate);
                    }

                }
            }
            catch (Exception ex)
            {

                throw;
            }
            return lentDetailForProviderTypeAndDateList;
        }

        public static entBasedOnBothProviderTypeAnddate GetSummaryReportForTransactionAmount(entStringData3 aentStringData1)
        {
            entBasedOnBothProviderTypeAnddate lentBasedOnBothProviderTypeAnddate = new entBasedOnBothProviderTypeAnddate();
            try
            {
                DataSet ldataset = dlBase.SelectSP("APP_SP_REPORT_GetTransactionAmountBasedonProviderTypeAndDate",
                   new string[] { "@START_DATE", "@END_DATE" }, new object[] { aentStringData1.Data1, aentStringData1.Data2 });

                if (ldataset != null && ldataset.Tables != null && ldataset.Tables.Count > 0
                    && ldataset.Tables[0] != null
                    && ldataset.Tables[0].Rows.Count > 0)
                {

                    foreach (DataRow ldatarow in ldataset.Tables[0].Rows)
                    {
                        entBasedOnProviderTypeAndDate lentBasedOnProviderTypeAndDate = new entBasedOnProviderTypeAndDate();
                        if (ldatarow["TRANSACTION_DATE"] != DBNull.Value)
                            lentBasedOnProviderTypeAndDate.TransactionDate = Convert.ToString(ldatarow["TRANSACTION_DATE"]);

                        if (ldatarow["Mpaisa"] != DBNull.Value)
                            lentBasedOnProviderTypeAndDate.Mpaisa = Convert.ToString(ldatarow["Mpaisa"]);

                        if (ldatarow["Mpaisa_Charges"] != DBNull.Value)
                            lentBasedOnProviderTypeAndDate.MpaisaCharges = Convert.ToString(ldatarow["Mpaisa_Charges"]);

                        if (ldatarow["Mpaisa_Total"] != DBNull.Value)
                            lentBasedOnProviderTypeAndDate.MpaisaTotal = Convert.ToString(ldatarow["Mpaisa_Total"]);

                        if (ldatarow["Master"] != DBNull.Value)
                            lentBasedOnProviderTypeAndDate.Master = Convert.ToString(ldatarow["Master"]);

                        if (ldatarow["Master_Charges"] != DBNull.Value)
                            lentBasedOnProviderTypeAndDate.MasterCharges = Convert.ToString(ldatarow["Master_Charges"]);

                        if (ldatarow["Master_Total"] != DBNull.Value)
                            lentBasedOnProviderTypeAndDate.MasterTotal = Convert.ToString(ldatarow["Master_Total"]);
                        if (ldatarow["Visa"] != DBNull.Value)
                            lentBasedOnProviderTypeAndDate.Visa = Convert.ToString(ldatarow["Visa"]);
                        if (ldatarow["Visa_Charges"] != DBNull.Value)
                            lentBasedOnProviderTypeAndDate.VisaCharges = Convert.ToString(ldatarow["Visa_Charges"]);
                        if (ldatarow["Visa_Total"] != DBNull.Value)
                            lentBasedOnProviderTypeAndDate.VisaTotal = Convert.ToString(ldatarow["Visa_Total"]);
                       
                        if (ldatarow["BSPDebitCard"] != DBNull.Value)
                            lentBasedOnProviderTypeAndDate.BSPDebitCard = Convert.ToString(ldatarow["BSPDebitCard"]);

                        if (ldatarow["BSPDebitCard_Charges"] != DBNull.Value)
                            lentBasedOnProviderTypeAndDate.BSPDebitCardCharges = Convert.ToString(ldatarow["BSPDebitCard_Charges"]);

                        if (ldatarow["BSPDebitCard_Total"] != DBNull.Value)
                            lentBasedOnProviderTypeAndDate.BSPDebitCardTotal = Convert.ToString(ldatarow["BSPDebitCard_Total"]);

                        if (ldatarow["Total_with_charges"] != DBNull.Value)
                            lentBasedOnProviderTypeAndDate.TotalWithCharges = Convert.ToString(ldatarow["Total_with_charges"]);

                        lentBasedOnBothProviderTypeAnddate.LstentBasedOnProviderTypeAndDate.Add(lentBasedOnProviderTypeAndDate);
                    }
                }

                if (ldataset != null && ldataset.Tables != null && ldataset.Tables.Count > 0
                      && ldataset.Tables[1] != null
                      && ldataset.Tables[1].Rows.Count > 0)
                {

                    foreach (DataRow ldatarow in ldataset.Tables[1].Rows)
                    {
                        entBasedOnProviderType entBasedOnProviderType = new entBasedOnProviderType();   

                        if (ldatarow["Mpaisa"] != DBNull.Value)
                            entBasedOnProviderType.Mpaisa = Convert.ToString(ldatarow["Mpaisa"]);

                        if (ldatarow["Mpaisa_Charges"] != DBNull.Value)
                            entBasedOnProviderType.MpaisaCharges = Convert.ToString(ldatarow["Mpaisa_Charges"]);

                        if (ldatarow["Mpaisa_Total"] != DBNull.Value)
                            entBasedOnProviderType.MpaisaTotal = Convert.ToString(ldatarow["Mpaisa_Total"]);

                        if (ldatarow["Master"] != DBNull.Value)
                            entBasedOnProviderType.Master = Convert.ToString(ldatarow["Master"]);

                        if (ldatarow["Master_Charges"] != DBNull.Value)
                            entBasedOnProviderType.MasterCharges = Convert.ToString(ldatarow["Master_Charges"]);

                        if (ldatarow["Master_Total"] != DBNull.Value)
                            entBasedOnProviderType.MasterTotal = Convert.ToString(ldatarow["Master_Total"]);
                        if (ldatarow["Visa"] != DBNull.Value)
                            entBasedOnProviderType.Visa = Convert.ToString(ldatarow["Visa"]);
                        if (ldatarow["Visa_Charges"] != DBNull.Value)
                            entBasedOnProviderType.VisaCharges = Convert.ToString(ldatarow["Visa_Charges"]);
                        if (ldatarow["Visa_Total"] != DBNull.Value)
                            entBasedOnProviderType.VisaTotal = Convert.ToString(ldatarow["Visa_Total"]);

                        if (ldatarow["BSPDebitCard"] != DBNull.Value)
                            entBasedOnProviderType.BSPDebitCard = Convert.ToString(ldatarow["BSPDebitCard"]);

                        if (ldatarow["BSPDebitCard_Charges"] != DBNull.Value)
                            entBasedOnProviderType.BSPDebitCardCharges = Convert.ToString(ldatarow["BSPDebitCard_Charges"]);

                        if (ldatarow["BSPDebitCard_Total"] != DBNull.Value)
                            entBasedOnProviderType.BSPDebitCardTotal = Convert.ToString(ldatarow["BSPDebitCard_Total"]);

                        if (ldatarow["Total_with_charges"] != DBNull.Value)
                            entBasedOnProviderType.TotalWithCharges = Convert.ToString(ldatarow["Total_with_charges"]);

                        lentBasedOnBothProviderTypeAnddate.LentBasedOnProviderType = (entBasedOnProviderType);
                        break;
                    }
                }
            }
        
            catch (Exception ex)
            {

                throw;
            }
            return lentBasedOnBothProviderTypeAnddate;
        }
       
        #region GenerateSummaryReportDetailForTransactionAmount

        public static void GenerateSummaryReportDetailForTransactionAmount(entDetailForProviderTypeAndDate aentDetailForProviderTypeAndDate, out string file_name, out byte[] lbyte)
        {
            try
            {
                file_name = string.Empty;
                lbyte = null;
                Dictionary<string, string> lstColumnNames = new Dictionary<string, string>()
                  {
                      { "PERMIT_APPLICATION_NO", "Permit Application No"},
                      { "APPLICANT_NAME", "Applicant_Name"},
                      { "EMPLOYER_INDIVIDUAL_NAME", "Employer Individual Name"},
                      { "PAYMENT_TRANSACTION_NO", "Payment Transaction No"},
                      { "WALLET_BANK", "wallet Bank"},
                      { "PROVIDER", "Provider"},
                      { "TRANSACTION_AMOUNT", "Transaction Amount"},
                      { "TRANSACTION_FEES", "Transaction Fees"},
                      { "TOTAL_TRANSACTION_AMOUNT", "Total Transaction Amount" },
                      { "TRANSACTION_INITIATION_TIME", "Transaction Initiation Time" }

                  };
               
                DataSet ldataset = dlBase.SelectSP("APP_SP_REPORT_GetDetailTransactionAmountBasedonProviderTypeAndDate",
                   new string[] { "@START_DATE", "@END_DATE", "@PROVIDER_TYPE_VALUE" }, new object[] { aentDetailForProviderTypeAndDate.StartDate, aentDetailForProviderTypeAndDate.EndDate , aentDetailForProviderTypeAndDate.Provider });

                if (ldataset != null && ldataset.Tables != null && ldataset.Tables.Count > 0
                    && ldataset.Tables[0] != null
                    && ldataset.Tables[0].Rows.Count > 0)
                {
                    
                    FileWrapper.Excel.GenerateExcelFileForSearchResults("Summary Report Detail For Transaction Amount", "Summary Report Detail For Transaction Amount Results", lstColumnNames, ldataset.Tables[0], out file_name, out lbyte);

                }

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }
        public static DataTable ConvertListObjectToDataTable<T>(List<T> items)
        {
            DataTable dataTable = new DataTable(typeof(T).Name);

            //Get all the properties
            PropertyInfo[] Props = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);
            foreach (PropertyInfo prop in Props)
            {
                //Defining type of data column gives proper data table 
                var type = (prop.PropertyType.IsGenericType && prop.PropertyType.GetGenericTypeDefinition() == typeof(Nullable<>) ? Nullable.GetUnderlyingType(prop.PropertyType) : prop.PropertyType);
                //Setting column names as Property names
                dataTable.Columns.Add(prop.Name, type);
            }
            foreach (T item in items)
            {
                var values = new object[Props.Length];
                for (int i = 0; i < Props.Length; i++)
                {
                    //inserting property values to datatable rows
                    values[i] = Props[i].GetValue(item, null);
                }
                dataTable.Rows.Add(values);
            }
            //put a breakpoint here and check datatable
            return dataTable;
        }

        #endregion

        public static void GenerateSummaryReportForTransactionAmount(entBasedOnProviderTypeAndDate aentBasedOnProviderTypeAndDate, out string file_name, out byte[] lbyte)
        {
            try
            {
                file_name = string.Empty;
                lbyte = null;   
                Dictionary<string, string> lstColumnNames = new Dictionary<string, string>()
                  {
                      { "TRANSACTION_DATE", "Transaction Date"},
                      { "MPAISA", "Mpaisa"},
                      { "MPAISA_CHARGES", "Mpaisa Charges"},
                      { "MPAISA_TOTAL", "Mpaisa Total"},
                      { "MASTER", "Master"},
                      { "MASTER_CHARGES", "Master Charges"},
                      { "MASTER_TOTAL", "Master Total"},
                      { "VISA", "Visa"},
                      { "VISA_CHARGES", "Visa Charges" },
                      { "VISA_TOTAL", "Visa Total" },
                      { "BSPDEBITCARD", "BSPDebitCard" },
                      { "BSPDEBITCARD_CHARGES", "BSPDebitCard Charges" },
                      { "BSPDEBITCARD_TOTAL", "BSPDebitCard Total" },
                      { "TOTAL_WITH_CHARGES", "Total with charges" }
                 
                      

                  };
                Dictionary<string, string> lstColumnNames1 = new Dictionary<string, string>()
                  {
                      { "MPAISA", "Mpaisa"},
                      { "MPAISA_CHARGES", "Mpaisa Charges"},
                      { "MPAISA_TOTAL", "Mpaisa Total"},
                      { "MASTER", "Master"},
                      { "MASTER_CHARGES", "Master Charges"},
                      { "MASTER_TOTAL", "Master Total"},
                      { "VISA", "Visa"},
                      { "VISA_CHARGES", "Visa Charges" },
                      { "VISA_TOTAL", "Visa Total" },
                      { "BSPDEBITCARD", "BSPDebitCard" },
                      { "BSPDEBITCARD_CHARGES", "BSPDebitCard Charges" },
                      { "BSPDEBITCARD_TOTAL", "BSPDebitCard Total" },
                      { "TOTAL_WITH_CHARGES", "Total with charges" }



                  };

                DataSet ldataset = dlBase.SelectSP("APP_SP_REPORT_GetTransactionAmountBasedonProviderTypeAndDate",
                   new string[] { "@START_DATE", "@END_DATE" }, new object[] { aentBasedOnProviderTypeAndDate.StartDate, aentBasedOnProviderTypeAndDate.EndDate });

                if (ldataset != null && ldataset.Tables != null && ldataset.Tables.Count > 0
                    && ldataset.Tables[0] != null
                    && ldataset.Tables[0].Rows.Count > 0 &&   ldataset.Tables[1] != null
                    && ldataset.Tables[1].Rows.Count > 0)
                {

                    FileWrapper.ReportExcel.GenerateExcelFileForSearchResult("Summary Report  For Transaction Amount", "Summary Report  For Transaction Amount Results", lstColumnNames, lstColumnNames1, ldataset.Tables[0],ldataset.Tables[1] ,out file_name, out lbyte);

                }

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }



        #region Approved Reject Count

        public static entApplicationApprovedRejectedCountReport GetApplicationApprovedRejectedCountReport(entApplicationApprovedRejectedCountReportSearch request)
        {
            entApplicationApprovedRejectedCountReport lentApplicationApprovedRejectedCountReport = new entApplicationApprovedRejectedCountReport();
            try
            {
               
            }

            catch (Exception ex)
            {

                throw;
            }
            return lentApplicationApprovedRejectedCountReport;
        }
        #region GenerateSummaryReportDetailForTransactionAmount

        public static void DownloadExcelApplicationApprovedRejectedCountReport(entApplicationApprovedRejectedCountReport aentDetailForProviderTypeAndDate, out string file_name, out byte[] lbyte)
        {
            try
            {
                file_name = string.Empty;
                lbyte = null;
                Dictionary<string, string> lstColumnNames = new Dictionary<string, string>()
                  {
                      { "PERMIT_APPLICATION_NO", "Permit Application No"},
                      { "APPLICANT_NAME", "Applicant_Name"},
                      { "EMPLOYER_INDIVIDUAL_NAME", "Employer Individual Name"},
                      { "PAYMENT_TRANSACTION_NO", "Payment Transaction No"},
                      { "WALLET_BANK", "wallet Bank"},
                      { "PROVIDER", "Provider"},
                      { "TRANSACTION_AMOUNT", "Transaction Amount"},
                      { "TRANSACTION_FEES", "Transaction Fees"},
                      { "TOTAL_TRANSACTION_AMOUNT", "Total Transaction Amount" },
                      { "TRANSACTION_INITIATION_TIME", "Transaction Initiation Time" }

                  };

                DataSet ldataset = new DataSet();
                    //dlBase.SelectSP("APP_SP_REPORT_GetDetailTransactionAmountBasedonProviderTypeAndDate",
                //   new string[] { "@START_DATE", "@END_DATE" }, new object[] { aentDetailForProviderTypeAndDate.StartDate, aentDetailForProviderTypeAndDate.EndDate });

                if (ldataset != null && ldataset.Tables != null && ldataset.Tables.Count > 0
                    && ldataset.Tables[0] != null
                    && ldataset.Tables[0].Rows.Count > 0)
                {

                    FileWrapper.Excel.GenerateExcelFileForSearchResults("Summary Report Detail For Transaction Amount", "Summary Report Detail For Transaction Amount Results", lstColumnNames, ldataset.Tables[0], out file_name, out lbyte);

                }

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }



        #endregion



        #endregion


        #region Summary report and Summary Detail Report 
        public static entByteData GenerateReportSummaryReport(entSummaryreportSearch request)
        {
            entByteData lentByteData = new entByteData();
            try
            {
                entReportRequest lentReportRequest = new entReportRequest();
                PrepareRequestReportForSummaryReport(ref lentReportRequest, request);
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
        private static void PrepareRequestReportForSummaryReport(ref entReportRequest lentBiReportRequest, entSummaryreportSearch request)
        {
            lentBiReportRequest.ReportPath = "/FID/PaymentSummaryReports";
            lentBiReportRequest.FilePath = @""; // 
            lentBiReportRequest.WriteFileFlag = false;
            lentBiReportRequest.FileFormat = request.FileFormat;
            lentBiReportRequest.Parameters.AddRange(GetReportForSummaryReportParameter(request));
        }
        private static List<entReportParameters> GetReportForSummaryReportParameter(entSummaryreportSearch request)
        {
            List<entReportParameters> parameters = new List<entReportParameters>();
            entReportParameters lentBiReportParameters = null;

            //PERMIT_APPLICATION_NO
            lentBiReportParameters = new entReportParameters();
            lentBiReportParameters.Name = "START_DATE";
            lentBiReportParameters.Value = request.StartDate;
            lentBiReportParameters.Type = entReportDataType.Datetime;
            parameters.Add(lentBiReportParameters);
            //EMPLOYER_OR_INDIVIDUAL_NAME
            lentBiReportParameters = new entReportParameters();
            lentBiReportParameters.Name = "END_DATE";
            lentBiReportParameters.Value = request.EndDtae;
            lentBiReportParameters.Type = entReportDataType.Datetime;
            parameters.Add(lentBiReportParameters);


            return parameters;
        }

        public static entByteData GenerateReportSummaryDetailReport(entSummaryDetailReportSearch request)
        {
            entByteData lentByteData = new entByteData();
            try
            {
                entReportRequest lentReportRequest = new entReportRequest();
                PrepareRequestReportForSummaryDetailReport(ref lentReportRequest, request);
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
        private static void PrepareRequestReportForSummaryDetailReport(ref entReportRequest lentBiReportRequest, entSummaryDetailReportSearch request)
        {
            lentBiReportRequest.ReportPath = "/FID/PaymentSmmaryDetailReports";
            lentBiReportRequest.FilePath = @""; // 
            lentBiReportRequest.WriteFileFlag = false;
            lentBiReportRequest.FileFormat = request.FileFormat;
            lentBiReportRequest.Parameters.AddRange(GetReportForSummaryReportDetailParameter(request));
        }
        private static List<entReportParameters> GetReportForSummaryReportDetailParameter(entSummaryDetailReportSearch request)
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
            //PROVIDER_TYPE_VALUE
            lentBiReportParameters = new entReportParameters();
            lentBiReportParameters.Name = "PROVIDER_TYPE_VALUE";
            lentBiReportParameters.Value = request.ProviderType;
            lentBiReportParameters.Type = entReportDataType.String;
            parameters.Add(lentBiReportParameters);
       


            return parameters;
        }
        #endregion

    }
}
