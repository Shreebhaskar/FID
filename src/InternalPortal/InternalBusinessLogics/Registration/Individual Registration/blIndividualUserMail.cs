using ApplicationConstants;
using ApplicationObjects;
using ApplicationUtility;
using DocumentFormat.OpenXml.Spreadsheet;
using Galaxy.BaseModules;
using Galaxy.BaseObjectLogics;
using Galaxy.Common;
using InternalBusinessLogics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UserInfo = Galaxy.Common.UserInfo;

namespace InternalBusinessLogics
{
    public static class blIndividualUserMail
    {
        internal static void SendEmailToUserforPasswordCreation(busIndividualUser ibusIndividualUser)
        {
            try
            {
                UserInfo lUserInfo = ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();

                blIndividualUser lblIndividualUser = new blIndividualUser(ibusIndividualUser);
                busIndividualUser lbusIndividualUser = lblIndividualUser.GenerateOTPAndSaveinIndividualUser(ibusIndividualUser, lUserInfo);

                string email_id = string.Empty;
                if (lbusIndividualUser != null && lbusIndividualUser.idoBase != null)
                {
                    email_id = lbusIndividualUser.idoBase.new_email_id;
                    lUserInfo = ApplicationWrapper.SetStaticUserInfo();
                    List<string> paramerters = GetParametersForEmailToIndividualUser(ibusIndividualUser);
                    string TemplateName = EmailTemplatesConstants.IndividualUserRegistrationResenOTP;
                    
                    cdoCommunicationTracking lcdoCommunicationTracking = EmailWrapper.SendEmail(email_id, paramerters, TemplateName, lUserInfo);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                //throw ex;
            }
        }

        private static List<string> GetParametersForEmailToIndividualUser(busIndividualUser ibusIndividualUser)
        {
            List<string> lstparamerters = new List<string>();
            try
            {
                if (ibusIndividualUser != null && ibusIndividualUser.idoBase != null)
                {
                        //string name = ibusIndividualUser.idoBase.first_name + " " + (ibusIndividualUser.idoBase.middle_name == null ? "" : ibusIndividualUser.idoBase.middle_name) +
                        //ibusIndividualUser.idoBase.last_name;
                        lstparamerters.Add(ibusIndividualUser.idoBase.first_name + " " + (ibusIndividualUser.idoBase.middle_name == null ? "" : ibusIndividualUser.idoBase.middle_name) +
                            ibusIndividualUser.idoBase.last_name);
                        lstparamerters.Add(ibusIndividualUser.idoBase.otp.ToString());
                       
                    
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lstparamerters;
        }

        internal static void ResentSentOTPtoUserforRegistration(busIndividualUser ibusIndividualUser)
        {
            try
            {
                UserInfo lUserInfo = ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();

                blIndividualUser lblIndividualUser = new blIndividualUser(ibusIndividualUser);
                busIndividualUser lbusIndividualUser = lblIndividualUser.GenerateOTPAndSaveinIndividualUser(ibusIndividualUser, lUserInfo);

                string email_id = string.Empty;
                if (lbusIndividualUser != null && lbusIndividualUser.idoBase != null)
                {
                    email_id = lbusIndividualUser.idoBase.new_email_id;
                    lUserInfo = ApplicationWrapper.SetStaticUserInfo();
                    List<string> paramerters = GetParametersForEmailToIndividualUserRESENTOTP(ibusIndividualUser);
                    string TemplateName = EmailTemplatesConstants.IndividualUserRegistrationResenOTP;

                    cdoCommunicationTracking lcdoCommunicationTracking = EmailWrapper.SendEmail(email_id, paramerters, TemplateName, lUserInfo);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                //throw ex;
            }
        }

        private static List<string> GetParametersForEmailToIndividualUserRESENTOTP(busIndividualUser ibusIndividualUser)
        {
            List<string> lstparamerters = new List<string>();
            try
            {
                if (ibusIndividualUser != null && ibusIndividualUser.idoBase != null)
                {
                    //string name = ibusIndividualUser.idoBase.first_name + " " + (ibusIndividualUser.idoBase.middle_name == null ? "" : ibusIndividualUser.idoBase.middle_name) +
                    //ibusIndividualUser.idoBase.last_name;
                    lstparamerters.Add(ibusIndividualUser.idoBase.first_name + " " + (ibusIndividualUser.idoBase.middle_name == null ? "" : ibusIndividualUser.idoBase.middle_name) +
                        ibusIndividualUser.idoBase.last_name);
                    lstparamerters.Add(ibusIndividualUser.idoBase.otp.ToString());


                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lstparamerters;
        }

        internal static void SendTFAOTPViaMail(busIndividualUser abusIndividualUser, UserInfo lUserInfo)
        {
            try
            {
                // UserInfo lUserInfo = ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();

                string email_id = string.Empty;
                if (abusIndividualUser != null && abusIndividualUser.idoBase != null)
                {
                    email_id = abusIndividualUser.idoBase.verified_email_id;
                    lUserInfo = ApplicationWrapper.SetStaticUserInfo();
                    List<string> paramerters = GetParametersForEmailTo2FactorAuthenticationForLogin(abusIndividualUser);
                    string TemplateName = EmailTemplatesConstants.Individual2FSCode;

                    cdoCommunicationTracking lcdoCommunicationTracking = EmailWrapper.SendEmail(email_id, paramerters, TemplateName, lUserInfo);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                //throw ex;
            }
        }

        private static List<string> GetParametersForEmailTo2FactorAuthenticationForLogin(busIndividualUser abusIndividualUser)
        {
            List<string> lstparamerters = new List<string>();
            try
            {
                if (abusIndividualUser != null && abusIndividualUser.idoBase != null)
                {
                    lstparamerters.Add(abusIndividualUser.idoBase.first_name + " " + abusIndividualUser.idoBase.last_name);
                    lstparamerters.Add(abusIndividualUser.idoBase.two_fa_passcode);

                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lstparamerters;
        }

        internal static void ReSendTFAOTPViaMail(busIndividualUser abusIndividualUser, UserInfo lUserInfo)
        {
            try
            {
                // UserInfo lUserInfo = ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();

                string email_id = string.Empty;
                if (abusIndividualUser != null && abusIndividualUser.idoBase != null)
                {
                    email_id = abusIndividualUser.idoBase.verified_email_id;
                    lUserInfo = ApplicationWrapper.SetStaticUserInfo();
                    List<string> paramerters = GetParametersForEmailTo2FactorAuthenticationForLoginResent(abusIndividualUser);
                    string TemplateName = EmailTemplatesConstants.IndividualResent2FSCode;

                    cdoCommunicationTracking lcdoCommunicationTracking = EmailWrapper.SendEmail(email_id, paramerters, TemplateName, lUserInfo);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                //throw ex;
            }
        }

        private static List<string> GetParametersForEmailTo2FactorAuthenticationForLoginResent(busIndividualUser abusIndividualUser)
        {
            List<string> lstparamerters = new List<string>();
            try
            {
                if (abusIndividualUser != null && abusIndividualUser.idoBase != null)
                {
                    lstparamerters.Add(abusIndividualUser.idoBase.first_name + " " + abusIndividualUser.idoBase.last_name);
                    lstparamerters.Add(abusIndividualUser.idoBase.two_fa_passcode);

                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lstparamerters;
        }

        internal static void SentOTPForgetforIndividualPassword(busIndividualUser lbusIndividualUser)
        {
            try
            {
                UserInfo lUserInfo = ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();

                blIndividualUser lblIndividualUser = new blIndividualUser(lbusIndividualUser);
                lbusIndividualUser = lblIndividualUser.GenerateOTPAndSaveinIndividualUser(lbusIndividualUser, lUserInfo);
                string email_id = lbusIndividualUser.idoBase.verified_email_id;
                Galaxy.Common.UserInfo aUserInfo = ApplicationWrapper.SetStaticUserInfo();
                List<string> paramerters = GetParametersForEmailForgetPasswordForLogin(lbusIndividualUser);
                EmailWrapper.SendEmailAsync(email_id, paramerters, EmailTemplatesConstants.SentOTPForgetPasswordIndividual, aUserInfo);
                //ibusEmployerContacts = lbusEmployerContacts;
                lbusIndividualUser.idoBase.otp = 0;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        private static List<string> GetParametersForEmailForgetPasswordForLogin(busIndividualUser lbusIndividualUser)
        {
            List<string> lstparamerters = new List<string>();
            try
            {
                if (lbusIndividualUser != null && lbusIndividualUser.idoBase != null)
                {
                    lstparamerters.Add(lbusIndividualUser.idoBase.first_name + " " + lbusIndividualUser.idoBase.last_name);
                    lstparamerters.Add(lbusIndividualUser.idoBase.otp.ToString());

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
