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
    public class blInstitutionEmail
    {
        internal static void SendTFAOTPViaMail(busInstitutionContacts abusInstitutionContacts, UserInfo lUserInfo)
        {
            try
            {
               // UserInfo lUserInfo = ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();

                string email_id = string.Empty;
                if (abusInstitutionContacts != null && abusInstitutionContacts.idoBase != null)
                {
                    email_id = abusInstitutionContacts.idoBase.verified_email_id;
                    lUserInfo = ApplicationWrapper.SetStaticUserInfo();
                    List<string> paramerters = GetParametersForEmailTo2FactorAuthenticationForLogin(abusInstitutionContacts);
                    string TemplateName = EmailTemplatesConstants.Institution2FSCode;

                    cdoCommunicationTracking lcdoCommunicationTracking = EmailWrapper.SendEmail(email_id, paramerters, TemplateName, lUserInfo);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                //throw ex;
            }
        }

        private static List<string> GetParametersForEmailTo2FactorAuthenticationForLogin(busInstitutionContacts abusInstitutionContacts)
        {
            List<string> lstparamerters = new List<string>();
            try
            {
                if (abusInstitutionContacts != null && abusInstitutionContacts.idoBase != null)
                {
                    lstparamerters.Add(abusInstitutionContacts.idoBase.contact_first_name + " " + abusInstitutionContacts.idoBase.contact_sur_name);
                    lstparamerters.Add(abusInstitutionContacts.idoBase.two_fa_passcode);
                   
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lstparamerters;
        }

        internal static void ReSendTFAOTPViaMail(busInstitutionContacts abusInstitutionContacts, UserInfo lUserInfo)
        {
            try
            {
                // UserInfo lUserInfo = ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();

                string email_id = string.Empty;
                if (abusInstitutionContacts != null && abusInstitutionContacts.idoBase != null)
                {
                    email_id = abusInstitutionContacts.idoBase.verified_email_id;
                    lUserInfo = ApplicationWrapper.SetStaticUserInfo();
                    List<string> paramerters = GetParametersForEmailTo2FactorAuthenticationForLoginResent(abusInstitutionContacts);
                    string TemplateName = EmailTemplatesConstants.InstitutionResent2FSCode;

                    cdoCommunicationTracking lcdoCommunicationTracking = EmailWrapper.SendEmail(email_id, paramerters, TemplateName, lUserInfo);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                //throw ex;
            }
        }

        private static List<string> GetParametersForEmailTo2FactorAuthenticationForLoginResent(busInstitutionContacts abusInstitutionContacts)
        {
            List<string> lstparamerters = new List<string>();
            try
            {
                if (abusInstitutionContacts != null && abusInstitutionContacts.idoBase != null)
                {
                    lstparamerters.Add(abusInstitutionContacts.idoBase.contact_first_name + " " + abusInstitutionContacts.idoBase.contact_sur_name);
                    lstparamerters.Add(abusInstitutionContacts.idoBase.two_fa_passcode);

                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lstparamerters;
        }
        ////// Institution - Resend OTP for registration
        ///
        internal static void SentOTPForgetforInstitutionPassword(busInstitutionContacts lbusInstitutionContacts)
        {
            try
            {
                string email_id = lbusInstitutionContacts.idoBase.verified_email_id;
                Galaxy.Common.UserInfo aUserInfo = ApplicationWrapper.SetStaticUserInfo();
                List<string> paramerters = GetParametersForEmailForgetPasswordForLogin(lbusInstitutionContacts);
                EmailWrapper.SendEmailAsync(email_id, paramerters, EmailTemplatesConstants.SentOTPForgetPasswordInstitution, aUserInfo);
                //ibusInstitutionContacts = lbusInstitutionContacts;
                lbusInstitutionContacts.idoBase.otp = 0;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        private static List<string> GetParametersForEmailForgetPasswordForLogin(busInstitutionContacts lbusInstitutionContacts)
        {
            List<string> lstparamerters = new List<string>();
            try
            {
                if (lbusInstitutionContacts != null && lbusInstitutionContacts.idoBase != null)
                {
                    lstparamerters.Add(lbusInstitutionContacts.idoBase.contact_first_name + " " + lbusInstitutionContacts.idoBase.contact_sur_name);
                    lstparamerters.Add(lbusInstitutionContacts.idoBase.otp.ToString());

                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lstparamerters;
        }

        ///// Institution user creation
        ///

        internal static void SendEmailToInstitutionContact(busInstitution lbusInstitution, busInstitutionContacts abusInstitutionContacts,UserInfo aUserInfo)
        {
            try
            {
                List<string> paramerters = GetParametersForEmailToInstitutionContact(lbusInstitution, abusInstitutionContacts);
                EmailWrapper.SendEmailAsync(abusInstitutionContacts.idoBase.contact_mail_id, paramerters, EmailTemplatesConstants.New_InstitutionContact, aUserInfo);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        private static List<string> GetParametersForEmailToInstitutionContact(busInstitution abusInstitution, busInstitutionContacts abusInstitutionContacts)
        {
            List<string> lstparamerters = new List<string>();
            try
            {
                if (abusInstitutionContacts != null && abusInstitutionContacts.idoBase != null)
                {
                    lstparamerters.Add(abusInstitutionContacts.idoBase.contact_first_name + " " + abusInstitutionContacts.idoBase.contact_sur_name);
                    lstparamerters.Add(GeneratePasswordCreationLinkForInstitutionContact(abusInstitution, abusInstitutionContacts));
                    lstparamerters.Add(abusInstitutionContacts.idoBase.otp.ToString());

                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lstparamerters;
        }

        private static string GeneratePasswordCreationLinkForInstitutionContact(busInstitution abusInstitution, busInstitutionContacts abusInstitutionContacts)
        {
            string link = string.Empty;
            try
            {
                string url = ConfigurationManager.AppSettings["ValidateInstitutionOTPURL"];
                if (!string.IsNullOrWhiteSpace(url))
                {
                    string encrypted_organization_name = AESEncryption.AESEncrypt22(abusInstitution.idoBase.organization_name);
                    string encrypted_institution_contact_id = string.Empty;
                    string encrypted_institution_mail_id = string.Empty;
                    if (abusInstitutionContacts != null && abusInstitutionContacts.idoBase != null)
                    {
                        encrypted_institution_contact_id = AESEncryption.AESEncrypt22(abusInstitutionContacts.idoBase.institution_contact_id.ToString());
                        encrypted_institution_mail_id = AESEncryption.AESEncrypt22(abusInstitutionContacts.idoBase.contact_mail_id);
                    }
                    var uriBuilder = new UriBuilder(url);
                    var query = HttpUtility.ParseQueryString(uriBuilder.Query);
                    query.Add("ReferenceType", encrypted_organization_name);
                    query.Add("ContactId", encrypted_institution_contact_id);
                    query.Add("MailId", encrypted_institution_mail_id);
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

        internal static void ResetPasswordforAddedContact(Galaxy.Common.UserInfo aUserInfo, busInstitutionContacts abusInstitutionContacts, string email_id)
        {
            try
            {
                List<string> paramerters = GetParametersForEmailToInstitutionContact(abusInstitutionContacts);
                EmailWrapper.SendEmailAsync(email_id, paramerters, EmailTemplatesConstants.InstitutionContactResetpasswordMail, aUserInfo);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
           
        }

        private static List<string> GetParametersForEmailToInstitutionContact(busInstitutionContacts abusInstitutionContacts)
        {
            List<string> lstparamerters = new List<string>();
            try
            {
                if (abusInstitutionContacts != null && abusInstitutionContacts.idoBase != null)
                {
                    lstparamerters.Add(abusInstitutionContacts.idoBase.contact_first_name + " " + abusInstitutionContacts.idoBase.contact_sur_name);
                    lstparamerters.Add(abusInstitutionContacts.idoBase.otp.ToString());
                    lstparamerters.Add(GeneratePasswordResetLinkForInstitutionContact(abusInstitutionContacts));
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

        private static string GeneratePasswordResetLinkForInstitutionContact(busInstitutionContacts abusInstitutionContacts)
        {
            string link = string.Empty;
            try
            {
                string url = ConfigurationManager.AppSettings["ResetInstitutionOTPURL"];
                if (!string.IsNullOrWhiteSpace(url))
                {
                    string encrypted_reference_type = AESEncryption.AESEncrypt22(MasterConstants.ReferenceType.Employer_Registration);
                    string encrypted_institution_contact_id = string.Empty;
                    string encrypted_institution_mail_id = string.Empty;
                    if (abusInstitutionContacts != null && abusInstitutionContacts.idoBase != null)
                    {
                        encrypted_institution_contact_id = AESEncryption.AESEncrypt22(abusInstitutionContacts.idoBase.institution_contact_id.ToString());
                        encrypted_institution_mail_id = AESEncryption.AESEncrypt22(abusInstitutionContacts.idoBase.contact_mail_id);
                    }
                    var uriBuilder = new UriBuilder(url);
                    var query = HttpUtility.ParseQueryString(uriBuilder.Query);
                    query.Add("ReferenceType", encrypted_reference_type);
                    query.Add("ContactId", encrypted_institution_contact_id);
                    query.Add("MailId", encrypted_institution_mail_id);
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
