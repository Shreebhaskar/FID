using AdminUtility;
using ApplicationConstants;
using ApplicationObjects;
using ApplicationServiceUtility;
using ApplicationUtility;
using DocumentFormat.OpenXml.Office2016.Excel;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Wordprocessing;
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
    public class blEmployerContacts : blBase
    {
        public blEmployerContacts(busEmployerContacts abusEmployerContacts) : base(abusEmployerContacts)
        {
            ibusEmployerContacts = abusEmployerContacts;
            iDLBase = new dlBase(abusEmployerContacts.idoBase);
        }

        [DataMember]
        public busEmployerContacts ibusEmployerContacts { get; private set; }


        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }

        public void AuthenticateEmployer2FAOTP()
        {
            try
            {
                cdoEmployerContacts lcdoEmployerContacts = dlBase.Select<cdoEmployerContacts>(new string[] { "VERIFIED_EMAIL_ID" }, new string[] { "=" }, new object[]
                   { ibusEmployerContacts.idoBase.verified_email_id }).FirstOrDefault();

                if (lcdoEmployerContacts != null)
                {
                    ibusEmployerContacts.idoBase = lcdoEmployerContacts.DeepClone();

                    if (ibusEmployerContacts.idoBase.two_fa_enabled == MasterConstants.YesConst)
                    {
                        if (ibusEmployerContacts.idoBase.two_fa_mode_value == MasterConstants.two_fa_mode_email)
                        {
                            SendTFAOTPViaMail();
                        }
                        else if (ibusEmployerContacts.idoBase.two_fa_mode_value == MasterConstants.two_fa_mode_sms)
                        {
                            //SendOTPViaSMS(lbusEmployerContacts);
                        }
                        else
                        {
                            SendTFAOTPViaMail();
                            //SendOTPViaSMS(lbusEmployerContacts);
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
                    ibusEmployerContacts.idoBase.last_login_datetime = ibusEmployerContacts.idoBase.current_login_datetime;
                    ibusEmployerContacts.idoBase.current_login_datetime = DateTime.Now;
                    ibusEmployerContacts.idoBase.retry_password_count = 0;
                    ibusEmployerContacts.idoBase.is_locked = MasterConstants.NoConst;
                    blBase lBase = new blBase(ibusEmployerContacts);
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
                if (ibusEmployerContacts != null && ibusEmployerContacts.idoBase != null)
                {
                    email_id = ibusEmployerContacts.idoBase.verified_email_id;
                    Galaxy.Common.UserInfo aUserInfo = ApplicationWrapper.SetStaticUserInfo();
                    List<string> paramerters = GetParametersForEmailToEmployerContactForLoginSuccessFull();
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
        private List<string> GetParametersForEmailToEmployerContactForLoginSuccessFull()
        {
            List<string> lstparamerters = new List<string>();
            try
            {
                if (ibusEmployerContacts != null && ibusEmployerContacts.idoBase != null)
                {
                    lstparamerters.Add(ibusEmployerContacts.idoBase.contact_first_name + " " + ibusEmployerContacts.idoBase.contact_sur_name);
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
                GenerateOTPAndSaveinEmployerContact();
                string email_id = string.Empty;
                if (ibusEmployerContacts != null && ibusEmployerContacts.idoBase != null)
                {
                    email_id = ibusEmployerContacts.idoBase.verified_email_id;
                    Galaxy.Common.UserInfo aUserInfo = ApplicationWrapper.SetStaticUserInfo();
                    List<string> paramerters = GetParametersForEmailToEmployerContactForLogin();
                    cdoCommunicationTracking lcdoCommunicationTracking = EmailWrapper.SendEmail(email_id, paramerters, EmailTemplatesConstants.EmployerPrimaryContactApprovedMail, aUserInfo);
                    //InsertEmployerRegistrationEmailHistoryByCommunicationTracking(lcdoCommunicationTracking, DBInfo.iDBInfo.iUserInfo, abusEmployerRegistration);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private List<string> GetParametersForEmailToEmployerContactForLogin()
        {
            List<string> lstparamerters = new List<string>();
            try
            {
                if (ibusEmployerContacts != null && ibusEmployerContacts.idoBase != null)
                {
                    lstparamerters.Add(ibusEmployerContacts.idoBase.contact_first_name + " " + ibusEmployerContacts.idoBase.contact_sur_name);
                    lstparamerters.Add(ibusEmployerContacts.idoBase.contact_desingation);
                    lstparamerters.Add(ibusEmployerContacts.idoBase.contact_desingation);
                    lstparamerters.Add(ibusEmployerContacts.idoBase.otp.ToString());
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

        private void GenerateOTPAndSaveinEmployerContact(bool isforget = false)
        {
            try
            {
                if (ibusEmployerContacts != null && ibusEmployerContacts.idoBase != null)
                {
                    string otp = ApplicationWrapper.GetOneTimeOTPNumber();
                    ibusEmployerContacts.idoBase.otp = Convert.ToInt64(otp);
                    if (!isforget)
                    {
                        ibusEmployerContacts.idoBase.url_sent_datetime = DateTime.Now;
                    }
                    ibusEmployerContacts.idoBase.otp_sent_datetime = DateTime.Now;
                    ibusEmployerContacts.idoBase.otp_verified = MasterConstants.NoConst;
                    blBase lblbase = new blBase(ibusEmployerContacts);
                    lblbase.Save();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

        private busEmployerContacts GenerateOTPAndSaveinEmployerContact(busEmployerContacts abusEmployerContacts)
        {
            try
            {
                if (abusEmployerContacts != null && abusEmployerContacts.idoBase != null)
                {
                    string otp = ApplicationWrapper.GetOneTimeOTPNumber();
                    abusEmployerContacts.idoBase.otp = Convert.ToInt64(otp);
                    abusEmployerContacts.idoBase.url_sent_datetime = DateTime.Now;
                    abusEmployerContacts.idoBase.otp_sent_datetime = DateTime.Now;
                    abusEmployerContacts.idoBase.otp_verified = MasterConstants.NoConst;
                    blBase lblbase = new blBase(abusEmployerContacts);
                    lblbase.Save();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return abusEmployerContacts;
        }

        public void EmployerPasswordCreation(List<string> encryption_token)
        {
            try
            {
                if (ibusEmployerContacts.errorMsgList == null)
                    ibusEmployerContacts.errorMsgList = new List<uMessage>();
                if (ibusEmployerContacts.userInfo == null)
                {
                    ibusEmployerContacts.userInfo = DBInfo.iDBInfo.iUserInfo;
                }
                string new_password = string.Empty;
                string confirm_password = string.Empty;
                if (ibusEmployerContacts != null && ibusEmployerContacts.idoBase != null)
                {
                    if (!string.IsNullOrWhiteSpace(ibusEmployerContacts.idoBase.new_password) && !string.IsNullOrWhiteSpace(ibusEmployerContacts.idoBase.confirm_password))
                    {
                        new_password = ibusEmployerContacts.idoBase.new_password;
                        confirm_password = ibusEmployerContacts.idoBase.confirm_password;
                        if (encryption_token != null && encryption_token.Count == 2)
                        {
                            new_password = AESEncryption.AESDecrypt(new_password, encryption_token);
                            confirm_password = AESEncryption.AESDecrypt(confirm_password, encryption_token);
                        }
                        if (new_password == confirm_password)
                        {
                            ibusEmployerContacts.idoBase.password = AESEncryption.AESEncrypt22(new_password);
                            ibusEmployerContacts.idoBase.password_last_changed_date = DateTime.Now;
                            ibusEmployerContacts.idoBase.verified_email_id = ibusEmployerContacts.idoBase.contact_mail_id;
                            ibusEmployerContacts.idoBase.is_locked = MasterConstants.NoConst;
                            ibusEmployerContacts.idoBase.retry_password_count = 0;
                            if (ibusEmployerContacts.idoBase.two_fa_enabled == MasterConstants.YesConst)
                            {
                                if (ibusEmployerContacts.idoBase.two_fa_mode_value == EmployerConstants.Employer.two_fa_mode_both)
                                {
                                    ibusEmployerContacts.idoBase.two_fa_email_id = ibusEmployerContacts.idoBase.contact_mail_id;
                                    ibusEmployerContacts.idoBase.two_fa_mobile_no = ibusEmployerContacts.idoBase.contact_phone_number;
                                }
                                else if (ibusEmployerContacts.idoBase.two_fa_mode_value == EmployerConstants.Employer.two_fa_mode_email)
                                {
                                    ibusEmployerContacts.idoBase.two_fa_email_id = ibusEmployerContacts.idoBase.contact_mail_id;
                                }
                                else if (ibusEmployerContacts.idoBase.two_fa_mode_value == EmployerConstants.Employer.two_fa_mode_sms)
                                {
                                    ibusEmployerContacts.idoBase.two_fa_mobile_no = ibusEmployerContacts.idoBase.contact_phone_number;
                                }
                            }
                            Save();
                        }
                        else
                        {
                            ibusEmployerContacts.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1504) });
                        }
                    }
                    else
                    {
                        ibusEmployerContacts.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1524) });

                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void ValidateEmployerRegistrationOTP(string otp)
        {
            try
            {
                if (ibusEmployerContacts.errorMsgList == null)
                    ibusEmployerContacts.errorMsgList = new List<uMessage>();
                if (ibusEmployerContacts.userInfo == null)
                {
                    ibusEmployerContacts.userInfo = DBInfo.iDBInfo.iUserInfo;
                }
                if (ibusEmployerContacts != null && ibusEmployerContacts.idoBase != null && ibusEmployerContacts.idoBase.employer_contact_id > 0)
                {
                    Open();
                    if (!string.IsNullOrWhiteSpace(otp) && ibusEmployerContacts.idoBase.otp > 0 && ibusEmployerContacts.idoBase.otp_verified == MasterConstants.NoConst)
                    {
                        if (!OTPExpiredornot(ibusEmployerContacts.idoBase.otp_sent_datetime))
                        {
                            if (ibusEmployerContacts.idoBase.otp == Convert.ToInt64(otp))
                            {
                                ibusEmployerContacts.idoBase.otp_verified = MasterConstants.YesConst;
                                // ibusEmployerContacts.idoBase.verified_email_id = ibusEmployerContacts.idoBase.contact_mail_id;
                                Save();
                            }
                            else
                            {
                                if (ibusEmployerContacts.errorMsgList == null)
                                    ibusEmployerContacts.errorMsgList = new List<uMessage>();
                                ibusEmployerContacts.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1503) });
                            }
                        }
                        else
                        {
                            if (ibusEmployerContacts.errorMsgList == null)
                                ibusEmployerContacts.errorMsgList = new List<uMessage>();
                            ibusEmployerContacts.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1520) });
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
        public void VerifyOTPForEmployerLogin(String EMPLOYER_NO)
        {
            try
            {
                if (ibusEmployerContacts.errorMsgList == null)
                    ibusEmployerContacts.errorMsgList = new List<uMessage>();
                if (ibusEmployerContacts.userInfo == null)
                {
                    ibusEmployerContacts.userInfo = DBInfo.iDBInfo.iUserInfo;
                }
                if (ibusEmployerContacts != null && ibusEmployerContacts.idoBase != null && ibusEmployerContacts.idoBase.contact_mail_id != null)
                {
                    string Qruery = " Select empc.* from App_Employer em WITH(NOLOCK) left join APP_EMPLOYER_CONTACTS empc WITH(NOLOCK) on empc.EMPLOYER_ID=em.EMPLOYER_ID" +
                        " where empc.CONTACT_MAIL_ID=@CONTACT_MAIL_D AND EM.EMPLOYER_NO=@EMPLOYER_NO  ";

                    busEmployerContacts lbusEmployerContacts = dlBase.Select<busEmployerContacts>(Qruery,
                        new string[] { "@CONTACT_MAIL_D", "@EMPLOYER_NO" },
                        new object[] { ibusEmployerContacts.idoBase.contact_mail_id, EMPLOYER_NO }
                        ).FirstOrDefault();

                    if (lbusEmployerContacts != null)
                    {
                        if (!string.IsNullOrWhiteSpace(Convert.ToString(ibusEmployerContacts.idoBase.temp_otp)) && lbusEmployerContacts.idoBase.otp > 0 && ibusEmployerContacts.idoBase.otp_verified == MasterConstants.NoConst)
                        {
                            if (!OTPExpiredornot(lbusEmployerContacts.idoBase.otp_sent_datetime))
                            {
                                if (lbusEmployerContacts.idoBase.otp == Convert.ToInt64(Convert.ToString(ibusEmployerContacts.idoBase.temp_otp)))
                                {
                                    ibusEmployerContacts = lbusEmployerContacts;
                                    ibusEmployerContacts.idoBase.otp_verified = MasterConstants.YesConst;
                                    ibusEmployerContacts.idoBase.verified_email_id = lbusEmployerContacts.idoBase.contact_mail_id;
                                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                                    blBase lblBase = new blBase(ibusEmployerContacts);
                                    lblBase.Save();
                                }
                                else
                                {
                                    if (ibusEmployerContacts.errorMsgList == null)
                                        ibusEmployerContacts.errorMsgList = new List<uMessage>();
                                    ibusEmployerContacts.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1503) });
                                }
                            }
                            else
                            {
                                if (ibusEmployerContacts.errorMsgList == null)
                                    ibusEmployerContacts.errorMsgList = new List<uMessage>();
                                ibusEmployerContacts.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1520) });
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




        public string ValidateEmployerRegistrationpasswordLinkExpiredorNot()
        {
            string is_expired = MasterConstants.YesConst;
            try
            {
                if (ibusEmployerContacts != null && ibusEmployerContacts.idoBase != null && ibusEmployerContacts.idoBase.employer_contact_id > 0)
                {
                    Open();
                    if (ibusEmployerContacts.idoBase.url_sent_datetime != null)
                    {
                        double difference = (DateTime.Now - ibusEmployerContacts.idoBase.url_sent_datetime.Value).TotalMinutes;
                        string meta_data_value = AdminWrapper.GetMetadataValueBasedOnMetadataName(MasterConstants.CommonOTPValidation.Application_Common_Configuration_Id, MasterConstants.CommonOTPValidation.Employer_Common_Configuration_Const, MasterConstants.CommonOTPValidation.Link_Expiry_Minutes_Metadata_Name);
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

        public void OpenEmployerContact()
        {
            try
            {
                if (ibusEmployerContacts?.idoBase?.employer_contact_id > 0)
                {
                    Open();
                    ibusEmployerContacts.ientAddress = LoadAddress(ibusEmployerContacts.idoBase.address_id);
                    ibusEmployerContacts.ientPhotoFile = LoadPhotoFile(ibusEmployerContacts.idoBase.photo_file_id);

                    LoadEmployerContactPermitType();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
        public entStringData OpenEmployerContacts()
        {
            entStringData lentStringData = new entStringData();
            try
            {
                if (ibusEmployerContacts.idoBase.employer_contact_id > 0)
                {
                    Open();
                 
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
            return lentStringData;
        }

        public void OpenEmployerContactByContactMailID()
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(ibusEmployerContacts.idoBase.contact_mail_id))
                {

                    cdoEmployerContacts lcdoEmployerContacts = dlBase.Select<cdoEmployerContacts>(new string[] { "CONTACT_MAIL_ID" }, new string[] { "=" }, new object[] { ibusEmployerContacts.idoBase.contact_mail_id }).ToList().FirstOrDefault();

                    if (lcdoEmployerContacts != null && lcdoEmployerContacts.employer_contact_id > 0)
                    {
                        ibusEmployerContacts.idoBase = lcdoEmployerContacts;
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

                ibusEmployerContacts.errorMsgList = new List<uMessage>();
                if (ibusEmployerContacts != null && ibusEmployerContacts.idoBase != null &&
                    ibusEmployerContacts.idoBase.employer_contact_id > 0 &&
                    ibusEmployerContacts.ientPhotoFile != null)
                {
                    blEmployerContactsPhotoFile lblEmployerContactsPhotoFile = new blEmployerContactsPhotoFile(ibusEmployerContacts.ientPhotoFile);
                    ibusEmployerContacts.ientPhotoFile = lblEmployerContactsPhotoFile.SaveAndWritePhotoFile(ibusEmployerContacts.idoBase.employer_contact_id, ibusEmployerContacts.ientPhotoFile.PhotoFileId);

                    if (ibusEmployerContacts.ientPhotoFile != null &&
                        ibusEmployerContacts.ientPhotoFile.PhotoFileId > 0)
                    {
                        ibusEmployerContacts.idoBase.photo_file_id = ibusEmployerContacts.ientPhotoFile.PhotoFileId;
                        blBase lblBase = new blBase(ibusEmployerContacts);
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

        public void CreateNewEmployerContact()
        {
            try
            {
                ibusEmployerContacts.idoBase.effective_date = DateTime.Today;
                ibusEmployerContacts.idoBase.status_value = MasterConstants.common.ActiveStatus;
                ibusEmployerContacts.ientAddress = new srvMasterServiceUtility().CreateNewAddress();
                LoadEmployerContactPermitType();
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
                if (ibusEmployerContacts != null && ibusEmployerContacts.idoBase.employer_contact_id > 0)
                {
                    Open();

                    if (ibusEmployerContacts != null && !string.IsNullOrWhiteSpace(oTP) && !string.IsNullOrWhiteSpace(ibusEmployerContacts.idoBase.two_fa_passcode))
                    {
                        if (!OTPExpiredornot(ibusEmployerContacts.idoBase.otp_sent_datetime))
                        {
                            if (oTP == ibusEmployerContacts.idoBase.two_fa_passcode)
                            {
                                SaveLoginAndSendMailConfirmation(true);
                                //ibusEmployerContacts.idoBase.last_login_datetime = ibusEmployerContacts.idoBase.current_login_datetime;
                                //ibusEmployerContacts.idoBase.current_login_datetime = DateTime.Now;
                                //ibusEmployerContacts.idoBase.two_fa_verified_flag = MasterConstants.YesConst;
                                //ibusEmployerContacts.idoBase.retry_password_count = 0;
                                //ibusEmployerContacts.idoBase.is_locked = MasterConstants.NoConst;
                                //blBase lBase = new blBase(ibusEmployerContacts);
                                //lBase.Save();
                            }
                            else
                            {
                                ibusEmployerContacts.errorMsgList = new List<uMessage>();
                                ibusEmployerContacts.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1503) });
                            }
                        }
                        else
                        {
                            ibusEmployerContacts.errorMsgList = new List<uMessage>();
                            ibusEmployerContacts.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1521) });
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
                GenerateTFAOTPAndSaveinEmployerContact();
                string email_id = string.Empty;
                if (ibusEmployerContacts != null && ibusEmployerContacts.idoBase != null)
                {
                    email_id = ibusEmployerContacts.idoBase.verified_email_id;
                    Galaxy.Common.UserInfo aUserInfo = ApplicationWrapper.SetStaticUserInfo();
                    //List<string> paramerters = GetParametersForEmailTo2FactorAuthenticationForLogin();
                    //EmailWrapper.SendEmailAsync(email_id, paramerters, EmailTemplatesConstants.TwoFActorAuthentication, aUserInfo);
                    //InsertEmployerRegistrationEmailHistoryByCommunicationTracking(lcdoCommunicationTracking, DBInfo.iDBInfo.iUserInfo, abusEmployerRegistration);

                    blEmployerEmail.SendTFAOTPViaMail(ibusEmployerContacts, aUserInfo);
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
                GenerateTFAOTPAndSaveinEmployerContact();
                string email_id = string.Empty;
                if (ibusEmployerContacts != null && ibusEmployerContacts.idoBase != null)
                {
                    email_id = ibusEmployerContacts.idoBase.verified_email_id;
                    Galaxy.Common.UserInfo aUserInfo = ApplicationWrapper.SetStaticUserInfo();

                    //List<string> paramerters = GetParametersForEmailTo2FactorAuthenticationForLogin();
                    //EmailWrapper.SendEmailAsync(email_id, paramerters, EmailTemplatesConstants.TwoFActorAuthentication, aUserInfo);
                    //InsertEmployerRegistrationEmailHistoryByCommunicationTracking(lcdoCommunicationTracking, DBInfo.iDBInfo.iUserInfo, abusEmployerRegistration);

                    blEmployerEmail.ReSendTFAOTPViaMail(ibusEmployerContacts, aUserInfo);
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

        private void GenerateTFAOTPAndSaveinEmployerContact()
        {
            try
            {
                if (ibusEmployerContacts != null && ibusEmployerContacts.idoBase != null)
                {
                    string otp = ApplicationWrapper.GetOneTimeOTPNumber();
                    ibusEmployerContacts.idoBase.two_fa_passcode = otp;
                    ibusEmployerContacts.idoBase.otp_sent_datetime = DateTime.Now;
                    ibusEmployerContacts.idoBase.two_fa_verified_flag = MasterConstants.NoConst;
                    blBase lblbase = new blBase(ibusEmployerContacts);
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
                if (ibusEmployerContacts != null && ibusEmployerContacts.idoBase != null)
                {
                    lstparamerters.Add("Employer");
                    lstparamerters.Add(ibusEmployerContacts.idoBase.contact_first_name + " " + ibusEmployerContacts.idoBase.contact_sur_name);
                    lstparamerters.Add(ibusEmployerContacts.idoBase.two_fa_passcode);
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

        public void SaveEmployerContact()
        {
            try
            {
                if (ibusEmployerContacts != null && ibusEmployerContacts.idoBase != null)
                {
                    ValidateEmployerContactSave();
                    if (ibusEmployerContacts.errorMsgList == null || ibusEmployerContacts.errorMsgList.Count == 0)
                    {
                        //Save();
                        if (ibusEmployerContacts.ientAddress != null)
                        {
                            PortalRegistrationLogic lExternalServiceLogics = new PortalRegistrationLogic();
                            ibusEmployerContacts.ientAddress.ReferenceTypeValue = MasterConstants.ReferenceType.Employer;
                            ibusEmployerContacts.ientAddress.ReferenceId = ibusEmployerContacts.idoBase.employer_contact_id;
                            ibusEmployerContacts.ientAddress = lExternalServiceLogics.SavePortalAddress(ibusEmployerContacts.ientAddress);
                            if (ibusEmployerContacts.ientAddress != null && ibusEmployerContacts.ientAddress.AddressId > 0)
                            {
                                if (ibusEmployerContacts.idoBase.address_id == 0)
                                {
                                    ibusEmployerContacts.idoBase.address_id = ibusEmployerContacts.ientAddress.AddressId;
                                }
                            }
                        }
                        if (ibusEmployerContacts != null && ibusEmployerContacts.idoBase != null &&
                    // ibusEmployerContacts.idoBase.employer_contact_id > 0 &&
                    ibusEmployerContacts.ientPhotoFile != null)
                        {
                            blEmployerContactsPhotoFile lblEmployerContactsPhotoFile = new blEmployerContactsPhotoFile(ibusEmployerContacts.ientPhotoFile);
                            ibusEmployerContacts.ientPhotoFile = lblEmployerContactsPhotoFile.SaveAndWritePhotoFile(ibusEmployerContacts.idoBase.employer_contact_id, ibusEmployerContacts.ientPhotoFile.PhotoFileId);

                            if (ibusEmployerContacts.ientPhotoFile != null &&
                                ibusEmployerContacts.ientPhotoFile.PhotoFileId > 0)
                            {
                                ibusEmployerContacts.idoBase.photo_file_id = ibusEmployerContacts.ientPhotoFile.PhotoFileId;
                                //blBase lblBase = new blBase(ibusEmployerContacts);
                                //lblBase.Save();
                            }
                        }
                        Save();

                        if (ibusEmployerContacts != null && ibusEmployerContacts.idoBase.employer_contact_id > 0)
                        {
                            if (ibusEmployerContacts.ilstbusEmployerContactPermitType != null && ibusEmployerContacts.ilstbusEmployerContactPermitType.Count > 0)
                            {
                                foreach (var obj in ibusEmployerContacts.ilstbusEmployerContactPermitType)
                                {
                                    obj.idoBase.employer_contact_id = ibusEmployerContacts.idoBase.employer_contact_id;
                                    blEmployerContactPermitType lblEmployerContactPermitType = new blEmployerContactPermitType(obj);
                                    lblEmployerContactPermitType.SaveEmployerContactPermitType();

                                }

                            }
                        }

                        if (ibusEmployerContacts.idoBase.update_seq <= 1)
                        {
                            SendEmailToEmployerContactInThread();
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

        private void SendEmailToEmployerContactInThread()
        {
            try
            {
                Thread SecondThread = null;
                SecondThread = new Thread(
               new ThreadStart(() => SendEmailToEmployerContact(ibusEmployerContacts.userInfo, ibusEmployerContacts)));
                SecondThread.IsBackground = true;
                SecondThread.Start();
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void SendEmailToEmployerContact(Galaxy.Common.UserInfo aUserInfo, busEmployerContacts abusEmployerContacts)
        {
            try
            {
                abusEmployerContacts = GenerateOTPAndSaveinEmployerContact(abusEmployerContacts);
                string email_id = string.Empty;
                if (abusEmployerContacts != null && abusEmployerContacts.idoBase != null && abusEmployerContacts.idoBase.employer_id > 0 && abusEmployerContacts.idoBase.employer_contact_id > 0)
                {
                    email_id = abusEmployerContacts.idoBase.contact_mail_id;
                    busEmployer lbusEmployer = new busEmployer();
                    lbusEmployer.idoBase.employer_id = abusEmployerContacts.idoBase.employer_id;
                    aUserInfo = ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();

                    blEmployerEmail.SendEmailToEmployerContact(lbusEmployer, abusEmployerContacts, aUserInfo);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }



        private List<string> GetParametersForEmailToEmployerContact(busEmployer abusEmployer, busEmployerContacts abusEmployerContacts)
        {
            List<string> lstparamerters = new List<string>();
            try
            {
                if (abusEmployerContacts != null && abusEmployerContacts.idoBase != null)
                {
                    lstparamerters.Add(abusEmployerContacts.idoBase.contact_first_name + " " + abusEmployerContacts.idoBase.contact_sur_name);
                    lstparamerters.Add(abusEmployer.idoBase.organization_name);
                    lstparamerters.Add(abusEmployer.idoBase.employer_no);
                    lstparamerters.Add(abusEmployerContacts.idoBase.otp.ToString());
                    lstparamerters.Add(GeneratePasswordCreationLinkForEmployerContact(abusEmployer, abusEmployerContacts));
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

        private string GeneratePasswordCreationLinkForEmployerContact(busEmployer abusEmployer, busEmployerContacts abusEmployerContacts)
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

        private void ValidateEmployerContactSave()
        {
            try
            {
                ibusEmployerContacts.errorMsgList ??= new List<uMessage>();
                CheckIfEmployerContactEmailIdAlreadyExists();
                //FIDREquestrackerpoints 108
                // CheckIfEmployerContactPhoneNumberAlreadyExists();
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
                if (ibusEmployerContacts.idoBase.contact_type_value == MasterConstants.common.Contact_Type_Admin)
                {
                    cdoEmployerContacts lcdoEmployerContacts = dlBase.Select<cdoEmployerContacts>(new string[] { "EMPLOYER_CONTACT_ID", "EMPLOYER_ID", "CONTACT_TYPE_VALUE" }, new string[] { "!=", "=", "=" }, new object[] { ibusEmployerContacts.idoBase.employer_contact_id, ibusEmployerContacts.idoBase.employer_id, ibusEmployerContacts.idoBase.contact_type_value }).ToList().FirstOrDefault();
                    if (lcdoEmployerContacts != null)
                    {
                        ibusEmployerContacts.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(2020) });
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void CheckIfEmployerContactPhoneNumberAlreadyExists()
        {
            try
            {
                cdoEmployerContacts lcdoEmployerContacts = dlBase.Select<cdoEmployerContacts>(new string[] { "EMPLOYER_CONTACT_ID", "CONTACT_PHONE_NUMBER" }, new string[] { "!=", "=" },
                    new object[] { ibusEmployerContacts.idoBase.employer_contact_id, ibusEmployerContacts.idoBase.contact_phone_number }).FirstOrDefault();
                if (lcdoEmployerContacts != null)
                {
                    ibusEmployerContacts.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(2010) });
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void CheckIfEmployerContactEmailIdAlreadyExists()
        {
            try
            {
                cdoEmployerContacts lcdoEmployerContacts = dlBase.Select<cdoEmployerContacts>(new string[] { "EMPLOYER_ID", "CONTACT_MAIL_ID", "EMPLOYER_CONTACT_ID" },
                  new string[] { "=", "=", "!=" }, new object[] { ibusEmployerContacts.idoBase.employer_id, ibusEmployerContacts.idoBase.contact_mail_id, ibusEmployerContacts.idoBase.employer_contact_id }).FirstOrDefault();
                //cdoEmployer lcdoEmployer = dlBase.Select<cdoEmployer>(new string[] { "EMPLOYER_ID","CONTACT_MAIL_IDs" },
                //  new string[] { "=","=" }, new object[] { ibusEmployerContacts.idoBase.employer_id, ibusEmployerContacts.idoBase.contact_mail_id}).ToList().FirstOrDefault();

                if (lcdoEmployerContacts != null)
                {
                    ibusEmployerContacts.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(2011) });
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void SentOTPforFogetPassword(string EmployerNo, string EmailId)
        {
            busEmployerContacts lbusEmployerContacts = new busEmployerContacts();
            try
            {
                string Qruery = @"select ca.*from APP_EMPLOYER_CONTACTS CA with(nolock) join APP_EMPLOYER em with(nolock) on em.EMPLOYER_ID = ca.EMPLOYER_ID 
                        where em.EMPLOYER_NO = @EMPLOYER_NO and ca.VERIFIED_EMAIL_ID = @VERIFIED_EMAIL_ID";

                lbusEmployerContacts = dlBase.Select<busEmployerContacts>(Qruery,
                    new string[] { "@EMPLOYER_NO", "@VERIFIED_EMAIL_ID" },
                    new object[] { EmployerNo, EmailId }
                    ).FirstOrDefault();

                if (lbusEmployerContacts != null && lbusEmployerContacts.idoBase.employer_contact_id > 0)
                {
                    ibusEmployerContacts.idoBase = lbusEmployerContacts.idoBase.DeepClone();
                    GenerateOTPAndSaveinEmployerContact(true);

                    // busEmployer lbusEmployer = new busEmployer();
                    //lbusEmployer.idoBase.employer_id = lbusEmployerContacts.idoBase.employer_id;
                    // new blEmployer(lbusEmployer).Open();
                    //string email_id = string.Empty;
                    if (ibusEmployerContacts != null && ibusEmployerContacts.idoBase != null)
                    {
                        ////// remove
                        //email_id = ibusEmployerContacts.idoBase.verified_email_id;
                        //Galaxy.Common.UserInfo aUserInfo = ApplicationWrapper.SetStaticUserInfo();
                        //List<string> paramerters = GetParametersForEmailForgetPasswordForLogin(lbusEmployer.idoBase.organization_name,"Employer");
                        //EmailWrapper.SendEmailAsync(email_id, paramerters, EmailTemplatesConstants.LoginForgetPassword, aUserInfo);
                        ////ibusEmployerContacts = lbusEmployerContacts;
                        //ibusEmployerContacts.idoBase.otp = 0;

                        blEmployerEmail.SentOTPForgetforEmployerPassword(ibusEmployerContacts);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private List<string> GetParametersForEmailForgetPasswordForLogin(string EmployerName, string paramFor = "")
        {
            List<string> lstparamerters = new List<string>();
            try
            {
                if (ibusEmployerContacts != null && ibusEmployerContacts.idoBase != null)
                {
                    lstparamerters.Add(ibusEmployerContacts.idoBase.contact_first_name + " " + ibusEmployerContacts.idoBase.contact_sur_name);
                    lstparamerters.Add(EmployerName);
                    lstparamerters.Add(paramFor);
                    lstparamerters.Add(ibusEmployerContacts.idoBase.otp.ToString());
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
                if (ibusEmployerContacts != null && ibusEmployerContacts.idoBase.employer_contact_id > 0)
                {
                    Open();

                    if (!string.IsNullOrWhiteSpace(otp) && ibusEmployerContacts.idoBase.otp > 0 && ibusEmployerContacts.idoBase.otp_verified == MasterConstants.NoConst)
                    {
                        if (!OTPExpiredornot(ibusEmployerContacts.idoBase.otp_sent_datetime))
                        {
                            if (ibusEmployerContacts.idoBase.otp == Convert.ToInt64(otp))
                            {
                                ibusEmployerContacts.idoBase.retry_password_count = 0;
                                ibusEmployerContacts.idoBase.is_locked = MasterConstants.NoConst;
                                ibusEmployerContacts.idoBase.otp_verified = MasterConstants.YesConst;
                                ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                                Save();
                            }
                            else
                            {
                                ibusEmployerContacts.errorMsgList = new List<uMessage>();
                                ibusEmployerContacts.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1503) });
                            }
                        }
                        else
                        {
                            ibusEmployerContacts.errorMsgList = new List<uMessage>();
                            ibusEmployerContacts.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1520) });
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

        public void SendOTPToEmployerConatctNo()
        {
            try
            {

                string otp = ApplicationWrapper.GetOneTimeOTPNumber();
                ibusEmployerContacts.idoBase.otp = Convert.ToInt64(otp);
                ibusEmployerContacts.idoBase.otp_sent_datetime = DateTime.Now;
                ibusEmployerContacts.idoBase.otp_verified = MasterConstants.NoConst;
                Save();
                //SendMessagetoEmployerContactNo

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }

        }
        public void VerifyOTPforEmployerContactNO()
        {
            try
            {
                if (ibusEmployerContacts.idoBase.employer_contact_id > 0)
                {
                    Open();
                    if (ibusEmployerContacts.errorMsgList == null)
                    {
                        ibusEmployerContacts.errorMsgList = new List<uMessage>();
                    }

                    // Initialize user info if null
                    if (ibusEmployerContacts.userInfo == null)
                    {
                        ibusEmployerContacts.userInfo = DBInfo.iDBInfo.iUserInfo;
                    }


                    if (ibusEmployerContacts != null &&
                        ibusEmployerContacts.idoBase != null &&
                        ibusEmployerContacts.idoBase.temp_otp != null)
                    {
                        // Check if the OTP is correct and has not been verified yet
                        if (ibusEmployerContacts.idoBase.otp > 0 &&
                            ibusEmployerContacts.idoBase.otp_verified == MasterConstants.NoConst)
                        {
                            if (!OTPExpiredornot(ibusEmployerContacts.idoBase.otp_sent_datetime))
                            {
                                if (ibusEmployerContacts.idoBase.otp == ibusEmployerContacts.idoBase.temp_otp)
                                {
                                    // Mark OTP as verified
                                    ibusEmployerContacts.idoBase.otp_verified = MasterConstants.YesConst;
                                    ibusEmployerContacts.idoBase.verified_mobile_no = ibusEmployerContacts.idoBase.contact_phone_number;
                                    Save();
                                }
                                else
                                {
                                    // Add error message for incorrect OTP
                                    ibusEmployerContacts.errorMsgList.Add(new uMessage()
                                    {
                                        errorMsgType = messageType.Error,
                                        errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1503)
                                    });
                                }
                            }
                            else
                            {
                                // Add error message for incorrect OTP
                                ibusEmployerContacts.errorMsgList.Add(new uMessage()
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

                if (ibusEmployerContacts.errorMsgList == null)
                {
                    ibusEmployerContacts.errorMsgList = new List<uMessage>();
                }

                // Initialize user info if null
                if (ibusEmployerContacts.userInfo == null)
                {
                    ibusEmployerContacts.userInfo = DBInfo.iDBInfo.iUserInfo;
                }

                // Variables for new and confirm passwords
                string current_password = string.Empty;
                string new_password = string.Empty;
                string confirm_password = string.Empty;

                if (ibusEmployerContacts != null && ibusEmployerContacts.idoBase != null)
                {
                    // Check if the current, new, and confirm passwords are not empty
                    if (!string.IsNullOrWhiteSpace(ibusEmployerContacts.idoBase.current_password) &&
                        !string.IsNullOrWhiteSpace(ibusEmployerContacts.idoBase.new_password) &&
                        !string.IsNullOrWhiteSpace(ibusEmployerContacts.idoBase.confirm_password))
                    {
                        current_password = ibusEmployerContacts.idoBase.current_password;
                        new_password = ibusEmployerContacts.idoBase.new_password;
                        confirm_password = ibusEmployerContacts.idoBase.confirm_password;

                        if (encryption_token != null && encryption_token.Count == 2)
                        {
                            current_password = AESEncryption.AESDecrypt(current_password, encryption_token);
                            new_password = AESEncryption.AESDecrypt(new_password, encryption_token);
                            confirm_password = AESEncryption.AESDecrypt(confirm_password, encryption_token);
                        }

                        // Verify the current password
                        string storedPassword = AESEncryption.AESDecrypt22(ibusEmployerContacts.idoBase.password);
                        if (storedPassword == current_password)
                        {
                            // Check if the new password and confirm password match
                            if (new_password == confirm_password)
                            {
                                // Encrypt and save the new password
                                ibusEmployerContacts.idoBase.password = AESEncryption.AESEncrypt22(new_password);
                                ibusEmployerContacts.idoBase.password_last_changed_date = DateTime.Now;
                                Save();
                            }
                            else
                            {
                                // Add error message for password mismatch
                                ibusEmployerContacts.errorMsgList.Add(new uMessage()
                                {
                                    errorMsgType = messageType.Error,
                                    errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1504)
                                });
                            }
                        }
                        else
                        {
                            // string errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1518);

                            ibusEmployerContacts.errorMsgList.Add(new uMessage()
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
        public void ResetPasswordForEmployercontacts()
        {
            try
            {

                if (ibusEmployerContacts != null)
                {
                    SendEmailToEmployerContactForRestPassword(ibusEmployerContacts.userInfo, ibusEmployerContacts);
                    ibusEmployerContacts.infoMessge = new uMessage();
                    ibusEmployerContacts.infoMessge.errorMsg = "Reset link has been sent to the Email of the Employer Contact.";
                }


            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }
        public void SendEmailToEmployerContactForRestPassword(Galaxy.Common.UserInfo aUserInfo, busEmployerContacts abusEmployerContacts)
        {
            try
            {
                abusEmployerContacts = GenerateOTPAndSaveinEmployerContact(abusEmployerContacts);
                string email_id = string.Empty;
                if (abusEmployerContacts != null && abusEmployerContacts.idoBase != null)
                {
                    email_id = abusEmployerContacts.idoBase.contact_mail_id;
                    aUserInfo = ApplicationWrapper.SetStaticUserInfo();
                    blEmployerEmail.ResetPasswordforAddedContact(aUserInfo, abusEmployerContacts, email_id);
                    //InsertEmployerRegistrationEmailHistoryByCommunicationTracking(lcdoCommunicationTracking, aUserInfo, aEmployerContacts);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }

        }

        private void ResetPasswordforAddedContact(Galaxy.Common.UserInfo aUserInfo, busEmployerContacts abusEmployerContacts, string email_id)
        {
            List<string> paramerters = GetParametersForEmailToEmployerContact(abusEmployerContacts);
            EmailWrapper.SendEmailAsync(email_id, paramerters, EmailTemplatesConstants.EmployerContactResetpasswordMail, aUserInfo);
        }

        private List<string> GetParametersForEmailToEmployerContact(busEmployerContacts abusEmployerContacts)
        {
            List<string> lstparamerters = new List<string>();
            try
            {
                if (abusEmployerContacts != null && abusEmployerContacts.idoBase != null)
                {
                    lstparamerters.Add(abusEmployerContacts.idoBase.contact_first_name + " " + abusEmployerContacts.idoBase.contact_sur_name);
                    lstparamerters.Add(abusEmployerContacts.idoBase.otp.ToString());
                    lstparamerters.Add(GeneratePasswordResetLinkForEmployerContact(abusEmployerContacts));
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
        private string GeneratePasswordResetLinkForEmployerContact(busEmployerContacts abusEmployerContacts)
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

        public void ResentOTPforEmployer(long data)
        {
            try
            {
                if (data > 0)
                {
                    ibusEmployerContacts.idoBase.employer_contact_id = data;
                    blBase lblbase = new blBase(ibusEmployerContacts);
                    lblbase.Open();
                    if (ibusEmployerContacts != null && ibusEmployerContacts.idoBase.employer_contact_id > 0)
                    {
                        GenerateOTPAndSaveinEmployerContact(true);
                        //busEmployer lbusEmployer = new busEmployer();
                        //lbusEmployer.idoBase.employer_id = ibusEmployerContacts.idoBase.employer_id;
                        //new blEmployer(lbusEmployer).Open();
                        //string email_id = string.Empty;
                        if (ibusEmployerContacts != null && ibusEmployerContacts.idoBase != null)
                        {
                            //email_id = ibusEmployerContacts.idoBase.verified_email_id;
                            //Galaxy.Common.UserInfo aUserInfo = ApplicationWrapper.SetStaticUserInfo();
                            //List<string> paramerters = GetParametersForEmailForgetPasswordForLogin(lbusEmployer.idoBase.organization_name,"OTP for Employer Contact Registration");
                            //EmailWrapper.SendEmailAsync(email_id, paramerters, EmailTemplatesConstants.ReSentOTPor2FACODE, aUserInfo);

                            blEmployerRegistrationEmail.ResentOTPforEmployerRegistration(ibusEmployerContacts);
                            ibusEmployerContacts.infoMessge = new uMessage();
                            ibusEmployerContacts.infoMessge.errorMsg = "Otp has been sent to your registered mail id";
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
        public void ResentOTPforEmployerContactLogin(string Employer_no)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(ibusEmployerContacts.idoBase.contact_mail_id))
                {

                    cdoEmployerContacts lcdoEmployerContacts = dlBase.Select<cdoEmployerContacts>(new string[] { "CONTACT_MAIL_ID" }, new string[] { "=" }, new object[] { ibusEmployerContacts.idoBase.contact_mail_id }).ToList().FirstOrDefault();

                    if (lcdoEmployerContacts != null && lcdoEmployerContacts.employer_contact_id > 0)
                    {
                        ibusEmployerContacts.idoBase = lcdoEmployerContacts;
                        GenerateOTPAndSaveinEmployerContact(true);
                        busEmployer lbusEmployer = new busEmployer();
                        lbusEmployer.idoBase.employer_id = lcdoEmployerContacts.employer_id;
                        new blEmployer(lbusEmployer).Open();
                        string email_id = string.Empty;
                        if (ibusEmployerContacts != null && ibusEmployerContacts.idoBase != null)
                        {
                            email_id = lcdoEmployerContacts.contact_mail_id;
                            Galaxy.Common.UserInfo aUserInfo = ApplicationWrapper.SetStaticUserInfo();
                            List<string> paramerters = GetParametersForEmailForgetPasswordForLogin(lbusEmployer.idoBase.organization_name, "OTP for Employer Contact Registration");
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

        public void ResentCodeforEmployer2FA(long data)
        {
            try
            {
                if (data > 0)
                {
                    ibusEmployerContacts.idoBase.employer_contact_id = data;
                    blBase lblbase = new blBase(ibusEmployerContacts);
                    lblbase.Open();
                    if (ibusEmployerContacts != null && ibusEmployerContacts.idoBase.employer_contact_id > 0)
                    {
                        if (ibusEmployerContacts.idoBase.two_fa_mode_value == MasterConstants.two_fa_mode_email)
                        {
                            ResentTFAOTPViaMail();
                        }
                        else if (ibusEmployerContacts.idoBase.two_fa_mode_value == MasterConstants.two_fa_mode_sms)
                        {
                            //SendOTPViaSMS(lbusEmployerContacts);
                        }
                        else
                        {
                            ResentTFAOTPViaMail();
                            //SendOTPViaSMS(lbusEmployerContacts);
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
                    lentIntStringData.Data2 = MasterConstants.CommonOTPValidation.Employer_Common_Configuration_Const;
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
        public void ResendLinkForemployerContact()
        {
            try
            {
                this.Open();
                if (ibusEmployerContacts != null)
                {
                    Thread SecondThread = null;
                    SecondThread = new Thread(
                   new ThreadStart(() => SendEmailToEmployerContactForResetPassword(ibusEmployerContacts.userInfo, ibusEmployerContacts)));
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
        public void SendEmailToEmployerContactForResetPassword(Galaxy.Common.UserInfo aUserInfo, busEmployerContacts abusEmployerContacts)
        {
            try
            {
                abusEmployerContacts = GenerateOTPAndSaveinEmployerContacts(abusEmployerContacts);
                string email_id = string.Empty;
                if (abusEmployerContacts != null && abusEmployerContacts.idoBase != null)
                {
                    email_id = abusEmployerContacts.idoBase.contact_mail_id;
                    aUserInfo = ApplicationWrapper.SetStaticUserInfo();
                    List<string> paramerters = GetParametersForEmailToEmployerContacts(abusEmployerContacts);
                    EmailWrapper.SendEmail(email_id, paramerters, EmailTemplatesConstants.EmployerPrimaryContactApprovedMail, aUserInfo);
                    //InsertAgentRegistrationEmailHistoryByCommunicationTracking(lcdoCommunicationTracking, aUserInfo, aAgentContacts);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }

        }
        private busEmployerContacts GenerateOTPAndSaveinEmployerContacts(busEmployerContacts abusEmployerContacts)
        {
            try
            {
                if (abusEmployerContacts != null && abusEmployerContacts.idoBase != null)
                {
                    string otp = ApplicationWrapper.GetOneTimeOTPNumber();
                    abusEmployerContacts.idoBase.otp = Convert.ToInt64(otp);
                    abusEmployerContacts.idoBase.url_sent_datetime = DateTime.Now;
                    abusEmployerContacts.idoBase.otp_sent_datetime = DateTime.Now;
                    abusEmployerContacts.idoBase.otp_verified = MasterConstants.NoConst;
                    blBase lblbase = new blBase(abusEmployerContacts);
                    lblbase.Save();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return abusEmployerContacts;
        }
        private List<string> GetParametersForEmailToEmployerContacts(busEmployerContacts abusEmployerContacts)
        {
            List<string> lstparamerters = new List<string>();
            try
            {
                cdoEmployer lcdoEmployer = dlBase.Select<cdoEmployer>(new string[] { "EMPLOYER_ID" }, new string[] { "=" }, new object[] { ibusEmployerContacts.idoBase.employer_id }).FirstOrDefault();


                if (abusEmployerContacts != null && abusEmployerContacts.idoBase != null)
                {
                    lstparamerters.Add(abusEmployerContacts.idoBase.contact_first_name + " " + abusEmployerContacts.idoBase.contact_sur_name);
                    lstparamerters.Add(lcdoEmployer.organization_name);
                    lstparamerters.Add(lcdoEmployer.employer_no);
                    lstparamerters.Add(abusEmployerContacts.idoBase.otp.ToString());
                    lstparamerters.Add(GeneratePasswordResetLinkForEmployerContacts(abusEmployerContacts));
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
        private string GeneratePasswordResetLinkForEmployerContacts(busEmployerContacts abusEmployerContacts)
        {
            string link = string.Empty;
            try
            {
                string url = ConfigurationManager.AppSettings["ValidateEmployerOTPURL"];

                cdoEmployer lcdoEmployer = dlBase.Select<cdoEmployer>(new string[] { "EMPLOYER_ID" }, new string[] { "=" }, new object[] { ibusEmployerContacts.idoBase.employer_id }).FirstOrDefault();
                if (!string.IsNullOrWhiteSpace(url))
                {
                    string encrypted_organization_name = AESEncryption.AESEncrypt22(lcdoEmployer.organization_name);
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

        public busEmployerContacts LoadEmployerAdminPrimaryContact(long EMployer_Id)
        {
            try
            {
                string query = @"select ca.* from APP_EMPLOYER_CONTACTS ca with(nolock) join APP_EMPLOYER em with(nolock) on em.EMPLOYER_ID = ca.EMPLOYER_ID
                where em.EMPLOYER_ID = @EMPLOYER_ID and ca.CONTACT_TYPE_VALUE = 'ADMIN' and ca.VERIFIED_EMAIL_ID is not null";

                busEmployerContacts lcontact = dlBase.Select<busEmployerContacts>(query, new string[] { "@EMPLOYER_ID" }, new object[] { EMployer_Id }).FirstOrDefault();

                return lcontact;

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void LoadEmployerContactPermitType()
        {
            try
            {
                if (ibusEmployerContacts != null && ibusEmployerContacts.idoBase != null && ibusEmployerContacts.idoBase.employer_contact_id > 0)
                {
                    List<busEmployerContactPermitType> ilstbusEmployerContactPermitType = dlBase.Select<busEmployerContactPermitType>(new string[] { "EMPLOYER_CONTACT_ID" }, new string[] { "=" }, new object[] { ibusEmployerContacts.idoBase.employer_contact_id });
                    if (ilstbusEmployerContactPermitType != null && ilstbusEmployerContactPermitType.Count > 0)
                    {
                        ibusEmployerContacts.ilstbusEmployerContactPermitType = ilstbusEmployerContactPermitType;
                    }
                }
                LoadInitialEmployerContactPermitType(ibusEmployerContacts.ilstbusEmployerContactPermitType);

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void LoadInitialEmployerContactPermitType(List<busEmployerContactPermitType> alstbusEmployerContactPermitType)
        {
            try
            {
                entconfigValueList lentconfigValueList = AdminWrapper.GetAllConfigValuesByConfigId(EmployerConstants.Employer.contact_permit_type);
                if (lentconfigValueList != null && lentconfigValueList.IlistConfigValue != null && lentconfigValueList.IlistConfigValue.Count > 0)
                {
                    cdoEmployer lcdoEmployer = dlBase.Select<cdoEmployer>(new string[] { "EMPLOYER_ID" },
                  new string[] { "=" }, new object[] { ibusEmployerContacts.idoBase.employer_id }).FirstOrDefault();
                   
                    if (ibusEmployerContacts.ilstbusEmployerContactPermitType == null)
                    {
                        ibusEmployerContacts.ilstbusEmployerContactPermitType = new List<busEmployerContactPermitType>();
                    }
                    foreach (entConfigValue lentConfigValue in lentconfigValueList.IlistConfigValue)
                    {
                        if (!CheckPermitTypeAlreadyExists(alstbusEmployerContactPermitType, lentConfigValue.ConfigConstant))
                        {
                            busEmployerContactPermitType lbusEmployerContactPermitType = new busEmployerContactPermitType();
                            lbusEmployerContactPermitType.idoBase.contact_permit_type_value = lentConfigValue.ConfigConstant;
                            lbusEmployerContactPermitType.idoBase.contact_permit_type_description = lentConfigValue.ConfigConstDescription;
                            lbusEmployerContactPermitType.idoBase.employer_contact_id = ibusEmployerContacts.idoBase.employer_contact_id;
                            ibusEmployerContacts.ilstbusEmployerContactPermitType.Add(lbusEmployerContactPermitType);
                        }                          
                    }
                    if (lcdoEmployer != null && (lcdoEmployer.is_applicable_for_applying_exemption == null || lcdoEmployer.is_applicable_for_applying_exemption =="N"))
                    {                      
                            var itemsToRemove = ibusEmployerContacts.ilstbusEmployerContactPermitType
                                   .Where(x => x.idoBase.contact_permit_type_value == PermitApplicationConstants.PermitApplication.exemption_category)
                                      .ToList();

                            foreach (var item in itemsToRemove)
                            {
                                ibusEmployerContacts.ilstbusEmployerContactPermitType.Remove(item);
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

        private bool CheckPermitTypeAlreadyExists(List<busEmployerContactPermitType> ilstbusEmployerContactPermitType, string configConstant)
        {
            try
            {
                bool Result = false;
                if (ilstbusEmployerContactPermitType != null && ilstbusEmployerContactPermitType.Count > 0)
                {
                    busEmployerContactPermitType lbusEmployerContactPermitType = ilstbusEmployerContactPermitType.Where(x => x.
                    idoBase.contact_permit_type_value == configConstant).FirstOrDefault();
                    if (lbusEmployerContactPermitType != null)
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
