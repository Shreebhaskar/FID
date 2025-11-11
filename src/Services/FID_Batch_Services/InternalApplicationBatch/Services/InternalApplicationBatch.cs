
using ApplicationObjects;
using ApplicationUtility;
using Galaxy.BaseModules;
using Galaxy.BaseObjectLogics;
using Galaxy.Common;
using Galaxy.DBUtility;
using InternalBusinessLogics;
using UserInfo = Galaxy.Common.UserInfo;

namespace InternalApplicationBatch
{
    public class InternalApplicationBatch
    {
        private bool CheckOfficerTaskReportDocumentExistsForToday()
        {
            if (InterAppBatchConstants.Configuration.Weekly.Is_Monday)
            {
                string todayDate = DateTime.Now.Date.ToString(InterAppBatchUtility.GetAppsettingVauleByKey("ClientDateFormat"));

                cdoOfficerTaskReportDocument lcdoOfficerTaskReportDocument = dlBase.Select<cdoOfficerTaskReportDocument>(InterAppBatchConstantQuery.get_officer_task_report_document_for_today,
                    new string[] { "@REPORT_DATE" }, new object[] { todayDate }).FirstOrDefault();

                if (lcdoOfficerTaskReportDocument != null && lcdoOfficerTaskReportDocument.officer_task_report_document_id > 0)
                    return true;
            }

            return false;
        }
        private void SetMondayFlag()
        {
            if (DateTime.Today.DayOfWeek != DayOfWeek.Monday)
            {
                InterAppBatchConstants.Configuration.Weekly.Is_Monday = false;
                InterAppBatchConstants.Configuration.Weekly.Is_Monday_Executed = false;
            }
            else
            {
                InterAppBatchConstants.Configuration.Weekly.Is_Monday = true;
            }
        }

        private bool CheckIfBatchTriggerOrNot()
        {
            try
            {
                SetMondayFlag();

                if (InterAppBatchConstants.Configuration.Weekly.Is_Monday && !InterAppBatchConstants.Configuration.Weekly.Is_Monday_Executed)
                {
                    if (CheckOfficerTaskReportDocumentExistsForToday())
                    {
                        InterAppBatchConstants.Configuration.Weekly.Is_Monday_Executed = true;
                        return false;
                    }
                    

                    string isIBMSPermitBatchNeedToRun = InterAppBatchUtility.GetMetadataValueBasedOnMetadataNameAndConfigIdAndConstant
                    (InterAppBatchConstants.InterAppBatchConfig.INTER_APP_BATCH_CONFIG_ID, InterAppBatchConstants.InterAppBatchConfig.INTER_APP_BATCH_CONST,
                    InterAppBatchConstants.InterAppBatchConfig.IS_INTER_APP_BATCH_RUN_META);

                    // SetCountValueOneIfDayIsWeekOfFirstDay();

                    if (isIBMSPermitBatchNeedToRun == InterAppBatchConstants.Common.Y)
                    {
                        return true;
                    }
                }
            }
            catch (Exception e)
            {
                InterAppBatchUtility.LogException("Error at CheckIfBatchTriggerOrNot() : " + e, InterAppBatchConstants.Common.BatchName.InterPermitAppBatchName);
            }
            return false;
        }

        //private void SetCountValueOneIfDayIsWeekOfFirstDay()
        //{
        //    if (DateTime.Today.DayOfWeek == DayOfWeek.Monday && !InterAppBatchConstants.Configuration.Weekly.Is_Monday)
        //    {
        //        InterAppBatchConstants.Configuration.Weekly.Is_Monday = true;
        //        InterAppBatchConstants.Configuration.Weekly.Count = 1;
        //    }
        //}
        //private void SetExecutionFlagAsFalse()
        //{
        //    InterAppBatchConstants.Configuration.Weekly.Is_Monday_Executed = false;
        //}

