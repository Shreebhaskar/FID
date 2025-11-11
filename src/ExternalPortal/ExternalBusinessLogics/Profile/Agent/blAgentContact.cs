using AdminUtility;
using ApplicationConstants;
using ApplicationObjects;
using ApplicationServiceUtility;
using ApplicationUtility;
using ExternalServiceLogics;
using Galaxy.BaseModules;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using Galaxy.DBUtility;
using Galaxy.SecurityServices;
using ITGAdminServiceContract;
using ITGCommonServiceContract;
using Master.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;
using System.Web;

namespace ExternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blAgentContact : blBase
    {
        public blAgentContact(busAgentContact abusAgentContact) : base(abusAgentContact)
        {
            ibusAgentContact = abusAgentContact;
            iDLBase = new dlBase(abusAgentContact.idoBase);
        }

        [DataMember]
        public busAgentContact ibusAgentContact { get; private set; }


        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }

        public void AgentPasswordCreation(List<string> encryption_token)
        {
            try
            {
                if (ibusAgentContact.errorMsgList == null)
                    ibusAgentContact.errorMsgList = new List<uMessage>();
                if (ibusAgentContact.userInfo == null)
                {
                    ibusAgentContact.userInfo = DBInfo.iDBInfo.iUserInfo;
                }
                string new_password = string.Empty;
                string confirm_password = string.Empty;
                if (ibusAgentContact != null && ibusAgentContact.idoBase != null)
                {
                    if (!string.IsNullOrWhiteSpace(ibusAgentContact.idoBase.new_password) && !string.IsNullOrWhiteSpace(ibusAgentContact.idoBase.confirm_password))
                    {
                        new_password = ibusAgentContact.idoBase.new_password;
                        confirm_password = ibusAgentContact.idoBase.confirm_password;
                        if (encryption_token != null && encryption_token.Count == 2)
                        {
                            new_password = AESEncryption.AESDecrypt(new_password, encryption_token);
                            confirm_password = AESEncryption.AESDecrypt(confirm_password, encryption_token);
                        }
                        if (new_password == confirm_password)
                        {
                            ibusAgentContact.idoBase.password = AESEncryption.AESEncrypt22(new_password);
                            ibusAgentContact.idoBase.password_last_changed_date = DateTime.Now;
                            ibusAgentContact.idoBase.verified_email_id = ibusAgentContact.idoBase.contact_mail_id;
                            ibusAgentContact.idoBase.is_locked = MasterConstants.NoConst;
                            ibusAgentContact.idoBase.retry_password_count = 0;
                            if (ibusAgentContact.idoBase.two_fa_enabled == MasterConstants.YesConst)
                            {
                                if (ibusAgentContact.idoBase.two_fa_mode_value == AgentConstants.Agent.two_fa_mode_both)
                                {
                                    ibusAgentContact.idoBase.two_fa_email_id = ibusAgentContact.idoBase.contact_mail_id;
                                    ibusAgentContact.idoBase.two_fa_mobile_no = ibusAgentContact.idoBase.contact_phone_number;
                                }
                                else if (ibusAgentContact.idoBase.two_fa_mode_value == AgentConstants.Agent.two_fa_mode_email)
                                {
                                    ibusAgentContact.idoBase.two_fa_email_id = ibusAgentContact.idoBase.contact_mail_id;
                                }
                                else if (ibusAgentContact.idoBase.two_fa_mode_value == AgentConstants.Agent.two_fa_mode_sms)
                                {
                                    ibusAgentContact.idoBase.two_fa_mobile_no = ibusAgentContact.idoBase.contact_phone_number;
                                }
                            }
                            Save();
                        }
                        else
                        {
                            ibusAgentContact.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1504) });
                        }
                    }
                    else
                    {
                        ibusAgentContact.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1524) });

                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void AuthenticateAgent2FAOTP()
        {
            try
            {
                cdoAgentContact lcdoAgentContact = dlBase.Select<cdoAgentContact>(new string[] { "VERIFIED_EMAIL_ID" }, new string[] { "=" }, new object[]
                   { ibusAgentContact.idoBase.verified_email_id }).FirstOrDefault();

                if (lcdoAgentContact != null)
                {
                    ibusAgentContact.idoBase = lcdoAgentContact;

                    if (ibusAgentContact != null && ibusAgentContact.idoBase.two_fa_enabled == MasterConstants.YesConst)
                    {
                        if (ibusAgentContact.idoBase.two_fa_mode_value == MasterConstants.two_fa_mode_email)
                        {
                            SendTFAOTPViaMail();
                        }
                        else if (ibusAgentContact.idoBase.two_fa_mode_value == MasterConstants.two_fa_mode_sms)
                        {
                            //SendOTPViaSMS(lbusAgentContact);
                        }
                        else
                        {
                            SendTFAOTPViaMail();
                            //SendOTPViaSMS(lbusAgentContact);
                        }
                    }
                    else
                    {
                        SaveLoginAndSendMailConfirmation(true);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void SendOTPViaSMS()
        {
            try
            {

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void SendOTPViaMail()
        {
            try
            {
                GenerateOTPAndSaveinAgentContact();
                string email_id = string.Empty;
                if (ibusAgentContact != null && ibusAgentContact.idoBase != null)
                {
                    email_id = ibusAgentContact.idoBase.verified_email_id;
                    Galaxy.Common.UserInfo aUserInfo = ApplicationWrapper.SetStaticUserInfo();
                    List<string> paramerters = GetParametersForEmailToAgentContactForLogin();
                    cdoCommunicationTracking lcdoCommunicationTracking = EmailWrapper.SendEmail(email_id, paramerters, EmailTemplatesConstants.AgentPrimaryContactApprovedMail, aUserInfo);
                    //InsertAgentRegistrationEmailHistoryByCommunicationTracking(lcdoCommunicationTracking, DBInfo.iDBInfo.iUserInfo, abusAgentRegistration);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private List<string> GetParametersForEmailToAgentContactForLogin()
        {
            List<string> lstparamerters = new List<string>();
            try
            {
                if (ibusAgentContact != null && ibusAgentContact.idoBase != null)
                {
                    lstparamerters.Add(ibusAgentContact.idoBase.contact_first_name + " " + ibusAgentContact.idoBase.contact_sur_name);
                    lstparamerters.Add(ibusAgentContact.idoBase.contact_desingation);
                    lstparamerters.Add(ibusAgentContact.idoBase.contact_desingation);
                    lstparamerters.Add(ibusAgentContact.idoBase.otp.ToString());
                    lstparamerters.Add(ConfigurationManager.AppSettings["ImmiHubURL"]);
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

        private void GenerateOTPAndSaveinAgentContact(bool isForget=false)
        {
            try
            {
                if (ibusAgentContact != null && ibusAgentContact.idoBase != null)
                {
                    string otp = ApplicationWrapper.GetOneTimeOTPNumber();
                    ibusAgentContact.idoBase.otp = Convert.ToInt64(otp);
                    if (!isForget)
                    {
                        ibusAgentContact.idoBase.url_sent_datetime = DateTime.Now;
                    }
                    ibusAgentContact.idoBase.otp_sent_datetime = DateTime.Now;
                    ibusAgentContact.idoBase.otp_verified = MasterConstants.NoConst;
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    blBase lblbase = new blBase(ibusAgentContact);
                    lblbase.Save();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private busAgentContact GenerateOTPAndSaveinAgentContact(busAgentContact abusAgentContacts)
        {
            try
            {
                if (abusAgentContacts != null && abusAgentContacts.idoBase != null)
                {
                    string otp = ApplicationWrapper.GetOneTimeOTPNumber();
                    abusAgentContacts.idoBase.otp = Convert.ToInt64(otp);
                    abusAgentContacts.idoBase.url_sent_datetime = DateTime.Now;
                    abusAgentContacts.idoBase.otp_sent_datetime = DateTime.Now;

                    abusAgentContacts.idoBase.otp_verified = MasterConstants.NoConst;
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    blBase lblbase = new blBase(abusAgentContacts);
                    lblbase.Save();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return abusAgentContacts;
        }

        public void ValidateAgentRegistrationOTP(string otp)
        {
            try
            {
                if (ibusAgentContact.errorMsgList == null)
                    ibusAgentContact.errorMsgList = new List<uMessage>();
                if (ibusAgentContact.userInfo == null)
                {
                    ibusAgentContact.userInfo = DBInfo.iDBInfo.iUserInfo;
                }
                if (ibusAgentContact != null && ibusAgentContact.idoBase != null && ibusAgentContact.idoBase.agent_contact_id > 0)
                {
                    Open();
                    if (!string.IsNullOrWhiteSpace(otp) && ibusAgentContact.idoBase.otp > 0 && ibusAgentContact.idoBase.otp_verified == MasterConstants.NoConst)
                    {
                        if (!OTPExpiredornot(ibusAgentContact.idoBase.otp_sent_datetime))
                        {
                            if (ibusAgentContact.idoBase.otp == Convert.ToInt64(otp))
                            {
                                ibusAgentContact.idoBase.otp_verified = MasterConstants.YesConst;
                               
                                Save();
                            }
                            else
                            {
                                if (ibusAgentContact.errorMsgList == null)
                                    ibusAgentContact.errorMsgList = new List<uMessage>();
                                ibusAgentContact.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1503) });
                            }
                        }
                        else
                        {
                            if (ibusAgentContact.errorMsgList == null)
                                ibusAgentContact.errorMsgList = new List<uMessage>();
                            ibusAgentContact.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1520) });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
        public void VerifyOTPForAgentLogin(String Agent_NO)
        {
            try
            {
                if (ibusAgentContact.errorMsgList == null)
                    ibusAgentContact.errorMsgList = new List<uMessage>();
                if (ibusAgentContact.userInfo == null)
                {
                    ibusAgentContact.userInfo = DBInfo.iDBInfo.iUserInfo;
                }
                if (ibusAgentContact != null && ibusAgentContact.idoBase != null && ibusAgentContact.idoBase.contact_mail_id != null)
                {
                    string Qruery = " Select empc.* from App_Agent em WITH(NOLOCK) left join APP_Agent_CONTACT empc WITH(NOLOCK) on empc.Agent_ID=em.Agent_ID" +
                        " where empc.CONTACT_MAIL_ID=@CONTACT_MAIL_D AND EM.AGENT_NO=@AGENT_NO";

                    busAgentContact lbusAgentContact = dlBase.Select<busAgentContact>(Qruery,
                        new string[] { "@CONTACT_MAIL_D", "@AGENT_NO" },
                        new object[] { ibusAgentContact.idoBase.contact_mail_id, Agent_NO}
                        ).FirstOrDefault();



                    if (!string.IsNullOrWhiteSpace(Convert.ToString(ibusAgentContact.idoBase.temp_otp)) && lbusAgentContact.idoBase.otp > 0 && ibusAgentContact.idoBase.otp_verified == MasterConstants.NoConst)
                    {
                        if (!OTPExpiredornot(lbusAgentContact.idoBase.otp_sent_datetime))
                        {
                            if (lbusAgentContact.idoBase.otp == Convert.ToInt64(Convert.ToString(ibusAgentContact.idoBase.temp_otp)))
                            {
                                ibusAgentContact = lbusAgentContact;
                                ibusAgentContact.idoBase.otp_verified = MasterConstants.YesConst;
                                ibusAgentContact.idoBase.verified_email_id = lbusAgentContact.idoBase.contact_mail_id;
                                ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                                blBase lblBase = new blBase(ibusAgentContact);
                                lblBase.Save();
                            }
                            else
                            {
                                if (ibusAgentContact.errorMsgList == null)
                                    ibusAgentContact.errorMsgList = new List<uMessage>();
                                ibusAgentContact.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1503) });
                            }
                        }
                        else
                        {
                            if (ibusAgentContact.errorMsgList == null)
                                ibusAgentContact.errorMsgList = new List<uMessage>();
                            ibusAgentContact.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1520) });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }


        public string ValidateAgentRegistrationpasswordLinkExpiredorNot()
        {
            string is_expired = MasterConstants.YesConst;
            try
            {
                if (ibusAgentContact != null && ibusAgentContact.idoBase != null && ibusAgentContact.idoBase.agent_contact_id > 0)
                {
                    Open();
                    if (ibusAgentContact.idoBase.url_sent_datetime != null)
                    {
                        double difference = (DateTime.Now - ibusAgentContact.idoBase.url_sent_datetime.Value).TotalMinutes;
                        string meta_data_value = AdminWrapper.GetMetadataValueBasedOnMetadataName(MasterConstants.CommonOTPValidation.Application_Common_Configuration_Id, MasterConstants.CommonOTPValidation.Agent_Common_Configuration_Const, MasterConstants.CommonOTPValidation.Link_Expiry_Minutes_Metadata_Name);
                        if (difference < Convert.ToDouble(meta_data_value))
                        {
                            is_expired = MasterConstants.NoConst;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return is_expired;
        }

        private void SendTFAOTPViaMail()
        {
            try
            {
                GenerateTFAOTPAndSaveinAgentContact();
                string email_id = string.Empty;
                if (ibusAgentContact != null && ibusAgentContact.idoBase != null)
                {
                    //email_id = ibusAgentContact.idoBase.verified_email_id;
                    Galaxy.Common.UserInfo aUserInfo = ApplicationWrapper.SetStaticUserInfo();
                    //List<string> paramerters = GetParametersForEmailTo2FactorAuthenticationForLogin();
                    // EmailWrapper.SendEmailAsync(email_id, paramerters, EmailTemplatesConstants.TwoFActorAuthentication, aUserInfo);
                    //InsertAgentRegistrationEmailHistoryByCommunicationTracking(lcdoCommunicationTracking, DBInfo.iDBInfo.iUserInfo, abusAgentRegistration);

                    blAgentMail.SendTFAOTPViaMail(ibusAgentContact, aUserInfo);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void ReSendTFAOTPViaMail()
        {
            try
            {
                GenerateTFAOTPAndSaveinAgentContact();
                string email_id = string.Empty;
                if (ibusAgentContact != null && ibusAgentContact.idoBase != null)
                {
                    //email_id = ibusAgentContact.idoBase.verified_email_id;
                    Galaxy.Common.UserInfo aUserInfo = ApplicationWrapper.SetStaticUserInfo();
                    //List<string> paramerters = GetParametersForEmailTo2FactorAuthenticationForLogin();
                    // EmailWrapper.SendEmailAsync(email_id, paramerters, EmailTemplatesConstants.TwoFActorAuthentication, aUserInfo);
                    //InsertAgentRegistrationEmailHistoryByCommunicationTracking(lcdoCommunicationTracking, DBInfo.iDBInfo.iUserInfo, abusAgentRegistration);

                    blAgentMail.ReSendTFAOTPViaMail(ibusAgentContact, aUserInfo);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void SendEmailinSecondThread(string email_id, List<string> paramerters, string Templatre, Galaxy.Common.UserInfo aUserInfo)
        {
            try
            {

                // Thread SecondThread = null;
                // SecondThread = new Thread(
                //new ThreadStart(() => EmailWrapper.SendEmail(email_id, paramerters, Templatre, aUserInfo)));
                // SecondThread.IsBackground = true;
                // SecondThread.Start();
                EmailWrapper.SendEmail(email_id, paramerters, Templatre, aUserInfo);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                // throw ex;
            }
        }

        private void GenerateTFAOTPAndSaveinAgentContact()
        {
            try
            {
                if (ibusAgentContact != null && ibusAgentContact.idoBase != null)
                {
                    string otp = ApplicationWrapper.GetOneTimeOTPNumber();
                    ibusAgentContact.idoBase.two_fa_passcode = otp;
                    ibusAgentContact.idoBase.otp_sent_datetime = DateTime.Now;
                    ibusAgentContact.idoBase.two_fa_verified_flag = MasterConstants.NoConst;
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    blBase lblbase = new blBase(ibusAgentContact);
                    lblbase.Save();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        private List<string> GetParametersForEmailTo2FactorAuthenticationForLogin()
        {
            List<string> lstparamerters = new List<string>();
            try
            {
                if (ibusAgentContact != null && ibusAgentContact.idoBase != null)
                {
                    lstparamerters.Add("Agent");
                    lstparamerters.Add(ibusAgentContact.idoBase.contact_first_name + " " + ibusAgentContact.idoBase.contact_sur_name);
                    lstparamerters.Add(ibusAgentContact.idoBase.two_fa_passcode);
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
        internal void Validate2FAContactOTP(string oTP)
        {
            try
            {
                if (ibusAgentContact != null && ibusAgentContact.idoBase.agent_contact_id > 0)
                {
                    Open();

                    if (ibusAgentContact != null && !string.IsNullOrWhiteSpace(oTP) && !string.IsNullOrWhiteSpace(ibusAgentContact.idoBase.two_fa_passcode))
                    {
                        if (!OTPExpiredornot(ibusAgentContact.idoBase.otp_sent_datetime))
                        {
                            if (oTP == ibusAgentContact.idoBase.two_fa_passcode)
                            {
                                SaveLoginAndSendMailConfirmation(true);
                            }
                            else
                            {
                                ibusAgentContact.errorMsgList = new List<uMessage>();
                                ibusAgentContact.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1503) });
                            }
                        }
                        else
                        {
                            ibusAgentContact.errorMsgList = new List<uMessage>();
                            ibusAgentContact.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1521) });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void SaveLoginAndSendMailConfirmation(bool is_mailSend=false)
        {
            try
            {
                if (is_mailSend)
                {
                    SendMailForSuccessfullLogin();
                    ibusAgentContact.idoBase.last_login_datetime = ibusAgentContact.idoBase.current_login_datetime;
                    ibusAgentContact.idoBase.current_login_datetime = DateTime.Now;
                    ibusAgentContact.idoBase.two_fa_verified_flag = MasterConstants.YesConst;
                    ibusAgentContact.idoBase.retry_password_count = 0;
                    ibusAgentContact.idoBase.is_locked = MasterConstants.NoConst;
                    //ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    blBase lBase = new blBase(ibusAgentContact);
                    lBase.Save();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }

        }

        public void SentOTPforFogetPassword(string AgentNo, string EmailId)
        {
            busAgentContact lbusAgentContact = new busAgentContact();
            try
            {
                string Qruery = @"select ca.*from APP_AGENT_CONTACT CA with(nolock) join APP_AGENT em with(nolock) on em.AGENT_ID = ca.AGENT_ID 
                        where em.AGENT_NO = @AGENT_NO and ca.VERIFIED_EMAIL_ID = @VERIFIED_EMAIL_ID";

                lbusAgentContact = dlBase.Select<busAgentContact>(Qruery,
                    new string[] { "@AGENT_NO", "@VERIFIED_EMAIL_ID" },
                    new object[] { AgentNo, EmailId }
                    ).FirstOrDefault();

                if (lbusAgentContact != null && lbusAgentContact.idoBase.agent_contact_id > 0)
                {
                    ibusAgentContact.idoBase = lbusAgentContact.idoBase.DeepClone();
                    GenerateOTPAndSaveinAgentContact(true);
                    busAgent lbusAgent = new busAgent();
                    lbusAgent.idoBase.employer_id = lbusAgentContact.idoBase.agent_id;
                    new blAgent(lbusAgent).Open();
                    string email_id = string.Empty;
                    if (ibusAgentContact != null && ibusAgentContact.idoBase != null)
                    {
                        //email_id = ibusAgentContact.idoBase.verified_email_id;
                        Galaxy.Common.UserInfo aUserInfo = ApplicationWrapper.SetStaticUserInfo();
                        //List<string> paramerters = GetParametersForEmailForgetPasswordForLogin(lbusAgent.idoBase.organization_name,"Agent");
                        //EmailWrapper.SendEmailAsync(email_id, paramerters, EmailTemplatesConstants.LoginForgetPassword, aUserInfo);
                        //ibusAgentContact = lbusAgentContact;

                        blAgentMail.SentOTPForgetforAgentPassword(ibusAgentContact);
                        ibusAgentContact.idoBase.otp = 0;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private List<string> GetParametersForEmailForgetPasswordForLogin(string OrganizationNAme, string paramFor = "")
        {
            List<string> lstparamerters = new List<string>();
            try
            {
                if (ibusAgentContact != null && ibusAgentContact.idoBase != null)
                {
                    lstparamerters.Add(ibusAgentContact.idoBase.contact_first_name + " " + ibusAgentContact.idoBase.contact_sur_name);
                    lstparamerters.Add(OrganizationNAme);
                    lstparamerters.Add(paramFor);
                    lstparamerters.Add(ibusAgentContact.idoBase.otp.ToString());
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

        public void ValidateForgetPasswordOTP(string otp)
        {
            try
            {
                if (ibusAgentContact != null && ibusAgentContact.idoBase.agent_contact_id > 0)
                {
                    Open();

                    if (!string.IsNullOrWhiteSpace(otp) && ibusAgentContact.idoBase.otp > 0 && ibusAgentContact.idoBase.otp_verified == MasterConstants.NoConst)
                    {
                        if (!OTPExpiredornot(ibusAgentContact.idoBase.otp_sent_datetime))
                        {
                            if (ibusAgentContact.idoBase.otp == Convert.ToInt64(otp))
                            {
                                ibusAgentContact.idoBase.retry_password_count = 0;
                                ibusAgentContact.idoBase.is_locked = MasterConstants.NoConst;
                                ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                                blBase lBase = new blBase(ibusAgentContact);
                                lBase.Save();
                            }
                            else
                            {
                                ibusAgentContact.errorMsgList = new List<uMessage>();
                                ibusAgentContact.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1503) });
                            }
                        }
                        else
                        {
                            ibusAgentContact.errorMsgList = new List<uMessage>();
                            ibusAgentContact.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1520) });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void ResentOTPforAgent(long data)
        {
            try
            {
                if (data > 0)
                {
                    ibusAgentContact.idoBase.agent_contact_id = data;
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    blBase lblbase = new blBase(ibusAgentContact);
                    lblbase.Open();
                    if (ibusAgentContact != null && ibusAgentContact.idoBase.agent_contact_id > 0)
                    {
                        GenerateOTPAndSaveinAgentContact(true);
                        //busAgent lbusAgent = new busAgent();
                        //lbusAgent.idoBase.employer_id = ibusAgentContact.idoBase.agent_id;
                        //new blAgent(lbusAgent).Open();
                        //string email_id = string.Empty;
                        if (ibusAgentContact != null && ibusAgentContact.idoBase != null)
                        {
                            //email_id = ibusAgentContact.idoBase.verified_email_id;
                            //Galaxy.Common.UserInfo aUserInfo = ApplicationWrapper.SetStaticUserInfo();
                            //List<string> paramerters = GetParametersForEmailForgetPasswordForLogin(lbusAgent.idoBase.organization_name, "OTP for Agent Contact Registration");
                            //EmailWrapper.SendEmailAsync(email_id, paramerters, EmailTemplatesConstants.ReSentOTPor2FACODE, aUserInfo);
                            blAgentRegistrationEmail.ResentOTPforagentRegistration(ibusAgentContact);
                        }
                    }
                }


            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
        public void ResentOTPforAgentContactLogin(string Employer_no)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(ibusAgentContact.idoBase.contact_mail_id))
                {

                    cdoAgentContact lcdoAgentContact = dlBase.Select<cdoAgentContact>(new string[] { "CONTACT_MAIL_ID" }, new string[] { "=" }, new object[] { ibusAgentContact.idoBase.contact_mail_id }).ToList().FirstOrDefault();

                    if (lcdoAgentContact != null && lcdoAgentContact.agent_contact_id > 0)
                    {
                        ibusAgentContact.idoBase = lcdoAgentContact;
                        GenerateOTPAndSaveinAgentContact(true);
                        busAgent lbusAgent = new busAgent();
                        lbusAgent.idoBase.agent_id = lcdoAgentContact.agent_id;
                        new blAgent(lbusAgent).Open();
                        string email_id = string.Empty;
                        if (ibusAgentContact != null && ibusAgentContact.idoBase != null)
                        {
                            email_id = lcdoAgentContact.contact_mail_id;
                            Galaxy.Common.UserInfo aUserInfo = ApplicationWrapper.SetStaticUserInfo();
                            List<string> paramerters = GetParametersForEmailForgetPasswordForLogin(lbusAgent.idoBase.organization_name, "OTP for Agent Contact Registration");
                            EmailWrapper.SendEmailAsync(email_id, paramerters, EmailTemplatesConstants.ReSentOTPor2FACODE, aUserInfo);
                        }
                    }
                }


            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void ResentCodeforAgent2FA(long data)
        {
            try
            {
                if (data > 0)
                {
                    ibusAgentContact.idoBase.agent_contact_id = data;
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    blBase lblbase = new blBase(ibusAgentContact);
                    lblbase.Open();
                    if (ibusAgentContact != null && ibusAgentContact.idoBase.agent_contact_id > 0)
                    {
                        if (ibusAgentContact.idoBase.two_fa_mode_value == MasterConstants.two_fa_mode_email)
                        {
                            ReSendTFAOTPViaMail();
                        }
                        else if (ibusAgentContact.idoBase.two_fa_mode_value == MasterConstants.two_fa_mode_sms)
                        {
                            //SendOTPViaSMS(lbusAgentContact);
                        }
                        else
                        {
                            ReSendTFAOTPViaMail();
                            //SendOTPViaSMS(lbusAgentContact);
                        }
                    }
                }


            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void OpenAgentContact()
        {
            try
            {
                if (ibusAgentContact?.idoBase?.agent_contact_id > 0)
                {
                    Open();
                    ibusAgentContact.ientAddress = LoadAddress(ibusAgentContact.idoBase.address_id);
                    ibusAgentContact.ientPhotoFile = LoadPhototFile(ibusAgentContact.idoBase.photo_file_id);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private entPhotoFile LoadPhototFile(long? photo_file_id)
        {
            entPhotoFile lentPhotoFile = new entPhotoFile();
            try
            {
                if (photo_file_id > 0)
                {
                    PortalRegistrationLogic lPortalRegistrationLogic = new PortalRegistrationLogic();
                    lentPhotoFile = lPortalRegistrationLogic.OpenPortalPhotoFile(photo_file_id);
                }
                return lentPhotoFile;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public entAddress LoadAddress(long addressid)
        {
            entAddress lentAddress = new entAddress();
            try
            {
                if (addressid > 0)
                {
                    PortalRegistrationLogic lPortalRegistrationLogic = new PortalRegistrationLogic();
                    lentAddress = lPortalRegistrationLogic.OpenAddress(addressid);
                }
                return lentAddress;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void CreateNewAgentContact()
        {
            try
            {
                ibusAgentContact.idoBase.effective_date = DateTime.Today;
                ibusAgentContact.idoBase.status_value = MasterConstants.common.ActiveStatus;
                ibusAgentContact.ientAddress = new srvMasterServiceUtility().CreateNewAddress();
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

       

        public void SaveAgentContact()
        {
            try
            {
                if (ibusAgentContact != null && ibusAgentContact.idoBase != null)
                {
                    ValidateAgentContactSave();
                    if (ibusAgentContact.errorMsgList == null || ibusAgentContact.errorMsgList.Count == 0)
                    {
                        //Save();
                        if (ibusAgentContact.ientAddress != null)
                        {
                            PortalRegistrationLogic lExternalServiceLogics = new PortalRegistrationLogic();
                            ibusAgentContact.ientAddress.ReferenceTypeValue = MasterConstants.ReferenceType.Employer;
                            ibusAgentContact.ientAddress.ReferenceId = ibusAgentContact.idoBase.agent_contact_id;
                            ibusAgentContact.ientAddress = lExternalServiceLogics.SavePortalAddress(ibusAgentContact.ientAddress);
                            if (ibusAgentContact.ientAddress != null && ibusAgentContact.ientAddress.AddressId > 0 && ibusAgentContact.ientAddress.UpdateSeq == 0)
                            {
                                if (ibusAgentContact.idoBase.address_id == 0)
                                {
                                    ibusAgentContact.idoBase.address_id = ibusAgentContact.ientAddress.AddressId;
                                    
                                }
                            }
                          
                        }
                        if (ibusAgentContact != null && ibusAgentContact.idoBase != null &&
                    //ibusAgentContact.idoBase.agent_contact_id > 0 &&
                    ibusAgentContact.ientPhotoFile != null)
                        {
                            blEmployerContactsPhotoFile lblEmployerContactsPhotoFile = new blEmployerContactsPhotoFile(ibusAgentContact.ientPhotoFile);
                            ibusAgentContact.ientPhotoFile = lblEmployerContactsPhotoFile.SaveAndWritePhotoFile(ibusAgentContact.idoBase.agent_contact_id, ibusAgentContact.ientPhotoFile.PhotoFileId);

                            if (ibusAgentContact.ientPhotoFile != null &&
                                ibusAgentContact.ientPhotoFile.PhotoFileId > 0)
                            {
                                ibusAgentContact.idoBase.photo_file_id = ibusAgentContact.ientPhotoFile.PhotoFileId;
                                ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                                blBase lblBase = new blBase(ibusAgentContact);
                                //lblBase.Save();
                            }
                        }
                        Save();
                        if (ibusAgentContact.idoBase.update_seq <= 1)
                        {
                            SendEmailToAgentContactInThread();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
        private void CheckIfOnlyOneAdminAdded()
        {
            try
            {
                if (ibusAgentContact.idoBase.contact_type_value == MasterConstants.common.Contact_Type_Admin)
                {
                    cdoAgentContact lcdoAgentContact = dlBase.Select<cdoAgentContact>(new string[] { "AGENT_CONTACT_ID", "AGENT_ID", "CONTACT_TYPE_VALUE" }, new string[] { "!=", "=", "=" }, new object[] { ibusAgentContact.idoBase.agent_contact_id, ibusAgentContact.idoBase.agent_id, ibusAgentContact.idoBase.contact_type_value }).ToList().FirstOrDefault();
                    if (lcdoAgentContact != null)
                    {
                        ibusAgentContact.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(2020) });
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }


        private void SendEmailToAgentContactInThread()
        {
            try
            {
                Thread SecondThread = null;
                SecondThread = new Thread(
               new ThreadStart(() => SendEmailToAgentContact(ibusAgentContact.userInfo, ibusAgentContact)));
                SecondThread.IsBackground = true;
                SecondThread.Start();
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void SendEmailToAgentContact(Galaxy.Common.UserInfo aUserInfo, busAgentContact abusAgentContact)
        {
            try
            {
                abusAgentContact = GenerateOTPAndSaveinAgentContact(abusAgentContact);
                string email_id = string.Empty;
                if (abusAgentContact != null && abusAgentContact.idoBase != null && abusAgentContact.idoBase.agent_id > 0 && abusAgentContact.idoBase.agent_contact_id > 0)
                {
                    email_id = abusAgentContact.idoBase.contact_mail_id;
                    busAgent lbusAgent = new busAgent();
                    lbusAgent.idoBase.agent_id = abusAgentContact.idoBase.agent_id;
                    aUserInfo = ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();

                    blAgentMail.SendEmailToAgentContact(lbusAgent, abusAgentContact, aUserInfo);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        private List<string> GetParametersForEmailToAgentContact(busAgent abusAgent, busAgentContact abusAgentContact)
        {
            List<string> lstparamerters = new List<string>();
            try
            {
                if (abusAgentContact != null && abusAgentContact.idoBase != null)
                {
                    lstparamerters.Add(abusAgentContact.idoBase.contact_first_name + " " + abusAgentContact.idoBase.contact_sur_name);
                    lstparamerters.Add(abusAgent.idoBase.organization_name);
                    lstparamerters.Add(abusAgent.idoBase.agent_no);
                    lstparamerters.Add(abusAgentContact.idoBase.otp.ToString());
                    lstparamerters.Add(GeneratePasswordCreationLinkForAgentContact(abusAgent, abusAgentContact));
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

        private string GeneratePasswordCreationLinkForAgentContact(busAgent abusAgent, busAgentContact abusAgentContact)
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

        private void ValidateAgentContactSave()
        {
            try
            {
                if (ibusAgentContact.errorMsgList == null)
                {
                    ibusAgentContact.errorMsgList = new List<uMessage>();
                    if (string.IsNullOrWhiteSpace(ibusAgentContact.idoBase.contact_first_name) )
                    {
                        ibusAgentContact.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(2512) });
                    }
                    else if (string.IsNullOrWhiteSpace(ibusAgentContact.idoBase.contact_sur_name))
                    {
                        ibusAgentContact.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(2513) });
                    }
                    else if (string.IsNullOrWhiteSpace(ibusAgentContact.idoBase.contact_mail_id))
                    {
                        ibusAgentContact.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(2514) });

                    }
                    else if (string.IsNullOrWhiteSpace(ibusAgentContact.idoBase.contact_phone_number))
                    {
                        ibusAgentContact.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(2515) });
                    }
                    else if (string.IsNullOrWhiteSpace(ibusAgentContact.idoBase.contact_desingation))
                    {
                        ibusAgentContact.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(2516) });
                    }                  
                }
                CheckIfAgentContactEmailIdAlreadyExists();
                //FIDRequestrackerPoints 108
              //  CheckIfAgentContactPhoneNumberAlreadyExists();
                //CheckIfOnlyOneAdminAdded();
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void CheckIfAgentContactPhoneNumberAlreadyExists()
        {
            try
            {
                cdoAgentContact lcdoAgentContact = dlBase.Select<cdoAgentContact>(new string[] { "AGENT_CONTACT_ID", "CONTACT_PHONE_NUMBER" }, new string[] { "!=", "=" }, new object[] { ibusAgentContact.idoBase.agent_contact_id, ibusAgentContact.idoBase.contact_phone_number }).ToList().FirstOrDefault();
                if (lcdoAgentContact != null)
                {
                    ibusAgentContact.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(2010) });
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void CheckIfAgentContactEmailIdAlreadyExists()
        {
            try
            {
                cdoAgentContact lcdoAgentContact = dlBase.Select<cdoAgentContact>(new string[] { "AGENT_ID", "CONTACT_MAIL_ID", "AGENT_CONTACT_ID" }, new string[] { "=", "=","!=" }, new object[] { ibusAgentContact.idoBase.agent_id, ibusAgentContact.idoBase.contact_mail_id, ibusAgentContact.idoBase.agent_contact_id }).ToList().FirstOrDefault();
                if (lcdoAgentContact != null)
                {
                    ibusAgentContact.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(2511) });
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void UploadContactPhoto()
        {
            try
            {

                ibusAgentContact.errorMsgList = new List<uMessage>();
                if (ibusAgentContact != null && ibusAgentContact.idoBase != null &&
                    ibusAgentContact.idoBase.agent_contact_id > 0 &&
                    ibusAgentContact.ientPhotoFile != null)
                {
                    ibusAgentContact.ientPhotoFile = ApplicationWrapper.SaveAndWritePhotoFile(ibusAgentContact.idoBase.agent_contact_id, ibusAgentContact.ientPhotoFile, ibusAgentContact.ientPhotoFile.PhotoFileId);

                    if (ibusAgentContact.ientPhotoFile != null &&
                        ibusAgentContact.ientPhotoFile.PhotoFileId > 0)
                    {
                        ibusAgentContact.idoBase.photo_file_id = ibusAgentContact.ientPhotoFile.PhotoFileId;
                        ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                        blBase lblBase = new blBase(ibusAgentContact);
                        lblBase.Save();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void SendOTPToAgentConatctNo()
        {
            try
            {

                string otp = ApplicationWrapper.GetOneTimeOTPNumber();
                ibusAgentContact.idoBase.otp = Convert.ToInt64(otp);
                ibusAgentContact.idoBase.otp_sent_datetime = DateTime.Now;
                ibusAgentContact.idoBase.otp_verified = MasterConstants.NoConst;
                Save();
                //SendMessagetoAgentContactNo

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void VerifyOTPforAgentContactNO()
        {
            try
            {
                if (ibusAgentContact.idoBase.agent_contact_id > 0)
                {
                    Open();
                    if (ibusAgentContact.errorMsgList == null)
                    {
                        ibusAgentContact.errorMsgList = new List<uMessage>();
                    }

                    // Initialize user info if null
                    if (ibusAgentContact.userInfo == null)
                    {
                        ibusAgentContact.userInfo = DBInfo.iDBInfo.iUserInfo;
                    }


                    if (ibusAgentContact != null &&
                        ibusAgentContact.idoBase != null &&
                        ibusAgentContact.idoBase.temp_otp != null)
                    {
                        // Check if the OTP is correct and has not been verified yet
                        if (ibusAgentContact.idoBase.otp > 0 &&
                            ibusAgentContact.idoBase.otp_verified == MasterConstants.NoConst)
                        {
                            if (!OTPExpiredornot(ibusAgentContact.idoBase.otp_sent_datetime))
                            {
                                if (ibusAgentContact.idoBase.otp == ibusAgentContact.idoBase.temp_otp)
                                {
                                    // Mark OTP as verified
                                    ibusAgentContact.idoBase.otp_verified = MasterConstants.YesConst;
                                    ibusAgentContact.idoBase.verified_mobile_no = ibusAgentContact.idoBase.contact_phone_number;
                                    Save();
                                }
                                else
                                {
                                    // Add error message for incorrect OTP
                                    ibusAgentContact.errorMsgList.Add(new uMessage()
                                    {
                                        errorMsgType = messageType.Error,
                                        errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1503)
                                    });
                                }
                            }
                            else
                            {
                                // Add error message for incorrect OTP
                                ibusAgentContact.errorMsgList.Add(new uMessage()
                                {
                                    errorMsgType = messageType.Error,
                                    errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1520)
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {

                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }

        public void ChangePasswordForAgentContact(List<string> encryption_token)
        {
            try
            {

                if (ibusAgentContact.errorMsgList == null)
                {
                    ibusAgentContact.errorMsgList = new List<uMessage>();
                }

                // Initialize user info if null
                if (ibusAgentContact.userInfo == null)
                {
                    ibusAgentContact.userInfo = DBInfo.iDBInfo.iUserInfo;
                }

                // Variables for new and confirm passwords
                string current_password = string.Empty;
                string new_password = string.Empty;
                string confirm_password = string.Empty;

                if (ibusAgentContact != null && ibusAgentContact.idoBase != null)
                {
                    // Check if the current, new, and confirm passwords are not empty
                    if (!string.IsNullOrWhiteSpace(ibusAgentContact.idoBase.current_password) &&
                        !string.IsNullOrWhiteSpace(ibusAgentContact.idoBase.new_password) &&
                        !string.IsNullOrWhiteSpace(ibusAgentContact.idoBase.confirm_password))
                    {
                        current_password = ibusAgentContact.idoBase.current_password;
                        new_password = ibusAgentContact.idoBase.new_password;
                        confirm_password = ibusAgentContact.idoBase.confirm_password;

                        if (encryption_token != null && encryption_token.Count == 2)
                        {
                            current_password = AESEncryption.AESDecrypt(current_password, encryption_token);
                            new_password = AESEncryption.AESDecrypt(new_password, encryption_token);
                            confirm_password = AESEncryption.AESDecrypt(confirm_password, encryption_token);
                        }

                        // Verify the current password
                        string storedPassword = AESEncryption.AESDecrypt22(ibusAgentContact.idoBase.password);
                        if (storedPassword == current_password)
                        {
                            // Check if the new password and confirm password match
                            if (new_password == confirm_password)
                            {
                                // Encrypt and save the new password
                                ibusAgentContact.idoBase.password = AESEncryption.AESEncrypt22(new_password);
                                ibusAgentContact.idoBase.password_last_changed_date = DateTime.Now;
                                Save();
                            }
                            else
                            {
                                // Add error message for password mismatch
                                ibusAgentContact.errorMsgList.Add(new uMessage()
                                {
                                    errorMsgType = messageType.Error,
                                    errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1504)
                                });
                            }
                        }
                        else
                        {
                            // string errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1518);

                            ibusAgentContact.errorMsgList.Add(new uMessage()
                            {
                                errorMsgType = messageType.Error,
                                errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1518)
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {

                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }

        public void ResetPasswordForAgentcontacts()
        {
            try
            {

                if (ibusAgentContact != null)
                {
                    SendEmailToAgentContactForRestPassword(ibusAgentContact.userInfo, ibusAgentContact);
                    ibusAgentContact.infoMessge = new uMessage();
                    ibusAgentContact.infoMessge.errorMsg = "Reset link has been sent to the Email of the Agent Contact.";
                }


            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }

        public void SendEmailToAgentContactForRestPassword(Galaxy.Common.UserInfo aUserInfo, busAgentContact abusAgentContacts)
        {
            try
            {
                abusAgentContacts = GenerateOTPAndSaveinAgentContact(abusAgentContacts);
                string email_id = string.Empty;
                if (abusAgentContacts != null && abusAgentContacts.idoBase != null)
                {
                    email_id = abusAgentContacts.idoBase.contact_mail_id;
                    aUserInfo = ApplicationWrapper.SetStaticUserInfo();
                    //List<string> paramerters = GetParametersForEmailToAgentContact(abusAgentContacts);
                    //EmailWrapper.SendEmail(email_id, paramerters, EmailTemplatesConstants.AgentContactResetpasswordMail, aUserInfo);
                    //InsertAgentRegistrationEmailHistoryByCommunicationTracking(lcdoCommunicationTracking, aUserInfo, aAgentContacts);

                    blAgentMail.ResetPasswordforAddedContact(aUserInfo, abusAgentContacts, email_id);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }

        }

        private List<string> GetParametersForEmailToAgentContact(busAgentContact abusAgentContacts)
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
        private string GeneratePasswordResetLinkForAgentContact(busAgentContact abusAgentContacts)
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

        private bool OTPExpiredornot(DateTime? otp_sent_datetime)
        {
            try
            {
                if (otp_sent_datetime != null)
                {
                    entIntStringData lentIntStringData = new entIntStringData();
                    lentIntStringData.Data1 = MasterConstants.CommonOTPValidation.Application_Common_Configuration_Id;
                    lentIntStringData.Data2 = MasterConstants.CommonOTPValidation.Agent_Common_Configuration_Const;
                    entConfigMetaDataList lentConfigMetaDataList = AdminWrapper.GetMetadatasUsingConfigIdAndConfigConst(lentIntStringData);
                    // Console.WriteLine(1);
                    if (lentConfigMetaDataList != null && lentConfigMetaDataList.IlistentConfigMetaData != null && lentConfigMetaDataList.IlistentConfigMetaData.Count > 0)
                    {
                        // Console.WriteLine(2);
                        entConfigMetaData lentConfigMetaData = lentConfigMetaDataList.IlistentConfigMetaData.Where(x => x.MetaDataName == MasterConstants.CommonOTPValidation.OTP_Expiry_Minutes_Metadata_Name).FirstOrDefault();

                        if (lentConfigMetaData != null && lentConfigMetaData.ConfigMetaDataId > 0)
                        {
                            long expiryMinutes = 0;
                            long.TryParse(lentConfigMetaData.MetaDataValue, out expiryMinutes);

                            if (expiryMinutes > 0)
                            {
                                DateTime AddedExiry = otp_sent_datetime.Value.AddMinutes(expiryMinutes);

                                if (DateTime.Now > AddedExiry)
                                {
                                    return true;
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return false;
        }
        public void ResendLinkForAgentContact()
        {
            try
            {
                this.Open();
                if (ibusAgentContact != null)
                {
                    Thread SecondThread = null;
                    SecondThread = new Thread(
                   new ThreadStart(() => SendEmailToAgentContactForResetPassword(ibusAgentContact.userInfo, ibusAgentContact)));
                    SecondThread.IsBackground = true;
                    SecondThread.Start();
                }


            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }
        public void SendEmailToAgentContactForResetPassword(Galaxy.Common.UserInfo aUserInfo, busAgentContact abusAgentContact)
        {
            try
            {
                abusAgentContact = GenerateOTPAndSaveinEmployerContacts(abusAgentContact);
                string email_id = string.Empty;
                if (abusAgentContact != null && abusAgentContact.idoBase != null)
                {
                    email_id = abusAgentContact.idoBase.contact_mail_id;
                    aUserInfo = ApplicationWrapper.SetStaticUserInfo();
                    List<string> paramerters = GetParametersForEmailToAgentContacts(abusAgentContact);
                    EmailWrapper.SendEmail(email_id, paramerters, EmailTemplatesConstants.AgentPrimaryContactApprovedMail, aUserInfo);
                    //InsertAgentRegistrationEmailHistoryByCommunicationTracking(lcdoCommunicationTracking, aUserInfo, aAgentContacts);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }

        }
        private busAgentContact GenerateOTPAndSaveinEmployerContacts(busAgentContact abusAgentContact)
        {
            try
            {
                if (abusAgentContact != null && abusAgentContact.idoBase != null)
                {
                    string otp = ApplicationWrapper.GetOneTimeOTPNumber();
                    abusAgentContact.idoBase.otp = Convert.ToInt64(otp);
                    abusAgentContact.idoBase.url_sent_datetime = DateTime.Now;
                    abusAgentContact.idoBase.otp_sent_datetime = DateTime.Now;
                    abusAgentContact.idoBase.otp_verified = MasterConstants.NoConst;
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    blBase lblbase = new blBase(abusAgentContact);
                    lblbase.Save();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return abusAgentContact;
        }
        private List<string> GetParametersForEmailToAgentContacts(busAgentContact abusAgentContact)
        {
            List<string> lstparamerters = new List<string>();
            try
            {
                cdoAgent lcdoAgent = dlBase.Select<cdoAgent>(new string[] { "AGENT_ID" }, new string[] { "=" }, new object[] { ibusAgentContact.idoBase.agent_id }).FirstOrDefault();


                if (abusAgentContact != null && abusAgentContact.idoBase != null)
                {
                    lstparamerters.Add(abusAgentContact.idoBase.contact_first_name + " " + abusAgentContact.idoBase.contact_sur_name);
                    lstparamerters.Add(lcdoAgent.organization_name);
                    lstparamerters.Add(lcdoAgent.agent_no);
                    lstparamerters.Add(abusAgentContact.idoBase.otp.ToString());
                    lstparamerters.Add(GeneratePasswordResetLinkForAgentContacts(abusAgentContact));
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
        private string GeneratePasswordResetLinkForAgentContacts(busAgentContact abusAgentContact)
        {
            string link = string.Empty;
            try
            {
                string url = ConfigurationManager.AppSettings["ValidateAgentOTPURL"];

                cdoAgent lcdoAgent = dlBase.Select<cdoAgent>(new string[] { "AGENT_ID" }, new string[] { "=" }, new object[] { ibusAgentContact.idoBase.agent_id }).FirstOrDefault();
                if (!string.IsNullOrWhiteSpace(url))
                {
                    string encrypted_organization_name = AESEncryption.AESEncrypt22(lcdoAgent.organization_name);
                    string encrypted_agent_contact_id = string.Empty;
                    string encrypted_agent_mail_id = string.Empty;
                    if (abusAgentContact != null && abusAgentContact.idoBase != null)
                    {
                        encrypted_agent_contact_id = AESEncryption.AESEncrypt22(abusAgentContact.idoBase.agent_contact_id.ToString());
                        encrypted_agent_mail_id = AESEncryption.AESEncrypt22(abusAgentContact.idoBase.contact_mail_id);
                    }
                    var uriBuilder = new UriBuilder(url);
                    var query = HttpUtility.ParseQueryString(uriBuilder.Query);
                    query.Add("OrganizationName", encrypted_organization_name);
                    query.Add("AgentContactId", encrypted_agent_contact_id);
                    query.Add("AgentMailId", encrypted_agent_mail_id);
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
        private void SendMailForSuccessfullLogin()
        {
            try
            {
               // GenerateOTPAndSaveinAgentContact();
                string email_id = string.Empty;
                if (ibusAgentContact != null && ibusAgentContact.idoBase != null)
                {
                    email_id = ibusAgentContact.idoBase.verified_email_id;
                    Galaxy.Common.UserInfo aUserInfo = ApplicationWrapper.SetStaticUserInfo();
                    List<string> paramerters = GetParametersForEmailToAgentContactForLoginSuccessFull();
                    cdoCommunicationTracking lcdoCommunicationTracking = EmailWrapper.SendEmail(email_id, paramerters, EmailTemplatesConstants.MailForSucessfullyLogin, aUserInfo);
                    //InsertAgentRegistrationEmailHistoryByCommunicationTracking(lcdoCommunicationTracking, DBInfo.iDBInfo.iUserInfo, abusAgentRegistration);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
        private List<string> GetParametersForEmailToAgentContactForLoginSuccessFull()
        {
            List<string> lstparamerters = new List<string>();
            try
            {
                if (ibusAgentContact != null && ibusAgentContact.idoBase != null)
                {
                    lstparamerters.Add(ibusAgentContact.idoBase.contact_first_name + " " + ibusAgentContact.idoBase.contact_sur_name);
                    lstparamerters.Add(Convert.ToString(DateTime.Now));              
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


    }
}

