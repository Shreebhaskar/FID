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
    public class blEmbassyEmail
    {
        internal static void SendTFAOTPViaMail(busEmbassyContacts abusEmbassyContacts, UserInfo lUserInfo)
        {
            try
            {
               // UserInfo lUserInfo = ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();

                string email_id = string.Empty;
                if (abusEmbassyContacts != null && abusEmbassyContacts.idoBase != null)
                {
                    email_id = abusEmbassyContacts.idoBase.verified_email_id;
                    lUserInfo = ApplicationWrapper.SetStaticUserInfo();
                    List<string> paramerters = GetParametersForEmailTo2FactorAuthenticationForLogin(abusEmbassyContacts);
                    string TemplateName = EmailTemplatesConstants.Embassy2FSCode;

                    cdoCommunicationTracking lcdoCommunicationTracking = EmailWrapper.SendEmail(email_id, paramerters, TemplateName, lUserInfo);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                //throw ex;
            }
        }

        private static List<string> GetParametersForEmailTo2FactorAuthenticationForLogin(busEmbassyContacts abusEmbassyContacts)
        {
            List<string> lstparamerters = new List<string>();
            try
            {
                if (abusEmbassyContacts != null && abusEmbassyContacts.idoBase != null)
                {
                    lstparamerters.Add(abusEmbassyContacts.idoBase.contact_first_name + " " + abusEmbassyContacts.idoBase.contact_sur_name);
                    lstparamerters.Add(abusEmbassyContacts.idoBase.two_fa_passcode);
                   
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lstparamerters;
        }

        internal static void ReSendTFAOTPViaMail(busEmbassyContacts abusEmbassyContacts, UserInfo lUserInfo)
        {
            try
            {
                // UserInfo lUserInfo = ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();

                string email_id = string.Empty;
                if (abusEmbassyContacts != null && abusEmbassyContacts.idoBase != null)
                {
                    email_id = abusEmbassyContacts.idoBase.verified_email_id;
                    lUserInfo = ApplicationWrapper.SetStaticUserInfo();
                    List<string> paramerters = GetParametersForEmailTo2FactorAuthenticationForLoginResent(abusEmbassyContacts);
                    string TemplateName = EmailTemplatesConstants.EmbassyResent2FSCode;

                    cdoCommunicationTracking lcdoCommunicationTracking = EmailWrapper.SendEmail(email_id, paramerters, TemplateName, lUserInfo);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                //throw ex;
            }
        }

        private static List<string> GetParametersForEmailTo2FactorAuthenticationForLoginResent(busEmbassyContacts abusEmbassyContacts)
        {
            List<string> lstparamerters = new List<string>();
            try
            {
                if (abusEmbassyContacts != null && abusEmbassyContacts.idoBase != null)
                {
                    lstparamerters.Add(abusEmbassyContacts.idoBase.contact_first_name + " " + abusEmbassyContacts.idoBase.contact_sur_name);
                    lstparamerters.Add(abusEmbassyContacts.idoBase.two_fa_passcode);

                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lstparamerters;
        }
        ////// Embassy - Resend OTP for registration
        ///
        internal static void SentOTPForgetforEmbassyPassword(busEmbassyContacts lbusEmbassyContacts)
        {
            try
            {
                string email_id = lbusEmbassyContacts.idoBase.verified_email_id;
                Galaxy.Common.UserInfo aUserInfo = ApplicationWrapper.SetStaticUserInfo();
                List<string> paramerters = GetParametersForEmailForgetPasswordForLogin(lbusEmbassyContacts);
                EmailWrapper.SendEmailAsync(email_id, paramerters, EmailTemplatesConstants.SentOTPForgetPasswordEmbassy, aUserInfo);
                //ibusEmbassyContacts = lbusEmbassyContacts;
                lbusEmbassyContacts.idoBase.otp = 0;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        private static List<string> GetParametersForEmailForgetPasswordForLogin(busEmbassyContacts lbusEmbassyContacts)
        {
            List<string> lstparamerters = new List<string>();
            try
            {
                if (lbusEmbassyContacts != null && lbusEmbassyContacts.idoBase != null)
                {
                    lstparamerters.Add(lbusEmbassyContacts.idoBase.contact_first_name + " " + lbusEmbassyContacts.idoBase.contact_sur_name);
                    lstparamerters.Add(lbusEmbassyContacts.idoBase.otp.ToString());

                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lstparamerters;
        }

        ///// Embassy user creation
        ///

        internal static void SendEmailToEmbassyContact(busEmbassy lbusEmbassy, busEmbassyContacts abusEmbassyContacts,UserInfo aUserInfo)
        {
            try
            {
                List<string> paramerters = GetParametersForEmailToEmbassyContact(lbusEmbassy, abusEmbassyContacts);
                EmailWrapper.SendEmailAsync(abusEmbassyContacts.idoBase.contact_mail_id, paramerters, EmailTemplatesConstants.New_EmbassyContact, aUserInfo);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        private static List<string> GetParametersForEmailToEmbassyContact(busEmbassy abusEmbassy, busEmbassyContacts abusEmbassyContacts)
        {
            List<string> lstparamerters = new List<string>();
            try
            {
                if (abusEmbassyContacts != null && abusEmbassyContacts.idoBase != null)
                {
                    lstparamerters.Add(abusEmbassyContacts.idoBase.contact_first_name + " " + abusEmbassyContacts.idoBase.contact_sur_name);
                    lstparamerters.Add(GeneratePasswordCreationLinkForEmbassyContact(abusEmbassy, abusEmbassyContacts));
                    lstparamerters.Add(abusEmbassyContacts.idoBase.otp.ToString());

                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lstparamerters;
        }

        private static string GeneratePasswordCreationLinkForEmbassyContact(busEmbassy abusEmbassy, busEmbassyContacts abusEmbassyContacts)
        {
            string link = string.Empty;
            try
            {
                string url = ConfigurationManager.AppSettings["ValidateEmbassyOTPURL"];
                if (!string.IsNullOrWhiteSpace(url))
                {
                    string encrypted_organization_name = AESEncryption.AESEncrypt22(abusEmbassy.idoBase.organization_name);
                    string encrypted_embassy_contact_id = string.Empty;
                    string encrypted_embassy_mail_id = string.Empty;
                    if (abusEmbassyContacts != null && abusEmbassyContacts.idoBase != null)
                    {
                        encrypted_embassy_contact_id = AESEncryption.AESEncrypt22(abusEmbassyContacts.idoBase.embassy_contact_id.ToString());
                        encrypted_embassy_mail_id = AESEncryption.AESEncrypt22(abusEmbassyContacts.idoBase.contact_mail_id);
                    }
                    var uriBuilder = new UriBuilder(url);
                    var query = HttpUtility.ParseQueryString(uriBuilder.Query);
                    query.Add("ReferenceType", encrypted_organization_name);
                    query.Add("ContactId", encrypted_embassy_contact_id);
                    query.Add("MailId", encrypted_embassy_mail_id);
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

        internal static void ResetPasswordforAddedContact(Galaxy.Common.UserInfo aUserInfo, busEmbassyContacts abusEmbassyContacts, string email_id)
        {
            try
            {
                List<string> paramerters = GetParametersForEmailToEmbassyContact(abusEmbassyContacts);
                EmailWrapper.SendEmailAsync(email_id, paramerters, EmailTemplatesConstants.EmbassyContactResetpasswordMail, aUserInfo);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
           
        }

        private static List<string> GetParametersForEmailToEmbassyContact(busEmbassyContacts abusEmbassyContacts)
        {
            List<string> lstparamerters = new List<string>();
            try
            {
                if (abusEmbassyContacts != null && abusEmbassyContacts.idoBase != null)
                {
                    lstparamerters.Add(abusEmbassyContacts.idoBase.contact_first_name + " " + abusEmbassyContacts.idoBase.contact_sur_name);
                    lstparamerters.Add(abusEmbassyContacts.idoBase.otp.ToString());
                    lstparamerters.Add(GeneratePasswordResetLinkForEmbassyContact(abusEmbassyContacts));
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

        private static string GeneratePasswordResetLinkForEmbassyContact(busEmbassyContacts abusEmbassyContacts)
        {
            string link = string.Empty;
            try
            {
                string url = ConfigurationManager.AppSettings["ResetEmbassyOTPURL"];
                if (!string.IsNullOrWhiteSpace(url))
                {
                    string encrypted_reference_type = AESEncryption.AESEncrypt22(MasterConstants.ReferenceType.Employer_Registration);
                    string encrypted_embassy_contact_id = string.Empty;
                    string encrypted_embassy_mail_id = string.Empty;
                    if (abusEmbassyContacts != null && abusEmbassyContacts.idoBase != null)
                    {
                        encrypted_embassy_contact_id = AESEncryption.AESEncrypt22(abusEmbassyContacts.idoBase.embassy_contact_id.ToString());
                        encrypted_embassy_mail_id = AESEncryption.AESEncrypt22(abusEmbassyContacts.idoBase.contact_mail_id);
                    }
                    var uriBuilder = new UriBuilder(url);
                    var query = HttpUtility.ParseQueryString(uriBuilder.Query);
                    query.Add("ReferenceType", encrypted_reference_type);
                    query.Add("ContactId", encrypted_embassy_contact_id);
                    query.Add("MailId", encrypted_embassy_mail_id);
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
