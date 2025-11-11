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
    public class blAgentRegistrationEmail
    {

        /// <summary>
        /// Submit Agent Registration
        /// </summary>
        /// <param name="aUserInfo"></param>
        /// <param name="abusagentRegistration"></param>
        internal static void SendEmailToagentContactforSubmmission(UserInfo aUserInfo, busAgentRegistration abusagentRegistration)
        {
            try
            {
                busWorkflow lbusWorkflow = new busWorkflow();
                lbusWorkflow = abusagentRegistration.ibusWorkflow;
                blAgentRegistration lblagentRegistration = new blAgentRegistration(abusagentRegistration);
                lblagentRegistration.LoadAgentRegistrationChildDetails();
                abusagentRegistration.ibusWorkflow = lbusWorkflow;
                List<string> paramerters = GetParametersForEmail(abusagentRegistration);

                string Contact_mail = string.Empty;
                string agentMai = string.Empty;

                if (abusagentRegistration.ilstbusAgentRegistrationContact != null && abusagentRegistration.ilstbusAgentRegistrationContact.Count > 0)
                {
                    Contact_mail = abusagentRegistration.ilstbusAgentRegistrationContact[0].idoBase.contact_mail_id;
                }
                if (!string.IsNullOrWhiteSpace(abusagentRegistration.idoBase.email_id))
                {
                    agentMai = abusagentRegistration.idoBase.email_id;
                }

                cdoCommunicationTracking lcdoCommunicationTracking = EmailWrapper.SendEmail(Contact_mail, paramerters, EmailTemplatesConstants.AgentApplicationSubmittedMail, aUserInfo, null, agentMai);

                lblagentRegistration.InsertAgentRegistrationEmailHistoryByCommunicationTracking(lcdoCommunicationTracking, aUserInfo, abusagentRegistration);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        internal static List<string> GetParametersForEmail(busAgentRegistration abusagentRegistration)
        {
            List<string> lstparamerters = new List<string>();
            try
            {
                // 
                string primaryContactName = "";

                if (abusagentRegistration.ilstbusAgentRegistrationContact != null && abusagentRegistration.ilstbusAgentRegistrationContact.Count > 0)
                {
                    primaryContactName = abusagentRegistration.ilstbusAgentRegistrationContact[0].idoBase.contact_first_name + " " +
                        abusagentRegistration.ilstbusAgentRegistrationContact[0].idoBase.contact_sur_name;
                }

                lstparamerters.Add(primaryContactName);
                lstparamerters.Add(abusagentRegistration.idoBase.agent_registration_ref_no);
                lstparamerters.Add(abusagentRegistration.idoBase.organization_name);
                lstparamerters.Add(DateTime.Today.ToString("dd MMM yyyy"));
                lstparamerters.Add(Convert.ToString(abusagentRegistration.ibusWorkflow.ibusWorkflowTemplate.idoBase.total_tat_days));
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lstparamerters;
        }

        ////// agent - Resend OTP for registration
        ///
        internal static void ResentOTPforagentRegistration(busAgentContact lbusagentContacts)
        {
            try
            {
                string email_id = lbusagentContacts.idoBase.verified_email_id;
                if (string.IsNullOrWhiteSpace(email_id))
                {
                    email_id = lbusagentContacts.idoBase.contact_mail_id;
                }

                Galaxy.Common.UserInfo aUserInfo = ApplicationWrapper.SetStaticUserInfo();
                List<string> paramerters = GetParametersForEmailForgetPasswordForLogin(lbusagentContacts);
                EmailWrapper.SendEmailAsync(email_id, paramerters, EmailTemplatesConstants.AgentRegistrationResentOTP, aUserInfo);
                //ibusagentContacts = lbusagentContacts;
                lbusagentContacts.idoBase.otp = 0;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        private static List<string> GetParametersForEmailForgetPasswordForLogin(busAgentContact lbusagentContacts)
        {
            List<string> lstparamerters = new List<string>();
            try
            {
                if (lbusagentContacts != null && lbusagentContacts.idoBase != null)
                {
                    lstparamerters.Add(lbusagentContacts.idoBase.contact_first_name + " " + lbusagentContacts.idoBase.contact_sur_name);
                    lstparamerters.Add(lbusagentContacts.idoBase.otp.ToString());

                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lstparamerters;
        }
        internal static void VerifyAgentContactEmail(Galaxy.Common.UserInfo aUserInfo, busAgentContact lbusagentContacts, string email_id)
        {
            try
            {
                List<string> paramerters = GetParametersForEmailToAgentContactForApproved(lbusagentContacts);
                EmailWrapper.SendEmail(email_id, paramerters, EmailTemplatesConstants.New_AgentVerifyemailContact, aUserInfo);
                //ibusEmployerContacts = lbusEmployerContacts;
                lbusagentContacts.idoBase.otp = 0;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        private static List<string> GetParametersForEmailToAgentContactForApproved(busAgentContact abusAgentContacts)
        {
            List<string> lstparamerters = new List<string>();
            try
            {
                if (abusAgentContacts != null && abusAgentContacts.idoBase != null)
                {
                    lstparamerters.Add(abusAgentContacts.idoBase.contact_first_name + " " + abusAgentContacts.idoBase.contact_sur_name);

                    lstparamerters.Add(abusAgentContacts.idoBase.otp.ToString());
                   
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
