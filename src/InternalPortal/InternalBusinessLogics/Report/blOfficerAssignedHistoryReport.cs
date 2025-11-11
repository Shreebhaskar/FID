using ApplicationObjects;
using ApplicationUtility;
using DocumentFormat.OpenXml.Bibliography;
using DocumentFormat.OpenXml.Drawing.Charts;
using Galaxy.BaseObjectLogics;
using Galaxy.Common;
using Galaxy.Workflow.Runtime;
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
    public static class blOfficerAssignedHistoryReport
    {
        #region GetOfficerAssignedHistoryReport

        public static busOfficerAssignedHistoryReport GetOfficerAssignedHistoryReport(busOfficerAssignedHistoryReportSearch abusOfficerAssignedHistoryReportSearch)
        {
            busOfficerAssignedHistoryReport lbusOfficerAssignedHistoryReport = new busOfficerAssignedHistoryReport();
            try
            {
                DataSet ldataset = dlBase.SelectSP("APP_SP_REPORT_OfficerAssignedHistoryReport",
                       new string[] { "@ASSIGNED_TO", "@ASSIGNED_DATE_FROM", "@ASSIGNED_DATE_TO"},
                       new object[] { abusOfficerAssignedHistoryReportSearch.assigned_to,
                       abusOfficerAssignedHistoryReportSearch.assigned_date_from,
                       abusOfficerAssignedHistoryReportSearch.assigned_date_to});
                if (ldataset != null && ldataset.Tables != null && ldataset.Tables.Count > 1)
                {
                    if (ldataset.Tables[0] != null && ldataset.Tables[0].Rows != null && ldataset.Tables[0].Rows.Count > 0)
                    {
                        if (ldataset.Tables[0].Rows[0]["USER_FULL_NAME"] != DBNull.Value)
                        {
                            lbusOfficerAssignedHistoryReport.user_full_name = Convert.ToString(ldataset.Tables[0].Rows[0]["USER_FULL_NAME"]);
                        }
                        if (ldataset.Tables[0].Rows[0]["AVG_TAT_IN_MINUTES"] != DBNull.Value)
                        {
                            lbusOfficerAssignedHistoryReport.avg_tat_in_minutes = Convert.ToDecimal(ldataset.Tables[0].Rows[0]["AVG_TAT_IN_MINUTES"]);
                            lbusOfficerAssignedHistoryReport.avg_tat_in_words = blWorkflow.ConvertMinutesToWorkingTime(Convert.ToInt32(lbusOfficerAssignedHistoryReport.avg_tat_in_minutes), out int days, out int hours, out int minutes);
                        }
                        if (ldataset.Tables[0].Rows[0]["AVG_COMPLETED_TAT_PERCENTAGE"] != DBNull.Value)
                        {
                            lbusOfficerAssignedHistoryReport.avg_completed_tat_percentage = Convert.ToDecimal(ldataset.Tables[0].Rows[0]["AVG_COMPLETED_TAT_PERCENTAGE"]);
                        }
                        if (ldataset.Tables[1] != null && ldataset.Tables[1].Rows != null && ldataset.Tables[1].Rows.Count > 0)
                        {
                            foreach(DataRow ldataRow in ldataset.Tables[1].Rows)
                            {
                                busOfficerAssignedHistoryDetailReport lbusOfficerAssignedHistoryDetailReport = new busOfficerAssignedHistoryDetailReport();

                                if (ldataRow["PERMIT_APPLICATION_NO"] != DBNull.Value)
                                {
                                    lbusOfficerAssignedHistoryDetailReport.permit_application_no = Convert.ToString(ldataRow["PERMIT_APPLICATION_NO"]);
                                }
                                if (ldataRow["EMPLOYER_OR_INDIVIDUAL_NAME"] != DBNull.Value)
                                {
                                    lbusOfficerAssignedHistoryDetailReport.employer_or_individual_name = Convert.ToString(ldataRow["EMPLOYER_OR_INDIVIDUAL_NAME"]);
                                }
                                if (ldataRow["APPLICANT_NAME"] != DBNull.Value)
                                {
                                    lbusOfficerAssignedHistoryDetailReport.applicant_name = Convert.ToString(ldataRow["APPLICANT_NAME"]);
                                }
                                if (ldataRow["APPLICANT_PASSPORT_NUMBER"] != DBNull.Value)
                                {
                                    lbusOfficerAssignedHistoryDetailReport.applicant_passport_number = Convert.ToString(ldataRow["APPLICANT_PASSPORT_NUMBER"]);
                                }
                                if (ldataRow["APPLICATION_STATUS"] != DBNull.Value)
                                {
                                    lbusOfficerAssignedHistoryDetailReport.application_status = Convert.ToString(ldataRow["APPLICATION_STATUS"]);
                                }
                                if (ldataRow["SUBMITTED_DATE"] != DBNull.Value)
                                {
                                    lbusOfficerAssignedHistoryDetailReport.submitted_date = Convert.ToDateTime(ldataRow["SUBMITTED_DATE"]);
                                }
                                if (ldataRow["STEP_NAME"] != DBNull.Value)
                                {
                                    lbusOfficerAssignedHistoryDetailReport.step_name = Convert.ToString(ldataRow["STEP_NAME"]);
                                }
                                if (ldataRow["STEP_STATUS"] != DBNull.Value)
                                {
                                    lbusOfficerAssignedHistoryDetailReport.step_status = Convert.ToString(ldataRow["STEP_STATUS"]);
                                }
                                if (ldataRow["ASSIGNED_DATE_TIME"] != DBNull.Value)
                                {
                                    lbusOfficerAssignedHistoryDetailReport.assigned_date_time = Convert.ToDateTime(ldataRow["ASSIGNED_DATE_TIME"]);
                                }
                                if (ldataRow["ACTUAL_TAT_IN_MINUTES"] != DBNull.Value)
                                {
                                    lbusOfficerAssignedHistoryDetailReport.actual_tat_in_minutes = Convert.ToDecimal(ldataRow["ACTUAL_TAT_IN_MINUTES"]);
                                    lbusOfficerAssignedHistoryDetailReport.actual_tat_in_words = blWorkflow.ConvertMinutesToWorkingTime(Convert.ToInt32(lbusOfficerAssignedHistoryDetailReport.actual_tat_in_minutes), out int days, out int hours, out int minutes);
                                }
                                if (ldataRow["COMPLETED_TAT_PERCENTAGE"] != DBNull.Value)
                                {
                                    lbusOfficerAssignedHistoryDetailReport.completed_tat_percentage = Convert.ToDecimal(ldataRow["COMPLETED_TAT_PERCENTAGE"]);
                                }

                                lbusOfficerAssignedHistoryReport.ilstbusOfficerAssignedHistoryDetailReport.Add(lbusOfficerAssignedHistoryDetailReport);
                            }
                        }

                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lbusOfficerAssignedHistoryReport;
        }

        #endregion

        #region DownloadExcelOfficerAssignedHistoryReport

        public static void DownloadExcelOfficerAssignedHistoryReport(busOfficerAssignedHistoryReportSearch abusOfficerAssignedHistoryReportSearch, out string file_name, out byte[] lbyte)
        {
            try
            {
                file_name = string.Empty;
                lbyte = null;
                Dictionary<string, string> lstColumnNames = new Dictionary<string, string>()
                  {
                      { "PERMIT_APPLICATION_NO", "Permit Application No"},
                      { "EMPLOYER_OR_INDIVIDUAL_NAME", "Employer / Individual Name"},
                      { "APPLICANT_NAME", "Applicant Name"},
                      { "APPLICANT_PASSPORT_NUMBER", "Passport No"},
                      { "APPLICATION_STATUS", "Application Status"},
                      { "SUBMITTED_DATE", "Submitted Date"},
                      { "STEP_NAME", "Step Name"},
                      { "STEP_STATUS", "Step Status"},
                      { "ASSIGNED_DATE_TIME", "Assigned Date" },
                      { "ACTUAL_TAT_IN_MINUTES", "Actual Tat In Words" },
                      { "COMPLETED_TAT_PERCENTAGE", "Completed Tata Percentage" },

                  };

                DataSet ldataset = dlBase.SelectSP("APP_SP_REPORT_OfficerAssignedHistoryReport",
                       new string[] { "@ASSIGNED_TO", "@ASSIGNED_DATE_FROM", "@ASSIGNED_DATE_TO" },
                       new object[] { abusOfficerAssignedHistoryReportSearch.assigned_to,
                       abusOfficerAssignedHistoryReportSearch.assigned_date_from,
                       abusOfficerAssignedHistoryReportSearch.assigned_date_to});

                if (ldataset != null && ldataset.Tables != null && ldataset.Tables.Count > 0
                && ldataset.Tables[1] != null
                && ldataset.Tables[1].Rows.Count > 0)
                {
                    FileWrapper.Excel.GenerateExcelFileForSearchResults("OfficerAssignedHistoryReport", "OfficerAssignedHistoryReport", lstColumnNames, ldataset.Tables[1], out file_name, out lbyte);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        #endregion
    }
}
