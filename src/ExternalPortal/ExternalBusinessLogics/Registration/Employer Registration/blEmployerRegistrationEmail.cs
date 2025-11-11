using ApplicationConstants;
using ApplicationObjects;
using ApplicationUtility;
using DocumentFormat.OpenXml.Spreadsheet;
using Galaxy.BaseModules;
using Galaxy.BaseObjectLogics;
using Galaxy.Common;
using Galaxy.Workflow.Runtime;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserInfo = Galaxy.Common.UserInfo;

namespace ExternalBusinessLogics
{
    public static class blEmployerRegistrationEmail
    {

        /// <summary>
        /// Submit Employer Registration
        /// </summary>
        /// <param name="aUserInfo"></param>
        /// <param name="abusEmployerRegistration"></param>
        internal static void SendEmailToEmployerContactforSubmmission(UserInfo aUserInfo, busEmployerRegistration abusEmployerRegistration)
        {
            try
            {
                busWorkflow lbusWorkflow = new busWorkflow();
                lbusWorkflow = abusEmployerRegistration.ibusWorkflow;
                blEmployerRegistration lblEmployerRegistration = new blEmployerRegistration(abusEmployerRegistration);
                lblEmployerRegistration.LoadEmployerRegistrationChildDetails();
                abusEmployerRegistration.ibusWorkflow = lbusWorkflow;
                List<string> paramerters = GetParametersForEmail(abusEmployerRegistration);

                string Contact_mail = string.Empty;
                string EmployerMai = string.Empty;

                if (abusEmployerRegistration.ilstbusEmployerRegistrationContacts != null && abusEmployerRegistration.ilstbusEmployerRegistrationContacts.Count > 0)
                {
                    Contact_mail = abusEmployerRegistration.ilstbusEmployerRegistrationContacts[0].idoBase.contact_mail_id;
                }
                if (!string.IsNullOrWhiteSpace(abusEmployerRegistration.idoBase.email_id))
                {
                    EmployerMai = abusEmployerRegistration.idoBase.email_id;
                }

                cdoCommunicationTracking lcdoCommunicationTracking = EmailWrapper.SendEmail(Contact_mail, paramerters, EmailTemplatesConstants.EmployerApplicationSubmittedMail, aUserInfo, null, EmployerMai);

                lblEmployerRegistration.InsertEmployerRegistrationEmailHistoryByCommunicationTracking(lcdoCommunicationTracking, aUserInfo, abusEmployerRegistration);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        internal static List<string> GetParametersForEmail(busEmployerRegistration abusEmployerRegistration)
        {
            List<string> lstparamerters = new List<string>();
            try
            {
                // 
                string primaryContactName = "";

                if (abusEmployerRegistration.ilstbusEmployerRegistrationContacts != null && abusEmployerRegistration.ilstbusEmployerRegistrationContacts.Count > 0)
                {
                    primaryContactName = abusEmployerRegistration.ilstbusEmployerRegistrationContacts[0].idoBase.contact_first_name + " " +
                        abusEmployerRegistration.ilstbusEmployerRegistrationContacts[0].idoBase.contact_sur_name;
                }

                lstparamerters.Add(primaryContactName);
                lstparamerters.Add(abusEmployerRegistration.idoBase.registration_ref_no);
                lstparamerters.Add(abusEmployerRegistration.idoBase.organization_name);
                lstparamerters.Add(DateTime.Today.ToString("dd MMM yyyy"));
                lstparamerters.Add(Convert.ToString( abusEmployerRegistration.ibusWorkflow.ibusWorkflowTemplate.idoBase.total_tat_days));
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lstparamerters;
        }

        ////// Employer - Resend OTP for registration
        ///
        internal static void ResentOTPforEmployerRegistration(busEmployerContacts lbusEmployerContacts)
        {
            try
            {
                string email_id = lbusEmployerContacts.idoBase.verified_email_id;

                if(string.IsNullOrWhiteSpace(email_id))
                {
                    email_id = lbusEmployerContacts.idoBase.contact_mail_id;
                }
                Galaxy.Common.UserInfo aUserInfo = ApplicationWrapper.SetStaticUserInfo();
                List<string> paramerters = GetParametersForEmailForgetPasswordForLogin(lbusEmployerContacts);
                EmailWrapper.SendEmailAsync(email_id, paramerters, EmailTemplatesConstants.EmployerRegistrationResentOTP, aUserInfo);
                //ibusEmployerContacts = lbusEmployerContacts;
                lbusEmployerContacts.idoBase.otp = 0;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        private static List<string> GetParametersForEmailForgetPasswordForLogin( busEmployerContacts lbusEmployerContacts)
        {
            List<string> lstparamerters = new List<string>();
            try
            {
                if (lbusEmployerContacts != null && lbusEmployerContacts.idoBase != null)
                {
                    lstparamerters.Add(lbusEmployerContacts.idoBase.contact_first_name + " " + lbusEmployerContacts.idoBase.contact_sur_name);
                    lstparamerters.Add(lbusEmployerContacts.idoBase.otp.ToString());
                    
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lstparamerters;
        }


        internal static void VerifyEmployerContactEmail(Galaxy.Common.UserInfo aUserInfo, busEmployerContacts lbusEmployerContacts, string email_id)
        {
            try
            {
                List<string> paramerters = GetParametersForEmailToEmployerContactForApproved(lbusEmployerContacts);
                EmailWrapper.SendEmail(email_id, paramerters, EmailTemplatesConstants.New_VerifyemailContact, aUserInfo);
                //ibusEmployerContacts = lbusEmployerContacts;
                lbusEmployerContacts.idoBase.otp = 0;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        private static List<string> GetParametersForEmailToEmployerContactForApproved(busEmployerContacts abusEmployerContacts)
        {
            List<string> lstparamerters = new List<string>();
            try
            {
                if (abusEmployerContacts != null && abusEmployerContacts.idoBase != null)
                {
                    lstparamerters.Add(abusEmployerContacts.idoBase.contact_first_name + " " + abusEmployerContacts.idoBase.contact_sur_name);
                    lstparamerters.Add(abusEmployerContacts.idoBase.otp.ToString());
                   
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
