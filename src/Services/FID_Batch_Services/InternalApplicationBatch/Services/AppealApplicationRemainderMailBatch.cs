using AdminUtility;
using ApplicationConstants;
using ApplicationObjects;
using ApplicationUtility;
using DocumentFormat.OpenXml.Spreadsheet;
using ExternalBusinessLogics;
using Galaxy.BaseModules;
using Galaxy.BaseObjectLogics;
using Galaxy.Common;
using Galaxy.DBUtility;
using ITGAdminServiceContract;
using ITGCommonServiceContract;
using UserInfo = Galaxy.Common.UserInfo;

namespace InternalApplicationBatch
{
    public class AppealApplicationRemainderMailBatch
    {
        private bool CheckIfBatchTriggerOrNot()
        {
            UpdateMetadataofInvestorBalanceRemainderMailBatch(true);
            InitializeDataForInvestorBalanceRemainderMailBatch();
            bool isBatchNeedstoRun = false;
            try
            {
                if (InterAppBatchConstants.AppealApplicationRemainderMailBatchConfiguration.BatchNeedsToRun == BatchConstants.Common.BatchNeedsToRun.yes_config_const)
                {
                    DateTime today = DateTime.Now;
                    if (today >= Convert.ToDateTime((InterAppBatchConstants.AppealApplicationRemainderMailBatchConfiguration.BatchRunningTime)))
                    {
                        isBatchNeedstoRun = true;
                        UpdateMetadataofInvestorBalanceRemainderMailBatch();
                    }
                }
            }
            catch (Exception e)
            {
                ErrorLog.Instance.WriteErrorLog(e);
                InterAppBatchUtility.LogException("Error at CheckIfBatchTriggerOrNot() : " + e, InterAppBatchConstants.Common.BatchName.InterAppealRemainderMail);
            }

            return isBatchNeedstoRun;
        }

