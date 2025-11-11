
using AdminUtility;
using ApplicationConstants;
using ApplicationObjects;
using ApplicationUtility;
using Galaxy.BaseModules;
using Galaxy.BaseObjectLogics;
using Galaxy.Common;
using ITGAdminServiceContract;
using ITGCommonServiceContract;

namespace InternalApplicationBatch
{
    public class PermitApplicationRemainderMailBatch
    {
        private bool CheckIfBatchTriggerOrNot()
        {
            UpdateMetadataofPermitApplicationRemainderMailBatch(true);
            InitializeDataForPermitApplicationRemainderMailBatch();
            bool isBatchNeedstoRun = false;
            try
            {
                if (InterAppBatchConstants.AppealApplicationRemainderMailBatchConfiguration.BatchNeedsToRun == BatchConstants.Common.BatchNeedsToRun.yes_config_const)
                {
                    DateTime today = DateTime.Now;
                    if (today >= Convert.ToDateTime((InterAppBatchConstants.AppealApplicationRemainderMailBatchConfiguration.BatchRunningTime)))
                    {
                        isBatchNeedstoRun = true;
                        UpdateMetadataofPermitApplicationRemainderMailBatch();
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

        private void UpdateMetadataofPermitApplicationRemainderMailBatch(bool is_before_condition = false)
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
        private void InitializeDataForPermitApplicationRemainderMailBatch()
        {
            try
            {
                BatchServiceLogic lBatchServiceLogic = new BatchServiceLogic(InterAppBatchConstants.Common.BatchUserName.AppealApplicationRemainderBatchName);
                entConfigMetaDataList lentConfigMetaDataList = lBatchServiceLogic.GetConfigMetaDataByConfigIdConfigValue(BatchConstants.Common.intenral_application_batch_config_id, BatchConstants.Common.appeal_remainder_batch_mail_batch_config_const);
                SetValuesForPermitApplicationRemainderMailBatch(lentConfigMetaDataList);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        private void SetValuesForPermitApplicationRemainderMailBatch(entConfigMetaDataList lentConfigMetaDataList)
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

        internal void ExecutePermitApplicationRemainderMailBatch()
        {
            try
            {
                bool triggerBatch = CheckIfBatchTriggerOrNot();
                if (triggerBatch)
                {
                    Console.WriteLine("Permit Application Remainder Mail Batch execution started at " + DateTime.Now);
                    BatchUtility.InsertProcessLog(InterAppBatchConstants.Common.BatchName.InterAppealRemainderMail, BatchConstants.LogType.DETAIL_TYPE_CONST, "Permit Application Remainder Mail Batch execution started at " + DateTime.Now);

                    
                    string query = "SELECT APA.* FROM APP_PERMIT_APPLICATION APA with(nolock) \r\njoin APP_PERMIT P WITH (NOLOCK) ON P.PERMIT_APPLICATION_ID =APA.PERMIT_APPLICATION_ID  \r\nWHERE DATEDIFF(DAY, CAST(GETDATE() AS DATE), CAST(P.VALID_TO_DATE AS DATE)) IN (\r\n SELECT CAST(META_DATA_VALUE AS INT)FROM itg_config_meta_data CMD WITH (NOLOCK)WHERE CMD.CONFIG_VALUE_SERIAL_ID IN (\r\n SELECT CV.CONFIG_VALUE_SERIAL_ID FROM itg_config_value CV WITH (NOLOCK) WHERE CV.CONFIG_ID = 4045 AND CV.CONFIG_CONSTANT = 'PERED' ))\r\n and P.PERMIT_STATUS_VALUE ='ACTVE'";

                    List<busPermitApplication> lstbusPermitApplication = dlBase.Select<busPermitApplication>(query, new string[] { " " }, new object[] { "" }).ToList();

                    if (lstbusPermitApplication != null && lstbusPermitApplication.Count > 0)
                    {
                        foreach (var lbusPermitApplication in lstbusPermitApplication)
                        {
                            SendMailToPermitApplicationRemainderMailBatch(lbusPermitApplication);
                        }
                    }

                    string Exemptionquery = "SELECT APA.* FROM APP_PERMIT_APPLICATION APA with(nolock) join APP_EXEMPTION P \r\nWITH (NOLOCK) ON P.PERMIT_APPLICATION_ID =APA.PERMIT_APPLICATION_ID \r\nWHERE DATEDIFF(DAY, CAST(GETDATE() AS DATE), CAST(P.VALID_TO_DATE AS DATE)) IN\r\n(SELECT CAST(META_DATA_VALUE AS INT)FROM itg_config_meta_data CMD WITH (NOLOCK)WHERE CMD.CONFIG_VALUE_SERIAL_ID \r\nIN (SELECT CV.CONFIG_VALUE_SERIAL_ID FROM itg_config_value CV WITH (NOLOCK) WHERE CV.CONFIG_ID = 4045 AND CV.CONFIG_CONSTANT = 'PERED' ))\r\nand P.EXEMPTION_STATUS_VALUE ='ACTVE'";

                    List<busPermitApplication> llstbusPermitApplication = dlBase.Select<busPermitApplication>(Exemptionquery, new string[] { " " }, new object[] { "" }).ToList();

                    if (llstbusPermitApplication != null && llstbusPermitApplication.Count > 0)
                    {
                        foreach (var llbusPermitApplication in llstbusPermitApplication)
                        {
                            SendMailToExemptionApplicationRemainderMailBatch(llbusPermitApplication);
                        }
                    }


                    BatchUtility.InsertProcessLog(InterAppBatchConstants.Common.BatchName.InterAppealRemainderMail, BatchConstants.LogType.DETAIL_TYPE_CONST, "Appeal Application Remainder Mail Batch execution ended at " + DateTime.Now);
                    Console.WriteLine("Permit Application Remainder Mail Batch execution ended at " + DateTime.Now);

                }
            }
            catch (Exception e)
            {
                ErrorLog.Instance.WriteErrorLog(e);
                InterAppBatchUtility.LogException("Error at ExecutePermitApplicationRemainderMailBatch() : " + e, InterAppBatchConstants.Common.BatchName.InterAppealRemainderMail);
            }
        }


        private void SendMailToPermitApplicationRemainderMailBatch(busPermitApplication lbusPermitApplication)
        {
            busPermit lbusPermit = new busPermit();
            try
            {
                if (lbusPermitApplication.idoBase.permit_application_id > 0)
                {
                     lbusPermit = dlBase.Select<busPermit>(new string[] { "PERMIT_APPLICATION_ID" }, new string[] { "=" }, new object[] { lbusPermitApplication.idoBase.permit_application_id }).FirstOrDefault();

                    if (lbusPermitApplication != null && lbusPermitApplication.idoBase != null && lbusPermitApplication.idoBase.applied_by_source_id > 0)
                    {
                        cdoCommunicationTracking lcdoCommunicationTracking = new cdoCommunicationTracking();


                        List<string> parameters = GetParametersForMailToIndividualUserToApplyForPermitApplicationRemainder(lbusPermit);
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
                        UserInfo iUserInfo = BatchUtility.GetStaticUserInfo("PermitApplicationRemainderMailBatchUser");


                        if (lbusPermit != null && lbusPermit.idoBase != null)
                        {
                            DateTime validToDate = DateTime.Parse(lbusPermit.idoBase.valid_to_date.ToString());
                            int? daysRemaining = (validToDate.Date - DateTime.Now.Date).Days;
                            if (daysRemaining > 0)
                            {
                                parameters.Add((daysRemaining?.ToString()) ?? string.Empty);//3
                            }
                            else
                            {
                                parameters.Add("0");//3
                            }

                            parameters.Add(lbusPermit.idoBase.valid_to_date.ToString());
                        }
                        lcdoCommunicationTracking = EmailWrapper.SendEmail(to_mail_id, parameters, EmailTemplatesConstants.PermitApplicationRemainderMail, iUserInfo);

                        if (lcdoCommunicationTracking == null)
                        {
                            string error = "Error Occured When sending mail to Application No - " + lbusPermitApplication.idoBase.permit_application_no;
                            ErrorLog.Instance.WriteErrorLog(error);
                            InterAppBatchUtility.LogException("Error at SendMailToPermitApplicationRemainderMailBatch() : " + error, InterAppBatchConstants.Common.BatchName.InterAppealRemainderMail);
                        }
                    }
                }
            }
            catch (Exception e)
            {
                ErrorLog.Instance.WriteErrorLog(e);
                InterAppBatchUtility.LogException("Error at ExecutePermitApplicationRemainderMailBatch() : " + e, InterAppBatchConstants.Common.BatchName.InterAppealRemainderMail);
            }
        }

        private List<string> GetParametersForMailToIndividualUserToApplyForPermitApplicationRemainder(busPermit abusPermit)
        {
            List<string> parameters = new List<string>();
            try
            {
                parameters.Add(abusPermit.idoBase.ibms_permit_ref_no);//0
                parameters.Add((abusPermit.idoBase.first_name ?? string.Empty) + " " + (abusPermit.idoBase.last_name ?? string.Empty));
                parameters.Add(abusPermit.idoBase.passport_no);
                parameters.Add(abusPermit.idoBase.permit_category_description);
                parameters.Add(Convert.ToString( abusPermit.idoBase.valid_to_date));//1
            }
            catch (Exception e)
            {
                ErrorLog.Instance.WriteErrorLog(e);
                InterAppBatchUtility.LogException("Error at ExecuteInvestorBalanceRemainderMailBatch() : " + e, InterAppBatchConstants.Common.BatchName.InterAppealRemainderMail);
            }
            return parameters;
        }

        private void SendMailToExemptionApplicationRemainderMailBatch(busPermitApplication lbusPermitApplication)
        {
            busExemption lbusExemption = new busExemption();
            try
            {
                if (lbusPermitApplication.idoBase.permit_application_id > 0)
                {
                    lbusExemption = dlBase.Select<busExemption>(new string[] { "PERMIT_APPLICATION_ID" }, new string[] { "=" }, new object[] { lbusPermitApplication.idoBase.permit_application_id }).FirstOrDefault();

                    if (lbusPermitApplication != null && lbusPermitApplication.idoBase != null && lbusPermitApplication.idoBase.applied_by_source_id > 0)
                    {
                        cdoCommunicationTracking lcdoCommunicationTracking = new cdoCommunicationTracking();


                        List<string> parameters = GetParametersForMailToIndividualUserToApplyForExemptionApplicationRemainder(lbusExemption);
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
                        UserInfo iUserInfo = BatchUtility.GetStaticUserInfo("PermitApplicationRemainderMailBatchUser");


                        if (lbusExemption != null && lbusExemption.idoBase != null)
                        {
                            DateTime validToDate = DateTime.Parse(lbusExemption.idoBase.valid_to_date.ToString());
                            int? daysRemaining = (validToDate.Date - DateTime.Now.Date).Days;
                            if (daysRemaining > 0)
                            {
                                parameters.Add((daysRemaining?.ToString()) ?? string.Empty);//3
                            }
                            else
                            {
                                parameters.Add("0");//3
                            }

                            parameters.Add(lbusExemption.idoBase.valid_to_date.ToString());
                        }
                        lcdoCommunicationTracking = EmailWrapper.SendEmail(to_mail_id, parameters, EmailTemplatesConstants.PermitApplicationRemainderMail, iUserInfo);

                        if (lcdoCommunicationTracking == null)
                        {
                            string error = "Error Occured When sending mail to Application No - " + lbusPermitApplication.idoBase.permit_application_no;
                            ErrorLog.Instance.WriteErrorLog(error);
                            InterAppBatchUtility.LogException("Error at SendMailToPermitApplicationRemainderMailBatch() : " + error, InterAppBatchConstants.Common.BatchName.InterAppealRemainderMail);
                        }
                    }
                }
            }
            catch (Exception e)
            {
                ErrorLog.Instance.WriteErrorLog(e);
                InterAppBatchUtility.LogException("Error at ExecutePermitApplicationRemainderMailBatch() : " + e, InterAppBatchConstants.Common.BatchName.InterAppealRemainderMail);
            }
        }

        private List<string> GetParametersForMailToIndividualUserToApplyForExemptionApplicationRemainder(busExemption abusExemption)
        {
            List<string> parameters = new List<string>();
            try
            {
                parameters.Add(abusExemption.idoBase.ibms_exemption_ref_no);//0
                parameters.Add((abusExemption.idoBase.first_name ?? string.Empty) + " " + (abusExemption.idoBase.last_name ?? string.Empty));
                parameters.Add(abusExemption.idoBase.passport_no);
                parameters.Add(abusExemption.idoBase.exemption_category_description);
                parameters.Add(Convert.ToString(abusExemption.idoBase.valid_to_date));//1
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
