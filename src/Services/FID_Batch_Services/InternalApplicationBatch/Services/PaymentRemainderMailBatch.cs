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
using Google.Protobuf.WellKnownTypes;
using InternalBusinessLogics;
using ITGAdminServiceContract;
using ITGCommonServiceContract;
using System.Data;
using blPermitApplication = InternalBusinessLogics.blPermitApplication;
using blResidentPermitApplication = InternalBusinessLogics.blResidentPermitApplication;
using blStudyPermitApplication = InternalBusinessLogics.blStudyPermitApplication;
using blVisitorsVisaApplication = InternalBusinessLogics.blVisitorsVisaApplication;
using UserInfo = Galaxy.Common.UserInfo;

namespace InternalApplicationBatch
{
    public class PaymentRemainderMailBatch
    {
        private bool CheckIfBatchTriggerOrNot()
        {
            UpdateMetadataofInvestorBalanceRemainderMailBatch(true);
            InitializeDataForInvestorBalanceRemainderMailBatch();
            bool isBatchNeedstoRun = false;
            try
            {
                if (InterAppBatchConstants.PaymentRemainderMailBatchConfiguration.BatchNeedsToRun == BatchConstants.Common.BatchNeedsToRun.yes_config_const)
                {
                    DateTime today = DateTime.Now;
                    if (today >= Convert.ToDateTime((InterAppBatchConstants.PaymentRemainderMailBatchConfiguration.BatchRunningTime)))
                    {
                        isBatchNeedstoRun = true;
                        UpdateMetadataofInvestorBalanceRemainderMailBatch();
                    }
                }
            }
            catch (Exception e)
            {
                ErrorLog.Instance.WriteErrorLog(e);
                InterAppBatchUtility.LogException("Error at CheckIfBatchTriggerOrNot() : " + e, InterAppBatchConstants.Common.BatchName.InterPaymentRemainderMail);
            }

            return isBatchNeedstoRun;
        }

