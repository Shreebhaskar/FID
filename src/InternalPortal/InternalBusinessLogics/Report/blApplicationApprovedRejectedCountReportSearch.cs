using ApplicationEntity;
using ApplicationObjects;
using ApplicationServiceUtility;
using ApplicationUtility;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using Galaxy.Workflow.Runtime;
using Google.Protobuf;
using ITGCommonServiceContract;
using RestSharp.Extensions;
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
    public static class blApplicationApprovedRejectedCountReportSearch
    {
        #region Approved Reject Count
        

        public static entApplicationApprovedRejectedCountReport GetApplicationApprovedRejectedCountReport(busApplicationApprovedRejectedCountReportSearch abusApplicationApprovedRejectedCountReportSearch)
        {
            entApplicationApprovedRejectedCountReport lentApplicationApprovedRejectedCountReport = new entApplicationApprovedRejectedCountReport();

            entApplicationApprovedRejectedCountDetailReport lentApplicationApprovedRejectedCountDetailReport = new entApplicationApprovedRejectedCountDetailReport();
            try
            {
                try
                {
                    DataSet ldataset = dlBase.SelectSP("APP_SP_REPORT_GetApplicationApprovedRejectedCountReport",
                       new string[] { "@PERMIT_APPLICATION_NO", "@EMPLOYER_OR_INDIVIDUAL_NAME", "@APPLICANT_PASSPORT_NUMBER", "@APPLICANT_NAME", "@APPLICATION_STATUS_VALUE", "@SUBMITTED_DATE_FROM", "@SUBMITTED_DATE_TO", "@PAYMENT_DATE_FROM", "@PAYMENT_DATE_TO",
                       "@APPROVED_OR_REJECTED_DATE_FROM", "@APPROVED_OR_REJECTED_DATE_TO", "@COMPLETED_TAT_FROM", "@COMPLETED_TAT_TO"}, new object[] { abusApplicationApprovedRejectedCountReportSearch.permit_application_no, abusApplicationApprovedRejectedCountReportSearch.employer_or_individual_name,
                       abusApplicationApprovedRejectedCountReportSearch.applicant_passport_number,
                       abusApplicationApprovedRejectedCountReportSearch.applicant_name,
                       abusApplicationApprovedRejectedCountReportSearch.application_status_value,
                       abusApplicationApprovedRejectedCountReportSearch.submitted_date_from,
                       abusApplicationApprovedRejectedCountReportSearch.submitted_date_to,
                       abusApplicationApprovedRejectedCountReportSearch.payment_date_from,
                       abusApplicationApprovedRejectedCountReportSearch.payment_date_to,
                       abusApplicationApprovedRejectedCountReportSearch.approved_or_rejected_date_from,
                       abusApplicationApprovedRejectedCountReportSearch.approved_or_rejected_date_to,
                       abusApplicationApprovedRejectedCountReportSearch.completed_tat_from,
                       abusApplicationApprovedRejectedCountReportSearch.completed_tat_to });

                    if (ldataset != null && ldataset.Tables != null && ldataset.Tables.Count > 0
                        && ldataset.Tables[0] != null
                        && ldataset.Tables[0].Rows.Count > 0)
                    {
                        entBasedOnProviderTypeAndDate lentBasedOnProviderTypeAndDate = new entBasedOnProviderTypeAndDate();
                        if (ldataset.Tables[0].Rows[0][0] != DBNull.Value)
                            lentApplicationApprovedRejectedCountReport.TotalCount = Convert.ToInt32(ldataset.Tables[0].Rows[0][0]);

                        if (ldataset.Tables[1].Rows[0][0] != DBNull.Value)
                            lentApplicationApprovedRejectedCountReport.TotalApprovedCount = Convert.ToInt32(ldataset.Tables[1].Rows[0][0]);

                        if (ldataset.Tables[2].Rows[0][0] != DBNull.Value)
                            lentApplicationApprovedRejectedCountReport.TotalRejectedCount = Convert.ToInt32(ldataset.Tables[2].Rows[0][0]);

                        if (ldataset.Tables[3].Rows[0][0] != DBNull.Value)
                            lentApplicationApprovedRejectedCountReport.TotalAppealCount = Convert.ToInt32(ldataset.Tables[3].Rows[0][0]);

                        if (ldataset.Tables[4].Rows[0][0] != DBNull.Value)
                            lentApplicationApprovedRejectedCountReport.AverageTatInDays = Convert.ToInt32(ldataset.Tables[4].Rows[0][0]);

                        if (ldataset != null && ldataset.Tables != null && ldataset.Tables.Count > 0
                        && ldataset.Tables[5] != null
                        && ldataset.Tables[5].Rows.Count > 0)
                        {
                            foreach (DataRow ldatarow in ldataset.Tables[5].Rows)
                            {
                                lentApplicationApprovedRejectedCountDetailReport = new entApplicationApprovedRejectedCountDetailReport();

                                if (ldatarow["PERMIT_APPLICATION_NO"] != DBNull.Value)
                                    lentApplicationApprovedRejectedCountDetailReport.PermitApplicationNo = Convert.ToString(ldatarow["PERMIT_APPLICATION_NO"]);

                                if (ldatarow["EMPLOYER_OR_INDIVIDUAL_NAME"] != DBNull.Value)
                                    lentApplicationApprovedRejectedCountDetailReport.EmployerOrIndividualName = Convert.ToString(ldatarow["EMPLOYER_OR_INDIVIDUAL_NAME"]);

                                if (ldatarow["APPLICANT_PASSPORT_NUMBER"] != DBNull.Value)
                                    lentApplicationApprovedRejectedCountDetailReport.ApplicantPassportNumber = Convert.ToString(ldatarow["APPLICANT_PASSPORT_NUMBER"]);

                                if (ldatarow["APPLICATION_STATUS"] != DBNull.Value)
                                    lentApplicationApprovedRejectedCountDetailReport.ApplicationStatus = Convert.ToString(ldatarow["APPLICATION_STATUS"]);

                                DateTime submittedDate;
                                if (ldatarow["SUBMITTED_DATE"] != DBNull.Value)
                                {
                                    if (DateTime.TryParse(ldatarow["SUBMITTED_DATE"].ToString(), out submittedDate))
                                    {
                                        lentApplicationApprovedRejectedCountDetailReport.SubmittedDate = submittedDate.ToString("dd/MM/yyyy HH:mm");
                                    }
                                    else
                                    {
                                        // Handle the case where the date could not be parsed (optional)
                                        lentApplicationApprovedRejectedCountDetailReport.SubmittedDate = "Invalid Date";
                                    }
                                }

                                DateTime StatusChangedDate;
                                if (ldatarow["APPROVED_OR_REJECTED_DATE"] != DBNull.Value)
                                {
                                    if (DateTime.TryParse(ldatarow["SUBMITTED_DATE"].ToString(), out StatusChangedDate))
                                    {
                                        lentApplicationApprovedRejectedCountDetailReport.ApprovedOrRejectedDate = StatusChangedDate.ToString("dd/MM/yyyy HH:mm");
                                    }
                                    else
                                    {
                                        // Handle the case where the date could not be parsed (optional)
                                        lentApplicationApprovedRejectedCountDetailReport.ApprovedOrRejectedDate = "Invalid Date";
                                    }
                                }

                                DateTime PaymentDate;
                                if (ldatarow["PAYMENT_DATE"] != DBNull.Value)
                                {
                                    if (DateTime.TryParse(ldatarow["PAYMENT_DATE"].ToString(), out StatusChangedDate))
                                    {
                                        lentApplicationApprovedRejectedCountDetailReport.PaymentDate = StatusChangedDate.ToString("dd/MM/yyyy HH:mm");
                                    }
                                    else
                                    {
                                        // Handle the case where the date could not be parsed (optional)
                                        lentApplicationApprovedRejectedCountDetailReport.ApprovedOrRejectedDate = "Invalid Date";
                                    }
                                }

                                //if (ldatarow["SUBMITTED_DATE"] != DBNull.Value)
                                //    lentApplicationApprovedRejectedCountDetailReport.SubmittedDate = Convert.ToString(ldatarow["SUBMITTED_DATE"]);

                                //if (ldatarow["APPROVED_OR_REJECTED_DATE"] != DBNull.Value)
                                //    lentApplicationApprovedRejectedCountDetailReport.ApprovedOrRejectedDate = Convert.ToString(ldatarow["APPROVED_OR_REJECTED_DATE"]);
                                long Work_flow_Id = 0;
                                Work_flow_Id =Convert.ToInt64(ldatarow["WORK_FLOW_ID"]);
                                if (Work_flow_Id > 0)
                                {
                                    entStringData3 lentStringData3 = new entStringData3();
                                    busWorkflow lbusWorkflow = new busWorkflow();
                                    lbusWorkflow.idoBase.workflow_id = Work_flow_Id;
                                    blWorkflow lblWorkflow = new blWorkflow(lbusWorkflow);
                                    lblWorkflow.CalculateCompletedInProgressAndRemainingTATForWorkflow(lbusWorkflow.idoBase.workflow_id);
                                    lentStringData3.Data1 = Convert.ToString(lbusWorkflow.idoBase.completed_tat_days);
                                    lentStringData3.Data2 = Convert.ToString(lbusWorkflow.idoBase.total_tat_days);

                                    lentApplicationApprovedRejectedCountDetailReport.CompletedTat = Convert.ToInt32(lentStringData3.Data1);

                                    lentApplicationApprovedRejectedCountDetailReport.TotalTat = Convert.ToInt32(lentStringData3.Data2);
                                }
                                else
                                {
                                    if (ldatarow["COMPLETED_TAT"] != DBNull.Value)
                                        lentApplicationApprovedRejectedCountDetailReport.CompletedTat = Convert.ToInt32(ldatarow["COMPLETED_TAT"]);

                                    if (ldatarow["TOTAL_TAT"] != DBNull.Value)
                                        lentApplicationApprovedRejectedCountDetailReport.TotalTat = Convert.ToInt32(ldatarow["TOTAL_TAT"]);
                                }




                                if (ldatarow["APPLICANT_NAME"] != DBNull.Value)
                                    lentApplicationApprovedRejectedCountDetailReport.ApplicantName = Convert.ToString(ldatarow["APPLICANT_NAME"]);

                                lentApplicationApprovedRejectedCountReport.PlstentApplicationApprovedRejectedCountDetailReport.Add(lentApplicationApprovedRejectedCountDetailReport);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    ErrorLog.Instance.WriteErrorLog(ex);
                    throw ex;
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lentApplicationApprovedRejectedCountReport;
        }
        #region GenerateSummaryReportDetailForTransactionAmount

        public static void DownloadExcelApplicationApprovedRejectedCountReport(busApplicationApprovedRejectedCountReportSearch abusApplicationApprovedRejectedCountReportSearch, out string file_name, out byte[] lbyte)
        {
            try
            {
                file_name = string.Empty;
                lbyte = null;
                Dictionary<string, string> lstColumnNames = new Dictionary<string, string>()
                  {
                      { "PERMIT_APPLICATION_NO", "Permit Application No"},
                      { "APPLICANT_NAME", "Applicant Name"},
                      { "EMPLOYER_OR_INDIVIDUAL_NAME", "Employer / Individual Name"},
                      { "APPLICANT_PASSPORT_NUMBER", "Passport No"},
                      { "APPLICATION_STATUS", "Application Status"},
                      { "SUBMITTED_DATE", "Submitted Date"},
                      { "APPROVED_OR_REJECTED_DATE", "Status Changed Date"},
                      { "COMPLETED_TAT", "Completed Tat"},
                      { "TOTAL_TAT", "Total Tat" },

                  };

                DataSet ldataset = dlBase.SelectSP("APP_SP_REPORT_GetApplicationApprovedRejectedCountReport",
                      new string[] { "@PERMIT_APPLICATION_NO", "@EMPLOYER_OR_INDIVIDUAL_NAME", "@APPLICANT_PASSPORT_NUMBER", "@APPLICANT_NAME", "@APPLICATION_STATUS_VALUE", "@SUBMITTED_DATE_FROM", "@SUBMITTED_DATE_TO", "@PAYMENT_DATE_FROM", "@PAYMENT_DATE_TO",
                       "@APPROVED_OR_REJECTED_DATE_FROM", "@APPROVED_OR_REJECTED_DATE_TO", "@COMPLETED_TAT_FROM", "@COMPLETED_TAT_TO"}, new object[] { abusApplicationApprovedRejectedCountReportSearch.permit_application_no, abusApplicationApprovedRejectedCountReportSearch.employer_or_individual_name,
                       abusApplicationApprovedRejectedCountReportSearch.applicant_passport_number,
                       abusApplicationApprovedRejectedCountReportSearch.applicant_name,
                       abusApplicationApprovedRejectedCountReportSearch.application_status_value,
                       abusApplicationApprovedRejectedCountReportSearch.submitted_date_from,
                       abusApplicationApprovedRejectedCountReportSearch.submitted_date_to,
                       abusApplicationApprovedRejectedCountReportSearch.payment_date_from,
                       abusApplicationApprovedRejectedCountReportSearch.payment_date_to,
                       abusApplicationApprovedRejectedCountReportSearch.approved_or_rejected_date_from,
                       abusApplicationApprovedRejectedCountReportSearch.approved_or_rejected_date_to,
                       abusApplicationApprovedRejectedCountReportSearch.completed_tat_from,
                       abusApplicationApprovedRejectedCountReportSearch.completed_tat_to });

                if (ldataset != null && ldataset.Tables != null && ldataset.Tables.Count > 0
                && ldataset.Tables[5] != null
                && ldataset.Tables[5].Rows.Count > 0)
                {
                    FileWrapper.Excel.GenerateExcelFileForSearchResults("Summary Report Detail For Approved Rejected Count", "Summary Report Detail For Approved Rejected Count", lstColumnNames, ldataset.Tables[5], out file_name, out lbyte);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }



        #endregion



        #endregion



        #region rdlc Report
        public static entByteData GenerateReportForApplicationApprovedRejectedCountReport(entApplicationApprovedRejectedCountReportSearch request)
        {
            entByteData lentByteData = new entByteData();
            try
            {
                entReportRequest lentReportRequest = new entReportRequest();
                PrepareRequestForApplicationApprovedRejectedCountReport(ref lentReportRequest, request);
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

        private static void PrepareRequestForApplicationApprovedRejectedCountReport(ref entReportRequest lentBiReportRequest, entApplicationApprovedRejectedCountReportSearch request)
        {
            lentBiReportRequest.ReportPath = "/FID/ApprovedORRejectedApplicationReports";
            lentBiReportRequest.FilePath = @""; // 
            lentBiReportRequest.WriteFileFlag = false;
            lentBiReportRequest.FileFormat = request.FileFormat;
            lentBiReportRequest.Parameters.AddRange(GetApplicationApprovedRejectedCountReportParameter(request));
        }

        private static List<entReportParameters> GetApplicationApprovedRejectedCountReportParameter(entApplicationApprovedRejectedCountReportSearch request)
        {
            List<entReportParameters> parameters = new List<entReportParameters>();
            entReportParameters lentBiReportParameters = null;

            //PERMIT_APPLICATION_NO
            lentBiReportParameters = new entReportParameters();
            lentBiReportParameters.Name = "PERMIT_APPLICATION_NO";
            lentBiReportParameters.Value = request.PermitApplicationNo;
            lentBiReportParameters.Type = entReportDataType.String;
            parameters.Add(lentBiReportParameters);
            //EMPLOYER_OR_INDIVIDUAL_NAME
            lentBiReportParameters = new entReportParameters();
            lentBiReportParameters.Name = "EMPLOYER_OR_INDIVIDUAL_NAME";
            lentBiReportParameters.Value = request.EmployerOrIndividualName;
            lentBiReportParameters.Type = entReportDataType.String;
            parameters.Add(lentBiReportParameters);
            //APPLICANT_PASSPORT_NUMBER
            lentBiReportParameters = new entReportParameters();
            lentBiReportParameters.Name = "APPLICANT_PASSPORT_NUMBER";
            lentBiReportParameters.Value = request.ApplicantPassportNumber;
            lentBiReportParameters.Type = entReportDataType.String;
            parameters.Add(lentBiReportParameters);
            //APPLICANT_NAME
            lentBiReportParameters = new entReportParameters();
            lentBiReportParameters.Name = "APPLICANT_NAME";
            lentBiReportParameters.Value = request.ApplicantName;
            lentBiReportParameters.Type = entReportDataType.String;
            parameters.Add(lentBiReportParameters);
            //APPLICATION_STATUS_VALUE
            lentBiReportParameters = new entReportParameters();
            lentBiReportParameters.Name = "APPLICATION_STATUS_VALUE";
            lentBiReportParameters.Value = request.ApplicationStatusValue;
            lentBiReportParameters.Type = entReportDataType.String;
            parameters.Add(lentBiReportParameters);
            //SUBMITTED_DATE_FROM
            lentBiReportParameters = new entReportParameters();
            lentBiReportParameters.Name = "SUBMITTED_DATE_FROM";
            lentBiReportParameters.Value = request.SubmittedDateFrom;
            lentBiReportParameters.Type = entReportDataType.Datetime;
            parameters.Add(lentBiReportParameters); 
            //SUBMITTED_DATE_TO
            lentBiReportParameters = new entReportParameters();
            lentBiReportParameters.Name = "SUBMITTED_DATE_TO";
            lentBiReportParameters.Value = request.SubmittedDateTo;
            lentBiReportParameters.Type = entReportDataType.Datetime;
            parameters.Add(lentBiReportParameters);
            //PAYMENT_DATE_FROM
            lentBiReportParameters = new entReportParameters();
            lentBiReportParameters.Name = "PAYMENT_DATE_FROM";
            lentBiReportParameters.Value = request.PaymentDateFrom;
            lentBiReportParameters.Type = entReportDataType.Datetime;
            parameters.Add(lentBiReportParameters);
            //PAYMENT_DATE_TO
            lentBiReportParameters = new entReportParameters();
            lentBiReportParameters.Name = "PAYMENT_DATE_TO";
            lentBiReportParameters.Value = request.PaymentDateTo;
            lentBiReportParameters.Type = entReportDataType.Datetime;
            parameters.Add(lentBiReportParameters);
            //APPROVED_OR_REJECTED_DATE_FROM
            lentBiReportParameters = new entReportParameters();
            lentBiReportParameters.Name = "APPROVED_OR_REJECTED_DATE_FROM";
            lentBiReportParameters.Value = request.ApprovedOrRejectedDateFrom;
            lentBiReportParameters.Type = entReportDataType.Datetime;
            parameters.Add(lentBiReportParameters);
            //APPROVED_OR_REJECTED_DATE_TO
            lentBiReportParameters = new entReportParameters();
            lentBiReportParameters.Name = "APPROVED_OR_REJECTED_DATE_TO";
            lentBiReportParameters.Value = request.ApprovedOrRejectedDateTo;
            lentBiReportParameters.Type = entReportDataType.Datetime;
            parameters.Add(lentBiReportParameters);
            //COMPLETED_TAT_FROM
            lentBiReportParameters = new entReportParameters();
            lentBiReportParameters.Name = "COMPLETED_TAT_FROM";
            lentBiReportParameters.Value = (request.CompletedTatFrom).ToString();
            lentBiReportParameters.Type = entReportDataType.Integer;
            parameters.Add(lentBiReportParameters);
            //COMPLETED_TAT_TO"
            lentBiReportParameters = new entReportParameters();
            lentBiReportParameters.Name = "COMPLETED_TAT_TO";
            lentBiReportParameters.Value = request.CompletedTatTo.ToString();
            lentBiReportParameters.Type = entReportDataType.Integer;
            parameters.Add(lentBiReportParameters);

            return parameters;
        }

        
        #endregion

    }
}
