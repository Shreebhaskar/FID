using AdminUtility;
using ApplicationObjects;
using ApplicationUtility;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using Galaxy.Workflow.Runtime;
using Google.Protobuf;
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
    public class blOfficerTaskReportDocument : blBase
    {
        public blOfficerTaskReportDocument(busOfficerTaskReportDocument abusOfficerTaskReportDocument) : base(abusOfficerTaskReportDocument)
        {
            ibusOfficerTaskReportDocument = abusOfficerTaskReportDocument;
        }
        [DataMember]
        public busOfficerTaskReportDocument ibusOfficerTaskReportDocument { get; set; }

        #region Save

        public void SaveOfficerTaskReportDocument()
        {
            try
            {
                if(ibusOfficerTaskReportDocument != null && ibusOfficerTaskReportDocument.idoBase != null)
                {
                    Save();
                }
            }
            catch(Exception e)
            {
                ErrorLog.Instance.WriteErrorLog(e);
                throw e;
            }
        }
        public void OpenOfficerTaskReportDocument()
        {
            try
            {
                if (ibusOfficerTaskReportDocument != null && ibusOfficerTaskReportDocument.idoBase != null && ibusOfficerTaskReportDocument.idoBase.officer_task_report_document_id >0)
                {
                    Open();
                }
            }
            catch (Exception e)
            {
                ErrorLog.Instance.WriteErrorLog(e);
                throw e;
            }
        }
        #endregion

        #region Report For In Progress Application
        public List<busPermitApplication> GetInProgressPermitApplicationData()
        {
            List<busPermitApplication> ilstbusPermitApplication = new List<busPermitApplication>();

            DataSet ldataSet = dlBase.SelectSP(ApplicationConstants.PermitApplicationConstants.SP_Name.App_Sp_LoadInProgressPermitApplicationForReport,
                new string[] { }, new object[] { });

            if (ldataSet != null && ldataSet.Tables != null && ldataSet.Tables.Count > 0)
            {
                if (ldataSet.Tables[0] != null && ldataSet.Tables[0].Rows != null && ldataSet.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow row in ldataSet.Tables[0].Rows)
                    {
                        busPermitApplication lbusPermitApplication = new busPermitApplication();

                        if (row["PERMIT_APPLICATION_ID"] != DBNull.Value)
                        {
                            lbusPermitApplication.idoBase.permit_application_id = Convert.ToInt64(row["PERMIT_APPLICATION_ID"]);
                        }
                        if (row["permit_application_no"] != DBNull.Value)
                        {
                            lbusPermitApplication.idoBase.permit_application_no = Convert.ToString(row["permit_application_no"]);
                        }
                        if (row["application_type_description"] != DBNull.Value)
                        {
                            lbusPermitApplication.idoBase.application_type_description = Convert.ToString(row["application_type_description"]);
                        }
                        if (row["permit_type_description"] != DBNull.Value)
                        {
                            lbusPermitApplication.idoBase.permit_type_description = Convert.ToString(row["permit_type_description"]);
                        }
                        if (row["permit_category_description"] != DBNull.Value)
                        {
                            lbusPermitApplication.idoBase.permit_category_description = Convert.ToString(row["permit_category_description"]);
                        }
                        if (row["employer_name"] != DBNull.Value)
                        {
                            lbusPermitApplication.idoBase.employer_name = Convert.ToString(row["employer_name"]);
                        }
                        if (row["applicant_name"] != DBNull.Value)
                        {
                            lbusPermitApplication.idoBase.applicant_name = Convert.ToString(row["applicant_name"]);
                        }
                        if (row["WORKFLOW_INITIATED_DATE"] != DBNull.Value)
                        {
                            lbusPermitApplication.idoBase.applied_date = Convert.ToDateTime(row["WORKFLOW_INITIATED_DATE"]);
                        }
                        if (row["assigned_to"] != DBNull.Value)
                        {
                            lbusPermitApplication.idoBase.assigned_to = Convert.ToString(row["assigned_to"]);
                        }
                        if (row["assigned_to_full_name"] != DBNull.Value)
                        {
                            lbusPermitApplication.idoBase.assigned_to_full_name = Convert.ToString(row["assigned_to_full_name"]);
                        }
                        if (row["assigned_date"] != DBNull.Value)
                        {
                            lbusPermitApplication.idoBase.assigned_Date = Convert.ToDateTime(row["assigned_date"]);
                        }
                        if (row["no_of_days_from_applied_date"] != DBNull.Value)
                        {
                            lbusPermitApplication.idoBase.no_of_days_from_applied_date = Convert.ToInt32(row["no_of_days_from_applied_date"]);
                        }
                        if (row["no_of_days_from_assigned_date"] != DBNull.Value)
                        {
                            lbusPermitApplication.idoBase.no_of_days_from_assigned_date = Convert.ToInt32(row["no_of_days_from_assigned_date"]);
                        }
                        ilstbusPermitApplication.Add(lbusPermitApplication);
                    }
                }
            }

            return ilstbusPermitApplication;
        }

        public entByteData GenerateExcelForOfficerTaskReport(long officer_task_report_document_id)
        {
            entByteData lentByteData = new entByteData();
            try
            {
                if (officer_task_report_document_id > 0)
                {
                    ibusOfficerTaskReportDocument.idoBase.officer_task_report_document_id = officer_task_report_document_id;
                    OpenOfficerTaskReportDocument();

                    lentByteData.FileName = ibusOfficerTaskReportDocument.idoBase.file_name;
                    lentByteData.ContentType = FileWrapper.file_type_excel;
                    byte[] file_byte = FileWrapper.GetFileByRelativePath(ibusOfficerTaskReportDocument.idoBase.relative_path);
                    if (file_byte != null && file_byte.Count() > 0)
                    {
                        lentByteData.ByteData = ByteString.CopyFrom(file_byte);
                    }
                    return lentByteData;
                }
                else
                {
                    List<busPermitApplication> ilstbusPermitApplication = GetInProgressPermitApplicationData();
                    if (ilstbusPermitApplication != null && ilstbusPermitApplication.Count > 0)
                    {
                        SetTATDaysForInProgressApplication(ilstbusPermitApplication);
                        byte[] file = GenerateExcelFileForInProgressPermitApplication(ilstbusPermitApplication, out string file_name, out string filePath);

                        if (file != null && file.Count() > 0)
                        {
                            lentByteData.FileName = file_name;
                            lentByteData.ContentType = FileWrapper.file_type_excel;
                            lentByteData.ByteData = ByteString.CopyFrom(file);
                        }
                    }
                }
                
            }
            catch (Exception e)
            {
                throw e;
            }
            return lentByteData;
        }

        public byte[] GenerateExcelFileForInProgressPermitApplication(List<busPermitApplication> ilstbusPermitApplication, out string fileName, out string filePath)
        {
            filePath = string.Empty;
            fileName = string.Empty;
            byte[] file = null;

            if (ilstbusPermitApplication == null || ilstbusPermitApplication.Count <= 0)
                return file;
            try
            {
                List<string> lstColumnNames = ApplicationConstants.PermitApplicationConstants.ExcelConstants.APP_IN_PROGRESS_WEEKLY_REPORT_COLUMNS;

                filePath = FileWrapper.AppExcel.GenerateExcelFileForInProgressPermitApplication(
                    ApplicationConstants.PermitApplicationConstants.ExcelConstants.APP_IN_PROGRESS_WEEKLY_REPORT_NAME,
                    ApplicationConstants.PermitApplicationConstants.ExcelConstants.APP_IN_PROGRESS_WEEKLY_REPORT_PATH, lstColumnNames,
                    ilstbusPermitApplication, out fileName, out file);
            }
            catch (Exception e)
            {
                throw e;
            }
            return file;
        }

        public void SetTATDaysForInProgressApplication(List<busPermitApplication> ilstbusPermitApplication)
        {
            if (ilstbusPermitApplication == null || ilstbusPermitApplication.Count <= 0)
                return;

            foreach (var obj in ilstbusPermitApplication)
            {
                try
                {
                    if (obj != null && obj.idoBase.permit_application_id > 0)
                    {
                        int daysfromapplied = GetTotalCompletedDays(obj.idoBase.applied_date, DateTime.Now);

                        if (daysfromapplied > 0)
                        {
                            obj.idoBase.no_of_days_from_applied_date = daysfromapplied;
                        }

                       int daysfromassigend = GetTotalCompletedDays(obj.idoBase.assigned_Date, DateTime.Now);

                        if (daysfromassigend > 0)
                        {
                            obj.idoBase.no_of_days_from_assigned_date = daysfromassigend;
                        }
                    }
                }
                catch (Exception e)
                {
                    ErrorLog.Instance.WriteErrorLog(e);
                }
            }
        }

        private int GetTotalCompletedDays(DateTime? fromData, DateTime? toDate)
        {
            if (fromData == null)
                return 0;

            if (toDate == null)
            {
                toDate = DateTime.Now;
            }

            int days = 0, hours = 0, min = 0;

            try
            {
                double totalCompletedMin = new blWorkflowElementStep(new busWorkflowElementStep()).CalculateCompletedTAT(fromData, toDate);

                if (totalCompletedMin > 0)
                {
                    blWorkflow.ConvertMinutesToWorkingTime((int)totalCompletedMin, out days, out hours, out min);
                }
            }
            catch (Exception e)
            {
            }

            return days;
        }

        #endregion

    }
}
