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
using UserInfo = Galaxy.Common.UserInfo;

namespace InternalApplicationBatch
{
    public class InvestorBalanceRemainderMailBatch
    {
        private bool CheckIfBatchTriggerOrNot()
        {
            UpdateMetadataofInvestorBalanceRemainderMailBatch(true);
            InitializeDataForInvestorBalanceRemainderMailBatch();
            bool isBatchNeedstoRun = false;
            try
            {
                if (InterAppBatchConstants.InvestorBalanceRemainderMailBatchConfiguration.BatchNeedsToRun == BatchConstants.Common.BatchNeedsToRun.yes_config_const)
                {
                    DateTime today = DateTime.Now;
                    if (today >= Convert.ToDateTime((InterAppBatchConstants.InvestorBalanceRemainderMailBatchConfiguration.BatchRunningTime)))
                    {
                        isBatchNeedstoRun = true;
                        UpdateMetadataofInvestorBalanceRemainderMailBatch();
                    }
                }
            }
            catch (Exception e)
            {
                ErrorLog.Instance.WriteErrorLog(e);
                InterAppBatchUtility.LogException("Error at CheckIfBatchTriggerOrNot() : " + e, InterAppBatchConstants.Common.BatchName.InvestorBalanceRemainderMailBatchName);
            }

            return isBatchNeedstoRun;
        }