        private void UpdateMetadataofInvestorBalanceRemainderMailBatch(bool is_before_condition = false)
        {
            try
            {
                BatchServiceLogic lBatchServiceLogic = new BatchServiceLogic(InterAppBatchConstants.Common.BatchUserName.AppealApplicationRemainderBatchName);
                entConfigMetaDataList lentConfigMetaDataList = lBatchServiceLogic.GetConfigMetaDataByConfigIdConfigValue(BatchConstants.Common.intenral_application_batch_config_id, BatchConstants.Common.appeal_remainder_batch_mail_batch_config_const);
                if (lentConfigMetaDataList != null && lentConfigMetaDataList.IlistentConfigMetaData != null && lentConfigMetaDataList.IlistentConfigMetaData.Count > 0)
                {
                    if (!is_before_condition)
                    {
                        entConfigMetaData lentlastrunningtimeConfigMetaData = lentConfigMetaDataList.IlistentConfigMetaData.Where(x => x.MetaDataName == BatchConstants.Common.MetadataNames.batch_last_running_datetime_metadata_name)?.FirstOrDefault();
                        if (lentlastrunningtimeConfigMetaData != null)
                        {
                            lentlastrunningtimeConfigMetaData.MetaDataValue = DateTime.Now.ToString();
                            lBatchServiceLogic.SaveConfigMetaData(lentlastrunningtimeConfigMetaData);
                        }
                        entConfigMetaData lentbatchtorunConfigMetaData = lentConfigMetaDataList.IlistentConfigMetaData.Where(x => x.MetaDataName == BatchConstants.Common.MetadataNames.batch_needs_to_run_metadata_name)?.FirstOrDefault();
                        if (lentbatchtorunConfigMetaData != null)
                        {
                            lentbatchtorunConfigMetaData.MetaDataValue = MasterConstants.NoConst;
                            lBatchServiceLogic.SaveConfigMetaData(lentbatchtorunConfigMetaData);
                        }
                    }
                    else
                    {
                        entConfigMetaData lentbatchtorunConfigMetaData = lentConfigMetaDataList.IlistentConfigMetaData.Where(x => x.MetaDataName == BatchConstants.Common.MetadataNames.batch_needs_to_run_metadata_name)?.FirstOrDefault();
                        if (lentbatchtorunConfigMetaData != null)
                        {
                            entConfigMetaData lentlastrunningtimeConfigMetaData = lentConfigMetaDataList.IlistentConfigMetaData.Where(x => x.MetaDataName == BatchConstants.Common.MetadataNames.batch_last_running_datetime_metadata_name)?.FirstOrDefault();
                            DateTime date = Convert.ToDateTime(lentlastrunningtimeConfigMetaData.MetaDataValue).Date.AddDays(1).AddMinutes(-1);
                            if (date <= Convert.ToDateTime(("00:00")))
                            {
                                lentbatchtorunConfigMetaData.MetaDataValue = MasterConstants.YesConst;
                                lBatchServiceLogic.SaveConfigMetaData(lentbatchtorunConfigMetaData);
                            }
                        }
                    }
                }
            }
            catch (Exception e)
            {
                ErrorLog.Instance.WriteErrorLog(e);
                InterAppBatchUtility.LogException("Error at CheckIfBatchTriggerOrNot() : " + e, InterAppBatchConstants.Common.BatchName.InterAppealRemainderMail);
            }
        }
        private void InitializeDataForInvestorBalanceRemainderMailBatch()
        {
            try
            {
                BatchServiceLogic lBatchServiceLogic = new BatchServiceLogic(InterAppBatchConstants.Common.BatchUserName.AppealApplicationRemainderBatchName);
                entConfigMetaDataList lentConfigMetaDataList = lBatchServiceLogic.GetConfigMetaDataByConfigIdConfigValue(BatchConstants.Common.intenral_application_batch_config_id, BatchConstants.Common.appeal_remainder_batch_mail_batch_config_const);
                SetValuesForInvestorBalanceRemainderMailBatch(lentConfigMetaDataList);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        private void SetValuesForInvestorBalanceRemainderMailBatch(entConfigMetaDataList lentConfigMetaDataList)
        {
            try
            {
                if (lentConfigMetaDataList != null && lentConfigMetaDataList.IlistentConfigMetaData != null && lentConfigMetaDataList.IlistentConfigMetaData.Count > 0)
                {
                    InterAppBatchConstants.AppealApplicationRemainderMailBatchConfiguration.BatchLastRunningDateTime = lentConfigMetaDataList.IlistentConfigMetaData.Where(x => x.MetaDataName == BatchConstants.Common.MetadataNames.batch_last_running_datetime_metadata_name)?.FirstOrDefault()?.MetaDataValue;
                    InterAppBatchConstants.AppealApplicationRemainderMailBatchConfiguration.BatchNeedsToRun = lentConfigMetaDataList.IlistentConfigMetaData.Where(x => x.MetaDataName == BatchConstants.Common.MetadataNames.batch_needs_to_run_metadata_name)?.FirstOrDefault()?.MetaDataValue;
                    InterAppBatchConstants.AppealApplicationRemainderMailBatchConfiguration.BatchRunningPeriod = lentConfigMetaDataList.IlistentConfigMetaData.Where(x => x.MetaDataName == BatchConstants.Common.MetadataNames.batch_running_period_metadata_name)?.FirstOrDefault()?.MetaDataValue;
                    InterAppBatchConstants.AppealApplicationRemainderMailBatchConfiguration.BatchRunningTime = lentConfigMetaDataList.IlistentConfigMetaData.Where(x => x.MetaDataName == BatchConstants.Common.MetadataNames.batch_running_time_metadata_name)?.FirstOrDefault()?.MetaDataValue;
                    InterAppBatchConstants.AppealApplicationRemainderMailBatchConfiguration.BatchRunningTimeInterval = lentConfigMetaDataList.IlistentConfigMetaData.Where(x => x.MetaDataName == BatchConstants.Common.MetadataNames.batch_running_time_interval_metadata_name)?.FirstOrDefault()?.MetaDataValue;
                    InterAppBatchConstants.AppealApplicationRemainderMailBatchConfiguration.BatchRunningTimeIntervalType = lentConfigMetaDataList.IlistentConfigMetaData.Where(x => x.MetaDataName == BatchConstants.Common.MetadataNames.batch_running_time_interval_type_metadata_name)?.FirstOrDefault()?.MetaDataValue;
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        internal void ExecuteAppealApplicationRemainderMailBatch()
        {
            try
            {
                bool triggerBatch = CheckIfBatchTriggerOrNot();
                if (triggerBatch)
                {
                    Console.WriteLine("Appeal Application Remainder Mail Batch execution started at " + DateTime.Now);
                    BatchUtility.InsertProcessLog(InterAppBatchConstants.Common.BatchName.InterAppealRemainderMail, BatchConstants.LogType.DETAIL_TYPE_CONST, "Appeal Application Remainder Mail Batch execution started at " + DateTime.Now);

                    // Update the query to include the reformatted IN clause condition.
                    List<busPermitApplication> lstbusPermitApplication = dlBase.Select<busPermitApplication>(
                        new string[] { "APPLICATION_CATEGORY_VALUE" },
                        new string[] { "=" },
                        new object[]
                        {
                    PermitApplicationConstants.PermitApplication.appeal_application_category
                        }).ToList();

                    lstbusPermitApplication = lstbusPermitApplication.Where(x => x.idoBase.status_value == PermitApplicationConstants.PermitApplication.pending_submission_status_value ||
                    x.idoBase.status_value == PermitApplicationConstants.PermitApplication.application_payment_progress_status_value).ToList();


                    if (lstbusPermitApplication != null && lstbusPermitApplication.Count > 0)
                    {
                        foreach (var lbusPermitApplication in lstbusPermitApplication)
                        {
                            SendMailToAppealApplicationRemainder(lbusPermitApplication);
                        }
                    }
                    BatchUtility.InsertProcessLog(InterAppBatchConstants.Common.BatchName.InterAppealRemainderMail, BatchConstants.LogType.DETAIL_TYPE_CONST, "Appeal Application Remainder Mail Batch execution ended at " + DateTime.Now);
                    Console.WriteLine("Appeal Application Remainder Mail Batch execution ended at " + DateTime.Now);

                }
            }
            catch (Exception e)
            {
                ErrorLog.Instance.WriteErrorLog(e);
                InterAppBatchUtility.LogException("Error at ExecuteInvestorBalanceRemainderMailBatch() : " + e, InterAppBatchConstants.Common.BatchName.InterAppealRemainderMail);
            }
        }

        private void SendMailToAppealApplicationRemainder(busPermitApplication lbusPermitApplication)
        {
            try
            {
                if (lbusPermitApplication != null && lbusPermitApplication.idoBase != null && lbusPermitApplication.idoBase.applied_by_source_id > 0)
                {
                    cdoCommunicationTracking lcdoCommunicationTracking = new cdoCommunicationTracking();
                    List<string> parameters = GetParametersForMailToIndividualUserToApplyForInvestorBalancePermit(lbusPermitApplication);
                    string to_mail_id = string.Empty;
                    string Contact_name = string.Empty;
                    string Remainderdays = string.Empty;

                    if (PermitApplicationConstants.PermitApplication.applied_by_individual_value == lbusPermitApplication.idoBase.applied_by_value)
                    {
                        busIndividualUser lbusIndividualUser = dlBase.Select<busIndividualUser>(new string[] { "INDIVIDUAL_USER_ID" }, new string[] { "=" }, new object[] { lbusPermitApplication.idoBase.applied_by_source_id }).FirstOrDefault();

                        if (lbusIndividualUser != null && lbusIndividualUser.idoBase != null)
                        {
                            to_mail_id = lbusIndividualUser.idoBase.verified_email_id;
                            Contact_name = (lbusIndividualUser.idoBase.first_name ?? string.Empty) + " " + (lbusIndividualUser.idoBase.last_name ?? string.Empty);
                        }
                    }
                    else if (PermitApplicationConstants.PermitApplication.applied_by_employer_value == lbusPermitApplication.idoBase.applied_by_value)
                    {
                        busEmployerContacts lbusEmployerContacts = dlBase.Select<busEmployerContacts>(new string[] { "EMPLOYER_CONTACT_ID" }, new string[] { "=" }, new object[] { lbusPermitApplication.idoBase.applied_by_source_id }).FirstOrDefault();
                        if (lbusEmployerContacts != null && lbusEmployerContacts.idoBase != null)
                        {
                            to_mail_id = lbusEmployerContacts.idoBase.contact_mail_id;
                            Contact_name = (lbusEmployerContacts.idoBase.contact_first_name ?? string.Empty) + " " + (lbusEmployerContacts.idoBase.contact_sur_name ?? string.Empty);
                        }
                    }
                    else if (PermitApplicationConstants.PermitApplication.applied_by_agent_value == lbusPermitApplication.idoBase.applied_by_value)
                    {
                        busAgentContact lbusAgentContact = dlBase.Select<busAgentContact>(new string[] { "AGENT_CONTACT_ID" }, new string[] { "=" }, new object[] { lbusPermitApplication.idoBase.applied_by_source_id }).FirstOrDefault();
                        if (lbusAgentContact != null && lbusAgentContact.idoBase != null)
                        {
                            to_mail_id = lbusAgentContact.idoBase.verified_email_id;
                            Contact_name = (lbusAgentContact.idoBase.contact_first_name ?? string.Empty) + " " + (lbusAgentContact.idoBase.contact_sur_name ?? string.Empty);
                        }
                    }
                    parameters.Add(Contact_name ?? string.Empty);//2
                    UserInfo iUserInfo = BatchUtility.GetStaticUserInfo("AppealApplicationRemainderMailBatchUser");


                    // Example: Application date
                    DateTime applicationDate = Convert.ToDateTime(lbusPermitApplication.idoBase.applied_date); // Change this as needed

                    entStringData TotaldayMetadataname = new srvAdminServiceUtility().GetMetadataValueBasedOnMetadataName(InterAppBatchConstants.AppealApplicationRemainderMailBatchConfiguration.Appeal_Batch_Id,InterAppBatchConstants.AppealApplicationRemainderMailBatchConfiguration.Appeal_Batch_Constant,InterAppBatchConstants.AppealApplicationRemainderMailBatchConfiguration.Total_Day_Meta_Data_Name);
                    int totalDays =Convert.ToInt32(TotaldayMetadataname.Data);// Total days allowed for the application process
                   
                 

                    // Calculate reminder dates
                    entStringData Remainder1 = new srvAdminServiceUtility().GetMetadataValueBasedOnMetadataName(InterAppBatchConstants.AppealApplicationRemainderMailBatchConfiguration.Appeal_Batch_Id, InterAppBatchConstants.AppealApplicationRemainderMailBatchConfiguration.Appeal_Batch_Constant, InterAppBatchConstants.AppealApplicationRemainderMailBatchConfiguration.Remainder1_Meta_Data_Name);                 
                   DateTime reminder1Date = applicationDate.AddDays(totalDays -Convert.ToInt32(Remainder1.Data));                   
                    entStringData BalanceDaysToMinus = new srvAdminServiceUtility().GetMetadataValueBasedOnMetadataName(InterAppBatchConstants.AppealApplicationRemainderMailBatchConfiguration.Appeal_Batch_Id, InterAppBatchConstants.AppealApplicationRemainderMailBatchConfiguration.Appeal_Batch_Constant, InterAppBatchConstants.AppealApplicationRemainderMailBatchConfiguration.BalanceDays1_Meta_Data_Name);
                    int? BalanceDaysToCompleteAppeal1 = totalDays - Convert.ToInt32(BalanceDaysToMinus.Data);// Reminder at 10 days

                    entStringData Remainder2 = new srvAdminServiceUtility().GetMetadataValueBasedOnMetadataName(InterAppBatchConstants.AppealApplicationRemainderMailBatchConfiguration.Appeal_Batch_Id, InterAppBatchConstants.AppealApplicationRemainderMailBatchConfiguration.Appeal_Batch_Constant, InterAppBatchConstants.AppealApplicationRemainderMailBatchConfiguration.Remainder2_Meta_Data_Name);
                    entStringData BalanceDaysToMinus2 = new srvAdminServiceUtility().GetMetadataValueBasedOnMetadataName(InterAppBatchConstants.AppealApplicationRemainderMailBatchConfiguration.Appeal_Batch_Id, InterAppBatchConstants.AppealApplicationRemainderMailBatchConfiguration.Appeal_Batch_Constant, InterAppBatchConstants.AppealApplicationRemainderMailBatchConfiguration.BalanceDays2_Meta_Data_Name);
                    // Reminder at 15 days
                   DateTime reminder2Date = applicationDate.AddDays(21 - Convert.ToInt32(BalanceDaysToMinus2.Data)); // Reminder at 15 days                  
                    int? BalanceDaysToCompleteAppeal2 = totalDays - Convert.ToInt32(Remainder2.Data);


                    entStringData Remainder3 = new srvAdminServiceUtility().GetMetadataValueBasedOnMetadataName(InterAppBatchConstants.AppealApplicationRemainderMailBatchConfiguration.Appeal_Batch_Id, InterAppBatchConstants.AppealApplicationRemainderMailBatchConfiguration.Appeal_Batch_Constant, InterAppBatchConstants.AppealApplicationRemainderMailBatchConfiguration.Remainder3_Meta_Data_Name);
                     // Reminder at 18 days
                    entStringData BalanceDaysToMinus3 = new srvAdminServiceUtility().GetMetadataValueBasedOnMetadataName(InterAppBatchConstants.AppealApplicationRemainderMailBatchConfiguration.Appeal_Batch_Id, InterAppBatchConstants.AppealApplicationRemainderMailBatchConfiguration.Appeal_Batch_Constant, InterAppBatchConstants.AppealApplicationRemainderMailBatchConfiguration.BalanceDays3_Meta_Data_Name);
                    DateTime reminder3Date = applicationDate.AddDays(21 - Convert.ToInt32(BalanceDaysToMinus3.Data)); // Reminder at 18 days                  
                    int? BalanceDaysToCompleteAppeal3 = totalDays - Convert.ToInt32(Remainder3.Data);


                    // Current date for testing
                    DateTime currentDate = DateTime.Now;

                    // Check if it's time to send reminders
                    if (currentDate.Date == reminder1Date.Date)
                    {
                        //SendEmail("Reminder: 15 days left to complete your application.", "Please complete your application soon.");
                        parameters.Add((BalanceDaysToCompleteAppeal1?.ToString()) ?? string.Empty);//3
                        lcdoCommunicationTracking = EmailWrapper.SendEmail(to_mail_id, parameters, EmailTemplatesConstants.AppealApplicationRemainderMail, iUserInfo);
                    }
                    else if (currentDate.Date == reminder2Date.Date)
                    {
                        //SendEmail("Reminder: 18 days left to complete your application.", "Please complete your application soon.");
                        parameters.Add((BalanceDaysToCompleteAppeal2?.ToString()) ?? string.Empty);//3
                        lcdoCommunicationTracking = EmailWrapper.SendEmail(to_mail_id, parameters, EmailTemplatesConstants.AppealApplicationRemainderMail, iUserInfo);
                    }
                    else if (currentDate.Date == reminder3Date.Date)
                    {
                        parameters.Add((BalanceDaysToCompleteAppeal3?.ToString()) ?? string.Empty);//3
                        lcdoCommunicationTracking = EmailWrapper.SendEmail(to_mail_id, parameters, EmailTemplatesConstants.AppealApplicationRemainderMail, iUserInfo);
                    }
                    else
                    {
                        Console.WriteLine("No reminder to send today.");
                    }

                    if (lcdoCommunicationTracking == null)
                    {
                        string error = "Error Occured When sending mail to Application No - " + lbusPermitApplication.idoBase.permit_application_no;
                        ErrorLog.Instance.WriteErrorLog(error);
                        InterAppBatchUtility.LogException("Error at SendMailToAppealApplicationRemainder() : " + error, InterAppBatchConstants.Common.BatchName.InterAppealRemainderMail);
                    }
                }
            }
            catch (Exception e)
            {
                ErrorLog.Instance.WriteErrorLog(e);
                InterAppBatchUtility.LogException("Error at ExecuteInvestorBalanceRemainderMailBatch() : " + e, InterAppBatchConstants.Common.BatchName.InterAppealRemainderMail);
            }
        }

        private List<string> GetParametersForMailToIndividualUserToApplyForInvestorBalancePermit(busPermitApplication abusPermitApplication)
        {
            List<string> parameters = new List<string>();
            try
            {
                parameters.Add(abusPermitApplication.idoBase.permit_category_description);//0
                parameters.Add(abusPermitApplication.idoBase.permit_application_no);//1               
            }
            catch (Exception e)
            {
                ErrorLog.Instance.WriteErrorLog(e);
                InterAppBatchUtility.LogException("Error at ExecuteInvestorBalanceRemainderMailBatch() : " + e, InterAppBatchConstants.Common.BatchName.InterAppealRemainderMail);
            }
            return parameters;
        }
    }
}