        internal void ExecuteInternalAppBatch()
        {
            try
            {
                bool triggerBatch = CheckIfBatchTriggerOrNot();
                if (triggerBatch)
                {
                    InternalBusinessLogics.blOfficerTaskReportDocument lblOfficerTaskReportDocument =
                        new InternalBusinessLogics.blOfficerTaskReportDocument(new busOfficerTaskReportDocument());
                    List<busPermitApplication> ilstbusPermitApplication = lblOfficerTaskReportDocument.GetInProgressPermitApplicationData();
                    if (ilstbusPermitApplication != null && ilstbusPermitApplication.Count > 0)
                    {
                        lblOfficerTaskReportDocument.SetTATDaysForInProgressApplication(ilstbusPermitApplication);
                        lblOfficerTaskReportDocument.GenerateExcelFileForInProgressPermitApplication(ilstbusPermitApplication, out string file_name, out string filePath);

                        InsertIntoOfficerTaskReportDocument(file_name);

                        string toEmailIds = GetUserEmailIds(ApplicationConstants.ReportConstant.OfficerTaskReport.OFFICER_TASK_REPORT_TOLIST_META);
                        string ccEmailIds = GetUserEmailIds(ApplicationConstants.ReportConstant.OfficerTaskReport.OFFICER_TASK_REPORT_CCLIST_META);

                        SendOfficerTaskReport(toEmailIds, ccEmailIds, filePath);
                    }
                }
            }
            catch (Exception e)
            {
                InterAppBatchUtility.LogException("Error at ExecuteInternalAppBatch() : " + e, InterAppBatchConstants.Common.BatchName.InterPermitAppBatchName);
            }
        }

        private void InsertIntoOfficerTaskReportDocument(string file_name)
        {
            if (string.IsNullOrWhiteSpace(file_name))
                return;

            try
            {
                InterAppBatchUtility.SetStaticUserInfo();
                busOfficerTaskReportDocument lbusOfficerTaskReportDocument = new busOfficerTaskReportDocument();
                lbusOfficerTaskReportDocument.userInfo = DBInfo.iDBInfo.iUserInfo;
                lbusOfficerTaskReportDocument.idoBase.report_date = DateTime.Now;
                lbusOfficerTaskReportDocument.idoBase.file_name = file_name;
                lbusOfficerTaskReportDocument.idoBase.relative_path = Path.Combine(ApplicationConstants.PermitApplicationConstants.ExcelConstants.APP_IN_PROGRESS_WEEKLY_REPORT_PATH, file_name);

                blOfficerTaskReportDocument lblOfficerTaskReportDocument = new blOfficerTaskReportDocument(lbusOfficerTaskReportDocument);
                lblOfficerTaskReportDocument.SaveOfficerTaskReportDocument();

            }
            catch (Exception e)
            {
                ErrorLog.Instance.WriteErrorLog(e);
            }
        }

        private void SendOfficerTaskReport(string toEmailId, string ccEmailId, string attachmentPath)
        {
            if (string.IsNullOrWhiteSpace(toEmailId))
                return;

            try
            {
                UserInfo userInfo = InterAppBatchUtility.GetStaticUserInfo();
                List<string> parameters = GetOfficerTaskReportParameters();
                List<string> attachments = GetOfficerTaskReportAttachments(attachmentPath);

                EmailWrapper.SendEmail(toEmailId, parameters, ApplicationConstants.EmailTemplatesConstants.OFFICER_TASK_REPORT,
                userInfo, attachments, ccEmailId);
            }
            catch (Exception e)
            {
                ErrorLog.Instance.WriteErrorLog(e);
            }
        }
        private List<string> GetOfficerTaskReportParameters()
        {
            List<string> lstParameter = new List<string>();
            lstParameter.Add(DateTime.Now.ToString(InterAppBatchUtility.GetAppsettingVauleByKey("ExcelDateFormat")));
            return lstParameter;
        }
        private List<string> GetOfficerTaskReportAttachments(params string[] param)
        {
            List<string> lstAttachment = new List<string>();
            lstAttachment.AddRange(param);
            return lstAttachment;
        }
        private string GetUserEmailIds(string metaName)
        {
            if (metaName == null)
                return string.Empty;

            string groupName = InterAppBatchUtility.GetMetadataValueBasedOnMetadataNameAndConfigIdAndConstant
                    (InterAppBatchConstants.InterAppBatchConfig.INTER_APP_BATCH_CONFIG_ID,
                    ApplicationConstants.ReportConstant.OfficerTaskReport.OFFICER_TASK_REPORT_CONST, metaName);

            if (!string.IsNullOrWhiteSpace(groupName))
            {
                List<cdoUser> lstcdoUser = InterAppBatchUtility.GetListOfUserQueryByGroup(groupName);
                if (lstcdoUser != null && lstcdoUser.Count > 0)
                {
                    return GetUserEmailIds(lstcdoUser);
                }
            }

            return string.Empty;
        }
        private string GetUserEmailIds(List<cdoUser> alstcdoUser)
        {
            if (alstcdoUser == null || alstcdoUser.Count <= 0)
                return string.Empty;

            string emailIds = string.Empty;

            foreach (var user in alstcdoUser)
            {
                if (string.IsNullOrWhiteSpace(emailIds))
                    emailIds = user.email_id;
                else
                    emailIds = emailIds + "," + user.email_id;
            }

            return emailIds;
        }
    }
}
