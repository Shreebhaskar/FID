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
    public class blInstitutionContacts : blBase
    {
        public blInstitutionContacts(busInstitutionContacts abusInstitutionContacts) : base(abusInstitutionContacts)
        {
            ibusInstitutionContacts = abusInstitutionContacts;
            iDLBase = new dlBase(abusInstitutionContacts.idoBase);
        }

        [DataMember]
        public busInstitutionContacts ibusInstitutionContacts { get; private set; }


        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }

        public void AuthenticateInstitution2FAOTP()
        {
            try
            {
                cdoInstitutionContacts lcdoInstitutionContacts = dlBase.Select<cdoInstitutionContacts>(new string[] { "VERIFIED_EMAIL_ID" }, new string[] { "=" }, new object[]
                   { ibusInstitutionContacts.idoBase.verified_email_id }).FirstOrDefault();

                if (lcdoInstitutionContacts != null)
                {
                    ibusInstitutionContacts.idoBase = lcdoInstitutionContacts.DeepClone();

                    if (ibusInstitutionContacts.idoBase.two_fa_enabled == MasterConstants.YesConst)
                    {
                        if (ibusInstitutionContacts.idoBase.two_fa_mode_value == MasterConstants.two_fa_mode_email)
                        {
                            SendTFAOTPViaMail();
                        }
                        else if (ibusInstitutionContacts.idoBase.two_fa_mode_value == MasterConstants.two_fa_mode_sms)
                        {
                            //SendOTPViaSMS(lbusInstitutionContacts);
                        }
                        else
                        {
                            SendTFAOTPViaMail();
                            //SendOTPViaSMS(lbusInstitutionContacts);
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
                    ibusInstitutionContacts.idoBase.last_login_datetime = ibusInstitutionContacts.idoBase.current_login_datetime;
                    ibusInstitutionContacts.idoBase.current_login_datetime = DateTime.Now;
                    ibusInstitutionContacts.idoBase.retry_password_count = 0;
                    ibusInstitutionContacts.idoBase.is_locked = MasterConstants.NoConst;
                    blBase lBase = new blBase(ibusInstitutionContacts);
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
                if (ibusInstitutionContacts != null && ibusInstitutionContacts.idoBase != null)
                {
                    email_id = ibusInstitutionContacts.idoBase.verified_email_id;
                    Galaxy.Common.UserInfo aUserInfo = ApplicationWrapper.SetStaticUserInfo();
                    List<string> paramerters = GetParametersForEmailToInstitutionContactForLoginSuccessFull();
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
        private List<string> GetParametersForEmailToInstitutionContactForLoginSuccessFull()
        {
            List<string> lstparamerters = new List<string>();
            try
            {
                if (ibusInstitutionContacts != null && ibusInstitutionContacts.idoBase != null)
                {
                    lstparamerters.Add(ibusInstitutionContacts.idoBase.contact_first_name + " " + ibusInstitutionContacts.idoBase.contact_sur_name);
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
                GenerateOTPAndSaveinInstitutionContact();
                string email_id = string.Empty;
                if (ibusInstitutionContacts != null && ibusInstitutionContacts.idoBase != null)
                {
                    email_id = ibusInstitutionContacts.idoBase.verified_email_id;
                    Galaxy.Common.UserInfo aUserInfo = ApplicationWrapper.SetStaticUserInfo();
                    List<string> paramerters = GetParametersForEmailToInstitutionContactForLogin();
                    cdoCommunicationTracking lcdoCommunicationTracking = EmailWrapper.SendEmail(email_id, paramerters, EmailTemplatesConstants.InstitutionPrimaryContactApprovedMail, aUserInfo);
                    //InsertInstitutionRegistrationEmailHistoryByCommunicationTracking(lcdoCommunicationTracking, DBInfo.iDBInfo.iUserInfo, abusInstitutionRegistration);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private List<string> GetParametersForEmailToInstitutionContactForLogin()
        {
            List<string> lstparamerters = new List<string>();
            try
            {
                if (ibusInstitutionContacts != null && ibusInstitutionContacts.idoBase != null)
                {
                    lstparamerters.Add(ibusInstitutionContacts.idoBase.contact_first_name + " " + ibusInstitutionContacts.idoBase.contact_sur_name);
                    lstparamerters.Add(ibusInstitutionContacts.idoBase.contact_desingation);
                    lstparamerters.Add(ibusInstitutionContacts.idoBase.contact_desingation);
                    lstparamerters.Add(ibusInstitutionContacts.idoBase.otp.ToString());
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

        private void GenerateOTPAndSaveinInstitutionContact(bool isforget = false)
        {
            try
            {
                if (ibusInstitutionContacts != null && ibusInstitutionContacts.idoBase != null)
                {
                    string otp = ApplicationWrapper.GetOneTimeOTPNumber();
                    ibusInstitutionContacts.idoBase.otp = Convert.ToInt64(otp);
                    if (!isforget)
                    {
                        ibusInstitutionContacts.idoBase.url_sent_datetime = DateTime.Now;
                    }
                    ibusInstitutionContacts.idoBase.otp_sent_datetime = DateTime.Now;
                    ibusInstitutionContacts.idoBase.otp_verified = MasterConstants.NoConst;
                    blBase lblbase = new blBase(ibusInstitutionContacts);
                    lblbase.Save();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        private busInstitutionContacts GenerateOTPAndSaveinInstitutionContact(busInstitutionContacts abusInstitutionContacts)
        {
            try
            {
                if (abusInstitutionContacts != null && abusInstitutionContacts.idoBase != null)
                {
                    string otp = ApplicationWrapper.GetOneTimeOTPNumber();
                    abusInstitutionContacts.idoBase.otp = Convert.ToInt64(otp);
                    abusInstitutionContacts.idoBase.url_sent_datetime = DateTime.Now;
                    abusInstitutionContacts.idoBase.otp_sent_datetime = DateTime.Now;
                    abusInstitutionContacts.idoBase.otp_verified = MasterConstants.NoConst;
                    blBase lblbase = new blBase(abusInstitutionContacts);
                    lblbase.Save();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return abusInstitutionContacts;
        }

        public void InstitutionPasswordCreation(List<string> encryption_token)
        {
            try
            {
                if (ibusInstitutionContacts.errorMsgList == null)
                    ibusInstitutionContacts.errorMsgList = new List<uMessage>();
                if (ibusInstitutionContacts.userInfo == null)
                {
                    ibusInstitutionContacts.userInfo = DBInfo.iDBInfo.iUserInfo;
                }
                string new_password = string.Empty;
                string confirm_password = string.Empty;
                if (ibusInstitutionContacts != null && ibusInstitutionContacts.idoBase != null)
                {
                    if (!string.IsNullOrWhiteSpace(ibusInstitutionContacts.idoBase.new_password) && !string.IsNullOrWhiteSpace(ibusInstitutionContacts.idoBase.confirm_password))
                    {
                        new_password = ibusInstitutionContacts.idoBase.new_password;
                        confirm_password = ibusInstitutionContacts.idoBase.confirm_password;
                        if (encryption_token != null && encryption_token.Count == 2)
                        {
                            new_password = AESEncryption.AESDecrypt(new_password, encryption_token);
                            confirm_password = AESEncryption.AESDecrypt(confirm_password, encryption_token);
                        }
                        if (new_password == confirm_password)
                        {
                            ibusInstitutionContacts.idoBase.password = AESEncryption.AESEncrypt22(new_password);
                            ibusInstitutionContacts.idoBase.password_last_changed_date = DateTime.Now;
                            ibusInstitutionContacts.idoBase.verified_email_id = ibusInstitutionContacts.idoBase.contact_mail_id;
                            ibusInstitutionContacts.idoBase.is_locked = MasterConstants.NoConst;
                            ibusInstitutionContacts.idoBase.retry_password_count = 0;
                            if (ibusInstitutionContacts.idoBase.two_fa_enabled == MasterConstants.YesConst)
                            {
                                if (ibusInstitutionContacts.idoBase.two_fa_mode_value == InstitutionConstants.Institution.two_fa_mode_both)
                                {
                                    ibusInstitutionContacts.idoBase.two_fa_email_id = ibusInstitutionContacts.idoBase.contact_mail_id;
                                    ibusInstitutionContacts.idoBase.two_fa_mobile_no = ibusInstitutionContacts.idoBase.contact_phone_number;
                                }
                                else if (ibusInstitutionContacts.idoBase.two_fa_mode_value == InstitutionConstants.Institution.two_fa_mode_email)
                                {
                                    ibusInstitutionContacts.idoBase.two_fa_email_id = ibusInstitutionContacts.idoBase.contact_mail_id;
                                }
                                else if (ibusInstitutionContacts.idoBase.two_fa_mode_value == InstitutionConstants.Institution.two_fa_mode_sms)
                                {
                                    ibusInstitutionContacts.idoBase.two_fa_mobile_no = ibusInstitutionContacts.idoBase.contact_phone_number;
                                }
                            }
                            Save();
                        }
                        else
                        {
                            ibusInstitutionContacts.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1504) });
                        }
                    }
                    else
                    {
                        ibusInstitutionContacts.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1524) });

                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void ValidateInstitutionRegistrationOTP(string otp)
        {
            try
            {
                if (ibusInstitutionContacts.errorMsgList == null)
                    ibusInstitutionContacts.errorMsgList = new List<uMessage>();
                if (ibusInstitutionContacts.userInfo == null)
                {
                    ibusInstitutionContacts.userInfo = DBInfo.iDBInfo.iUserInfo;
                }
                if (ibusInstitutionContacts != null && ibusInstitutionContacts.idoBase != null && ibusInstitutionContacts.idoBase.institution_contact_id > 0)
                {
                    Open();
                    if (!string.IsNullOrWhiteSpace(otp) && ibusInstitutionContacts.idoBase.otp > 0 && ibusInstitutionContacts.idoBase.otp_verified == MasterConstants.NoConst)
                    {
                        if (!OTPExpiredornot(ibusInstitutionContacts.idoBase.otp_sent_datetime))
                        {
                            if (ibusInstitutionContacts.idoBase.otp == Convert.ToInt64(otp))
                            {
                                ibusInstitutionContacts.idoBase.otp_verified = MasterConstants.YesConst;
                                // ibusInstitutionContacts.idoBase.verified_email_id = ibusInstitutionContacts.idoBase.contact_mail_id;
                                Save();
                            }
                            else
                            {
                                if (ibusInstitutionContacts.errorMsgList == null)
                                    ibusInstitutionContacts.errorMsgList = new List<uMessage>();
                                ibusInstitutionContacts.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1503) });
                            }
                        }
                        else
                        {
                            if (ibusInstitutionContacts.errorMsgList == null)
                                ibusInstitutionContacts.errorMsgList = new List<uMessage>();
                            ibusInstitutionContacts.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1520) });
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
        public void VerifyOTPForInstitutionLogin(String INSTITUTION_NO)
        {
            try
            {
                if (ibusInstitutionContacts.errorMsgList == null)
                    ibusInstitutionContacts.errorMsgList = new List<uMessage>();
                if (ibusInstitutionContacts.userInfo == null)
                {
                    ibusInstitutionContacts.userInfo = DBInfo.iDBInfo.iUserInfo;
                }
                if (ibusInstitutionContacts != null && ibusInstitutionContacts.idoBase != null && ibusInstitutionContacts.idoBase.contact_mail_id != null)
                {
                    string Qruery = " Select empc.* from App_Institution em WITH(NOLOCK) left join APP_INSTITUTION_CONTACTS empc WITH(NOLOCK) on empc.INSTITUTION_ID=em.INSTITUTION_ID" +
                        " where empc.CONTACT_MAIL_ID=@CONTACT_MAIL_D AND EM.INSTITUTION_NO=@INSTITUTION_NO  ";

                    busInstitutionContacts lbusInstitutionContacts = dlBase.Select<busInstitutionContacts>(Qruery,
                        new string[] { "@CONTACT_MAIL_D", "@INSTITUTION_NO" },
                        new object[] { ibusInstitutionContacts.idoBase.contact_mail_id, INSTITUTION_NO }
                        ).FirstOrDefault();

                    if (lbusInstitutionContacts != null)
                    {
                        if (!string.IsNullOrWhiteSpace(Convert.ToString(ibusInstitutionContacts.idoBase.temp_otp)) && lbusInstitutionContacts.idoBase.otp > 0 && ibusInstitutionContacts.idoBase.otp_verified == MasterConstants.NoConst)
                        {
                            if (!OTPExpiredornot(lbusInstitutionContacts.idoBase.otp_sent_datetime))
                            {
                                if (lbusInstitutionContacts.idoBase.otp == Convert.ToInt64(Convert.ToString(ibusInstitutionContacts.idoBase.temp_otp)))
                                {
                                    ibusInstitutionContacts = lbusInstitutionContacts;
                                    ibusInstitutionContacts.idoBase.otp_verified = MasterConstants.YesConst;
                                    ibusInstitutionContacts.idoBase.verified_email_id = lbusInstitutionContacts.idoBase.contact_mail_id;
                                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                                    blBase lblBase = new blBase(ibusInstitutionContacts);
                                    lblBase.Save();
                                }
                                else
                                {
                                    if (ibusInstitutionContacts.errorMsgList == null)
                                        ibusInstitutionContacts.errorMsgList = new List<uMessage>();
                                    ibusInstitutionContacts.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1503) });
                                }
                            }
                            else
                            {
                                if (ibusInstitutionContacts.errorMsgList == null)
                                    ibusInstitutionContacts.errorMsgList = new List<uMessage>();
                                ibusInstitutionContacts.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1520) });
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




        public string ValidateInstitutionRegistrationpasswordLinkExpiredorNot()
        {
            string is_expired = MasterConstants.YesConst;
            try
            {
                if (ibusInstitutionContacts != null && ibusInstitutionContacts.idoBase != null && ibusInstitutionContacts.idoBase.institution_contact_id > 0)
                {
                    Open();
                    if (ibusInstitutionContacts.idoBase.url_sent_datetime != null)
                    {
                        double difference = (DateTime.Now - ibusInstitutionContacts.idoBase.url_sent_datetime.Value).TotalMinutes;
                        string meta_data_value = AdminWrapper.GetMetadataValueBasedOnMetadataName(MasterConstants.CommonOTPValidation.Application_Common_Configuration_Id, MasterConstants.CommonOTPValidation.Institution_Common_Configuration_Const, MasterConstants.CommonOTPValidation.Link_Expiry_Minutes_Metadata_Name);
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

        public void OpenInstitutionContact()
        {
            try
            {
                if (ibusInstitutionContacts?.idoBase?.institution_contact_id > 0)
                {
                    Open();
                    ibusInstitutionContacts.ientAddress = LoadAddress(ibusInstitutionContacts.idoBase.address_id);
                    ibusInstitutionContacts.ientPhotoFile = LoadPhotoFile(ibusInstitutionContacts.idoBase.photo_file_id);
                    LoadInstitutionContactPermitType();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void OpenInstitutionContactByContactMailID()
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(ibusInstitutionContacts.idoBase.contact_mail_id))
                {

                    cdoInstitutionContacts lcdoInstitutionContacts = dlBase.Select<cdoInstitutionContacts>(new string[] { "CONTACT_MAIL_ID" }, new string[] { "=" }, new object[] { ibusInstitutionContacts.idoBase.contact_mail_id }).ToList().FirstOrDefault();

                    if (lcdoInstitutionContacts != null && lcdoInstitutionContacts.institution_contact_id > 0)
                    {
                        ibusInstitutionContacts.idoBase = lcdoInstitutionContacts;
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

                ibusInstitutionContacts.errorMsgList = new List<uMessage>();
                if (ibusInstitutionContacts != null && ibusInstitutionContacts.idoBase != null &&
                    ibusInstitutionContacts.idoBase.institution_contact_id > 0 &&
                    ibusInstitutionContacts.ientPhotoFile != null)
                {
                    blInstitutionContactsPhotoFile lblInstitutionContactsPhotoFile = new blInstitutionContactsPhotoFile(ibusInstitutionContacts.ientPhotoFile);
                    ibusInstitutionContacts.ientPhotoFile = lblInstitutionContactsPhotoFile.SaveAndWritePhotoFile(ibusInstitutionContacts.idoBase.institution_contact_id, ibusInstitutionContacts.ientPhotoFile.PhotoFileId);

                    if (ibusInstitutionContacts.ientPhotoFile != null &&
                        ibusInstitutionContacts.ientPhotoFile.PhotoFileId > 0)
                    {
                        ibusInstitutionContacts.idoBase.photo_file_id = ibusInstitutionContacts.ientPhotoFile.PhotoFileId;
                        blBase lblBase = new blBase(ibusInstitutionContacts);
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

        public void CreateNewInstitutionContact()
        {
            try
            {
                ibusInstitutionContacts.idoBase.effective_date = DateTime.Today;
                ibusInstitutionContacts.idoBase.status_value = MasterConstants.common.ActiveStatus;
                ibusInstitutionContacts.ientAddress = new srvMasterServiceUtility().CreateNewAddress();
                LoadInstitutionContactPermitType();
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
                if (ibusInstitutionContacts != null && ibusInstitutionContacts.idoBase.institution_contact_id > 0)
                {
                    Open();

                    if (ibusInstitutionContacts != null && !string.IsNullOrWhiteSpace(oTP) && !string.IsNullOrWhiteSpace(ibusInstitutionContacts.idoBase.two_fa_passcode))
                    {
                        if (!OTPExpiredornot(ibusInstitutionContacts.idoBase.otp_sent_datetime))
                        {
                            if (oTP == ibusInstitutionContacts.idoBase.two_fa_passcode)
                            {
                                SaveLoginAndSendMailConfirmation(true);
                                //ibusInstitutionContacts.idoBase.last_login_datetime = ibusInstitutionContacts.idoBase.current_login_datetime;
                                //ibusInstitutionContacts.idoBase.current_login_datetime = DateTime.Now;
                                //ibusInstitutionContacts.idoBase.two_fa_verified_flag = MasterConstants.YesConst;
                                //ibusInstitutionContacts.idoBase.retry_password_count = 0;
                                //ibusInstitutionContacts.idoBase.is_locked = MasterConstants.NoConst;
                                //blBase lBase = new blBase(ibusInstitutionContacts);
                                //lBase.Save();
                            }
                            else
                            {
                                ibusInstitutionContacts.errorMsgList = new List<uMessage>();
                                ibusInstitutionContacts.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1503) });
                            }
                        }
                        else
                        {
                            ibusInstitutionContacts.errorMsgList = new List<uMessage>();
                            ibusInstitutionContacts.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1521) });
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
                GenerateTFAOTPAndSaveinInstitutionContact();
                string email_id = string.Empty;
                if (ibusInstitutionContacts != null && ibusInstitutionContacts.idoBase != null)
                {
                    email_id = ibusInstitutionContacts.idoBase.verified_email_id;
                    Galaxy.Common.UserInfo aUserInfo = ApplicationWrapper.SetStaticUserInfo();
                    //List<string> paramerters = GetParametersForEmailTo2FactorAuthenticationForLogin();
                    //EmailWrapper.SendEmailAsync(email_id, paramerters, EmailTemplatesConstants.TwoFActorAuthentication, aUserInfo);
                    //InsertInstitutionRegistrationEmailHistoryByCommunicationTracking(lcdoCommunicationTracking, DBInfo.iDBInfo.iUserInfo, abusInstitutionRegistration);

                    blInstitutionEmail.SendTFAOTPViaMail(ibusInstitutionContacts, aUserInfo);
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
                GenerateTFAOTPAndSaveinInstitutionContact();
                string email_id = string.Empty;
                if (ibusInstitutionContacts != null && ibusInstitutionContacts.idoBase != null)
                {
                    email_id = ibusInstitutionContacts.idoBase.verified_email_id;
                    Galaxy.Common.UserInfo aUserInfo = ApplicationWrapper.SetStaticUserInfo();

                    //List<string> paramerters = GetParametersForEmailTo2FactorAuthenticationForLogin();
                    //EmailWrapper.SendEmailAsync(email_id, paramerters, EmailTemplatesConstants.TwoFActorAuthentication, aUserInfo);
                    //InsertInstitutionRegistrationEmailHistoryByCommunicationTracking(lcdoCommunicationTracking, DBInfo.iDBInfo.iUserInfo, abusInstitutionRegistration);

                    blInstitutionEmail.ReSendTFAOTPViaMail(ibusInstitutionContacts, aUserInfo);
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

        private void GenerateTFAOTPAndSaveinInstitutionContact()
        {
            try
            {
                if (ibusInstitutionContacts != null && ibusInstitutionContacts.idoBase != null)
                {
                    string otp = ApplicationWrapper.GetOneTimeOTPNumber();
                    ibusInstitutionContacts.idoBase.two_fa_passcode = otp;
                    ibusInstitutionContacts.idoBase.otp_sent_datetime = DateTime.Now;
                    ibusInstitutionContacts.idoBase.two_fa_verified_flag = MasterConstants.NoConst;
                    blBase lblbase = new blBase(ibusInstitutionContacts);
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
                if (ibusInstitutionContacts != null && ibusInstitutionContacts.idoBase != null)
                {
                    lstparamerters.Add("Institution");
                    lstparamerters.Add(ibusInstitutionContacts.idoBase.contact_first_name + " " + ibusInstitutionContacts.idoBase.contact_sur_name);
                    lstparamerters.Add(ibusInstitutionContacts.idoBase.two_fa_passcode);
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

        public void SaveInstitutionContact()
        {
            try
            {
                if (ibusInstitutionContacts != null && ibusInstitutionContacts.idoBase != null)
                {
                    ValidateInstitutionContactSave();
                    if (ibusInstitutionContacts.errorMsgList == null || ibusInstitutionContacts.errorMsgList.Count == 0)
                    {
                        //Save();
                        if (ibusInstitutionContacts.ientAddress != null)
                        {
                            PortalRegistrationLogic lExternalServiceLogics = new PortalRegistrationLogic();
                            ibusInstitutionContacts.ientAddress.ReferenceTypeValue = MasterConstants.ReferenceType.Institution;
                            ibusInstitutionContacts.ientAddress.ReferenceId = ibusInstitutionContacts.idoBase.institution_contact_id;
                            ibusInstitutionContacts.ientAddress = lExternalServiceLogics.SavePortalAddress(ibusInstitutionContacts.ientAddress);
                            if (ibusInstitutionContacts.ientAddress != null && ibusInstitutionContacts.ientAddress.AddressId > 0)
                            {
                                if (ibusInstitutionContacts.idoBase.address_id == 0)
                                {
                                    ibusInstitutionContacts.idoBase.address_id = ibusInstitutionContacts.ientAddress.AddressId;
                                }
                            }
                        }
                        if (ibusInstitutionContacts != null && ibusInstitutionContacts.idoBase != null &&
                    // ibusInstitutionContacts.idoBase.institution_contact_id > 0 &&
                    ibusInstitutionContacts.ientPhotoFile != null)
                        {
                            blInstitutionContactsPhotoFile lblInstitutionContactsPhotoFile = new blInstitutionContactsPhotoFile(ibusInstitutionContacts.ientPhotoFile);
                            ibusInstitutionContacts.ientPhotoFile = lblInstitutionContactsPhotoFile.SaveAndWritePhotoFile(ibusInstitutionContacts.idoBase.institution_contact_id, ibusInstitutionContacts.ientPhotoFile.PhotoFileId);

                            if (ibusInstitutionContacts.ientPhotoFile != null &&
                                ibusInstitutionContacts.ientPhotoFile.PhotoFileId > 0)
                            {
                                ibusInstitutionContacts.idoBase.photo_file_id = ibusInstitutionContacts.ientPhotoFile.PhotoFileId;
                                //blBase lblBase = new blBase(ibusInstitutionContacts);
                                //lblBase.Save();
                            }
                        }
                        Save();
                        if (ibusInstitutionContacts != null && ibusInstitutionContacts.idoBase.institution_contact_id > 0)
                        {
                            if (ibusInstitutionContacts.ilstbusInstitutionContactPermitType != null && ibusInstitutionContacts.ilstbusInstitutionContactPermitType.Count > 0)
                            {
                                foreach (var obj in ibusInstitutionContacts.ilstbusInstitutionContactPermitType)
                                {
                                    obj.idoBase.institution_contact_id = ibusInstitutionContacts.idoBase.institution_contact_id;
                                    blInstitutionContactPermitType lblInstitutionContactPermitType = new blInstitutionContactPermitType(obj);
                                    lblInstitutionContactPermitType.SaveInstitutionContactPermitType();

                                }

                            }
                        }

                        if (ibusInstitutionContacts.idoBase.update_seq <= 1)
                        {
                            SendEmailToInstitutionContactInThread();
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

        private void SendEmailToInstitutionContactInThread()
        {
            try
            {
                Thread SecondThread = null;
                SecondThread = new Thread(
               new ThreadStart(() => SendEmailToInstitutionContact(ibusInstitutionContacts.userInfo, ibusInstitutionContacts)));
                SecondThread.IsBackground = true;
                SecondThread.Start();
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void SendEmailToInstitutionContact(Galaxy.Common.UserInfo aUserInfo, busInstitutionContacts abusInstitutionContacts)
        {
            try
            {
                abusInstitutionContacts = GenerateOTPAndSaveinInstitutionContact(abusInstitutionContacts);
                string email_id = string.Empty;
                if (abusInstitutionContacts != null && abusInstitutionContacts.idoBase != null && abusInstitutionContacts.idoBase.institution_id > 0 && abusInstitutionContacts.idoBase.institution_contact_id > 0)
                {
                    email_id = abusInstitutionContacts.idoBase.contact_mail_id;
                    busInstitution lbusInstitution = new busInstitution();
                    lbusInstitution.idoBase.institution_id = abusInstitutionContacts.idoBase.institution_id;
                    aUserInfo = ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();

                    blInstitutionEmail.SendEmailToInstitutionContact(lbusInstitution, abusInstitutionContacts, aUserInfo);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }



        private List<string> GetParametersForEmailToInstitutionContact(busInstitution abusInstitution, busInstitutionContacts abusInstitutionContacts)
        {
            List<string> lstparamerters = new List<string>();
            try
            {
                if (abusInstitutionContacts != null && abusInstitutionContacts.idoBase != null)
                {
                    lstparamerters.Add(abusInstitutionContacts.idoBase.contact_first_name + " " + abusInstitutionContacts.idoBase.contact_sur_name);
                    lstparamerters.Add(abusInstitution.idoBase.organization_name);
                    lstparamerters.Add(abusInstitution.idoBase.institution_no);
                    lstparamerters.Add(abusInstitutionContacts.idoBase.otp.ToString());
                    lstparamerters.Add(GeneratePasswordCreationLinkForInstitutionContact(abusInstitution, abusInstitutionContacts));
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

        private string GeneratePasswordCreationLinkForInstitutionContact(busInstitution abusInstitution, busInstitutionContacts abusInstitutionContacts)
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

        private void ValidateInstitutionContactSave()
        {
            try
            {
                ibusInstitutionContacts.errorMsgList ??= new List<uMessage>();
                CheckIfInstitutionContactEmailIdAlreadyExists();
                //FIDREquestrackerpoints 108
                // CheckIfInstitutionContactPhoneNumberAlreadyExists();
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
                if (ibusInstitutionContacts.idoBase.contact_type_value == MasterConstants.common.Contact_Type_Admin)
                {
                    cdoInstitutionContacts lcdoInstitutionContacts = dlBase.Select<cdoInstitutionContacts>(new string[] { "INSTITUTION_CONTACT_ID", "INSTITUTION_ID", "CONTACT_TYPE_VALUE" }, new string[] { "!=", "=", "=" }, new object[] { ibusInstitutionContacts.idoBase.institution_contact_id, ibusInstitutionContacts.idoBase.institution_id, ibusInstitutionContacts.idoBase.contact_type_value }).ToList().FirstOrDefault();
                    if (lcdoInstitutionContacts != null)
                    {
                        ibusInstitutionContacts.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5020) });
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void CheckIfInstitutionContactPhoneNumberAlreadyExists()
        {
            try
            {
                cdoInstitutionContacts lcdoInstitutionContacts = dlBase.Select<cdoInstitutionContacts>(new string[] { "INSTITUTION_CONTACT_ID", "CONTACT_PHONE_NUMBER" }, new string[] { "!=", "=" },
                    new object[] { ibusInstitutionContacts.idoBase.institution_contact_id, ibusInstitutionContacts.idoBase.contact_phone_number }).FirstOrDefault();
                if (lcdoInstitutionContacts != null)
                {
                    ibusInstitutionContacts.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5010) });
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void CheckIfInstitutionContactEmailIdAlreadyExists()
        {
            try
            {
                cdoInstitutionContacts lcdoInstitutionContacts = dlBase.Select<cdoInstitutionContacts>(new string[] { "INSTITUTION_ID", "CONTACT_MAIL_ID", "INSTITUTION_CONTACT_ID" },
                  new string[] { "=", "=", "!=" }, new object[] { ibusInstitutionContacts.idoBase.institution_id, ibusInstitutionContacts.idoBase.contact_mail_id, ibusInstitutionContacts.idoBase.institution_contact_id }).FirstOrDefault();
                //cdoInstitution lcdoInstitution = dlBase.Select<cdoInstitution>(new string[] { "INSTITUTION_ID","CONTACT_MAIL_IDs" },
                //  new string[] { "=","=" }, new object[] { ibusInstitutionContacts.idoBase.institution_id, ibusInstitutionContacts.idoBase.contact_mail_id}).ToList().FirstOrDefault();

                if (lcdoInstitutionContacts != null)
                {
                    ibusInstitutionContacts.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5011) });
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void SentOTPforFogetPassword(string InstitutionNo, string EmailId)
        {
            busInstitutionContacts lbusInstitutionContacts = new busInstitutionContacts();
            try
            {
                string Qruery = @"select ca.*from APP_INSTITUTION_CONTACTS CA with(nolock) join APP_INSTITUTION em with(nolock) on em.INSTITUTION_ID = ca.INSTITUTION_ID 
                        where em.INSTITUTION_NO = @INSTITUTION_NO and ca.VERIFIED_EMAIL_ID = @VERIFIED_EMAIL_ID";

                lbusInstitutionContacts = dlBase.Select<busInstitutionContacts>(Qruery,
                    new string[] { "@INSTITUTION_NO", "@VERIFIED_EMAIL_ID" },
                    new object[] { InstitutionNo, EmailId }
                    ).FirstOrDefault();

                if (lbusInstitutionContacts != null && lbusInstitutionContacts.idoBase.institution_contact_id > 0)
                {
                    ibusInstitutionContacts.idoBase = lbusInstitutionContacts.idoBase.DeepClone();
                    GenerateOTPAndSaveinInstitutionContact(true);

                    // busInstitution lbusInstitution = new busInstitution();
                    //lbusInstitution.idoBase.institution_id = lbusInstitutionContacts.idoBase.institution_id;
                    // new blInstitution(lbusInstitution).Open();
                    //string email_id = string.Empty;
                    if (ibusInstitutionContacts != null && ibusInstitutionContacts.idoBase != null)
                    {
                        ////// remove
                        //email_id = ibusInstitutionContacts.idoBase.verified_email_id;
                        //Galaxy.Common.UserInfo aUserInfo = ApplicationWrapper.SetStaticUserInfo();
                        //List<string> paramerters = GetParametersForEmailForgetPasswordForLogin(lbusInstitution.idoBase.organization_name,"Institution");
                        //EmailWrapper.SendEmailAsync(email_id, paramerters, EmailTemplatesConstants.LoginForgetPassword, aUserInfo);
                        ////ibusInstitutionContacts = lbusInstitutionContacts;
                        //ibusInstitutionContacts.idoBase.otp = 0;

                        blInstitutionEmail.SentOTPForgetforInstitutionPassword(ibusInstitutionContacts);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private List<string> GetParametersForEmailForgetPasswordForLogin(string InstitutionName, string paramFor = "")
        {
            List<string> lstparamerters = new List<string>();
            try
            {
                if (ibusInstitutionContacts != null && ibusInstitutionContacts.idoBase != null)
                {
                    lstparamerters.Add(ibusInstitutionContacts.idoBase.contact_first_name + " " + ibusInstitutionContacts.idoBase.contact_sur_name);
                    lstparamerters.Add(InstitutionName);
                    lstparamerters.Add(paramFor);
                    lstparamerters.Add(ibusInstitutionContacts.idoBase.otp.ToString());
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
                if (ibusInstitutionContacts != null && ibusInstitutionContacts.idoBase.institution_contact_id > 0)
                {
                    Open();

                    if (!string.IsNullOrWhiteSpace(otp) && ibusInstitutionContacts.idoBase.otp > 0 && ibusInstitutionContacts.idoBase.otp_verified == MasterConstants.NoConst)
                    {
                        if (!OTPExpiredornot(ibusInstitutionContacts.idoBase.otp_sent_datetime))
                        {
                            if (ibusInstitutionContacts.idoBase.otp == Convert.ToInt64(otp))
                            {
                                ibusInstitutionContacts.idoBase.retry_password_count = 0;
                                ibusInstitutionContacts.idoBase.is_locked = MasterConstants.NoConst;
                                ibusInstitutionContacts.idoBase.otp_verified = MasterConstants.YesConst;
                                ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                                Save();
                            }
                            else
                            {
                                ibusInstitutionContacts.errorMsgList = new List<uMessage>();
                                ibusInstitutionContacts.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1503) });
                            }
                        }
                        else
                        {
                            ibusInstitutionContacts.errorMsgList = new List<uMessage>();
                            ibusInstitutionContacts.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1520) });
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

        public void SendOTPToInstitutionConatctNo()
        {
            try
            {

                string otp = ApplicationWrapper.GetOneTimeOTPNumber();
                ibusInstitutionContacts.idoBase.otp = Convert.ToInt64(otp);
                ibusInstitutionContacts.idoBase.otp_sent_datetime = DateTime.Now;
                ibusInstitutionContacts.idoBase.otp_verified = MasterConstants.NoConst;
                Save();
                //SendMessagetoInstitutionContactNo

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }

        }
        public void VerifyOTPforInstitutionContactNO()
        {
            try
            {
                if (ibusInstitutionContacts.idoBase.institution_contact_id > 0)
                {
                    Open();
                    if (ibusInstitutionContacts.errorMsgList == null)
                    {
                        ibusInstitutionContacts.errorMsgList = new List<uMessage>();
                    }

                    // Initialize user info if null
                    if (ibusInstitutionContacts.userInfo == null)
                    {
                        ibusInstitutionContacts.userInfo = DBInfo.iDBInfo.iUserInfo;
                    }


                    if (ibusInstitutionContacts != null &&
                        ibusInstitutionContacts.idoBase != null &&
                        ibusInstitutionContacts.idoBase.temp_otp != null)
                    {
                        // Check if the OTP is correct and has not been verified yet
                        if (ibusInstitutionContacts.idoBase.otp > 0 &&
                            ibusInstitutionContacts.idoBase.otp_verified == MasterConstants.NoConst)
                        {
                            if (!OTPExpiredornot(ibusInstitutionContacts.idoBase.otp_sent_datetime))
                            {
                                if (ibusInstitutionContacts.idoBase.otp == ibusInstitutionContacts.idoBase.temp_otp)
                                {
                                    // Mark OTP as verified
                                    ibusInstitutionContacts.idoBase.otp_verified = MasterConstants.YesConst;
                                    ibusInstitutionContacts.idoBase.verified_mobile_no = ibusInstitutionContacts.idoBase.contact_phone_number;
                                    Save();
                                }
                                else
                                {
                                    // Add error message for incorrect OTP
                                    ibusInstitutionContacts.errorMsgList.Add(new uMessage()
                                    {
                                        errorMsgType = messageType.Error,
                                        errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1503)
                                    });
                                }
                            }
                            else
                            {
                                // Add error message for incorrect OTP
                                ibusInstitutionContacts.errorMsgList.Add(new uMessage()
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

                if (ibusInstitutionContacts.errorMsgList == null)
                {
                    ibusInstitutionContacts.errorMsgList = new List<uMessage>();
                }

                // Initialize user info if null
                if (ibusInstitutionContacts.userInfo == null)
                {
                    ibusInstitutionContacts.userInfo = DBInfo.iDBInfo.iUserInfo;
                }

                // Variables for new and confirm passwords
                string current_password = string.Empty;
                string new_password = string.Empty;
                string confirm_password = string.Empty;

                if (ibusInstitutionContacts != null && ibusInstitutionContacts.idoBase != null)
                {
                    // Check if the current, new, and confirm passwords are not empty
                    if (!string.IsNullOrWhiteSpace(ibusInstitutionContacts.idoBase.current_password) &&
                        !string.IsNullOrWhiteSpace(ibusInstitutionContacts.idoBase.new_password) &&
                        !string.IsNullOrWhiteSpace(ibusInstitutionContacts.idoBase.confirm_password))
                    {
                        current_password = ibusInstitutionContacts.idoBase.current_password;
                        new_password = ibusInstitutionContacts.idoBase.new_password;
                        confirm_password = ibusInstitutionContacts.idoBase.confirm_password;

                        if (encryption_token != null && encryption_token.Count == 2)
                        {
                            current_password = AESEncryption.AESDecrypt(current_password, encryption_token);
                            new_password = AESEncryption.AESDecrypt(new_password, encryption_token);
                            confirm_password = AESEncryption.AESDecrypt(confirm_password, encryption_token);
                        }

                        // Verify the current password
                        string storedPassword = AESEncryption.AESDecrypt22(ibusInstitutionContacts.idoBase.password);
                        if (storedPassword == current_password)
                        {
                            // Check if the new password and confirm password match
                            if (new_password == confirm_password)
                            {
                                // Encrypt and save the new password
                                ibusInstitutionContacts.idoBase.password = AESEncryption.AESEncrypt22(new_password);
                                ibusInstitutionContacts.idoBase.password_last_changed_date = DateTime.Now;
                                Save();
                            }
                            else
                            {
                                // Add error message for password mismatch
                                ibusInstitutionContacts.errorMsgList.Add(new uMessage()
                                {
                                    errorMsgType = messageType.Error,
                                    errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1504)
                                });
                            }
                        }
                        else
                        {
                            // string errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1518);

                            ibusInstitutionContacts.errorMsgList.Add(new uMessage()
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
        public void ResetPasswordForInstitutioncontacts()
        {
            try
            {

                if (ibusInstitutionContacts != null)
                {
                    SendEmailToInstitutionContactForRestPassword(ibusInstitutionContacts.userInfo, ibusInstitutionContacts);
                    ibusInstitutionContacts.infoMessge = new uMessage();
                    ibusInstitutionContacts.infoMessge.errorMsg = "Reset link has been sent to the Email of the Institution Contact.";
                }


            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }
        public void SendEmailToInstitutionContactForRestPassword(Galaxy.Common.UserInfo aUserInfo, busInstitutionContacts abusInstitutionContacts)
        {
            try
            {
                abusInstitutionContacts = GenerateOTPAndSaveinInstitutionContact(abusInstitutionContacts);
                string email_id = string.Empty;
                if (abusInstitutionContacts != null && abusInstitutionContacts.idoBase != null)
                {
                    email_id = abusInstitutionContacts.idoBase.contact_mail_id;
                    aUserInfo = ApplicationWrapper.SetStaticUserInfo();
                    blInstitutionEmail.ResetPasswordforAddedContact(aUserInfo, abusInstitutionContacts, email_id);
                    //InsertInstitutionRegistrationEmailHistoryByCommunicationTracking(lcdoCommunicationTracking, aUserInfo, aInstitutionContacts);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }

        }

        private void ResetPasswordforAddedContact(Galaxy.Common.UserInfo aUserInfo, busInstitutionContacts abusInstitutionContacts, string email_id)
        {
            List<string> paramerters = GetParametersForEmailToInstitutionContact(abusInstitutionContacts);
            EmailWrapper.SendEmailAsync(email_id, paramerters, EmailTemplatesConstants.InstitutionContactResetpasswordMail, aUserInfo);
        }

        private List<string> GetParametersForEmailToInstitutionContact(busInstitutionContacts abusInstitutionContacts)
        {
            List<string> lstparamerters = new List<string>();
            try
            {
                if (abusInstitutionContacts != null && abusInstitutionContacts.idoBase != null)
                {
                    lstparamerters.Add(abusInstitutionContacts.idoBase.contact_first_name + " " + abusInstitutionContacts.idoBase.contact_sur_name);
                    lstparamerters.Add(abusInstitutionContacts.idoBase.otp.ToString());
                    lstparamerters.Add(GeneratePasswordResetLinkForInstitutionContact(abusInstitutionContacts));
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
        private string GeneratePasswordResetLinkForInstitutionContact(busInstitutionContacts abusInstitutionContacts)
        {
            string link = string.Empty;
            try
            {
                string url = ConfigurationManager.AppSettings["ResetInstitutionOTPURL"];
                if (!string.IsNullOrWhiteSpace(url))
                {
                    string encrypted_reference_type = AESEncryption.AESEncrypt22(MasterConstants.ReferenceType.Institution);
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

        public void ResentOTPforInstitution(long data)
        {
            try
            {
                if (data > 0)
                {
                    ibusInstitutionContacts.idoBase.institution_contact_id = data;
                    blBase lblbase = new blBase(ibusInstitutionContacts);
                    lblbase.Open();
                    if (ibusInstitutionContacts != null && ibusInstitutionContacts.idoBase.institution_contact_id > 0)
                    {
                        GenerateOTPAndSaveinInstitutionContact(true);
                        //busInstitution lbusInstitution = new busInstitution();
                        //lbusInstitution.idoBase.institution_id = ibusInstitutionContacts.idoBase.institution_id;
                        //new blInstitution(lbusInstitution).Open();
                        //string email_id = string.Empty;
                        if (ibusInstitutionContacts != null && ibusInstitutionContacts.idoBase != null)
                        {
                            //email_id = ibusInstitutionContacts.idoBase.verified_email_id;
                            //Galaxy.Common.UserInfo aUserInfo = ApplicationWrapper.SetStaticUserInfo();
                            //List<string> paramerters = GetParametersForEmailForgetPasswordForLogin(lbusInstitution.idoBase.organization_name,"OTP for Institution Contact Registration");
                            //EmailWrapper.SendEmailAsync(email_id, paramerters, EmailTemplatesConstants.ReSentOTPor2FACODE, aUserInfo);

                            //blInstitutionRegistrationEmail.ResentOTPforInstitutionRegistration(ibusInstitutionContacts);
                            ibusInstitutionContacts.infoMessge = new uMessage();
                            ibusInstitutionContacts.infoMessge.errorMsg = "Otp has been sent to your registered mail id";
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
        public void ResentOTPforInstitutionContactLogin(string Institution_no)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(ibusInstitutionContacts.idoBase.contact_mail_id))
                {

                    cdoInstitutionContacts lcdoInstitutionContacts = dlBase.Select<cdoInstitutionContacts>(new string[] { "CONTACT_MAIL_ID" }, new string[] { "=" }, new object[] { ibusInstitutionContacts.idoBase.contact_mail_id }).ToList().FirstOrDefault();

                    if (lcdoInstitutionContacts != null && lcdoInstitutionContacts.institution_contact_id > 0)
                    {
                        ibusInstitutionContacts.idoBase = lcdoInstitutionContacts;
                        GenerateOTPAndSaveinInstitutionContact(true);
                        busInstitution lbusInstitution = new busInstitution();
                        lbusInstitution.idoBase.institution_id = lcdoInstitutionContacts.institution_id;
                        new blInstitution(lbusInstitution).Open();
                        string email_id = string.Empty;
                        if (ibusInstitutionContacts != null && ibusInstitutionContacts.idoBase != null)
                        {
                            email_id = lcdoInstitutionContacts.contact_mail_id;
                            Galaxy.Common.UserInfo aUserInfo = ApplicationWrapper.SetStaticUserInfo();
                            List<string> paramerters = GetParametersForEmailForgetPasswordForLogin(lbusInstitution.idoBase.organization_name, "OTP for Institution Contact Registration");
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

        public void ResentCodeforInstitution2FA(long data)
        {
            try
            {
                if (data > 0)
                {
                    ibusInstitutionContacts.idoBase.institution_contact_id = data;
                    blBase lblbase = new blBase(ibusInstitutionContacts);
                    lblbase.Open();
                    if (ibusInstitutionContacts != null && ibusInstitutionContacts.idoBase.institution_contact_id > 0)
                    {
                        if (ibusInstitutionContacts.idoBase.two_fa_mode_value == MasterConstants.two_fa_mode_email)
                        {
                            ResentTFAOTPViaMail();
                        }
                        else if (ibusInstitutionContacts.idoBase.two_fa_mode_value == MasterConstants.two_fa_mode_sms)
                        {
                            //SendOTPViaSMS(lbusInstitutionContacts);
                        }
                        else
                        {
                            ResentTFAOTPViaMail();
                            //SendOTPViaSMS(lbusInstitutionContacts);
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
                    lentIntStringData.Data2 = MasterConstants.CommonOTPValidation.Institution_Common_Configuration_Const;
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
        public void ResendLinkForinstitutionContact()
        {
            try
            {
                this.Open();
                if (ibusInstitutionContacts != null)
                {
                    Thread SecondThread = null;
                    SecondThread = new Thread(
                   new ThreadStart(() => SendEmailToInstitutionContactForResetPassword(ibusInstitutionContacts.userInfo, ibusInstitutionContacts)));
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
        public void SendEmailToInstitutionContactForResetPassword(Galaxy.Common.UserInfo aUserInfo, busInstitutionContacts abusInstitutionContacts)
        {
            try
            {
                abusInstitutionContacts = GenerateOTPAndSaveinInstitutionContacts(abusInstitutionContacts);
                string email_id = string.Empty;
                if (abusInstitutionContacts != null && abusInstitutionContacts.idoBase != null)
                {
                    email_id = abusInstitutionContacts.idoBase.contact_mail_id;
                    aUserInfo = ApplicationWrapper.SetStaticUserInfo();
                    List<string> paramerters = GetParametersForEmailToInstitutionContacts(abusInstitutionContacts);
                    EmailWrapper.SendEmail(email_id, paramerters, EmailTemplatesConstants.InstitutionPrimaryContactApprovedMail, aUserInfo);
                    //InsertAgentRegistrationEmailHistoryByCommunicationTracking(lcdoCommunicationTracking, aUserInfo, aAgentContacts);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }

        }
        private busInstitutionContacts GenerateOTPAndSaveinInstitutionContacts(busInstitutionContacts abusInstitutionContacts)
        {
            try
            {
                if (abusInstitutionContacts != null && abusInstitutionContacts.idoBase != null)
                {
                    string otp = ApplicationWrapper.GetOneTimeOTPNumber();
                    abusInstitutionContacts.idoBase.otp = Convert.ToInt64(otp);
                    abusInstitutionContacts.idoBase.url_sent_datetime = DateTime.Now;
                    abusInstitutionContacts.idoBase.otp_sent_datetime = DateTime.Now;
                    abusInstitutionContacts.idoBase.otp_verified = MasterConstants.NoConst;
                    blBase lblbase = new blBase(abusInstitutionContacts);
                    lblbase.Save();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return abusInstitutionContacts;
        }
        private List<string> GetParametersForEmailToInstitutionContacts(busInstitutionContacts abusInstitutionContacts)
        {
            List<string> lstparamerters = new List<string>();
            try
            {
                cdoInstitution lcdoInstitution = dlBase.Select<cdoInstitution>(new string[] { "INSTITUTION_ID" }, new string[] { "=" }, new object[] { ibusInstitutionContacts.idoBase.institution_id }).FirstOrDefault();


                if (abusInstitutionContacts != null && abusInstitutionContacts.idoBase != null)
                {
                    lstparamerters.Add(abusInstitutionContacts.idoBase.contact_first_name + " " + abusInstitutionContacts.idoBase.contact_sur_name);
                    lstparamerters.Add(lcdoInstitution.organization_name);
                    lstparamerters.Add(lcdoInstitution.institution_no);
                    lstparamerters.Add(abusInstitutionContacts.idoBase.otp.ToString());
                    lstparamerters.Add(GeneratePasswordResetLinkForInstitutionContacts(abusInstitutionContacts));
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
        private string GeneratePasswordResetLinkForInstitutionContacts(busInstitutionContacts abusInstitutionContacts)
        {
            string link = string.Empty;
            try
            {
                string url = ConfigurationManager.AppSettings["ValidateInstitutionOTPURL"];

                cdoInstitution lcdoInstitution = dlBase.Select<cdoInstitution>(new string[] { "INSTITUTION_ID" }, new string[] { "=" }, new object[] { ibusInstitutionContacts.idoBase.institution_id }).FirstOrDefault();
                if (!string.IsNullOrWhiteSpace(url))
                {
                    string encrypted_organization_name = AESEncryption.AESEncrypt22(lcdoInstitution.organization_name);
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

        public busInstitutionContacts LoadInstitutionAdminPrimaryContact(long EMployer_Id)
        {
            try
            {
                string query = @"select ca.* from APP_INSTITUTION_CONTACTS ca with(nolock) join APP_INSTITUTION em with(nolock) on em.INSTITUTION_ID = ca.INSTITUTION_ID
                where em.INSTITUTION_ID = @INSTITUTION_ID and ca.CONTACT_TYPE_VALUE = 'ADMIN' and ca.VERIFIED_EMAIL_ID is not null";

                busInstitutionContacts lcontact = dlBase.Select<busInstitutionContacts>(query, new string[] { "@INSTITUTION_ID" }, new object[] { EMployer_Id }).FirstOrDefault();

                return lcontact;

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void LoadInstitutionContactPermitType()
        {
            try
            {
                if (ibusInstitutionContacts != null && ibusInstitutionContacts.idoBase != null && ibusInstitutionContacts.idoBase.institution_contact_id > 0)
                {
                    List<busInstitutionContactPermitType> ilstbusInstitutionContactPermitType = dlBase.Select<busInstitutionContactPermitType>(new string[] { "INSTITUTION_CONTACT_ID" }, new string[] { "=" }, new object[] { ibusInstitutionContacts.idoBase.institution_contact_id });
                    if (ilstbusInstitutionContactPermitType != null && ilstbusInstitutionContactPermitType.Count > 0)
                    {
                        ibusInstitutionContacts.ilstbusInstitutionContactPermitType = ilstbusInstitutionContactPermitType;
                    }
                }
                LoadInitialInstitutionContactPermitType(ibusInstitutionContacts.ilstbusInstitutionContactPermitType);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void LoadInitialInstitutionContactPermitType(List<busInstitutionContactPermitType> lstbusInstitutionContactPermitType)
        {
            try
            {
                entconfigValueList lentconfigValueList = AdminWrapper.GetAllConfigValuesByConfigId(InstitutionRegistrationConstants.InstitutionRegistration.contact_permit_type);
                if (lentconfigValueList != null && lentconfigValueList.IlistConfigValue != null && lentconfigValueList.IlistConfigValue.Count > 0)
                {
                    if (ibusInstitutionContacts.ilstbusInstitutionContactPermitType == null)
                    {
                        ibusInstitutionContacts.ilstbusInstitutionContactPermitType = new List<busInstitutionContactPermitType>();
                    }
                    foreach (entConfigValue lentConfigValue in lentconfigValueList.IlistConfigValue)
                    {
                        if (!CheckPermitTypeAlreadyExists(lstbusInstitutionContactPermitType, lentConfigValue.ConfigConstant))
                        {
                            busInstitutionContactPermitType lbusInstitutionContactPermitType = new busInstitutionContactPermitType();
                            lbusInstitutionContactPermitType.idoBase.contact_permit_type_value = lentConfigValue.ConfigConstant;
                            lbusInstitutionContactPermitType.idoBase.contact_permit_type_description = lentConfigValue.ConfigConstDescription;
                            lbusInstitutionContactPermitType.idoBase.institution_contact_id = ibusInstitutionContacts.idoBase.institution_contact_id;
                            ibusInstitutionContacts.ilstbusInstitutionContactPermitType.Add(lbusInstitutionContactPermitType);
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

        private bool CheckPermitTypeAlreadyExists(List<busInstitutionContactPermitType> ilstbusInstitutionContactPermitType, string configConstant)
        {
            try
            {
                bool Result = false;
                if (ilstbusInstitutionContactPermitType != null && ilstbusInstitutionContactPermitType.Count > 0)
                {
                    busInstitutionContactPermitType lbusInstitutionContactPermitType = ilstbusInstitutionContactPermitType.Where(x => x.
                    idoBase.contact_permit_type_value == configConstant).FirstOrDefault();
                    if (lbusInstitutionContactPermitType != null)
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
