using AdminUtility;
using ApplicationConstants;
using ApplicationObjects;
using ApplicationServiceUtility;
using ApplicationUtility;
using DocumentFormat.OpenXml.Office2016.Excel;
using DocumentFormat.OpenXml.Spreadsheet;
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
using System.Data;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;
using System.Web;

namespace ExternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blEmbassyContacts : blBase
    {
        public blEmbassyContacts(busEmbassyContacts abusEmbassyContacts) : base(abusEmbassyContacts)
        {
            ibusEmbassyContacts = abusEmbassyContacts;
            iDLBase = new dlBase(abusEmbassyContacts.idoBase);
        }

        [DataMember]
        public busEmbassyContacts ibusEmbassyContacts { get; private set; }


        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }

        public void AuthenticateEmbassy2FAOTP()
        {
            try
            {
                cdoEmbassyContacts lcdoEmbassyContacts = dlBase.Select<cdoEmbassyContacts>(new string[] { "VERIFIED_EMAIL_ID" }, new string[] { "=" }, new object[]
                   { ibusEmbassyContacts.idoBase.verified_email_id }).FirstOrDefault();

                if (lcdoEmbassyContacts != null)
                {
                    ibusEmbassyContacts.idoBase = lcdoEmbassyContacts.DeepClone();

                    if (ibusEmbassyContacts.idoBase.two_fa_enabled == MasterConstants.YesConst)
                    {
                        if (ibusEmbassyContacts.idoBase.two_fa_mode_value == MasterConstants.two_fa_mode_email)
                        {
                            SendTFAOTPViaMail();
                        }
                        else if (ibusEmbassyContacts.idoBase.two_fa_mode_value == MasterConstants.two_fa_mode_sms)
                        {
                            //SendOTPViaSMS(lbusEmbassyContacts);
                        }
                        else
                        {
                            SendTFAOTPViaMail();
                            //SendOTPViaSMS(lbusEmbassyContacts);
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

        private void SaveLoginAndSendMailConfirmation(bool is_mailSend = false)
        {
            try
            {
                if (is_mailSend)
                {
                    SendMailForSuccessfullLogin();
                    ibusEmbassyContacts.idoBase.last_login_datetime = ibusEmbassyContacts.idoBase.current_login_datetime;
                    ibusEmbassyContacts.idoBase.current_login_datetime = DateTime.Now;
                    ibusEmbassyContacts.idoBase.retry_password_count = 0;
                    ibusEmbassyContacts.idoBase.is_locked = MasterConstants.NoConst;
                    blBase lBase = new blBase(ibusEmbassyContacts);
                    lBase.Save();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
        private void SendMailForSuccessfullLogin()
        {
            try
            {
                // GenerateOTPAndSaveinAgentContact();
                string email_id = string.Empty;
                if (ibusEmbassyContacts != null && ibusEmbassyContacts.idoBase != null)
                {
                    email_id = ibusEmbassyContacts.idoBase.verified_email_id;
                    Galaxy.Common.UserInfo aUserInfo = ApplicationWrapper.SetStaticUserInfo();
                    List<string> paramerters = GetParametersForEmailToEmbassyContactForLoginSuccessFull();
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
        private List<string> GetParametersForEmailToEmbassyContactForLoginSuccessFull()
        {
            List<string> lstparamerters = new List<string>();
            try
            {
                if (ibusEmbassyContacts != null && ibusEmbassyContacts.idoBase != null)
                {
                    lstparamerters.Add(ibusEmbassyContacts.idoBase.contact_first_name + " " + ibusEmbassyContacts.idoBase.contact_sur_name);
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
                GenerateOTPAndSaveinEmbassyContact();
                string email_id = string.Empty;
                if (ibusEmbassyContacts != null && ibusEmbassyContacts.idoBase != null)
                {
                    email_id = ibusEmbassyContacts.idoBase.verified_email_id;
                    Galaxy.Common.UserInfo aUserInfo = ApplicationWrapper.SetStaticUserInfo();
                    List<string> paramerters = GetParametersForEmailToEmbassyContactForLogin();
                    cdoCommunicationTracking lcdoCommunicationTracking = EmailWrapper.SendEmail(email_id, paramerters, EmailTemplatesConstants.EmbassyPrimaryContactApprovedMail, aUserInfo);
                    //InsertEmbassyRegistrationEmailHistoryByCommunicationTracking(lcdoCommunicationTracking, DBInfo.iDBInfo.iUserInfo, abusEmbassyRegistration);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private List<string> GetParametersForEmailToEmbassyContactForLogin()
        {
            List<string> lstparamerters = new List<string>();
            try
            {
                if (ibusEmbassyContacts != null && ibusEmbassyContacts.idoBase != null)
                {
                    lstparamerters.Add(ibusEmbassyContacts.idoBase.contact_first_name + " " + ibusEmbassyContacts.idoBase.contact_sur_name);
                    lstparamerters.Add(ibusEmbassyContacts.idoBase.contact_desingation);
                    lstparamerters.Add(ibusEmbassyContacts.idoBase.contact_desingation);
                    lstparamerters.Add(ibusEmbassyContacts.idoBase.otp.ToString());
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

        private void GenerateOTPAndSaveinEmbassyContact(bool isforget = false)
        {
            try
            {
                if (ibusEmbassyContacts != null && ibusEmbassyContacts.idoBase != null)
                {
                    string otp = ApplicationWrapper.GetOneTimeOTPNumber();
                    ibusEmbassyContacts.idoBase.otp = Convert.ToInt64(otp);
                    if (!isforget)
                    {
                        ibusEmbassyContacts.idoBase.url_sent_datetime = DateTime.Now;
                    }
                    ibusEmbassyContacts.idoBase.otp_sent_datetime = DateTime.Now;
                    ibusEmbassyContacts.idoBase.otp_verified = MasterConstants.NoConst;
                    blBase lblbase = new blBase(ibusEmbassyContacts);
                    lblbase.Save();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        private busEmbassyContacts GenerateOTPAndSaveinEmbassyContact(busEmbassyContacts abusEmbassyContacts)
        {
            try
            {
                if (abusEmbassyContacts != null && abusEmbassyContacts.idoBase != null)
                {
                    string otp = ApplicationWrapper.GetOneTimeOTPNumber();
                    abusEmbassyContacts.idoBase.otp = Convert.ToInt64(otp);
                    abusEmbassyContacts.idoBase.url_sent_datetime = DateTime.Now;
                    abusEmbassyContacts.idoBase.otp_sent_datetime = DateTime.Now;
                    abusEmbassyContacts.idoBase.otp_verified = MasterConstants.NoConst;
                    blBase lblbase = new blBase(abusEmbassyContacts);
                    lblbase.Save();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return abusEmbassyContacts;
        }

        public void EmbassyPasswordCreation(List<string> encryption_token)
        {
            try
            {
                if (ibusEmbassyContacts.errorMsgList == null)
                    ibusEmbassyContacts.errorMsgList = new List<uMessage>();
                if (ibusEmbassyContacts.userInfo == null)
                {
                    ibusEmbassyContacts.userInfo = DBInfo.iDBInfo.iUserInfo;
                }
                string new_password = string.Empty;
                string confirm_password = string.Empty;
                if (ibusEmbassyContacts != null && ibusEmbassyContacts.idoBase != null)
                {
                    if (!string.IsNullOrWhiteSpace(ibusEmbassyContacts.idoBase.new_password) && !string.IsNullOrWhiteSpace(ibusEmbassyContacts.idoBase.confirm_password))
                    {
                        new_password = ibusEmbassyContacts.idoBase.new_password;
                        confirm_password = ibusEmbassyContacts.idoBase.confirm_password;
                        if (encryption_token != null && encryption_token.Count == 2)
                        {
                            new_password = AESEncryption.AESDecrypt(new_password, encryption_token);
                            confirm_password = AESEncryption.AESDecrypt(confirm_password, encryption_token);
                        }
                        if (new_password == confirm_password)
                        {
                            ibusEmbassyContacts.idoBase.password = AESEncryption.AESEncrypt22(new_password);
                            ibusEmbassyContacts.idoBase.password_last_changed_date = DateTime.Now;
                            ibusEmbassyContacts.idoBase.verified_email_id = ibusEmbassyContacts.idoBase.contact_mail_id;
                            ibusEmbassyContacts.idoBase.is_locked = MasterConstants.NoConst;
                            ibusEmbassyContacts.idoBase.retry_password_count = 0;
                            if (ibusEmbassyContacts.idoBase.two_fa_enabled == MasterConstants.YesConst)
                            {
                                if (ibusEmbassyContacts.idoBase.two_fa_mode_value == EmbassyConstants.Embassy.two_fa_mode_both)
                                {
                                    ibusEmbassyContacts.idoBase.two_fa_email_id = ibusEmbassyContacts.idoBase.contact_mail_id;
                                    ibusEmbassyContacts.idoBase.two_fa_mobile_no = ibusEmbassyContacts.idoBase.contact_phone_number;
                                }
                                else if (ibusEmbassyContacts.idoBase.two_fa_mode_value == EmbassyConstants.Embassy.two_fa_mode_email)
                                {
                                    ibusEmbassyContacts.idoBase.two_fa_email_id = ibusEmbassyContacts.idoBase.contact_mail_id;
                                }
                                else if (ibusEmbassyContacts.idoBase.two_fa_mode_value == EmbassyConstants.Embassy.two_fa_mode_sms)
                                {
                                    ibusEmbassyContacts.idoBase.two_fa_mobile_no = ibusEmbassyContacts.idoBase.contact_phone_number;
                                }
                            }
                            Save();
                        }
                        else
                        {
                            ibusEmbassyContacts.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1504) });
                        }
                    }
                    else
                    {
                        ibusEmbassyContacts.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1524) });

                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void ValidateEmbassyRegistrationOTP(string otp)
        {
            try
            {
                if (ibusEmbassyContacts.errorMsgList == null)
                    ibusEmbassyContacts.errorMsgList = new List<uMessage>();
                if (ibusEmbassyContacts.userInfo == null)
                {
                    ibusEmbassyContacts.userInfo = DBInfo.iDBInfo.iUserInfo;
                }
                if (ibusEmbassyContacts != null && ibusEmbassyContacts.idoBase != null && ibusEmbassyContacts.idoBase.embassy_contact_id > 0)
                {
                    Open();
                    if (!string.IsNullOrWhiteSpace(otp) && ibusEmbassyContacts.idoBase.otp > 0 && ibusEmbassyContacts.idoBase.otp_verified == MasterConstants.NoConst)
                    {
                        if (!OTPExpiredornot(ibusEmbassyContacts.idoBase.otp_sent_datetime))
                        {
                            if (ibusEmbassyContacts.idoBase.otp == Convert.ToInt64(otp))
                            {
                                ibusEmbassyContacts.idoBase.otp_verified = MasterConstants.YesConst;
                                // ibusEmbassyContacts.idoBase.verified_email_id = ibusEmbassyContacts.idoBase.contact_mail_id;
                                Save();
                            }
                            else
                            {
                                if (ibusEmbassyContacts.errorMsgList == null)
                                    ibusEmbassyContacts.errorMsgList = new List<uMessage>();
                                ibusEmbassyContacts.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1503) });
                            }
                        }
                        else
                        {
                            if (ibusEmbassyContacts.errorMsgList == null)
                                ibusEmbassyContacts.errorMsgList = new List<uMessage>();
                            ibusEmbassyContacts.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1520) });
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
        public void VerifyOTPForEmbassyLogin(String EMBASSY_NO)
        {
            try
            {
                if (ibusEmbassyContacts.errorMsgList == null)
                    ibusEmbassyContacts.errorMsgList = new List<uMessage>();
                if (ibusEmbassyContacts.userInfo == null)
                {
                    ibusEmbassyContacts.userInfo = DBInfo.iDBInfo.iUserInfo;
                }
                if (ibusEmbassyContacts != null && ibusEmbassyContacts.idoBase != null && ibusEmbassyContacts.idoBase.contact_mail_id != null)
                {
                    string Qruery = " Select empc.* from App_Embassy em WITH(NOLOCK) left join APP_EMBASSY_CONTACTS empc WITH(NOLOCK) on empc.EMBASSY_ID=em.EMBASSY_ID" +
                        " where empc.CONTACT_MAIL_ID=@CONTACT_MAIL_D AND EM.EMBASSY_NO=@EMBASSY_NO  ";

                    busEmbassyContacts lbusEmbassyContacts = dlBase.Select<busEmbassyContacts>(Qruery,
                        new string[] { "@CONTACT_MAIL_D", "@EMBASSY_NO" },
                        new object[] { ibusEmbassyContacts.idoBase.contact_mail_id, EMBASSY_NO }
                        ).FirstOrDefault();

                    if (lbusEmbassyContacts != null)
                    {
                        if (!string.IsNullOrWhiteSpace(Convert.ToString(ibusEmbassyContacts.idoBase.temp_otp)) && lbusEmbassyContacts.idoBase.otp > 0 && ibusEmbassyContacts.idoBase.otp_verified == MasterConstants.NoConst)
                        {
                            if (!OTPExpiredornot(lbusEmbassyContacts.idoBase.otp_sent_datetime))
                            {
                                if (lbusEmbassyContacts.idoBase.otp == Convert.ToInt64(Convert.ToString(ibusEmbassyContacts.idoBase.temp_otp)))
                                {
                                    ibusEmbassyContacts = lbusEmbassyContacts;
                                    ibusEmbassyContacts.idoBase.otp_verified = MasterConstants.YesConst;
                                    ibusEmbassyContacts.idoBase.verified_email_id = lbusEmbassyContacts.idoBase.contact_mail_id;
                                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                                    blBase lblBase = new blBase(ibusEmbassyContacts);
                                    lblBase.Save();
                                }
                                else
                                {
                                    if (ibusEmbassyContacts.errorMsgList == null)
                                        ibusEmbassyContacts.errorMsgList = new List<uMessage>();
                                    ibusEmbassyContacts.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1503) });
                                }
                            }
                            else
                            {
                                if (ibusEmbassyContacts.errorMsgList == null)
                                    ibusEmbassyContacts.errorMsgList = new List<uMessage>();
                                ibusEmbassyContacts.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1520) });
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
        }




        public string ValidateEmbassyRegistrationpasswordLinkExpiredorNot()
        {
            string is_expired = MasterConstants.YesConst;
            try
            {
                if (ibusEmbassyContacts != null && ibusEmbassyContacts.idoBase != null && ibusEmbassyContacts.idoBase.embassy_contact_id > 0)
                {
                    Open();
                    if (ibusEmbassyContacts.idoBase.url_sent_datetime != null)
                    {
                        double difference = (DateTime.Now - ibusEmbassyContacts.idoBase.url_sent_datetime.Value).TotalMinutes;
                        string meta_data_value = AdminWrapper.GetMetadataValueBasedOnMetadataName(MasterConstants.CommonOTPValidation.Application_Common_Configuration_Id, MasterConstants.CommonOTPValidation.Embassy_Common_Configuration_Const, MasterConstants.CommonOTPValidation.Link_Expiry_Minutes_Metadata_Name);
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

        public void OpenEmbassyContact()
        {
            try
            {
                if (ibusEmbassyContacts?.idoBase?.embassy_contact_id > 0)
                {
                    Open();
                    ibusEmbassyContacts.ientAddress = LoadAddress(ibusEmbassyContacts.idoBase.address_id);
                    ibusEmbassyContacts.ientPhotoFile = LoadPhotoFile(ibusEmbassyContacts.idoBase.photo_file_id);
                    LoadEmbassyContactPermitType();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void OpenEmbassyContactByContactMailID()
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(ibusEmbassyContacts.idoBase.contact_mail_id))
                {

                    cdoEmbassyContacts lcdoEmbassyContacts = dlBase.Select<cdoEmbassyContacts>(new string[] { "CONTACT_MAIL_ID" }, new string[] { "=" }, new object[] { ibusEmbassyContacts.idoBase.contact_mail_id }).ToList().FirstOrDefault();

                    if (lcdoEmbassyContacts != null && lcdoEmbassyContacts.embassy_contact_id > 0)
                    {
                        ibusEmbassyContacts.idoBase = lcdoEmbassyContacts;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private entPhotoFile LoadPhotoFile(long? photo_file_id)
        {
            entPhotoFile lentPhotoFile = new entPhotoFile();
            try
            {
                if (photo_file_id > 0)
                {
                    PortalRegistrationLogic lPortalRegistrationLogic = new PortalRegistrationLogic();
                    lentPhotoFile = lPortalRegistrationLogic.OpenPortalPhotoFile(photo_file_id.Value);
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

        public void UploadContactPhoto()
        {
            try
            {

                ibusEmbassyContacts.errorMsgList = new List<uMessage>();
                if (ibusEmbassyContacts != null && ibusEmbassyContacts.idoBase != null &&
                    ibusEmbassyContacts.idoBase.embassy_contact_id > 0 &&
                    ibusEmbassyContacts.ientPhotoFile != null)
                {
                    blEmbassyContactsPhotoFile lblEmbassyContactsPhotoFile = new blEmbassyContactsPhotoFile(ibusEmbassyContacts.ientPhotoFile);
                    ibusEmbassyContacts.ientPhotoFile = lblEmbassyContactsPhotoFile.SaveAndWritePhotoFile(ibusEmbassyContacts.idoBase.embassy_contact_id, ibusEmbassyContacts.ientPhotoFile.PhotoFileId);

                    if (ibusEmbassyContacts.ientPhotoFile != null &&
                        ibusEmbassyContacts.ientPhotoFile.PhotoFileId > 0)
                    {
                        ibusEmbassyContacts.idoBase.photo_file_id = ibusEmbassyContacts.ientPhotoFile.PhotoFileId;
                        blBase lblBase = new blBase(ibusEmbassyContacts);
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

        public void CreateNewEmbassyContact()
        {
            try
            {
                ibusEmbassyContacts.idoBase.effective_date = DateTime.Today;
                ibusEmbassyContacts.idoBase.status_value = MasterConstants.common.ActiveStatus;
                ibusEmbassyContacts.ientAddress = new srvMasterServiceUtility().CreateNewAddress();
                LoadEmbassyContactPermitType();
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        internal void Validate2FAContactOTP(string oTP)
        {
            try
            {
                if (ibusEmbassyContacts != null && ibusEmbassyContacts.idoBase.embassy_contact_id > 0)
                {
                    Open();

                    if (ibusEmbassyContacts != null && !string.IsNullOrWhiteSpace(oTP) && !string.IsNullOrWhiteSpace(ibusEmbassyContacts.idoBase.two_fa_passcode))
                    {
                        if (!OTPExpiredornot(ibusEmbassyContacts.idoBase.otp_sent_datetime))
                        {
                            if (oTP == ibusEmbassyContacts.idoBase.two_fa_passcode)
                            {
                                SaveLoginAndSendMailConfirmation(true);
                                //ibusEmbassyContacts.idoBase.last_login_datetime = ibusEmbassyContacts.idoBase.current_login_datetime;
                                //ibusEmbassyContacts.idoBase.current_login_datetime = DateTime.Now;
                                //ibusEmbassyContacts.idoBase.two_fa_verified_flag = MasterConstants.YesConst;
                                //ibusEmbassyContacts.idoBase.retry_password_count = 0;
                                //ibusEmbassyContacts.idoBase.is_locked = MasterConstants.NoConst;
                                //blBase lBase = new blBase(ibusEmbassyContacts);
                                //lBase.Save();
                            }
                            else
                            {
                                ibusEmbassyContacts.errorMsgList = new List<uMessage>();
                                ibusEmbassyContacts.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1503) });
                            }
                        }
                        else
                        {
                            ibusEmbassyContacts.errorMsgList = new List<uMessage>();
                            ibusEmbassyContacts.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1521) });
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


        private void SendTFAOTPViaMail()
        {
            try
            {
                GenerateTFAOTPAndSaveinEmbassyContact();
                string email_id = string.Empty;
                if (ibusEmbassyContacts != null && ibusEmbassyContacts.idoBase != null)
                {
                    email_id = ibusEmbassyContacts.idoBase.verified_email_id;
                    Galaxy.Common.UserInfo aUserInfo = ApplicationWrapper.SetStaticUserInfo();
                    //List<string> paramerters = GetParametersForEmailTo2FactorAuthenticationForLogin();
                    //EmailWrapper.SendEmailAsync(email_id, paramerters, EmailTemplatesConstants.TwoFActorAuthentication, aUserInfo);
                    //InsertEmbassyRegistrationEmailHistoryByCommunicationTracking(lcdoCommunicationTracking, DBInfo.iDBInfo.iUserInfo, abusEmbassyRegistration);

                    blEmbassyEmail.SendTFAOTPViaMail(ibusEmbassyContacts, aUserInfo);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void ResentTFAOTPViaMail()
        {
            try
            {
                GenerateTFAOTPAndSaveinEmbassyContact();
                string email_id = string.Empty;
                if (ibusEmbassyContacts != null && ibusEmbassyContacts.idoBase != null)
                {
                    email_id = ibusEmbassyContacts.idoBase.verified_email_id;
                    Galaxy.Common.UserInfo aUserInfo = ApplicationWrapper.SetStaticUserInfo();

                    //List<string> paramerters = GetParametersForEmailTo2FactorAuthenticationForLogin();
                    //EmailWrapper.SendEmailAsync(email_id, paramerters, EmailTemplatesConstants.TwoFActorAuthentication, aUserInfo);
                    //InsertEmbassyRegistrationEmailHistoryByCommunicationTracking(lcdoCommunicationTracking, DBInfo.iDBInfo.iUserInfo, abusEmbassyRegistration);

                    blEmbassyEmail.ReSendTFAOTPViaMail(ibusEmbassyContacts, aUserInfo);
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

                Thread SecondThread = null;
                SecondThread = new Thread(
               new ThreadStart(() => EmailWrapper.SendEmail(email_id, paramerters, Templatre, aUserInfo)));
                SecondThread.IsBackground = true;
                SecondThread.Start();
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                // throw ex;
            }
        }

        private void GenerateTFAOTPAndSaveinEmbassyContact()
        {
            try
            {
                if (ibusEmbassyContacts != null && ibusEmbassyContacts.idoBase != null)
                {
                    string otp = ApplicationWrapper.GetOneTimeOTPNumber();
                    ibusEmbassyContacts.idoBase.two_fa_passcode = otp;
                    ibusEmbassyContacts.idoBase.otp_sent_datetime = DateTime.Now;
                    ibusEmbassyContacts.idoBase.two_fa_verified_flag = MasterConstants.NoConst;
                    blBase lblbase = new blBase(ibusEmbassyContacts);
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
                if (ibusEmbassyContacts != null && ibusEmbassyContacts.idoBase != null)
                {
                    lstparamerters.Add("Embassy");
                    lstparamerters.Add(ibusEmbassyContacts.idoBase.contact_first_name + " " + ibusEmbassyContacts.idoBase.contact_sur_name);
                    lstparamerters.Add(ibusEmbassyContacts.idoBase.two_fa_passcode);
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

        public void SaveEmbassyContact()
        {
            try
            {
                if (ibusEmbassyContacts != null && ibusEmbassyContacts.idoBase != null)
                {
                    ValidateEmbassyContactSave();
                    if (ibusEmbassyContacts.errorMsgList == null || ibusEmbassyContacts.errorMsgList.Count == 0)
                    {
                        //Save();
                        if (ibusEmbassyContacts.ientAddress != null)
                        {
                            PortalRegistrationLogic lExternalServiceLogics = new PortalRegistrationLogic();
                            ibusEmbassyContacts.ientAddress.ReferenceTypeValue = MasterConstants.ReferenceType.Embassy;
                            ibusEmbassyContacts.ientAddress.ReferenceId = ibusEmbassyContacts.idoBase.embassy_contact_id;
                            ibusEmbassyContacts.ientAddress = lExternalServiceLogics.SavePortalAddress(ibusEmbassyContacts.ientAddress);
                            if (ibusEmbassyContacts.ientAddress != null && ibusEmbassyContacts.ientAddress.AddressId > 0)
                            {
                                if (ibusEmbassyContacts.idoBase.address_id == 0)
                                {
                                    ibusEmbassyContacts.idoBase.address_id = ibusEmbassyContacts.ientAddress.AddressId;
                                }
                            }
                        }
                        if (ibusEmbassyContacts != null && ibusEmbassyContacts.idoBase != null &&
                    // ibusEmbassyContacts.idoBase.embassy_contact_id > 0 &&
                    ibusEmbassyContacts.ientPhotoFile != null)
                        {
                            blEmbassyContactsPhotoFile lblEmbassyContactsPhotoFile = new blEmbassyContactsPhotoFile(ibusEmbassyContacts.ientPhotoFile);
                            ibusEmbassyContacts.ientPhotoFile = lblEmbassyContactsPhotoFile.SaveAndWritePhotoFile(ibusEmbassyContacts.idoBase.embassy_contact_id, ibusEmbassyContacts.ientPhotoFile.PhotoFileId);

                            if (ibusEmbassyContacts.ientPhotoFile != null &&
                                ibusEmbassyContacts.ientPhotoFile.PhotoFileId > 0)
                            {
                                ibusEmbassyContacts.idoBase.photo_file_id = ibusEmbassyContacts.ientPhotoFile.PhotoFileId;
                                //blBase lblBase = new blBase(ibusEmbassyContacts);
                                //lblBase.Save();
                            }
                        }
                        Save();

                        if (ibusEmbassyContacts != null && ibusEmbassyContacts.idoBase.embassy_contact_id > 0)
                        {
                            if (ibusEmbassyContacts.ilstbusEmbassyContactPermitType != null && ibusEmbassyContacts.ilstbusEmbassyContactPermitType.Count > 0)
                            {
                                foreach (var obj in ibusEmbassyContacts.ilstbusEmbassyContactPermitType)
                                {
                                    obj.idoBase.embassy_contact_id = ibusEmbassyContacts.idoBase.embassy_contact_id;
                                    blEmbassyContactPermitType lblEmbassyContactPermitType = new blEmbassyContactPermitType(obj);
                                    lblEmbassyContactPermitType.SaveEmbassyContactPermitType();

                                }

                            }
                        }

                        if (ibusEmbassyContacts.idoBase.update_seq <= 1)
                        {
                            SendEmailToEmbassyContactInThread();
                        }
                        //Refresh();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void SendEmailToEmbassyContactInThread()
        {
            try
            {
                Thread SecondThread = null;
                SecondThread = new Thread(
               new ThreadStart(() => SendEmailToEmbassyContact(ibusEmbassyContacts.userInfo, ibusEmbassyContacts)));
                SecondThread.IsBackground = true;
                SecondThread.Start();
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void SendEmailToEmbassyContact(Galaxy.Common.UserInfo aUserInfo, busEmbassyContacts abusEmbassyContacts)
        {
            try
            {
                abusEmbassyContacts = GenerateOTPAndSaveinEmbassyContact(abusEmbassyContacts);
                string email_id = string.Empty;
                if (abusEmbassyContacts != null && abusEmbassyContacts.idoBase != null && abusEmbassyContacts.idoBase.embassy_id > 0 && abusEmbassyContacts.idoBase.embassy_contact_id > 0)
                {
                    email_id = abusEmbassyContacts.idoBase.contact_mail_id;
                    busEmbassy lbusEmbassy = new busEmbassy();
                    lbusEmbassy.idoBase.embassy_id = abusEmbassyContacts.idoBase.embassy_id;
                    aUserInfo = ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();

                    blEmbassyEmail.SendEmailToEmbassyContact(lbusEmbassy, abusEmbassyContacts, aUserInfo);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }



        private List<string> GetParametersForEmailToEmbassyContact(busEmbassy abusEmbassy, busEmbassyContacts abusEmbassyContacts)
        {
            List<string> lstparamerters = new List<string>();
            try
            {
                if (abusEmbassyContacts != null && abusEmbassyContacts.idoBase != null)
                {
                    lstparamerters.Add(abusEmbassyContacts.idoBase.contact_first_name + " " + abusEmbassyContacts.idoBase.contact_sur_name);
                    lstparamerters.Add(abusEmbassy.idoBase.organization_name);
                    lstparamerters.Add(abusEmbassy.idoBase.embassy_no);
                    lstparamerters.Add(abusEmbassyContacts.idoBase.otp.ToString());
                    lstparamerters.Add(GeneratePasswordCreationLinkForEmbassyContact(abusEmbassy, abusEmbassyContacts));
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

        private string GeneratePasswordCreationLinkForEmbassyContact(busEmbassy abusEmbassy, busEmbassyContacts abusEmbassyContacts)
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

        private void ValidateEmbassyContactSave()
        {
            try
            {
                ibusEmbassyContacts.errorMsgList ??= new List<uMessage>();
                CheckIfEmbassyContactEmailIdAlreadyExists();
                //FIDREquestrackerpoints 108
                // CheckIfEmbassyContactPhoneNumberAlreadyExists();
                //CheckIfOnlyOneAdminAdded();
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
                if (ibusEmbassyContacts.idoBase.contact_type_value == MasterConstants.common.Contact_Type_Admin)
                {
                    cdoEmbassyContacts lcdoEmbassyContacts = dlBase.Select<cdoEmbassyContacts>(new string[] { "EMBASSY_CONTACT_ID", "EMBASSY_ID", "CONTACT_TYPE_VALUE" }, new string[] { "!=", "=", "=" }, new object[] { ibusEmbassyContacts.idoBase.embassy_contact_id, ibusEmbassyContacts.idoBase.embassy_id, ibusEmbassyContacts.idoBase.contact_type_value }).ToList().FirstOrDefault();
                    if (lcdoEmbassyContacts != null)
                    {
                        ibusEmbassyContacts.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(4520) });
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void CheckIfEmbassyContactPhoneNumberAlreadyExists()
        {
            try
            {
                cdoEmbassyContacts lcdoEmbassyContacts = dlBase.Select<cdoEmbassyContacts>(new string[] { "EMBASSY_CONTACT_ID", "CONTACT_PHONE_NUMBER" }, new string[] { "!=", "=" },
                    new object[] { ibusEmbassyContacts.idoBase.embassy_contact_id, ibusEmbassyContacts.idoBase.contact_phone_number }).FirstOrDefault();
                if (lcdoEmbassyContacts != null)
                {
                    ibusEmbassyContacts.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(4510) });
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void CheckIfEmbassyContactEmailIdAlreadyExists()
        {
            try
            {
                cdoEmbassyContacts lcdoEmbassyContacts = dlBase.Select<cdoEmbassyContacts>(new string[] { "EMBASSY_ID", "CONTACT_MAIL_ID", "EMBASSY_CONTACT_ID" },
                  new string[] { "=", "=", "!=" }, new object[] { ibusEmbassyContacts.idoBase.embassy_id, ibusEmbassyContacts.idoBase.contact_mail_id, ibusEmbassyContacts.idoBase.embassy_contact_id }).FirstOrDefault();
                //cdoEmbassy lcdoEmbassy = dlBase.Select<cdoEmbassy>(new string[] { "EMBASSY_ID","CONTACT_MAIL_IDs" },
                //  new string[] { "=","=" }, new object[] { ibusEmbassyContacts.idoBase.embassy_id, ibusEmbassyContacts.idoBase.contact_mail_id}).ToList().FirstOrDefault();

                if (lcdoEmbassyContacts != null)
                {
                    ibusEmbassyContacts.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(4511) });
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void SentOTPforFogetPassword(string EmbassyNo, string EmailId)
        {
            busEmbassyContacts lbusEmbassyContacts = new busEmbassyContacts();
            try
            {
                string Qruery = @"select ca.*from APP_EMBASSY_CONTACTS CA with(nolock) join APP_EMBASSY em with(nolock) on em.EMBASSY_ID = ca.EMBASSY_ID 
                        where em.EMBASSY_NO = @EMBASSY_NO and ca.VERIFIED_EMAIL_ID = @VERIFIED_EMAIL_ID";

                lbusEmbassyContacts = dlBase.Select<busEmbassyContacts>(Qruery,
                    new string[] { "@EMBASSY_NO", "@VERIFIED_EMAIL_ID" },
                    new object[] { EmbassyNo, EmailId }
                    ).FirstOrDefault();

                if (lbusEmbassyContacts != null && lbusEmbassyContacts.idoBase.embassy_contact_id > 0)
                {
                    ibusEmbassyContacts.idoBase = lbusEmbassyContacts.idoBase.DeepClone();
                    GenerateOTPAndSaveinEmbassyContact(true);

                    // busEmbassy lbusEmbassy = new busEmbassy();
                    //lbusEmbassy.idoBase.embassy_id = lbusEmbassyContacts.idoBase.embassy_id;
                    // new blEmbassy(lbusEmbassy).Open();
                    //string email_id = string.Empty;
                    if (ibusEmbassyContacts != null && ibusEmbassyContacts.idoBase != null)
                    {
                        ////// remove
                        //email_id = ibusEmbassyContacts.idoBase.verified_email_id;
                        //Galaxy.Common.UserInfo aUserInfo = ApplicationWrapper.SetStaticUserInfo();
                        //List<string> paramerters = GetParametersForEmailForgetPasswordForLogin(lbusEmbassy.idoBase.organization_name,"Embassy");
                        //EmailWrapper.SendEmailAsync(email_id, paramerters, EmailTemplatesConstants.LoginForgetPassword, aUserInfo);
                        ////ibusEmbassyContacts = lbusEmbassyContacts;
                        //ibusEmbassyContacts.idoBase.otp = 0;

                        blEmbassyEmail.SentOTPForgetforEmbassyPassword(ibusEmbassyContacts);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private List<string> GetParametersForEmailForgetPasswordForLogin(string EmbassyName, string paramFor = "")
        {
            List<string> lstparamerters = new List<string>();
            try
            {
                if (ibusEmbassyContacts != null && ibusEmbassyContacts.idoBase != null)
                {
                    lstparamerters.Add(ibusEmbassyContacts.idoBase.contact_first_name + " " + ibusEmbassyContacts.idoBase.contact_sur_name);
                    lstparamerters.Add(EmbassyName);
                    lstparamerters.Add(paramFor);
                    lstparamerters.Add(ibusEmbassyContacts.idoBase.otp.ToString());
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
                if (ibusEmbassyContacts != null && ibusEmbassyContacts.idoBase.embassy_contact_id > 0)
                {
                    Open();

                    if (!string.IsNullOrWhiteSpace(otp) && ibusEmbassyContacts.idoBase.otp > 0 && ibusEmbassyContacts.idoBase.otp_verified == MasterConstants.NoConst)
                    {
                        if (!OTPExpiredornot(ibusEmbassyContacts.idoBase.otp_sent_datetime))
                        {
                            if (ibusEmbassyContacts.idoBase.otp == Convert.ToInt64(otp))
                            {
                                ibusEmbassyContacts.idoBase.retry_password_count = 0;
                                ibusEmbassyContacts.idoBase.is_locked = MasterConstants.NoConst;
                                ibusEmbassyContacts.idoBase.otp_verified = MasterConstants.YesConst;
                                ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                                Save();
                            }
                            else
                            {
                                ibusEmbassyContacts.errorMsgList = new List<uMessage>();
                                ibusEmbassyContacts.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1503) });
                            }
                        }
                        else
                        {
                            ibusEmbassyContacts.errorMsgList = new List<uMessage>();
                            ibusEmbassyContacts.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1520) });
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

        public void SendOTPToEmbassyConatctNo()
        {
            try
            {

                string otp = ApplicationWrapper.GetOneTimeOTPNumber();
                ibusEmbassyContacts.idoBase.otp = Convert.ToInt64(otp);
                ibusEmbassyContacts.idoBase.otp_sent_datetime = DateTime.Now;
                ibusEmbassyContacts.idoBase.otp_verified = MasterConstants.NoConst;
                Save();
                //SendMessagetoEmbassyContactNo

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }

        }
        public void VerifyOTPforEmbassyContactNO()
        {
            try
            {
                if (ibusEmbassyContacts.idoBase.embassy_contact_id > 0)
                {
                    Open();
                    if (ibusEmbassyContacts.errorMsgList == null)
                    {
                        ibusEmbassyContacts.errorMsgList = new List<uMessage>();
                    }

                    // Initialize user info if null
                    if (ibusEmbassyContacts.userInfo == null)
                    {
                        ibusEmbassyContacts.userInfo = DBInfo.iDBInfo.iUserInfo;
                    }


                    if (ibusEmbassyContacts != null &&
                        ibusEmbassyContacts.idoBase != null &&
                        ibusEmbassyContacts.idoBase.temp_otp != null)
                    {
                        // Check if the OTP is correct and has not been verified yet
                        if (ibusEmbassyContacts.idoBase.otp > 0 &&
                            ibusEmbassyContacts.idoBase.otp_verified == MasterConstants.NoConst)
                        {
                            if (!OTPExpiredornot(ibusEmbassyContacts.idoBase.otp_sent_datetime))
                            {
                                if (ibusEmbassyContacts.idoBase.otp == ibusEmbassyContacts.idoBase.temp_otp)
                                {
                                    // Mark OTP as verified
                                    ibusEmbassyContacts.idoBase.otp_verified = MasterConstants.YesConst;
                                    ibusEmbassyContacts.idoBase.verified_mobile_no = ibusEmbassyContacts.idoBase.contact_phone_number;
                                    Save();
                                }
                                else
                                {
                                    // Add error message for incorrect OTP
                                    ibusEmbassyContacts.errorMsgList.Add(new uMessage()
                                    {
                                        errorMsgType = messageType.Error,
                                        errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1503)
                                    });
                                }
                            }
                            else
                            {
                                // Add error message for incorrect OTP
                                ibusEmbassyContacts.errorMsgList.Add(new uMessage()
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
        public void ChangePasswordForempolyerContact(List<string> encryption_token)
        {
            try
            {

                if (ibusEmbassyContacts.errorMsgList == null)
                {
                    ibusEmbassyContacts.errorMsgList = new List<uMessage>();
                }

                // Initialize user info if null
                if (ibusEmbassyContacts.userInfo == null)
                {
                    ibusEmbassyContacts.userInfo = DBInfo.iDBInfo.iUserInfo;
                }

                // Variables for new and confirm passwords
                string current_password = string.Empty;
                string new_password = string.Empty;
                string confirm_password = string.Empty;

                if (ibusEmbassyContacts != null && ibusEmbassyContacts.idoBase != null)
                {
                    // Check if the current, new, and confirm passwords are not empty
                    if (!string.IsNullOrWhiteSpace(ibusEmbassyContacts.idoBase.current_password) &&
                        !string.IsNullOrWhiteSpace(ibusEmbassyContacts.idoBase.new_password) &&
                        !string.IsNullOrWhiteSpace(ibusEmbassyContacts.idoBase.confirm_password))
                    {
                        current_password = ibusEmbassyContacts.idoBase.current_password;
                        new_password = ibusEmbassyContacts.idoBase.new_password;
                        confirm_password = ibusEmbassyContacts.idoBase.confirm_password;

                        if (encryption_token != null && encryption_token.Count == 2)
                        {
                            current_password = AESEncryption.AESDecrypt(current_password, encryption_token);
                            new_password = AESEncryption.AESDecrypt(new_password, encryption_token);
                            confirm_password = AESEncryption.AESDecrypt(confirm_password, encryption_token);
                        }

                        // Verify the current password
                        string storedPassword = AESEncryption.AESDecrypt22(ibusEmbassyContacts.idoBase.password);
                        if (storedPassword == current_password)
                        {
                            // Check if the new password and confirm password match
                            if (new_password == confirm_password)
                            {
                                // Encrypt and save the new password
                                ibusEmbassyContacts.idoBase.password = AESEncryption.AESEncrypt22(new_password);
                                ibusEmbassyContacts.idoBase.password_last_changed_date = DateTime.Now;
                                Save();
                            }
                            else
                            {
                                // Add error message for password mismatch
                                ibusEmbassyContacts.errorMsgList.Add(new uMessage()
                                {
                                    errorMsgType = messageType.Error,
                                    errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1504)
                                });
                            }
                        }
                        else
                        {
                            // string errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1518);

                            ibusEmbassyContacts.errorMsgList.Add(new uMessage()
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
        public void ResetPasswordForEmbassycontacts()
        {
            try
            {

                if (ibusEmbassyContacts != null)
                {
                    SendEmailToEmbassyContactForRestPassword(ibusEmbassyContacts.userInfo, ibusEmbassyContacts);
                    ibusEmbassyContacts.infoMessge = new uMessage();
                    ibusEmbassyContacts.infoMessge.errorMsg = "Reset link has been sent to the Email of the Embassy Contact.";
                }


            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }
        public void SendEmailToEmbassyContactForRestPassword(Galaxy.Common.UserInfo aUserInfo, busEmbassyContacts abusEmbassyContacts)
        {
            try
            {
                abusEmbassyContacts = GenerateOTPAndSaveinEmbassyContact(abusEmbassyContacts);
                string email_id = string.Empty;
                if (abusEmbassyContacts != null && abusEmbassyContacts.idoBase != null)
                {
                    email_id = abusEmbassyContacts.idoBase.contact_mail_id;
                    aUserInfo = ApplicationWrapper.SetStaticUserInfo();
                    blEmbassyEmail.ResetPasswordforAddedContact(aUserInfo, abusEmbassyContacts, email_id);
                    //InsertEmbassyRegistrationEmailHistoryByCommunicationTracking(lcdoCommunicationTracking, aUserInfo, aEmbassyContacts);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }

        }

        private void ResetPasswordforAddedContact(Galaxy.Common.UserInfo aUserInfo, busEmbassyContacts abusEmbassyContacts, string email_id)
        {
            List<string> paramerters = GetParametersForEmailToEmbassyContact(abusEmbassyContacts);
            EmailWrapper.SendEmailAsync(email_id, paramerters, EmailTemplatesConstants.EmbassyContactResetpasswordMail, aUserInfo);
        }

        private List<string> GetParametersForEmailToEmbassyContact(busEmbassyContacts abusEmbassyContacts)
        {
            List<string> lstparamerters = new List<string>();
            try
            {
                if (abusEmbassyContacts != null && abusEmbassyContacts.idoBase != null)
                {
                    lstparamerters.Add(abusEmbassyContacts.idoBase.contact_first_name + " " + abusEmbassyContacts.idoBase.contact_sur_name);
                    lstparamerters.Add(abusEmbassyContacts.idoBase.otp.ToString());
                    lstparamerters.Add(GeneratePasswordResetLinkForEmbassyContact(abusEmbassyContacts));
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
        private string GeneratePasswordResetLinkForEmbassyContact(busEmbassyContacts abusEmbassyContacts)
        {
            string link = string.Empty;
            try
            {
                string url = ConfigurationManager.AppSettings["ResetEmbassyOTPURL"];
                if (!string.IsNullOrWhiteSpace(url))
                {
                    string encrypted_reference_type = AESEncryption.AESEncrypt22(MasterConstants.ReferenceType.Embassy);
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

        public void ResentOTPforEmbassy(long data)
        {
            try
            {
                if (data > 0)
                {
                    ibusEmbassyContacts.idoBase.embassy_contact_id = data;
                    blBase lblbase = new blBase(ibusEmbassyContacts);
                    lblbase.Open();
                    if (ibusEmbassyContacts != null && ibusEmbassyContacts.idoBase.embassy_contact_id > 0)
                    {
                        GenerateOTPAndSaveinEmbassyContact(true);
                        //busEmbassy lbusEmbassy = new busEmbassy();
                        //lbusEmbassy.idoBase.embassy_id = ibusEmbassyContacts.idoBase.embassy_id;
                        //new blEmbassy(lbusEmbassy).Open();
                        //string email_id = string.Empty;
                        if (ibusEmbassyContacts != null && ibusEmbassyContacts.idoBase != null)
                        {
                            //email_id = ibusEmbassyContacts.idoBase.verified_email_id;
                            //Galaxy.Common.UserInfo aUserInfo = ApplicationWrapper.SetStaticUserInfo();
                            //List<string> paramerters = GetParametersForEmailForgetPasswordForLogin(lbusEmbassy.idoBase.organization_name,"OTP for Embassy Contact Registration");
                            //EmailWrapper.SendEmailAsync(email_id, paramerters, EmailTemplatesConstants.ReSentOTPor2FACODE, aUserInfo);

                            //blEmbassyRegistrationEmail.ResentOTPforEmbassyRegistration(ibusEmbassyContacts);
                            ibusEmbassyContacts.infoMessge = new uMessage();
                            ibusEmbassyContacts.infoMessge.errorMsg = "Otp has been sent to your registered mail id";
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
        public void ResentOTPforEmbassyContactLogin(string Embassy_no)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(ibusEmbassyContacts.idoBase.contact_mail_id))
                {

                    cdoEmbassyContacts lcdoEmbassyContacts = dlBase.Select<cdoEmbassyContacts>(new string[] { "CONTACT_MAIL_ID" }, new string[] { "=" }, new object[] { ibusEmbassyContacts.idoBase.contact_mail_id }).ToList().FirstOrDefault();

                    if (lcdoEmbassyContacts != null && lcdoEmbassyContacts.embassy_contact_id > 0)
                    {
                        ibusEmbassyContacts.idoBase = lcdoEmbassyContacts;
                        GenerateOTPAndSaveinEmbassyContact(true);
                        busEmbassy lbusEmbassy = new busEmbassy();
                        lbusEmbassy.idoBase.embassy_id = lcdoEmbassyContacts.embassy_id;
                        new blEmbassy(lbusEmbassy).Open();
                        string email_id = string.Empty;
                        if (ibusEmbassyContacts != null && ibusEmbassyContacts.idoBase != null)
                        {
                            email_id = lcdoEmbassyContacts.contact_mail_id;
                            Galaxy.Common.UserInfo aUserInfo = ApplicationWrapper.SetStaticUserInfo();
                            List<string> paramerters = GetParametersForEmailForgetPasswordForLogin(lbusEmbassy.idoBase.organization_name, "OTP for Embassy Contact Registration");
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

        public void ResentCodeforEmbassy2FA(long data)
        {
            try
            {
                if (data > 0)
                {
                    ibusEmbassyContacts.idoBase.embassy_contact_id = data;
                    blBase lblbase = new blBase(ibusEmbassyContacts);
                    lblbase.Open();
                    if (ibusEmbassyContacts != null && ibusEmbassyContacts.idoBase.embassy_contact_id > 0)
                    {
                        if (ibusEmbassyContacts.idoBase.two_fa_mode_value == MasterConstants.two_fa_mode_email)
                        {
                            ResentTFAOTPViaMail();
                        }
                        else if (ibusEmbassyContacts.idoBase.two_fa_mode_value == MasterConstants.two_fa_mode_sms)
                        {
                            //SendOTPViaSMS(lbusEmbassyContacts);
                        }
                        else
                        {
                            ResentTFAOTPViaMail();
                            //SendOTPViaSMS(lbusEmbassyContacts);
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

        private bool OTPExpiredornot(DateTime? otp_sent_datetime)
        {
            try
            {
                if (otp_sent_datetime != null)
                {
                    entIntStringData lentIntStringData = new entIntStringData();
                    lentIntStringData.Data1 = MasterConstants.CommonOTPValidation.Application_Common_Configuration_Id;
                    lentIntStringData.Data2 = MasterConstants.CommonOTPValidation.Embassy_Common_Configuration_Const;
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
        public void ResendLinkForembassyContact()
        {
            try
            {
                this.Open();
                if (ibusEmbassyContacts != null)
                {
                    Thread SecondThread = null;
                    SecondThread = new Thread(
                   new ThreadStart(() => SendEmailToEmbassyContactForResetPassword(ibusEmbassyContacts.userInfo, ibusEmbassyContacts)));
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
        public void SendEmailToEmbassyContactForResetPassword(Galaxy.Common.UserInfo aUserInfo, busEmbassyContacts abusEmbassyContacts)
        {
            try
            {
                abusEmbassyContacts = GenerateOTPAndSaveinEmbassyContacts(abusEmbassyContacts);
                string email_id = string.Empty;
                if (abusEmbassyContacts != null && abusEmbassyContacts.idoBase != null)
                {
                    email_id = abusEmbassyContacts.idoBase.contact_mail_id;
                    aUserInfo = ApplicationWrapper.SetStaticUserInfo();
                    List<string> paramerters = GetParametersForEmailToEmbassyContacts(abusEmbassyContacts);
                    EmailWrapper.SendEmail(email_id, paramerters, EmailTemplatesConstants.EmbassyPrimaryContactApprovedMail, aUserInfo);
                    //InsertAgentRegistrationEmailHistoryByCommunicationTracking(lcdoCommunicationTracking, aUserInfo, aAgentContacts);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }

        }
        private busEmbassyContacts GenerateOTPAndSaveinEmbassyContacts(busEmbassyContacts abusEmbassyContacts)
        {
            try
            {
                if (abusEmbassyContacts != null && abusEmbassyContacts.idoBase != null)
                {
                    string otp = ApplicationWrapper.GetOneTimeOTPNumber();
                    abusEmbassyContacts.idoBase.otp = Convert.ToInt64(otp);
                    abusEmbassyContacts.idoBase.url_sent_datetime = DateTime.Now;
                    abusEmbassyContacts.idoBase.otp_sent_datetime = DateTime.Now;
                    abusEmbassyContacts.idoBase.otp_verified = MasterConstants.NoConst;
                    blBase lblbase = new blBase(abusEmbassyContacts);
                    lblbase.Save();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return abusEmbassyContacts;
        }
        private List<string> GetParametersForEmailToEmbassyContacts(busEmbassyContacts abusEmbassyContacts)
        {
            List<string> lstparamerters = new List<string>();
            try
            {
                cdoEmbassy lcdoEmbassy = dlBase.Select<cdoEmbassy>(new string[] { "EMBASSY_ID" }, new string[] { "=" }, new object[] { ibusEmbassyContacts.idoBase.embassy_id }).FirstOrDefault();


                if (abusEmbassyContacts != null && abusEmbassyContacts.idoBase != null)
                {
                    lstparamerters.Add(abusEmbassyContacts.idoBase.contact_first_name + " " + abusEmbassyContacts.idoBase.contact_sur_name);
                    lstparamerters.Add(lcdoEmbassy.organization_name);
                    lstparamerters.Add(lcdoEmbassy.embassy_no);
                    lstparamerters.Add(abusEmbassyContacts.idoBase.otp.ToString());
                    lstparamerters.Add(GeneratePasswordResetLinkForEmbassyContacts(abusEmbassyContacts));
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
        private string GeneratePasswordResetLinkForEmbassyContacts(busEmbassyContacts abusEmbassyContacts)
        {
            string link = string.Empty;
            try
            {
                string url = ConfigurationManager.AppSettings["ValidateEmbassyOTPURL"];

                cdoEmbassy lcdoEmbassy = dlBase.Select<cdoEmbassy>(new string[] { "EMBASSY_ID" }, new string[] { "=" }, new object[] { ibusEmbassyContacts.idoBase.embassy_id }).FirstOrDefault();
                if (!string.IsNullOrWhiteSpace(url))
                {
                    string encrypted_organization_name = AESEncryption.AESEncrypt22(lcdoEmbassy.organization_name);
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

        public busEmbassyContacts LoadEmbassyAdminPrimaryContact(long EMployer_Id)
        {
            try
            {
                string query = @"select ca.* from APP_EMBASSY_CONTACTS ca with(nolock) join APP_EMBASSY em with(nolock) on em.EMBASSY_ID = ca.EMBASSY_ID
                where em.EMBASSY_ID = @EMBASSY_ID and ca.CONTACT_TYPE_VALUE = 'ADMIN' and ca.VERIFIED_EMAIL_ID is not null";

                busEmbassyContacts lcontact = dlBase.Select<busEmbassyContacts>(query, new string[] { "@EMBASSY_ID" }, new object[] { EMployer_Id }).FirstOrDefault();

                return lcontact;

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void LoadEmbassyContactPermitType()
        {
            try
            {
                if (ibusEmbassyContacts != null && ibusEmbassyContacts.idoBase != null && ibusEmbassyContacts.idoBase.embassy_contact_id > 0)
                {
                    List<busEmbassyContactPermitType> ilstbusEmbassyContactPermitType = dlBase.Select<busEmbassyContactPermitType>(new string[] { "EMBASSY_CONTACT_ID" }, new string[] { "=" }, new object[] { ibusEmbassyContacts.idoBase.embassy_contact_id });
                    if (ilstbusEmbassyContactPermitType != null && ilstbusEmbassyContactPermitType.Count > 0)
                    {
                        ibusEmbassyContacts.ilstbusEmbassyContactPermitType = ilstbusEmbassyContactPermitType;
                    }
                }
                LoadInitialEmbassyContactPermitType(ibusEmbassyContacts.ilstbusEmbassyContactPermitType);

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void LoadInitialEmbassyContactPermitType(List<busEmbassyContactPermitType> ilstbusEmbassyContactPermitType)
        {
            try
            {


                entconfigValueList lentconfigValueList = AdminWrapper.GetAllConfigValuesByConfigId(EmbassyRegistrationConstants.EmbassyRegistration.contact_permit_type);
                if (lentconfigValueList != null && lentconfigValueList.IlistConfigValue != null && lentconfigValueList.IlistConfigValue.Count > 0)
                {
                    if (ibusEmbassyContacts.ilstbusEmbassyContactPermitType == null)
                    {
                        ibusEmbassyContacts.ilstbusEmbassyContactPermitType = new List<busEmbassyContactPermitType>();
                    }
                    foreach (entConfigValue lentConfigValue in lentconfigValueList.IlistConfigValue)
                    {
                        if (!CheckPermitTypeAlreadyExists(ilstbusEmbassyContactPermitType, lentConfigValue.ConfigConstant))
                        {
                            busEmbassyContactPermitType lbusEmbassyContactPermitType = new busEmbassyContactPermitType();
                            lbusEmbassyContactPermitType.idoBase.contact_permit_type_value = lentConfigValue.ConfigConstant;
                            lbusEmbassyContactPermitType.idoBase.contact_permit_type_description = lentConfigValue.ConfigConstDescription;
                            lbusEmbassyContactPermitType.idoBase.embassy_contact_id = ibusEmbassyContacts.idoBase.embassy_contact_id;
                            ibusEmbassyContacts.ilstbusEmbassyContactPermitType.Add(lbusEmbassyContactPermitType);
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

        private bool CheckPermitTypeAlreadyExists(List<busEmbassyContactPermitType> ilstbusEmbassyContactPermitType, string configConstant)
        {
            try
            {
                bool Result = false;
                if (ilstbusEmbassyContactPermitType != null && ilstbusEmbassyContactPermitType.Count > 0)
                {
                    busEmbassyContactPermitType lbusEmbassyContactPermitType = ilstbusEmbassyContactPermitType.Where(x => x.
                    idoBase.contact_permit_type_value == configConstant).FirstOrDefault();
                    if (lbusEmbassyContactPermitType != null)
                    {
                        Result = true;
                    }

                }
                return Result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