        private void UpdateMetadataofInvestorBalanceRemainderMailBatch(bool is_before_condition = false)
        {
            try
            {
                BatchServiceLogic lBatchServiceLogic = new BatchServiceLogic(InterAppBatchConstants.Common.BatchUserName.InvestorBalanceRemainderMailBatchName);
                entConfigMetaDataList lentConfigMetaDataList = lBatchServiceLogic.GetConfigMetaDataByConfigIdConfigValue(BatchConstants.Common.intenral_application_batch_config_id, BatchConstants.Common.investor_balance_remainder_mail_batch_config_const);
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
                InterAppBatchUtility.LogException("Error at CheckIfBatchTriggerOrNot() : " + e, InterAppBatchConstants.Common.BatchName.InvestorBalanceRemainderMailBatchName);
            }
        }
        private void InitializeDataForInvestorBalanceRemainderMailBatch()
        {
            try
            {
                BatchServiceLogic lBatchServiceLogic = new BatchServiceLogic(InterAppBatchConstants.Common.BatchUserName.InvestorBalanceRemainderMailBatchName);
                entConfigMetaDataList lentConfigMetaDataList = lBatchServiceLogic.GetConfigMetaDataByConfigIdConfigValue(BatchConstants.Common.intenral_application_batch_config_id, BatchConstants.Common.investor_balance_remainder_mail_batch_config_const);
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
                    InterAppBatchConstants.InvestorBalanceRemainderMailBatchConfiguration.BatchLastRunningDateTime = lentConfigMetaDataList.IlistentConfigMetaData.Where(x => x.MetaDataName == BatchConstants.Common.MetadataNames.batch_last_running_datetime_metadata_name)?.FirstOrDefault()?.MetaDataValue;
                    InterAppBatchConstants.InvestorBalanceRemainderMailBatchConfiguration.BatchNeedsToRun = lentConfigMetaDataList.IlistentConfigMetaData.Where(x => x.MetaDataName == BatchConstants.Common.MetadataNames.batch_needs_to_run_metadata_name)?.FirstOrDefault()?.MetaDataValue;
                    InterAppBatchConstants.InvestorBalanceRemainderMailBatchConfiguration.BatchRunningPeriod = lentConfigMetaDataList.IlistentConfigMetaData.Where(x => x.MetaDataName == BatchConstants.Common.MetadataNames.batch_running_period_metadata_name)?.FirstOrDefault()?.MetaDataValue;
                    InterAppBatchConstants.InvestorBalanceRemainderMailBatchConfiguration.BatchRunningTime = lentConfigMetaDataList.IlistentConfigMetaData.Where(x => x.MetaDataName == BatchConstants.Common.MetadataNames.batch_running_time_metadata_name)?.FirstOrDefault()?.MetaDataValue;
                    InterAppBatchConstants.InvestorBalanceRemainderMailBatchConfiguration.BatchRunningTimeInterval = lentConfigMetaDataList.IlistentConfigMetaData.Where(x => x.MetaDataName == BatchConstants.Common.MetadataNames.batch_running_time_interval_metadata_name)?.FirstOrDefault()?.MetaDataValue;
                    InterAppBatchConstants.InvestorBalanceRemainderMailBatchConfiguration.BatchRunningTimeIntervalType = lentConfigMetaDataList.IlistentConfigMetaData.Where(x => x.MetaDataName == BatchConstants.Common.MetadataNames.batch_running_time_interval_type_metadata_name)?.FirstOrDefault()?.MetaDataValue;
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        internal void ExecuteInvestorBalanceRemainderMailBatch()
        {
            try
            {
                bool triggerBatch = CheckIfBatchTriggerOrNot();
                if (triggerBatch)
                {
                    Console.WriteLine("Investor Balance Remainder Mail Batch execution started at " + DateTime.Now);
                    BatchUtility.InsertProcessLog(InterAppBatchConstants.Common.BatchName.InvestorBalanceRemainderMailBatchName, BatchConstants.LogType.DETAIL_TYPE_CONST, "Investor Balance Remainder Mail Batch execution started at " + DateTime.Now);
                    DateTime? two_month_after_date = DateTime.Today.AddMonths(2);
                    List<busPermitApplication> lstbusPermitApplication = dlBase.Select<busPermitApplication>(new string[] { "PERMIT_CATEGORY_VALUE", "APPLICATION_TYPE_VALUE", "STATUS_VALUE" }, new string[] { "=", "=", "=" }, new object[] { PermitApplicationConstants.PermitApplication.Investor_permit_category, PermitApplicationConstants.PermitApplication.Application_New, PermitApplicationConstants.PermitApplication.approved_status_value }).ToList();
                    if (lstbusPermitApplication != null && lstbusPermitApplication.Count > 0)
                    {
                        foreach (var lbusPermitApplication in lstbusPermitApplication)
                        {
                            if (lbusPermitApplication != null && lbusPermitApplication.idoBase != null && lbusPermitApplication.idoBase.end_date != null && lbusPermitApplication.idoBase.end_date != DateTime.MinValue && lbusPermitApplication.idoBase.end_date.Value.Date == two_month_after_date)
                            {
                                SendMailToIndividualUserToApplyForInvestorBalancePermit(lbusPermitApplication);
                            }
                        }
                    }
                    BatchUtility.InsertProcessLog(InterAppBatchConstants.Common.BatchName.InvestorBalanceRemainderMailBatchName, BatchConstants.LogType.DETAIL_TYPE_CONST, "Investor Balance Remainder Mail Batch execution ended at " + DateTime.Now);
                    Console.WriteLine("Investor Balance Remainder Mail Batch execution ended at " + DateTime.Now);

                }
            }
            catch (Exception e)
            {
                ErrorLog.Instance.WriteErrorLog(e);
                InterAppBatchUtility.LogException("Error at ExecuteInvestorBalanceRemainderMailBatch() : " + e, InterAppBatchConstants.Common.BatchName.InvestorBalanceRemainderMailBatchName);
            }
        }

        private void SendMailToIndividualUserToApplyForInvestorBalancePermit(busPermitApplication lbusPermitApplication)
        {
            try
            {
                if (lbusPermitApplication != null && lbusPermitApplication.idoBase != null && lbusPermitApplication.idoBase.applied_by_value == PermitApplicationConstants.PermitApplication.applied_by_individual_value && lbusPermitApplication.idoBase.applied_by_source_id > 0)
                {
                    List<string> parameters = GetParametersForMailToIndividualUserToApplyForInvestorBalancePermit(lbusPermitApplication);
                    busIndividualUser lbusIndividualUser = dlBase.Select<busIndividualUser>(new string[] { "INDIVIDUAL_USER_ID" }, new string[] { "=" }, new object[] { lbusPermitApplication.idoBase.applied_by_source_id }).FirstOrDefault();
                    string to_mail_id = string.Empty;
                    string individual_user_name = string.Empty;
                    if (lbusIndividualUser != null && lbusIndividualUser.idoBase != null)
                    {
                        to_mail_id = lbusIndividualUser.idoBase.verified_email_id;
                        individual_user_name = (lbusIndividualUser.idoBase.first_name ?? string.Empty) + " " + (lbusIndividualUser.idoBase.last_name ?? string.Empty);
                    }
                    parameters.Add(individual_user_name ??  string.Empty);//6
                    UserInfo iUserInfo = BatchUtility.GetStaticUserInfo("InvestorBalanceRemainderMailBatchUser");
                    cdoCommunicationTracking lcdoCommunicationTracking = EmailWrapper.SendEmail(to_mail_id, parameters, EmailTemplatesConstants.InvestorBalanceRemainderMail, iUserInfo);
                    if (lcdoCommunicationTracking == null)
                    {
                        string error = "Error Occured When sending mail to Application No - " + lbusPermitApplication.idoBase.permit_application_no;
                        ErrorLog.Instance.WriteErrorLog(error);
                        InterAppBatchUtility.LogException("Error at SendMailToIndividualUserToApplyForInvestorBalancePermit() : " + error, InterAppBatchConstants.Common.BatchName.InvestorBalanceRemainderMailBatchName);
                    }
                }
            }
            catch (Exception e)
            {
                ErrorLog.Instance.WriteErrorLog(e);
                InterAppBatchUtility.LogException("Error at ExecuteInvestorBalanceRemainderMailBatch() : " + e, InterAppBatchConstants.Common.BatchName.InvestorBalanceRemainderMailBatchName);
            }
        }

        private List<string> GetParametersForMailToIndividualUserToApplyForInvestorBalancePermit(busPermitApplication abusPermitApplication)
        {
            List<string> parameters = new List<string>();
            try
            {
                parameters.Add(abusPermitApplication.idoBase.permit_type_description);//0
                parameters.Add(abusPermitApplication.idoBase.application_type_description);//1
                parameters.Add(abusPermitApplication.idoBase.permit_number);//2
                parameters.Add(abusPermitApplication.idoBase.end_date.Value.ToString("dd/MMM/yyyy"));//3
                string ibms_permit_no = string.Empty;
                string applicant_name = string.Empty;
                if (abusPermitApplication.idoBase.permit_application_id > 0)
                {
                    cdoPermit lcdoPermit = dlBase.Select<cdoPermit>(new string[] { "PERMIT_APPLICATION_ID", "APPLICANT_TYPE_VALUE" }, new string[] { "=", "=" }, new object[] { abusPermitApplication.idoBase.permit_application_id, PermitApplicationConstants.PermitApplication.document_for_primary_applicant_value }).FirstOrDefault();
                    if (lcdoPermit != null)
                    {
                        ibms_permit_no = lcdoPermit.ibms_permit_ref_no ?? string.Empty;
                        applicant_name = (lcdoPermit.first_name ?? string.Empty) + " " + (lcdoPermit.last_name ?? string.Empty);
                    }

                }
                parameters.Add(ibms_permit_no ?? string.Empty);//4
                parameters.Add(applicant_name ?? string.Empty);//5
            }
            catch (Exception e)
            {
                ErrorLog.Instance.WriteErrorLog(e);
                InterAppBatchUtility.LogException("Error at ExecuteInvestorBalanceRemainderMailBatch() : " + e, InterAppBatchConstants.Common.BatchName.InvestorBalanceRemainderMailBatchName);
            }
            return parameters;
        }

        public void ConfigurePIUpliftRejectionRemainderForComplianceOfficer()
        {
            try
            {
                bool triggerBatch = CheckIfBatchTriggerOrNot();
                if (triggerBatch)
                {
                    Console.WriteLine("PIUplift Rejection Remainder For ComplianceOfficer Batch execution started at" + DateTime.Now);
                    BatchUtility.InsertProcessLog(InterAppBatchConstants.Common.BatchName.PIUpliftRejectionRemainderForComplianceOfficer, BatchConstants.LogType.DETAIL_TYPE_CONST, "PIUplift Rejection Remainder For ComplianceOfficer Batch execution started at" + DateTime.Now);

                    string query = "SELECT  APA.* FROM APP_PERMIT_APPLICATION APA WITH (NOLOCK)\r\nLEFT JOIN APP_PI_UPLIFT_APPLICATION PIU WITH (NOLOCK)ON PIU.PERMIT_APPLICATION_ID = APA.PERMIT_APPLICATION_ID\r\nWHERE APA.PERMIT_CATEGORY_VALUE = 'PIUPL' AND APA.STATUS_VALUE = 'REJEC' AND PIU.BREACHED_PERMIT_VALUE = 'STUPR' and PIU.CURRENT_LOCATION_VALUE ='WTINF'";

                    List<busPermitApplication> lstbusPermitApplication = dlBase.Select<busPermitApplication>(query, new string[] { " " }, new object[] { "" }).ToList();

                    if (lstbusPermitApplication != null && lstbusPermitApplication.Count > 0)
                    {
                        foreach (var lbusPermitApplication in lstbusPermitApplication)
                        {
                            if (lbusPermitApplication != null && lbusPermitApplication.idoBase != null)
                            {
                                var srvAdminUtility = new srvAdminServiceUtility();
                                var lentStringData = srvAdminUtility.GetMetadataValueBasedOnMetadataName(
                                    PermitApplicationConstants.PermitApplication.PI_Uplift.ComplianceteamConfigurationId,
                                    PermitApplicationConstants.PermitApplication.PI_Uplift.ComplianceteamConfigurationValue,
                                   PermitApplicationConstants.PermitApplication.PI_Uplift.NoOfDayAterRejectedtobeNotify);
                                if (int.TryParse(lentStringData.Data, out int allowedDays))
                                {
                                    int appealDateDifference = (DateTime.Now - lbusPermitApplication.idoBase.modified_date).Days;

                                    if (appealDateDifference == allowedDays)
                                    {
                                        SendMailToPIUpliftRejectionRemainderForComplianceOfficer(lbusPermitApplication);
                                    }
                                }
                            }
                        }
                    }
                    BatchUtility.InsertProcessLog(InterAppBatchConstants.Common.BatchName.InvestorBalanceRemainderMailBatchName, BatchConstants.LogType.DETAIL_TYPE_CONST, "Investor Balance Remainder Mail Batch execution ended at " + DateTime.Now);
                    Console.WriteLine("Investor Balance Remainder Mail Batch execution ended at " + DateTime.Now);

                }
            }
            catch (Exception e)
            {
                ErrorLog.Instance.WriteErrorLog(e);
                InterAppBatchUtility.LogException("Error at ExecuteInvestorBalanceRemainderMailBatch() : " + e, InterAppBatchConstants.Common.BatchName.InvestorBalanceRemainderMailBatchName);
            }
        }

        private void SendMailToPIUpliftRejectionRemainderForComplianceOfficer(busPermitApplication lbusPermitApplication)
        {
            try
            {
                if (lbusPermitApplication != null && lbusPermitApplication.idoBase != null && lbusPermitApplication.idoBase.applied_by_source_id > 0)
                {
                    List<string> parameters = GetParametersForPIUpliftRejectionRemainderForComplianceOfficer(lbusPermitApplication);

                    busIndividualUser lbusIndividualUser = dlBase.Select<busIndividualUser>(new string[] { "INDIVIDUAL_USER_ID" }, new string[] { "=" }, new object[] { lbusPermitApplication.idoBase.applied_by_source_id }).FirstOrDefault();
                    string to_mail_id = string.Empty;
                    string individual_user_name = string.Empty;

                    to_mail_id = AdminWrapper.GetMetadataValueUsingConfigIdAndConfigConstandMetaDataName(PermitApplicationConstants.PermitApplication.PI_Uplift.ComplianceteamConfigurationId, PermitApplicationConstants.PermitApplication.PI_Uplift.ComplianceteamConfigurationValue, PermitApplicationConstants.PermitApplication.PI_Uplift.ComplianceTeamEmailID);


                    if (lbusIndividualUser != null && lbusIndividualUser.idoBase != null)
                    {
                        to_mail_id = lbusIndividualUser.idoBase.verified_email_id;
                        individual_user_name = (lbusIndividualUser.idoBase.first_name ?? string.Empty) + " " + (lbusIndividualUser.idoBase.last_name ?? string.Empty);
                    }
                    parameters.Add(individual_user_name ?? string.Empty);//6


                    UserInfo iUserInfo = BatchUtility.GetStaticUserInfo("PIUpliftRejectionRemainderForComplianceOfficerBatchUser");
                    cdoCommunicationTracking lcdoCommunicationTracking = EmailWrapper.SendEmail(to_mail_id, parameters, EmailTemplatesConstants.MailForPIUpliftRejectionRemainderForComplianceOfficer, iUserInfo);
                    if (lcdoCommunicationTracking == null)
                    {
                        string error = "Error Occured When sending mail to Application No - " + lbusPermitApplication.idoBase.permit_application_no;
                        ErrorLog.Instance.WriteErrorLog(error);
                        InterAppBatchUtility.LogException("Error at SendMailToIndividualUserToApplyForInvestorBalancePermit() : " + error, InterAppBatchConstants.Common.BatchName.InvestorBalanceRemainderMailBatchName);
                    }
                }
            }
            catch (Exception e)
            {
                ErrorLog.Instance.WriteErrorLog(e);
                InterAppBatchUtility.LogException("Error at ExecuteInvestorBalanceRemainderMailBatch() : " + e, InterAppBatchConstants.Common.BatchName.InvestorBalanceRemainderMailBatchName);
            }
        }

        private List<string> GetParametersForPIUpliftRejectionRemainderForComplianceOfficer(busPermitApplication abusPermitApplication)
        {
            List<string> parameters = new List<string>();
            try
            {
                parameters.Add(abusPermitApplication.idoBase.permit_application_no);//0
                if (abusPermitApplication.idoBase.permit_application_id > 0)
                {
                    cdoPiUplift lcdoPiUplift = dlBase.Select<cdoPiUplift>(new string[] { "PERMIT_APPLICATION_ID", "APPLICANT_TYPE_VALUE" }, new string[] { "=", "=" }, new object[] { abusPermitApplication.idoBase.permit_application_id, PermitApplicationConstants.PermitApplication.document_for_primary_applicant_value }).FirstOrDefault();
                    if (lcdoPiUplift != null)
                    {
                        parameters.Add((lcdoPiUplift.first_name ?? string.Empty) + " " + (lcdoPiUplift.last_name ?? string.Empty));
                        parameters.Add(lcdoPiUplift.passport_no ?? string.Empty);
                    }

                }
                parameters.Add(abusPermitApplication.idoBase.modified_date.Date.ToString("dd/MMM/yyyy") ?? string.Empty);//2
            }
            catch (Exception e)
            {
                ErrorLog.Instance.WriteErrorLog(e);
                InterAppBatchUtility.LogException("Error at ExecuteInvestorBalanceRemainderMailBatch() : " + e, InterAppBatchConstants.Common.BatchName.InvestorBalanceRemainderMailBatchName);
            }
            return parameters;
        }
    }
}
