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
    public class blEmbassyRegistrationEmail
    {

        /// <summary>
        /// Submit Embassy Registration
        /// </summary>
        /// <param name="aUserInfo"></param>
        /// <param name="abusembassyRegistration"></param>
        internal static void SendEmailToembassyContactforSubmmission(UserInfo aUserInfo, busEmbassyRegistration abusembassyRegistration)
        {
            try
            {
                busWorkflow lbusWorkflow = new busWorkflow();
                lbusWorkflow = abusembassyRegistration.ibusWorkflow;
                blEmbassyRegistration lblembassyRegistration = new blEmbassyRegistration(abusembassyRegistration);
                lblembassyRegistration.LoadEmbassyRegistrationChildDetails();
                abusembassyRegistration.ibusWorkflow = lbusWorkflow;
                List<string> paramerters = GetParametersForEmail(abusembassyRegistration);

                string Contact_mail = string.Empty;
                string embassyMai = string.Empty;

                if (abusembassyRegistration.ilstbusEmbassyRegistrationContacts != null && abusembassyRegistration.ilstbusEmbassyRegistrationContacts.Count > 0)
                {
                    Contact_mail = abusembassyRegistration.ilstbusEmbassyRegistrationContacts[0].idoBase.contact_mail_id;
                }
                if (!string.IsNullOrWhiteSpace(abusembassyRegistration.idoBase.email_id))
                {
                    embassyMai = abusembassyRegistration.idoBase.email_id;
                }

                cdoCommunicationTracking lcdoCommunicationTracking = EmailWrapper.SendEmail(Contact_mail, paramerters, EmailTemplatesConstants.EmbassyApplicationSubmittedMail, aUserInfo, null, embassyMai);

                lblembassyRegistration.InsertEmbassyRegistrationEmailHistoryByCommunicationTracking(lcdoCommunicationTracking, aUserInfo, abusembassyRegistration);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        internal static List<string> GetParametersForEmail(busEmbassyRegistration abusembassyRegistration)
        {
            List<string> lstparamerters = new List<string>();
            try
            {
                // 
                string primaryContactName = "";

                if (abusembassyRegistration.ilstbusEmbassyRegistrationContacts != null && abusembassyRegistration.ilstbusEmbassyRegistrationContacts.Count > 0)
                {
                    primaryContactName = abusembassyRegistration.ilstbusEmbassyRegistrationContacts[0].idoBase.contact_first_name + " " +
                        abusembassyRegistration.ilstbusEmbassyRegistrationContacts[0].idoBase.contact_sur_name;
                }

                lstparamerters.Add(primaryContactName);
                lstparamerters.Add(abusembassyRegistration.idoBase.registration_ref_no);
                lstparamerters.Add(abusembassyRegistration.idoBase.organization_name);
                lstparamerters.Add(DateTime.Today.ToString("dd MMM yyyy"));
                lstparamerters.Add(Convert.ToString(abusembassyRegistration.ibusWorkflow.ibusWorkflowTemplate.idoBase.total_tat_days));
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lstparamerters;
        }

        ////// embassy - Resend OTP for registration
        ///
        internal static void ResentOTPforembassyRegistration(busEmbassyContacts lbusembassyContacts)
        {
            try
            {
                string email_id = lbusembassyContacts.idoBase.verified_email_id;
                if (string.IsNullOrWhiteSpace(email_id))
                {
                    email_id = lbusembassyContacts.idoBase.contact_mail_id;
                }

                Galaxy.Common.UserInfo aUserInfo = ApplicationWrapper.SetStaticUserInfo();
                List<string> paramerters = GetParametersForEmailForgetPasswordForLogin(lbusembassyContacts);
                EmailWrapper.SendEmailAsync(email_id, paramerters, EmailTemplatesConstants.EmbassyRegistrationResentOTP, aUserInfo);
                //ibusembassyContacts = lbusembassyContacts;
                lbusembassyContacts.idoBase.otp = 0;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        private static List<string> GetParametersForEmailForgetPasswordForLogin(busEmbassyContacts lbusembassyContacts)
        {
            List<string> lstparamerters = new List<string>();
            try
            {
                if (lbusembassyContacts != null && lbusembassyContacts.idoBase != null)
                {
                    lstparamerters.Add(lbusembassyContacts.idoBase.contact_first_name + " " + lbusembassyContacts.idoBase.contact_sur_name);
                    lstparamerters.Add(lbusembassyContacts.idoBase.otp.ToString());

                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lstparamerters;
        }
        internal static void VerifyEmbassyContactEmail(Galaxy.Common.UserInfo aUserInfo, busEmbassyContacts lbusembassyContacts, string email_id)
        {
            try
            {
                List<string> paramerters = GetParametersForEmailToEmbassyContactForApproved(lbusembassyContacts);
                EmailWrapper.SendEmail(email_id, paramerters, "", aUserInfo);
                //ibusEmployerContacts = lbusEmployerContacts;
                lbusembassyContacts.idoBase.otp = 0;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        private static List<string> GetParametersForEmailToEmbassyContactForApproved(busEmbassyContacts abusEmbassyContacts)
        {
            List<string> lstparamerters = new List<string>();
            try
            {
                if (abusEmbassyContacts != null && abusEmbassyContacts.idoBase != null)
                {
                    lstparamerters.Add(abusEmbassyContacts.idoBase.contact_first_name + " " + abusEmbassyContacts.idoBase.contact_sur_name);

                    lstparamerters.Add(abusEmbassyContacts.idoBase.otp.ToString());
                   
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
