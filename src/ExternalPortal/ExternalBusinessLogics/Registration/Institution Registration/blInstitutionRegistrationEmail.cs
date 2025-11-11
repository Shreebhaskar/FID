using ApplicationConstants;
using ApplicationObjects;
using ApplicationUtility;
using Galaxy.BaseModules;
using Galaxy.BaseObjectLogics;
using Galaxy.Common;
using Galaxy.Workflow.Runtime;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExternalBusinessLogics
{
    public class blInstitutionRegistrationEmail
    {

        /// <summary>
        /// Submit Institution Registration
        /// </summary>
        /// <param name="aUserInfo"></param>
        /// <param name="abusinstitutionRegistration"></param>
        internal static void SendEmailToinstitutionContactforSubmmission(UserInfo aUserInfo, busInstitutionRegistration abusinstitutionRegistration)
        {
            try
            {
                busWorkflow lbusWorkflow = new busWorkflow();
                lbusWorkflow = abusinstitutionRegistration.ibusWorkflow;
                blInstitutionRegistration lblinstitutionRegistration = new blInstitutionRegistration(abusinstitutionRegistration);
                lblinstitutionRegistration.LoadInstitutionRegistrationChildDetails();
                abusinstitutionRegistration.ibusWorkflow = lbusWorkflow;
                List<string> paramerters = GetParametersForEmail(abusinstitutionRegistration);

                string Contact_mail = string.Empty;
                string institutionMai = string.Empty;

                if (abusinstitutionRegistration.ilstbusInstitutionRegistrationContacts != null && abusinstitutionRegistration.ilstbusInstitutionRegistrationContacts.Count > 0)
                {
                    Contact_mail = abusinstitutionRegistration.ilstbusInstitutionRegistrationContacts[0].idoBase.contact_mail_id;
                }
                if (!string.IsNullOrWhiteSpace(abusinstitutionRegistration.idoBase.email_id))
                {
                    institutionMai = abusinstitutionRegistration.idoBase.email_id;
                }

                cdoCommunicationTracking lcdoCommunicationTracking = EmailWrapper.SendEmail(Contact_mail, paramerters, EmailTemplatesConstants.InstitutionApplicationSubmittedMail, aUserInfo, null, institutionMai);

                lblinstitutionRegistration.InsertInstitutionRegistrationEmailHistoryByCommunicationTracking(lcdoCommunicationTracking, aUserInfo, abusinstitutionRegistration);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        internal static List<string> GetParametersForEmail(busInstitutionRegistration abusinstitutionRegistration)
        {
            List<string> lstparamerters = new List<string>();
            try
            {
                // 
                string primaryContactName = "";

                if (abusinstitutionRegistration.ilstbusInstitutionRegistrationContacts != null && abusinstitutionRegistration.ilstbusInstitutionRegistrationContacts.Count > 0)
                {
                    primaryContactName = abusinstitutionRegistration.ilstbusInstitutionRegistrationContacts[0].idoBase.contact_first_name + " " +
                        abusinstitutionRegistration.ilstbusInstitutionRegistrationContacts[0].idoBase.contact_sur_name;
                }

                lstparamerters.Add(primaryContactName);
                lstparamerters.Add(abusinstitutionRegistration.idoBase.registration_ref_no);
                lstparamerters.Add(abusinstitutionRegistration.idoBase.organization_name);
                lstparamerters.Add(DateTime.Today.ToString("dd MMM yyyy"));
                lstparamerters.Add(Convert.ToString(abusinstitutionRegistration.ibusWorkflow.ibusWorkflowTemplate.idoBase.total_tat_days));
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lstparamerters;
        }

        ////// institution - Resend OTP for registration
        ///
        internal static void ResentOTPforinstitutionRegistration(busInstitutionContacts lbusinstitutionContacts)
        {
            try
            {
                string email_id = lbusinstitutionContacts.idoBase.verified_email_id;
                if (string.IsNullOrWhiteSpace(email_id))
                {
                    email_id = lbusinstitutionContacts.idoBase.contact_mail_id;
                }

                Galaxy.Common.UserInfo aUserInfo = ApplicationWrapper.SetStaticUserInfo();
                List<string> paramerters = GetParametersForEmailForgetPasswordForLogin(lbusinstitutionContacts);
                EmailWrapper.SendEmailAsync(email_id, paramerters, EmailTemplatesConstants.InstitutionRegistrationResentOTP, aUserInfo);
                //ibusinstitutionContacts = lbusinstitutionContacts;
                lbusinstitutionContacts.idoBase.otp = 0;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        private static List<string> GetParametersForEmailForgetPasswordForLogin(busInstitutionContacts lbusinstitutionContacts)
        {
            List<string> lstparamerters = new List<string>();
            try
            {
                if (lbusinstitutionContacts != null && lbusinstitutionContacts.idoBase != null)
                {
                    lstparamerters.Add(lbusinstitutionContacts.idoBase.contact_first_name + " " + lbusinstitutionContacts.idoBase.contact_sur_name);
                    lstparamerters.Add(lbusinstitutionContacts.idoBase.otp.ToString());

                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lstparamerters;
        }
        internal static void VerifyInstitutionContactEmail(Galaxy.Common.UserInfo aUserInfo, busInstitutionContacts lbusinstitutionContacts, string email_id)
        {
            try
            {
                List<string> paramerters = GetParametersForEmailToInstitutionContactForApproved(lbusinstitutionContacts);
                EmailWrapper.SendEmail(email_id, paramerters, EmailTemplatesConstants.New_VerifyemailContact, aUserInfo);
                //ibusEmployerContacts = lbusEmployerContacts;
                lbusinstitutionContacts.idoBase.otp = 0;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        private static List<string> GetParametersForEmailToInstitutionContactForApproved(busInstitutionContacts abusInstitutionContacts)
        {
            List<string> lstparamerters = new List<string>();
            try
            {
                if (abusInstitutionContacts != null && abusInstitutionContacts.idoBase != null)
                {
                    lstparamerters.Add(abusInstitutionContacts.idoBase.contact_first_name + " " + abusInstitutionContacts.idoBase.contact_sur_name);

                    lstparamerters.Add(abusInstitutionContacts.idoBase.otp.ToString());
                   
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lstparamerters;
        }

    }
}