        private void UpdateMetadataofInvestorBalanceRemainderMailBatch(bool is_before_condition = false)
        {
            try
            {
                BatchServiceLogic lBatchServiceLogic = new BatchServiceLogic(InterAppBatchConstants.Common.BatchUserName.PaymentRemainderBatchName);
                entConfigMetaDataList lentConfigMetaDataList = lBatchServiceLogic.GetConfigMetaDataByConfigIdConfigValue(BatchConstants.Common.intenral_application_batch_config_id, BatchConstants.Common.payment_remainder_batch_mail_batch_config_const);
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
                            lentbatchtorunConfigMetaData.MetaDataValue = MasterConstants.YesConst;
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
                InterAppBatchUtility.LogException("Error at CheckIfBatchTriggerOrNot() : " + e, InterAppBatchConstants.Common.BatchName.InterPaymentRemainderMail);
            }
        }
        private void InitializeDataForInvestorBalanceRemainderMailBatch()
        {
            try
            {
                BatchServiceLogic lBatchServiceLogic = new BatchServiceLogic(InterAppBatchConstants.Common.BatchUserName.PaymentRemainderBatchName);
                entConfigMetaDataList lentConfigMetaDataList = lBatchServiceLogic.GetConfigMetaDataByConfigIdConfigValue(BatchConstants.Common.intenral_application_batch_config_id, BatchConstants.Common.payment_remainder_batch_mail_batch_config_const);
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
                    InterAppBatchConstants.PaymentRemainderMailBatchConfiguration.BatchLastRunningDateTime = lentConfigMetaDataList.IlistentConfigMetaData.Where(x => x.MetaDataName == BatchConstants.Common.MetadataNames.batch_last_running_datetime_metadata_name)?.FirstOrDefault()?.MetaDataValue;
                    InterAppBatchConstants.PaymentRemainderMailBatchConfiguration.BatchNeedsToRun = lentConfigMetaDataList.IlistentConfigMetaData.Where(x => x.MetaDataName == BatchConstants.Common.MetadataNames.batch_needs_to_run_metadata_name)?.FirstOrDefault()?.MetaDataValue;
                    InterAppBatchConstants.PaymentRemainderMailBatchConfiguration.BatchRunningPeriod = lentConfigMetaDataList.IlistentConfigMetaData.Where(x => x.MetaDataName == BatchConstants.Common.MetadataNames.batch_running_period_metadata_name)?.FirstOrDefault()?.MetaDataValue;
                    InterAppBatchConstants.PaymentRemainderMailBatchConfiguration.BatchRunningTime = lentConfigMetaDataList.IlistentConfigMetaData.Where(x => x.MetaDataName == BatchConstants.Common.MetadataNames.batch_running_time_metadata_name)?.FirstOrDefault()?.MetaDataValue;
                    InterAppBatchConstants.PaymentRemainderMailBatchConfiguration.BatchRunningTimeInterval = lentConfigMetaDataList.IlistentConfigMetaData.Where(x => x.MetaDataName == BatchConstants.Common.MetadataNames.batch_running_time_interval_metadata_name)?.FirstOrDefault()?.MetaDataValue;
                    InterAppBatchConstants.PaymentRemainderMailBatchConfiguration.BatchRunningTimeIntervalType = lentConfigMetaDataList.IlistentConfigMetaData.Where(x => x.MetaDataName == BatchConstants.Common.MetadataNames.batch_running_time_interval_type_metadata_name)?.FirstOrDefault()?.MetaDataValue;
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        internal void ExecutePaymentRemainderMailBatch()
        {
            try
            {
                
                bool triggerBatch = CheckIfBatchTriggerOrNot();
                if (triggerBatch)
                {
                    Console.WriteLine("Payment Remainder Mail Batch execution started at " + DateTime.Now);
                    BatchUtility.InsertProcessLog(InterAppBatchConstants.Common.BatchName.InterPaymentRemainderMail, BatchConstants.LogType.DETAIL_TYPE_CONST, "Payment Remainder Mail Batch execution started at " + DateTime.Now);

                    List<busPermitApplication> lstbusPermitApplication = dlBase.Select<busPermitApplication>(new string[] { "STATUS_VALUE" }, new string[] { "=" }, new object[] { PermitApplicationConstants.PermitApplication.application_payment_progress_status_value }).ToList();

                    if (lstbusPermitApplication != null && lstbusPermitApplication.Count > 0)
                    {
                        foreach (var lbusPermitApplication in lstbusPermitApplication)
                        {
                            SendMailToPaymentRemainder(lbusPermitApplication);
                        }
                    }
                    BatchUtility.InsertProcessLog(InterAppBatchConstants.Common.BatchName.InterPaymentRemainderMail, BatchConstants.LogType.DETAIL_TYPE_CONST, "Payment Remainder Mail Batch execution ended at " + DateTime.Now);
                    Console.WriteLine("Payment Remainder Mail Batch execution ended at " + DateTime.Now);

                }
            }
            catch (Exception e)
            {
                ErrorLog.Instance.WriteErrorLog(e);
                InterAppBatchUtility.LogException("Error at ExecuteInvestorBalanceRemainderMailBatch() : " + e, InterAppBatchConstants.Common.BatchName.InterPaymentRemainderMail);
            }
        }

        private void SendMailToPaymentRemainder(busPermitApplication lbusPermitApplication)
        {
            try
            {
                if (lbusPermitApplication != null && lbusPermitApplication.idoBase != null && lbusPermitApplication.idoBase.applied_by_source_id > 0)
                {
                    blPermitApplication lblPermitApplication = new blPermitApplication(lbusPermitApplication);

                    if (lbusPermitApplication.idoBase.permit_category_value == PermitApplicationConstants.PermitApplication.Visitors_Visa_category)
                    {
                        blVisitorsVisaApplication lblVisitorsVisaApplication = new blVisitorsVisaApplication(lbusPermitApplication);
                        lblVisitorsVisaApplication.OpenVisitorVisaApplication();

                    }
                    else if (lbusPermitApplication.idoBase.permit_category_value == PermitApplicationConstants.PermitApplication.Study_permit_category)
                    {
                        blStudyPermitApplication lblStudyPermitApplication = new blStudyPermitApplication(lbusPermitApplication);
                        lblStudyPermitApplication.OpenStudyPermitApplication();
                    }
                    else if (lbusPermitApplication.idoBase.permit_category_value == PermitApplicationConstants.PermitApplication.resident_permit_category)
                    {
                        blResidentPermitApplication lblResidentPermitApplication = new blResidentPermitApplication(lbusPermitApplication);
                        lblResidentPermitApplication.OpenResidentPermitApplication();
                    }
                    else if (lbusPermitApplication.idoBase.permit_category_value == PermitApplicationConstants.PermitApplication.Investor_permit_category)
                    {
                        lblPermitApplication.LoadInvesterPermitApplicationPrimaryApplicantDetails();
                    }
                    else if (lbusPermitApplication.idoBase.permit_category_value == PermitApplicationConstants.PermitApplication.work_permit_category)
                    {
                        lblPermitApplication.LoadPermitApplicationPrimaryApplicantDetails();
                    }

                    //if (lbusPermitApplication.idoBase.permit_application_id>0)
                    //{
                    //    blPermitApplication lbl = new blPermitApplication(lbusPermitApplication);
                    //    lbl.LoadPermitApplicationBasicInformation();
                    //}

                    cdoCommunicationTracking lcdoCommunicationTracking = new cdoCommunicationTracking();
                    List<string> parameters = GetParametersForMailToPaymentRemainder(lbusPermitApplication);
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
                    else if (PermitApplicationConstants.PermitApplication.applied_by_embassy_value == lbusPermitApplication.idoBase.applied_by_value)
                    {
                        busEmbassyContacts lbusEmbassyContacts = dlBase.Select<busEmbassyContacts>(new string[] { "EMBASSY_CONTACT_ID" }, new string[] { "=" }, new object[] { lbusPermitApplication.idoBase.applied_by_source_id }).FirstOrDefault();
                        if (lbusEmbassyContacts != null && lbusEmbassyContacts.idoBase != null)
                        {
                            to_mail_id = lbusEmbassyContacts.idoBase.verified_email_id;
                            Contact_name = (lbusEmbassyContacts.idoBase.contact_first_name ?? string.Empty) + " " + (lbusEmbassyContacts.idoBase.contact_sur_name ?? string.Empty);
                        }
                    }
                    else if (PermitApplicationConstants.PermitApplication.applied_by_institution_value == lbusPermitApplication.idoBase.applied_by_value)
                    {
                        busInstitutionContacts lbusInstitutionContacts = dlBase.Select<busInstitutionContacts>(new string[] { "INSTITUTION_CONTACT_ID" }, new string[] { "=" }, new object[] { lbusPermitApplication.idoBase.applied_by_source_id }).FirstOrDefault();
                        if (lbusInstitutionContacts != null && lbusInstitutionContacts.idoBase != null)
                        {
                            to_mail_id = lbusInstitutionContacts.idoBase.verified_email_id;
                            Contact_name = (lbusInstitutionContacts.idoBase.contact_first_name ?? string.Empty) + " " + (lbusInstitutionContacts.idoBase.contact_sur_name ?? string.Empty);
                        }
                    }
                    parameters.Add(Contact_name ?? string.Empty);//2
                    UserInfo iUserInfo = BatchUtility.GetStaticUserInfo("PaymentRemainderMailBatchUser");


                    // Example: Application date
                    DateTime SubmittedDate = Convert.ToDateTime(lbusPermitApplication.idoBase.submitted_date); // Change this as needed

                    // Reminder at 72 hours
                    entStringData Remainder4 = new srvAdminServiceUtility().GetMetadataValueBasedOnMetadataName(InterAppBatchConstants.PaymentRemainderMailBatchConfiguration.Payment_Batch_Id, InterAppBatchConstants.PaymentRemainderMailBatchConfiguration.Payment_Batch_Constant, InterAppBatchConstants.PaymentRemainderMailBatchConfiguration.Remainder4_Meta_Data_Name);

                    // Reminder at 24 hours
                    entStringData Remainder1 = new srvAdminServiceUtility().GetMetadataValueBasedOnMetadataName(InterAppBatchConstants.PaymentRemainderMailBatchConfiguration.Payment_Batch_Id, InterAppBatchConstants.PaymentRemainderMailBatchConfiguration.Payment_Batch_Constant, InterAppBatchConstants.PaymentRemainderMailBatchConfiguration.Remainder1_Meta_Data_Name);

                    // Reminder at 48 hours
                    entStringData Remainder2 = new srvAdminServiceUtility().GetMetadataValueBasedOnMetadataName(InterAppBatchConstants.PaymentRemainderMailBatchConfiguration.Payment_Batch_Id, InterAppBatchConstants.PaymentRemainderMailBatchConfiguration.Payment_Batch_Constant, InterAppBatchConstants.PaymentRemainderMailBatchConfiguration.Remainder2_Meta_Data_Name);

                    // Reminder at 60 hours
                    entStringData Remainder3 = new srvAdminServiceUtility().GetMetadataValueBasedOnMetadataName(InterAppBatchConstants.PaymentRemainderMailBatchConfiguration.Payment_Batch_Id, InterAppBatchConstants.PaymentRemainderMailBatchConfiguration.Payment_Batch_Constant, InterAppBatchConstants.PaymentRemainderMailBatchConfiguration.Remainder3_Meta_Data_Name);

                    DateTime currentTime = DateTime.Now;

                    int elapsedTime = (int)(currentTime - SubmittedDate).TotalHours;

                    if (elapsedTime >= Convert.ToInt32(Remainder1.Data) && elapsedTime < Convert.ToInt32(Remainder2.Data))
                    {
                        string Remainderhour = Convert.ToString(Convert.ToInt32(Remainder4.Data) - Convert.ToInt32(Remainder1.Data));
                        parameters.Add(Remainderhour ?? string.Empty);
                        lcdoCommunicationTracking = EmailWrapper.SendEmail(to_mail_id, parameters, EmailTemplatesConstants.PaymentRemainderMail, iUserInfo);
                    }
                    else if (elapsedTime >= Convert.ToInt32(Remainder2.Data) && elapsedTime < Convert.ToInt32(Remainder3.Data))
                    {
                        string Remainderhour = Convert.ToString(Convert.ToInt32(Remainder4.Data) - Convert.ToInt32(Remainder2.Data));
                        parameters.Add(Remainderhour ?? string.Empty);//3
                        lcdoCommunicationTracking = EmailWrapper.SendEmail(to_mail_id, parameters, EmailTemplatesConstants.PaymentRemainderMail, iUserInfo);
                    }
                    else if (elapsedTime >= Convert.ToInt32(Remainder3.Data) && elapsedTime <= Convert.ToInt32(Remainder3.Data))
                    {
                        string Remainderhour = Convert.ToString(Convert.ToInt32(Remainder4.Data) - Convert.ToInt32(Remainder3.Data));
                        parameters.Add(Remainderhour ?? string.Empty);//3
                        lcdoCommunicationTracking = EmailWrapper.SendEmail(to_mail_id, parameters, EmailTemplatesConstants.PaymentRemainderMail, iUserInfo);
                    }

                    if (lcdoCommunicationTracking == null)
                    {
                        string error = "Error Occured When sending mail to Application No - " + lbusPermitApplication.idoBase.permit_application_no;
                        ErrorLog.Instance.WriteErrorLog(error);
                        InterAppBatchUtility.LogException("Error at SendMailToPaymentRemainder() : " + error, InterAppBatchConstants.Common.BatchName.InterPaymentRemainderMail);
                    }
                }
            }
            catch (Exception e)
            {
                ErrorLog.Instance.WriteErrorLog(e);
                InterAppBatchUtility.LogException("Error at ExecuteInvestorBalanceRemainderMailBatch() : " + e, InterAppBatchConstants.Common.BatchName.InterPaymentRemainderMail);
            }
        }

        private DataTable LoadEmployerDetails(long applied_for_employer_id)
        {
            DataTable ltable = new DataTable();

            try
            {
                if (applied_for_employer_id > 0)
                {
                    string query = @"select em.ORGANIZATION_NAME,em.EMPLOYER_NO,ca.VERIFIED_EMAIL_ID from APP_EMPLOYER_CONTACTS ca with(nolock)
                    join APP_EMPLOYER em with(nolock) on em.EMPLOYER_ID = ca.EMPLOYER_ID
                    where em.EMPLOYER_ID = @EMPLOYER_ID and ca.CONTACT_TYPE_VALUE = 'ADMIN' and ca.VERIFIED_EMAIL_ID is not null";

                    ltable = dlBase.Select(query, new string[] { "@EMPLOYER_ID" }, new object[] { applied_for_employer_id });
                }

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                //throw ex;
            }
            return ltable;

        }

        private List<string> GetParametersForMailToPaymentRemainder(busPermitApplication abusPermitApplication)
        {
            List<string> lststring = new List<string>();
            try
            {
                string fullname = string.Empty;
                string dependentnames = string.Empty;
                string dependentCount = "0";
                string employername = "";
                string employerRefno = "";
                string permitCategory = "";
                string permitType = "";
                string FeesAmount = string.Empty;

                DataTable lttdtTable = LoadEmployerDetails(abusPermitApplication.idoBase.applied_for_employer_id);

                DataSet ldataset = dlBase.SelectSP("APP_SP_LoadPermitApplicationPaymentDetails",
                   new string[] { "@PERMIT_APPLICATION_ID" }, new object[] { abusPermitApplication.idoBase.permit_application_id });


                if (lttdtTable != null && lttdtTable.Rows != null && lttdtTable.Rows.Count > 0)
                {
                    if (lttdtTable.Rows[0]["ORGANIZATION_NAME"] != DBNull.Value)
                    {
                        employername = lttdtTable.Rows[0]["ORGANIZATION_NAME"].ToString();
                    }

                    if (lttdtTable.Rows[0]["EMPLOYER_NO"] != DBNull.Value)
                    {
                        employerRefno = lttdtTable.Rows[0]["EMPLOYER_NO"].ToString();
                    }
                }

                Decimal TotalFee = 0;


                // Initialize TotalFee outside the loop

                if (ldataset?.Tables?.Count > 0 && ldataset.Tables[0].Rows.Count > 0)
                {
                    foreach (DataRow ldatarow in ldataset.Tables[0].Rows)
                    {
                        if (ldatarow["TOTAL_AMOUNT"] != DBNull.Value)
                            TotalFee = Convert.ToDecimal(ldatarow["TOTAL_AMOUNT"]);
                    }
                }


                FeesAmount = TotalFee.ToString();

                if (abusPermitApplication.idoBase.permit_category_value == ApplicationConstants.PermitApplicationConstants.PermitApplication.work_permit_category)
                {
                    lststring.Add(abusPermitApplication.idoBase.permit_category_description);
                    lststring.Add(abusPermitApplication.idoBase.permit_type_description);
                    lststring.Add(abusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.idoBase.given_names + " " + abusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.idoBase.surname);
                    lststring.Add(abusPermitApplication.idoBase.permit_application_no);
                    lststring.Add(employername);
                    lststring.Add(employerRefno);
                    lststring.Add(abusPermitApplication.idoBase.submitted_date.Value.ToString("dd MMM yyyy"));
                    lststring.Add(abusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.idoBase.passport_number);

                    if (abusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.ilstbusWorkPermitApplicationPrimaryApplicantDependentsDetail != null &&
                       abusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.ilstbusWorkPermitApplicationPrimaryApplicantDependentsDetail.Count > 0)
                    {
                        dependentCount = abusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.ilstbusWorkPermitApplicationPrimaryApplicantDependentsDetail.Count().ToString();
                    }


                    if (abusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.ilstbusWorkPermitApplicationPrimaryApplicantDependentsDetail != null &&
                       abusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.ilstbusWorkPermitApplicationPrimaryApplicantDependentsDetail.Count > 0)
                    {
                        foreach (var obj in abusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.ilstbusWorkPermitApplicationPrimaryApplicantDependentsDetail)
                        {
                            // Concatenate each dependent's name, with a space between the first and last name
                            string fullName = string.Concat(obj.idoBase.given_names, " ", obj.idoBase.surname);

                            // Append the full name to the dependentnames string with a separator (e.g., comma and space)
                            if (!string.IsNullOrEmpty(dependentnames))
                            {
                                dependentnames += ", "; // Add a comma and space if there are already names in the string
                            }

                            dependentnames += fullName;
                        }

                    }

                    lststring.Add(dependentCount);
                    lststring.Add(dependentnames);
                    lststring.Add(FeesAmount);

                }
                else if (abusPermitApplication.idoBase.permit_category_value == ApplicationConstants.PermitApplicationConstants.PermitApplication.Investor_permit_category)
                {
                    lststring.Add(abusPermitApplication.idoBase.permit_category_description);
                    lststring.Add(abusPermitApplication.idoBase.permit_type_description);
                    lststring.Add(abusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.given_names + " " + abusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.surname);
                    lststring.Add(abusPermitApplication.idoBase.permit_application_no);
                    lststring.Add(employername);
                    lststring.Add(employerRefno);
                    lststring.Add(abusPermitApplication.idoBase.submitted_date.Value.ToString("dd MMM yyyy"));
                    lststring.Add(abusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.passport_number);

                    if (abusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ilstbusInvestorPermitApplicationPrimaryApplicantDependentsDetail != null &&
                       abusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ilstbusInvestorPermitApplicationPrimaryApplicantDependentsDetail.Count > 0)
                    {
                        dependentCount = abusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ilstbusInvestorPermitApplicationPrimaryApplicantDependentsDetail.Count().ToString();
                    }


                    if (abusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ilstbusInvestorPermitApplicationPrimaryApplicantDependentsDetail != null &&
                       abusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ilstbusInvestorPermitApplicationPrimaryApplicantDependentsDetail.Count > 0)
                    {
                        foreach (var obj in abusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.ilstbusInvestorPermitApplicationPrimaryApplicantDependentsDetail)
                        {
                            // Concatenate each dependent's name, with a space between the first and last name
                            string fullName = string.Concat(obj.idoBase.given_names, " ", obj.idoBase.surname);

                            // Append the full name to the dependentnames string with a separator (e.g., comma and space)
                            if (!string.IsNullOrEmpty(dependentnames))
                            {
                                dependentnames += ", "; // Add a comma and space if there are already names in the string
                            }

                            dependentnames += fullName;
                        }

                    }

                    lststring.Add(dependentCount);
                    lststring.Add(dependentnames);
                    lststring.Add(FeesAmount);
                }
                else if (abusPermitApplication.idoBase.permit_category_value == ApplicationConstants.PermitApplicationConstants.PermitApplication.Study_permit_category)
                {
                    lststring.Add(abusPermitApplication.idoBase.permit_category_description);
                    lststring.Add(abusPermitApplication.idoBase.permit_type_description);
                    lststring.Add(abusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.idoBase.given_names + " " + abusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.idoBase.surname);
                    lststring.Add(abusPermitApplication.idoBase.permit_application_no);
                    lststring.Add(employername);
                    lststring.Add(employerRefno);
                    lststring.Add(abusPermitApplication.idoBase.submitted_date.Value.ToString("dd MMM yyyy"));
                    lststring.Add(abusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.passport_number);

                    if (abusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ilstbusStudyPermitApplicationPrimaryApplicantDependentDetails != null &&
                       abusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ilstbusStudyPermitApplicationPrimaryApplicantDependentDetails.Count > 0)
                    {
                        dependentCount = abusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ilstbusStudyPermitApplicationPrimaryApplicantDependentDetails.Count().ToString();
                    }


                    if (abusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ilstbusStudyPermitApplicationPrimaryApplicantDependentDetails != null &&
                       abusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ilstbusStudyPermitApplicationPrimaryApplicantDependentDetails.Count > 0)
                    {
                        foreach (var obj in abusPermitApplication.ibusStudyPermitApplication.ibusStudyPermitApplicationPrimaryApplicantDetail.ilstbusStudyPermitApplicationPrimaryApplicantDependentDetails)
                        {
                            // Concatenate each dependent's name, with a space between the first and last name
                            string fullName = string.Concat(obj.idoBase.given_name, " ", obj.idoBase.surname);

                            // Append the full name to the dependentnames string with a separator (e.g., comma and space)
                            if (!string.IsNullOrEmpty(dependentnames))
                            {
                                dependentnames += ", "; // Add a comma and space if there are already names in the string
                            }

                            dependentnames += fullName;
                        }

                    }

                    lststring.Add(dependentCount);
                    lststring.Add(dependentnames);
                    lststring.Add(FeesAmount);
                }
                else if (abusPermitApplication.idoBase.permit_category_value == ApplicationConstants.PermitApplicationConstants.PermitApplication.resident_permit_category)
                {
                    lststring.Add(abusPermitApplication.idoBase.permit_category_description);
                    lststring.Add(abusPermitApplication.idoBase.permit_type_description);
                    lststring.Add(abusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase.given_names + " " + abusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase.surname);
                    lststring.Add(abusPermitApplication.idoBase.permit_application_no);
                    lststring.Add(employername);
                    lststring.Add(employerRefno);
                    lststring.Add(abusPermitApplication.idoBase.submitted_date.Value.ToString("dd MMM yyyy"));
                    lststring.Add(abusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.idoBase.passport_number);

                    if (abusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ilstbusResidentPermitApplicationPrimaryApplicantDependentDetails != null &&
                       abusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ilstbusResidentPermitApplicationPrimaryApplicantDependentDetails.Count > 0)
                    {
                        dependentCount = abusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ilstbusResidentPermitApplicationPrimaryApplicantDependentDetails.Count().ToString();
                    }


                    if (abusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ilstbusResidentPermitApplicationPrimaryApplicantDependentDetails != null &&
                       abusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ilstbusResidentPermitApplicationPrimaryApplicantDependentDetails.Count > 0)
                    {
                        foreach (var obj in abusPermitApplication.ibusResidentPermitApplication.ibusResidentPermitApplicationPrimaryApplicantDetail.ilstbusResidentPermitApplicationPrimaryApplicantDependentDetails)
                        {
                            // Concatenate each dependent's name, with a space between the first and last name
                            string fullName = string.Concat(obj.idoBase.given_name, " ", obj.idoBase.surname);

                            // Append the full name to the dependentnames string with a separator (e.g., comma and space)
                            if (!string.IsNullOrEmpty(dependentnames))
                            {
                                dependentnames += ", "; // Add a comma and space if there are already names in the string
                            }

                            dependentnames += fullName;
                        }

                    }

                    lststring.Add(dependentCount);
                    lststring.Add(dependentnames);
                    lststring.Add(FeesAmount);
                }
            }
            catch (Exception e)
            {
                ErrorLog.Instance.WriteErrorLog(e);
                InterAppBatchUtility.LogException("Error at ExecutePaymentRemainderMailBatch() : " + e, InterAppBatchConstants.Common.BatchName.InvestorBalanceRemainderMailBatchName);
            }
            return lststring;

        }
    }
}
