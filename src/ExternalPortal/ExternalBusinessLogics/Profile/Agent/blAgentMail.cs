using ApplicationConstants;
using ApplicationObjects;
using ApplicationUtility;
using Galaxy.BaseModules;
using Galaxy.BaseObjectLogics;
using Galaxy.Common;
using Galaxy.SecurityServices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace ExternalBusinessLogics
{
    public class blAgentMail
    {
        internal static void SendTFAOTPViaMail(busAgentContact abusAgentContact, UserInfo lUserInfo)
        {
            try
            {
                // UserInfo lUserInfo = ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();

                string email_id = string.Empty;
                if (abusAgentContact != null && abusAgentContact.idoBase != null)
                {
                    email_id = abusAgentContact.idoBase.verified_email_id;
                    lUserInfo = ApplicationWrapper.SetStaticUserInfo();
                    List<string> paramerters = GetParametersForEmailTo2FactorAuthenticationForLogin(abusAgentContact);
                    string TemplateName = EmailTemplatesConstants.Agent2FSCode;

                    cdoCommunicationTracking lcdoCommunicationTracking = EmailWrapper.SendEmail(email_id, paramerters, TemplateName, lUserInfo);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                //throw ex;
            }
        }

        private static List<string> GetParametersForEmailTo2FactorAuthenticationForLogin(busAgentContact abusAgentContact)
        {
            List<string> lstparamerters = new List<string>();
            try
            {
                if (abusAgentContact != null && abusAgentContact.idoBase != null)
                {
                    lstparamerters.Add(abusAgentContact.idoBase.contact_first_name + " " + abusAgentContact.idoBase.contact_sur_name);
                    lstparamerters.Add(abusAgentContact.idoBase.two_fa_passcode);

                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lstparamerters;
        }

        internal static void ReSendTFAOTPViaMail(busAgentContact abusAgentContact, UserInfo lUserInfo)
        {
            try
            {
                // UserInfo lUserInfo = ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();

                string email_id = string.Empty;
                if (abusAgentContact != null && abusAgentContact.idoBase != null)
                {
                    email_id = abusAgentContact.idoBase.verified_email_id;
                    lUserInfo = ApplicationWrapper.SetStaticUserInfo();
                    List<string> paramerters = GetParametersForEmailTo2FactorAuthenticationForLoginResent(abusAgentContact);
                    string TemplateName = EmailTemplatesConstants.AgentResent2FSCode;

                    cdoCommunicationTracking lcdoCommunicationTracking = EmailWrapper.SendEmail(email_id, paramerters, TemplateName, lUserInfo);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                //throw ex;
            }
        }

        private static List<string> GetParametersForEmailTo2FactorAuthenticationForLoginResent(busAgentContact abusAgentContact)
        {
            List<string> lstparamerters = new List<string>();
            try
            {
                if (abusAgentContact != null && abusAgentContact.idoBase != null)
                {
                    lstparamerters.Add(abusAgentContact.idoBase.contact_first_name + " " + abusAgentContact.idoBase.contact_sur_name);
                    lstparamerters.Add(abusAgentContact.idoBase.two_fa_passcode);

                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lstparamerters;
        }
        ////// Employer - Resend OTP for registration
        ///
        internal static void SentOTPForgetforAgentPassword(busAgentContact abusAgentContact)
        {
            try
            {
                string email_id = abusAgentContact.idoBase.verified_email_id;
                Galaxy.Common.UserInfo aUserInfo = ApplicationWrapper.SetStaticUserInfo();
                List<string> paramerters = GetParametersForEmailForgetPasswordForLogin(abusAgentContact);
                EmailWrapper.SendEmailAsync(email_id, paramerters, EmailTemplatesConstants.SentOTPForgetPasswordAgent, aUserInfo);
                //ibusEmployerContacts = lbusEmployerContacts;
                abusAgentContact.idoBase.otp = 0;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        private static List<string> GetParametersForEmailForgetPasswordForLogin(busAgentContact abusAgentContact)
        {
            List<string> lstparamerters = new List<string>();
            try
            {
                if (abusAgentContact != null && abusAgentContact.idoBase != null)
                {
                    lstparamerters.Add(abusAgentContact.idoBase.contact_first_name + " " + abusAgentContact.idoBase.contact_sur_name);
                    lstparamerters.Add(abusAgentContact.idoBase.otp.ToString());

                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lstparamerters;
        }

        ///// Employer user creation
        ///

        internal static void SendEmailToAgentContact(busAgent abusAgent, busAgentContact abusAgentContact, UserInfo aUserInfo)
        {
            try
            {
                List<string> paramerters = GetParametersForEmailToAgentContact(abusAgent, abusAgentContact);
                EmailWrapper.SendEmailAsync(abusAgentContact.idoBase.contact_mail_id, paramerters, EmailTemplatesConstants.New_AgentContact, aUserInfo);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        private static List<string> GetParametersForEmailToAgentContact(busAgent abusAgent, busAgentContact abusAgentContact)
        {
            List<string> lstparamerters = new List<string>();
            try
            {
                if (abusAgentContact != null && abusAgentContact.idoBase != null)
                {
                    lstparamerters.Add(abusAgentContact.idoBase.contact_first_name + " " + abusAgentContact.idoBase.contact_sur_name);
                    lstparamerters.Add(GeneratePasswordCreationLinkForAgentContact(abusAgent, abusAgentContact));

                    lstparamerters.Add(abusAgentContact.idoBase.otp.ToString());
                    
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lstparamerters;
        }

        private static string GeneratePasswordCreationLinkForAgentContact(busAgent abusAgent, busAgentContact abusAgentContact)
        {
            string link = string.Empty;
            try
            {
                string url = ConfigurationManager.AppSettings["ValidateAgentOTPURL"];
                if (!string.IsNullOrWhiteSpace(url))
                {
                    string encrypted_organization_name = AESEncryption.AESEncrypt22(abusAgent.idoBase.organization_name);
                    string encrypted_employer_contact_id = string.Empty;
                    string encrypted_employer_mail_id = string.Empty;
                    if (abusAgentContact != null && abusAgentContact.idoBase != null)
                    {
                        encrypted_employer_contact_id = AESEncryption.AESEncrypt22(abusAgentContact.idoBase.agent_contact_id.ToString());
                        encrypted_employer_mail_id = AESEncryption.AESEncrypt22(abusAgentContact.idoBase.contact_mail_id);
                    }
                    var uriBuilder = new UriBuilder(url);
                    var query = HttpUtility.ParseQueryString(uriBuilder.Query);
                    query.Add("OrganizationName", encrypted_organization_name);
                    query.Add("AgentContactId", encrypted_employer_contact_id);
                    query.Add("AgentMailId", encrypted_employer_mail_id);
                    uriBuilder.Query = query.ToString();
                    link = string.Concat(url, uriBuilder.Query);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return link;
        }

        internal static void ResetPasswordforAddedContact(Galaxy.Common.UserInfo aUserInfo, busAgentContact abusAgentContact, string email_id)
        {
            try
            {
                List<string> paramerters = GetParametersForEmailToAgentContact(abusAgentContact);
                EmailWrapper.SendEmailAsync(email_id, paramerters, EmailTemplatesConstants.AgentContactResetpasswordMail, aUserInfo);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }

        }

        private static List<string> GetParametersForEmailToAgentContact(busAgentContact abusAgentContacts)
        {
            List<string> lstparamerters = new List<string>();
            try
            {
                if (abusAgentContacts != null && abusAgentContacts.idoBase != null)
                {
                    lstparamerters.Add(abusAgentContacts.idoBase.contact_first_name + " " + abusAgentContacts.idoBase.contact_sur_name);
                    lstparamerters.Add(abusAgentContacts.idoBase.otp.ToString());
                    lstparamerters.Add(GeneratePasswordResetLinkForAgentContact(abusAgentContacts));
                    string url = ConfigurationManager.AppSettings["ImmiHubURL"];
                    if (!string.IsNullOrEmpty(url))
                    {
                        lstparamerters.Add(url.ToString());
                    }
                    else
                    {
                        lstparamerters.Add(" ");
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lstparamerters;
        }
        private static string GeneratePasswordResetLinkForAgentContact(busAgentContact abusAgentContacts)
        {
            string link = string.Empty;
            try
            {
                string url = ConfigurationManager.AppSettings["ResetAgentOTPURL"];
                if (!string.IsNullOrWhiteSpace(url))
                {
                    string encrypted_reference_type = AESEncryption.AESEncrypt22(MasterConstants.ReferenceType.Agent);
                    //string encrypted_organization_name = AESEncryption.AESEncrypt22(lcdoAgent.organization_name);
                    string encrypted_employer_contact_id = string.Empty;
                    string encrypted_employer_mail_id = string.Empty;
                    if (abusAgentContacts != null && abusAgentContacts.idoBase != null)
                    {
                        encrypted_employer_contact_id = AESEncryption.AESEncrypt22(abusAgentContacts.idoBase.agent_contact_id.ToString());
                        encrypted_employer_mail_id = AESEncryption.AESEncrypt22(abusAgentContacts.idoBase.contact_mail_id);
                    }
                    var uriBuilder = new UriBuilder(url);
                    var query = HttpUtility.ParseQueryString(uriBuilder.Query);
                    query.Add("ReferenceType", encrypted_reference_type);
                    query.Add("ContactId", encrypted_employer_contact_id);
                    query.Add("MailId", encrypted_employer_mail_id);
                    uriBuilder.Query = query.ToString();
                    link = string.Concat(url, uriBuilder.Query);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return link;
        }
    }
}
