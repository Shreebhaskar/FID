using ApplicationConstants;
using ApplicationObjects;
using ApplicationUtility;
using DocumentFormat.OpenXml.Spreadsheet;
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
using UserInfo = Galaxy.Common.UserInfo;

namespace ExternalBusinessLogics
{
    public class blEmployerEmail
    {
        internal static void SendTFAOTPViaMail(busEmployerContacts abusEmployerContacts, UserInfo lUserInfo)
        {
            try
            {
               // UserInfo lUserInfo = ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();

                string email_id = string.Empty;
                if (abusEmployerContacts != null && abusEmployerContacts.idoBase != null)
                {
                    email_id = abusEmployerContacts.idoBase.verified_email_id;
                    lUserInfo = ApplicationWrapper.SetStaticUserInfo();
                    List<string> paramerters = GetParametersForEmailTo2FactorAuthenticationForLogin(abusEmployerContacts);
                    string TemplateName = EmailTemplatesConstants.Employer2FSCode;

                    cdoCommunicationTracking lcdoCommunicationTracking = EmailWrapper.SendEmail(email_id, paramerters, TemplateName, lUserInfo);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                //throw ex;
            }
        }

        private static List<string> GetParametersForEmailTo2FactorAuthenticationForLogin(busEmployerContacts abusEmployerContacts)
        {
            List<string> lstparamerters = new List<string>();
            try
            {
                if (abusEmployerContacts != null && abusEmployerContacts.idoBase != null)
                {
                    lstparamerters.Add(abusEmployerContacts.idoBase.contact_first_name + " " + abusEmployerContacts.idoBase.contact_sur_name);
                    lstparamerters.Add(abusEmployerContacts.idoBase.two_fa_passcode);
                   
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lstparamerters;
        }

        internal static void ReSendTFAOTPViaMail(busEmployerContacts abusEmployerContacts, UserInfo lUserInfo)
        {
            try
            {
                // UserInfo lUserInfo = ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();

                string email_id = string.Empty;
                if (abusEmployerContacts != null && abusEmployerContacts.idoBase != null)
                {
                    email_id = abusEmployerContacts.idoBase.verified_email_id;
                    lUserInfo = ApplicationWrapper.SetStaticUserInfo();
                    List<string> paramerters = GetParametersForEmailTo2FactorAuthenticationForLoginResent(abusEmployerContacts);
                    string TemplateName = EmailTemplatesConstants.EmployerResent2FSCode;

                    cdoCommunicationTracking lcdoCommunicationTracking = EmailWrapper.SendEmail(email_id, paramerters, TemplateName, lUserInfo);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                //throw ex;
            }
        }

        private static List<string> GetParametersForEmailTo2FactorAuthenticationForLoginResent(busEmployerContacts abusEmployerContacts)
        {
            List<string> lstparamerters = new List<string>();
            try
            {
                if (abusEmployerContacts != null && abusEmployerContacts.idoBase != null)
                {
                    lstparamerters.Add(abusEmployerContacts.idoBase.contact_first_name + " " + abusEmployerContacts.idoBase.contact_sur_name);
                    lstparamerters.Add(abusEmployerContacts.idoBase.two_fa_passcode);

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
        internal static void SentOTPForgetforEmployerPassword(busEmployerContacts lbusEmployerContacts)
        {
            try
            {
                string email_id = lbusEmployerContacts.idoBase.verified_email_id;
                Galaxy.Common.UserInfo aUserInfo = ApplicationWrapper.SetStaticUserInfo();
                List<string> paramerters = GetParametersForEmailForgetPasswordForLogin(lbusEmployerContacts);
                EmailWrapper.SendEmailAsync(email_id, paramerters, EmailTemplatesConstants.SentOTPForgetPassword, aUserInfo);
                //ibusEmployerContacts = lbusEmployerContacts;
                lbusEmployerContacts.idoBase.otp = 0;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        private static List<string> GetParametersForEmailForgetPasswordForLogin(busEmployerContacts lbusEmployerContacts)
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

        ///// Employer user creation
        ///

        internal static void SendEmailToEmployerContact(busEmployer lbusEmployer, busEmployerContacts abusEmployerContacts,UserInfo aUserInfo)
        {
            try
            {
                List<string> paramerters = GetParametersForEmailToEmployerContact(lbusEmployer, abusEmployerContacts);
                EmailWrapper.SendEmailAsync(abusEmployerContacts.idoBase.contact_mail_id, paramerters, EmailTemplatesConstants.New_EmployerContact, aUserInfo);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        private static List<string> GetParametersForEmailToEmployerContact(busEmployer abusEmployer, busEmployerContacts abusEmployerContacts)
        {
            List<string> lstparamerters = new List<string>();
            try
            {
                if (abusEmployerContacts != null && abusEmployerContacts.idoBase != null)
                {
                    lstparamerters.Add(abusEmployerContacts.idoBase.contact_first_name + " " + abusEmployerContacts.idoBase.contact_sur_name);
                    lstparamerters.Add(GeneratePasswordCreationLinkForEmployerContact(abusEmployer, abusEmployerContacts));
                    lstparamerters.Add(abusEmployerContacts.idoBase.otp.ToString());

                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lstparamerters;
        }

        private static string GeneratePasswordCreationLinkForEmployerContact(busEmployer abusEmployer, busEmployerContacts abusEmployerContacts)
        {
            string link = string.Empty;
            try
            {
                string url = ConfigurationManager.AppSettings["ValidateEmployerOTPURL"];
                if (!string.IsNullOrWhiteSpace(url))
                {
                    string encrypted_organization_name = AESEncryption.AESEncrypt22(abusEmployer.idoBase.organization_name);
                    string encrypted_employer_contact_id = string.Empty;
                    string encrypted_employer_mail_id = string.Empty;
                    if (abusEmployerContacts != null && abusEmployerContacts.idoBase != null)
                    {
                        encrypted_employer_contact_id = AESEncryption.AESEncrypt22(abusEmployerContacts.idoBase.employer_contact_id.ToString());
                        encrypted_employer_mail_id = AESEncryption.AESEncrypt22(abusEmployerContacts.idoBase.contact_mail_id);
                    }
                    var uriBuilder = new UriBuilder(url);
                    var query = HttpUtility.ParseQueryString(uriBuilder.Query);
                    query.Add("ReferenceType", encrypted_organization_name);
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

        internal static void ResetPasswordforAddedContact(Galaxy.Common.UserInfo aUserInfo, busEmployerContacts abusEmployerContacts, string email_id)
        {
            try
            {
                List<string> paramerters = GetParametersForEmailToEmployerContact(abusEmployerContacts);
                EmailWrapper.SendEmailAsync(email_id, paramerters, EmailTemplatesConstants.EmployerContactResetpasswordMail, aUserInfo);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
           
        }

        private static List<string> GetParametersForEmailToEmployerContact(busEmployerContacts abusEmployerContacts)
        {
            List<string> lstparamerters = new List<string>();
            try
            {
                if (abusEmployerContacts != null && abusEmployerContacts.idoBase != null)
                {
                    lstparamerters.Add(abusEmployerContacts.idoBase.contact_first_name + " " + abusEmployerContacts.idoBase.contact_sur_name);
                    lstparamerters.Add(abusEmployerContacts.idoBase.otp.ToString());
                    lstparamerters.Add(GeneratePasswordResetLinkForEmployerContact(abusEmployerContacts));
                    //string url = ConfigurationManager.AppSettings["ImmiHubURL"];
                    //if (!string.IsNullOrEmpty(url))
                    //{
                    //    lstparamerters.Add(url.ToString());
                    //}
                    //else
                    //{
                    //    lstparamerters.Add(" ");
                    //}
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lstparamerters;
        }

        private static string GeneratePasswordResetLinkForEmployerContact(busEmployerContacts abusEmployerContacts)
        {
            string link = string.Empty;
            try
            {
                string url = ConfigurationManager.AppSettings["ResetEmployerOTPURL"];
                if (!string.IsNullOrWhiteSpace(url))
                {
                    string encrypted_reference_type = AESEncryption.AESEncrypt22(MasterConstants.ReferenceType.Employer);
                    string encrypted_employer_contact_id = string.Empty;
                    string encrypted_employer_mail_id = string.Empty;
                    if (abusEmployerContacts != null && abusEmployerContacts.idoBase != null)
                    {
                        encrypted_employer_contact_id = AESEncryption.AESEncrypt22(abusEmployerContacts.idoBase.employer_contact_id.ToString());
                        encrypted_employer_mail_id = AESEncryption.AESEncrypt22(abusEmployerContacts.idoBase.contact_mail_id);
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
