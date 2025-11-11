using AdminUtility;
using ApplicationConstants;
using ApplicationObjects;
using ApplicationUtility;
using CommonEntity;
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
using RestSharp.Extensions;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;
using System.Web;
using UserInfo = Galaxy.Common.UserInfo;

namespace InternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blIndividualUser : blBase
    {
        public blIndividualUser(busIndividualUser abusIndividualUser) : base(abusIndividualUser)
        {
            ibusIndividualUser = abusIndividualUser;
            iDLBase = new dlBase(abusIndividualUser.idoBase);
        }

        [DataMember]
        public busIndividualUser ibusIndividualUser { get; private set; }


        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }

        public void CheckIfUserEmailAlreadyExists()
        {

            try
            {
                cdoIndividualUser lcdoIndividualUser = dlBase.Select<cdoIndividualUser>(new string[] { "NEW_EMAIL_ID", "INDIVIDUAL_USER_ID" },new string[] { "=", "!=" },new object[] { ibusIndividualUser.idoBase.new_email_id, ibusIndividualUser.idoBase.individual_user_id }).FirstOrDefault();

                if (lcdoIndividualUser != null && lcdoIndividualUser.individual_user_id > 0)
                {
                    if (ibusIndividualUser.errorMsgList == null)
                        ibusIndividualUser.errorMsgList = new List<uMessage>();
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(3008);// Entered Email already used by another User.
                    luMessage.errorMsgType = messageType.Error;
                    ibusIndividualUser.errorMsgList.Add(luMessage);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void CheckIfUserContactNumberAlreadyExists()
        {

            try
            {
                cdoIndividualUser lcdoIndividualUser = dlBase.Select<cdoIndividualUser>( new string[] { "NEW_MOBILE_NO", "INDIVIDUAL_USER_ID" }, new string[] { "=", "!=" },new object[] { ibusIndividualUser.idoBase.new_mobile_no, ibusIndividualUser.idoBase.individual_user_id }).FirstOrDefault();
                if (lcdoIndividualUser != null && lcdoIndividualUser.individual_user_id > 0)
                {
                    if (ibusIndividualUser.errorMsgList == null)
                        ibusIndividualUser.errorMsgList = new List<uMessage>();
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(3009);// Entered Conatct Number already used by another User.
                    luMessage.errorMsgType = messageType.Error;
                    ibusIndividualUser.errorMsgList.Add(luMessage);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void ValidateMandatoryFields()
        {
            try
            {
                if (ibusIndividualUser.errorMsgList == null)
                    ibusIndividualUser.errorMsgList = new List<uMessage>();
                if (string.IsNullOrWhiteSpace(ibusIndividualUser.idoBase.first_name))
                {
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(3001);//First Name can not be empty
                    luMessage.errorMsgType = messageType.Error;
                    ibusIndividualUser.errorMsgList.Add(luMessage);
                }

                if (string.IsNullOrWhiteSpace(ibusIndividualUser.idoBase.last_name))
                {
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(3002);//Last Name can not be empty
                    luMessage.errorMsgType = messageType.Error;
                    ibusIndividualUser.errorMsgList.Add(luMessage);
                }

                if (ibusIndividualUser.idoBase.date_of_birth == null)
                {
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(3003);//Date of birh can not be empty
                    luMessage.errorMsgType = messageType.Error;
                    ibusIndividualUser.errorMsgList.Add(luMessage);
                }

                if (string.IsNullOrWhiteSpace(ibusIndividualUser.idoBase.nationality_value))
                {
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(3004);//Natinality can not be empty
                    luMessage.errorMsgType = messageType.Error;
                    ibusIndividualUser.errorMsgList.Add(luMessage);
                }

                if (string.IsNullOrWhiteSpace(ibusIndividualUser.idoBase.new_email_id))
                {
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(3005);//Email Id can not be empty
                    luMessage.errorMsgType = messageType.Error;
                    ibusIndividualUser.errorMsgList.Add(luMessage);
                }

                if (string.IsNullOrWhiteSpace(ibusIndividualUser.idoBase.new_mobile_no))
                {
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(3006);//Mobile No can not be empty
                    luMessage.errorMsgType = messageType.Error;
                    ibusIndividualUser.errorMsgList.Add(luMessage);
                }

                if (string.IsNullOrWhiteSpace(ibusIndividualUser.idoBase.gender_value))
                {
                    uMessage luMessage = new uMessage();
                    luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(3007);//Gender can not be empty
                    luMessage.errorMsgType = messageType.Error;
                    ibusIndividualUser.errorMsgList.Add(luMessage);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void CheckAlreadyDeatilsExistsintheSystem()
        {
            try
            {
                CheckIfUserContactNumberAlreadyExists();
                CheckIfUserEmailAlreadyExists();
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void SubmitIndividualUser()
        {
            try
            {
                ValidateMandatoryFields();
                CheckAlreadyDeatilsExistsintheSystem();
                if (ibusIndividualUser.errorMsgList == null || ibusIndividualUser.errorMsgList.Count == 0)
                {
                    Save();

                    ///// send OTP to User
                    //SentOTPtoUserforRegistration(ibusIndividualUser);

                    SentOTPtoUserforRegistrationNew(ibusIndividualUser);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }


        public void SentOTPtoUserforRegistration(busIndividualUser abusIndividualUser)
        {
            try
            {
                Thread SecondThread = null;
                SecondThread = new Thread(
               new ThreadStart(() => blIndividualUserMail.SentOTPForgetforIndividualPassword(abusIndividualUser)));
                SecondThread.IsBackground = true;
                SecondThread.Start();

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                //throw ex;
            }
        }
        public void SentOTPtoUserforRegistrationNew(busIndividualUser abusIndividualUser)
        {
            try
            {
                Thread SecondThread = null;
                SecondThread = new Thread(
               new ThreadStart(() => blIndividualUserMail.SendEmailToUserforPasswordCreation(abusIndividualUser)));
                SecondThread.IsBackground = true;
                SecondThread.Start();

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                //throw ex;
            }
        }

        public void ResentSentOTPtoUserforRegistration(busIndividualUser abusIndividualUser)
        {
            try
            {
                Thread SecondThread = null;
                SecondThread = new Thread(
               new ThreadStart(() => blIndividualUserMail.ResentSentOTPtoUserforRegistration(abusIndividualUser)));
                SecondThread.IsBackground = true;
                SecondThread.Start();

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                //throw ex;
            }
        }

        private void SendEmailToUserforPasswordCreation(busIndividualUser ibusIndividualUser, bool isforget = false)
        {
            try
            {
                UserInfo lUserInfo = ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();

                busIndividualUser lbusIndividualUser = GenerateOTPAndSaveinIndividualUser(ibusIndividualUser, lUserInfo);

                string email_id = string.Empty;
                if (lbusIndividualUser != null && lbusIndividualUser.idoBase != null)
                {
                    email_id = lbusIndividualUser.idoBase.new_email_id;
                    lUserInfo = ApplicationWrapper.SetStaticUserInfo();
                    List<string> paramerters = GetParametersForEmailToIndividualUser(ibusIndividualUser, isforget);
                    string TemplateName = string.Empty;
                    if (!isforget)
                    { 
                        TemplateName = EmailTemplatesConstants.IndividualUserOTPMail;
                    }
                    else
                    {
                        TemplateName = EmailTemplatesConstants.LoginForgetPassword;
                    }
                    cdoCommunicationTracking lcdoCommunicationTracking = EmailWrapper.SendEmail(email_id, paramerters, TemplateName, lUserInfo);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                //throw ex;
            }
        }

        private List<string> GetParametersForEmailToIndividualUser(busIndividualUser ibusIndividualUser, bool isforget = false)
        {
            List<string> lstparamerters = new List<string>(); 
            try
            {
                if (ibusIndividualUser != null && ibusIndividualUser.idoBase != null)
                {
                    if (!isforget)
                    {
                        //string name = ibusIndividualUser.idoBase.first_name + " " + (ibusIndividualUser.idoBase.middle_name == null ? "" : ibusIndividualUser.idoBase.middle_name) +
                        //ibusIndividualUser.idoBase.last_name;
                        lstparamerters.Add(ibusIndividualUser.idoBase.first_name + " " + (ibusIndividualUser.idoBase.middle_name == null ? "" : ibusIndividualUser.idoBase.middle_name) +
                            ibusIndividualUser.idoBase.last_name);
                        lstparamerters.Add(ibusIndividualUser.idoBase.otp.ToString());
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
                    else
                    {
                        lstparamerters.Add(ibusIndividualUser.idoBase.first_name + " " + ibusIndividualUser.idoBase.last_name);
                        lstparamerters.Add(ibusIndividualUser.idoBase.verified_email_id);
                        lstparamerters.Add("Individual User");
                        lstparamerters.Add(ibusIndividualUser.idoBase.otp.ToString());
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
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lstparamerters;
        }

        internal busIndividualUser GenerateOTPAndSaveinIndividualUser(busIndividualUser ibusIndividualUser, UserInfo lUserInfo)
        {
            try
            {
                if (ibusIndividualUser != null && ibusIndividualUser.idoBase != null && ibusIndividualUser.idoBase.individual_user_id > 0)
                {
                    string otp = ApplicationWrapper.GetOneTimeOTPNumber();
                    ibusIndividualUser.idoBase.otp = Convert.ToInt64(otp);
                    ibusIndividualUser.idoBase.otp_verified = MasterConstants.NoConst;
                    ibusIndividualUser.idoBase.otp_sent_datetime = DateTime.Now;
                    ibusIndividualUser.userInfo = new UserInfo();
                    ibusIndividualUser.userInfo = lUserInfo;

                    blIndividualUser lblIndividualUser = new blIndividualUser(ibusIndividualUser);
                    lblIndividualUser.Save();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                //throw ex;
            }
            return ibusIndividualUser;
        }
        public void ValidateIndividualUserRegistrationOTP(string otp)
        {
            try
            {
                if (ibusIndividualUser.errorMsgList == null)
                    ibusIndividualUser.errorMsgList = new List<uMessage>();
                if (ibusIndividualUser != null && ibusIndividualUser.idoBase != null && ibusIndividualUser.idoBase.individual_user_id > 0)
                {
                    Open();
                    if (!string.IsNullOrWhiteSpace(otp) && ibusIndividualUser.idoBase.otp > 0 && ibusIndividualUser.idoBase.otp_verified == MasterConstants.NoConst)
                    {
                        if (!OTPExpiredornot(ibusIndividualUser.idoBase.otp_sent_datetime))
                        {
                            if (ibusIndividualUser.idoBase.otp == Convert.ToInt64(otp))
                            {
                                ibusIndividualUser.idoBase.otp_verified = MasterConstants.YesConst;
                                ibusIndividualUser.idoBase.verified_email_id = ibusIndividualUser.idoBase.new_email_id;
                                Save();
                            }
                            else
                            {
                                if (ibusIndividualUser.errorMsgList == null)
                                    ibusIndividualUser.errorMsgList = new List<uMessage>();
                                ibusIndividualUser.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1503) });
                            }
                        }
                        else
                        {
                            if (ibusIndividualUser.errorMsgList == null)
                                ibusIndividualUser.errorMsgList = new List<uMessage>();
                            ibusIndividualUser.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1520) });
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
        public void VerifyIndividualUserOTPForLogin()
        {
            try
            {
                if (ibusIndividualUser.errorMsgList == null)
                    ibusIndividualUser.errorMsgList = new List<uMessage>();
                if (ibusIndividualUser.userInfo == null)
                {
                    ibusIndividualUser.userInfo = DBInfo.iDBInfo.iUserInfo;
                }
                if (ibusIndividualUser != null && ibusIndividualUser.idoBase != null && ibusIndividualUser.idoBase.new_email_id != null)
                {
                    string Qruery = "Select * from APP_INDIVIDUAL_USER with(nolock) where NEW_EMAIL_ID = @NEW_EMAIL_ID";

                    busIndividualUser lbusIndividualUser = dlBase.Select<busIndividualUser>(Qruery,
                        new string[] { "@NEW_EMAIL_ID" },
                        new object[] { ibusIndividualUser.idoBase.new_email_id  }
                        ).FirstOrDefault();

                    if (lbusIndividualUser != null)
                    {
                        if (!string.IsNullOrWhiteSpace(Convert.ToString(ibusIndividualUser.idoBase.temp_otp)) && lbusIndividualUser.idoBase.otp > 0 && lbusIndividualUser.idoBase.otp_verified == MasterConstants.NoConst)
                        {
                            if (!OTPExpiredornot(lbusIndividualUser.idoBase.otp_sent_datetime))
                            {
                                if (lbusIndividualUser.idoBase.otp == Convert.ToInt64(Convert.ToString(ibusIndividualUser.idoBase.temp_otp)))
                                {
                                    ibusIndividualUser = lbusIndividualUser;
                                    ibusIndividualUser.idoBase.otp_verified = MasterConstants.YesConst;
                                    ibusIndividualUser.idoBase.verified_email_id = ibusIndividualUser.idoBase.new_email_id;
                                    blBase lblbase = new blBase(ibusIndividualUser);
                                    lblbase.Save();
                                }
                                else
                                {
                                    if (ibusIndividualUser.errorMsgList == null)
                                        ibusIndividualUser.errorMsgList = new List<uMessage>();
                                    ibusIndividualUser.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1503) });
                                }
                            }
                            else
                            {
                                if (ibusIndividualUser.errorMsgList == null)
                                    ibusIndividualUser.errorMsgList = new List<uMessage>();
                                ibusIndividualUser.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1520) });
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

        public void IndividualUserPasswordCreation(CommonEntity.entPasswordCreation request)
        {
            try
            {
                if (ibusIndividualUser.errorMsgList == null)
                    ibusIndividualUser.errorMsgList = new List<uMessage>();
                string new_password = string.Empty;
                string confirm_password = string.Empty;

                LoadIndividualUserByMailId(request.EmailId);

                if (ibusIndividualUser != null && ibusIndividualUser.idoBase != null)
                {
                    if (!string.IsNullOrWhiteSpace(request.NewPassword) && !string.IsNullOrWhiteSpace(request.ConfirmPassword))
                    {
                        new_password = request.NewPassword;
                        confirm_password = request.ConfirmPassword;
                        if (request.EncryptionToken != null && request.EncryptionToken.Count == 2)
                        {
                            new_password = AESEncryption.AESDecrypt(new_password, request.EncryptionToken.ToList());
                            confirm_password = AESEncryption.AESDecrypt(confirm_password, request.EncryptionToken.ToList());
                        }
                        if (new_password == confirm_password)
                        {
                            ibusIndividualUser.idoBase.password = AESEncryption.AESEncrypt22(new_password);
                            ibusIndividualUser.idoBase.password_last_changed_date = DateTime.Now;
                            ibusIndividualUser.idoBase.verified_email_id = ibusIndividualUser.idoBase.new_email_id;
                            ibusIndividualUser.idoBase.is_locked = MasterConstants.NoConst;
                            ibusIndividualUser.idoBase.retry_password_count = 0;
                            if (request.Enable2FA)
                            {
                                ibusIndividualUser.idoBase.two_fa_enabled = "Y";
                                if (request.Mode2Fa == EmployerConstants.Employer.two_fa_mode_both)
                                {
                                    ibusIndividualUser.idoBase.two_fa_email_id = ibusIndividualUser.idoBase.new_email_id;
                                    ibusIndividualUser.idoBase.two_fa_mobile_no = ibusIndividualUser.idoBase.new_mobile_no;
                                }
                                else if (request.Mode2Fa == EmployerConstants.Employer.two_fa_mode_email)
                                {
                                    ibusIndividualUser.idoBase.two_fa_email_id = ibusIndividualUser.idoBase.new_mobile_no;
                                }
                                else if (request.Mode2Fa == EmployerConstants.Employer.two_fa_mode_sms)
                                {
                                    ibusIndividualUser.idoBase.two_fa_mobile_no = ibusIndividualUser.idoBase.new_mobile_no;
                                }
                            }
                            else
                            {
                                ibusIndividualUser.idoBase.two_fa_enabled = "N";
                            }
                            blBase lbl = new blBase(ibusIndividualUser);
                            lbl.Save();
                        }
                        else
                        {
                            ibusIndividualUser.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1504) });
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

        private void LoadIndividualUserByMailId(string emailId)
        {
            try
            {
                ibusIndividualUser.idoBase = dlBase.Select<cdoIndividualUser>(
                    new string[] { "NEW_EMAIL_ID" },
                    new string[] { "=" },
                    new object[] { emailId }).FirstOrDefault();

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public string ValidateIndividualUserNameandMailforLogin()
        {
            string errmsg = string.Empty;
            try
            {
                if (!string.IsNullOrWhiteSpace(ibusIndividualUser.idoBase.verified_email_id))
                {
                    string Qruery = @"select ca.*from APP_INDIVIDUAL_USER CA with(nolock) where  ca.VERIFIED_EMAIL_ID = @VERIFIED_EMAIL_ID";

                    busIndividualUser lbusIndividualUser = dlBase.Select<busIndividualUser>(Qruery,
                        new string[] { "@VERIFIED_EMAIL_ID" },
                        new object[] { ibusIndividualUser.idoBase.verified_email_id }).FirstOrDefault();

                    if (lbusIndividualUser != null)
                    {
                        if (lbusIndividualUser.idoBase.verified_email_id == ibusIndividualUser.idoBase.verified_email_id)
                        {
                            if (lbusIndividualUser.idoBase.new_email_id != ibusIndividualUser.idoBase.verified_email_id)
                            {
                                errmsg = AdminWrapper.GetMessageBasedOnMessageNo(2520);
                            }
                            else
                            {
                                if (lbusIndividualUser.idoBase.individual_user_id > 0 && !string.IsNullOrWhiteSpace(lbusIndividualUser.idoBase.is_locked) &&
                                    string.Equals(lbusIndividualUser.idoBase.is_locked, MasterConstants.YesConst))
                                {
                                    errmsg = AdminWrapper.GetMessageBasedOnMessageNo(1509);
                                }
                            }
                        }
                    }
                    else
                    {
                        if (lbusIndividualUser == null)
                        {
                            errmsg = ValidateEmployerNoandMailAfterChangedMailForLogin(lbusIndividualUser);

                        }
                      
                    }
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
            return errmsg;
        }

        public busIndividualUser ValidateIndividualUserNamePasswordforLogin(entPortalLogin request)
        {
            string errmsg = string.Empty;
            busIndividualUser lbusIndividualUser = new busIndividualUser();
            try
            {
                if (request != null)
                {
                    if (ApplicationWrapper.IsEmail(request.Emailid))
                    {
                        lbusIndividualUser.idoBase.verified_email_id = request.Emailid;

                        string Qruery = @"select ca.*from APP_INDIVIDUAL_USER CA with(nolock) where  ca.VERIFIED_EMAIL_ID = @VERIFIED_EMAIL_ID";

                        lbusIndividualUser = dlBase.Select<busIndividualUser>(Qruery,
                       new string[] { "@VERIFIED_EMAIL_ID" },
                       new object[] { lbusIndividualUser.idoBase.verified_email_id }).FirstOrDefault();

                        if (lbusIndividualUser != null)
                        {
                            ibusIndividualUser = lbusIndividualUser;
                            if (ibusIndividualUser.idoBase.individual_user_id > 0 && !string.IsNullOrWhiteSpace(ibusIndividualUser.idoBase.is_locked) &&
                            string.Equals(ibusIndividualUser.idoBase.is_locked, MasterConstants.YesConst))
                            {
                                errmsg = AdminWrapper.GetMessageBasedOnMessageNo(1509);
                                ibusIndividualUser.errorMsgList = new List<uMessage>();
                                ibusIndividualUser.errorMsgList.Add(new uMessage() { errorMsg = errmsg, errorMsgType = messageType.Error });
                                return ibusIndividualUser;
                            }
                            if (ibusIndividualUser.idoBase.password != null)
                            {
                                string contactpasswordindb = AESEncryption.AESDecrypt22(lbusIndividualUser.idoBase.password);
                                string decryptpassword = AESEncryption.AESDecrypt(request.Password, request.Token.ToList());

                                if (!string.Equals(contactpasswordindb, decryptpassword))
                                {
                                    return ValidateIncorrectPassword();

                                    //errmsg = AdminWrapper.GetMessageBasedOnMessageNo(1505);
                                    //if (ibusIndividualUser.errorMsgList == null)
                                    //    ibusIndividualUser.errorMsgList = new List<uMessage>();
                                    //uMessage msg = new uMessage() { errorMsg = errmsg, errorMsgType = messageType.Error };
                                    //ibusIndividualUser.errorMsgList.Add(msg);
                                    //return ibusIndividualUser;
                                }
                                else
                                {
                                    if (!string.IsNullOrWhiteSpace(request.CaptchaResponse))
                                    {
                                        PortalRegistrationLogic llogics = new PortalRegistrationLogic();
                                        entStringData ldata = llogics.ValidateCaptchaforLogin(request.CaptchaResponse);
                                        if (string.IsNullOrWhiteSpace(ldata.Data))
                                        {
                                            AfterLogin2FAOTP(request.Emailid);
                                        }
                                        else
                                        {
                                            if (ibusIndividualUser.errorMsgList == null)
                                                ibusIndividualUser.errorMsgList = new List<uMessage>();
                                            uMessage msg = new uMessage() { errorMsg = ldata.Data, errorMsgType = messageType.Error };
                                            ibusIndividualUser.errorMsgList.Add(msg);
                                            return ibusIndividualUser;
                                        }
                                    }
                                    else
                                    {
                                        errmsg = AdminWrapper.GetMessageBasedOnMessageNo(1507);
                                        if (ibusIndividualUser.errorMsgList == null)
                                            ibusIndividualUser.errorMsgList = new List<uMessage>();
                                        uMessage msg = new uMessage() { errorMsg = errmsg, errorMsgType = messageType.Error };
                                        ibusIndividualUser.errorMsgList.Add(msg);
                                        return ibusIndividualUser;
                                    }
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
            return ibusIndividualUser = lbusIndividualUser;
        }

        private busIndividualUser ValidateIncorrectPassword()
        {
            try
            {
                uMessage lumessage = new uMessage();
                if (ibusIndividualUser.idoBase.retry_password_count == 6)
                {
                    ibusIndividualUser.idoBase.is_locked = MasterConstants.YesConst;

                    // Incorrect password. Your accoount is locked. Please click on Forget Password to unlock and create a new password.
                    lumessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1517);
                    // lumessage.errorMsg = string.Format(lumessage.errorMsg, 6, 6);
                    lumessage.errorMsgType = messageType.Error;
                    
                    ibusIndividualUser.errorMsgList = new List<uMessage>();
                    ibusIndividualUser.errorMsgList.Add(lumessage);
                    return ibusIndividualUser;
                }
                ibusIndividualUser.idoBase.retry_password_count += 1;

                if (ibusIndividualUser.idoBase.retry_password_count == 6)
                {

                    ibusIndividualUser.idoBase.is_locked = MasterConstants.YesConst;

                    //Incorrect password. This is your last attempt. Please try again carefully.
                    lumessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1517);
                    lumessage.errorMsgType = messageType.Error;
                   
                    ibusIndividualUser.errorMsgList = new List<uMessage>();
                    ibusIndividualUser.errorMsgList.Add(lumessage);
                    return ibusIndividualUser;
                }
                else if (ibusIndividualUser.idoBase.retry_password_count >= 1 && ibusIndividualUser.idoBase.retry_password_count < 3)
                {
                    // lumessage.errorMsg = "Incorrect password. Please try again.";

                    lumessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1514);
                }
                else if (ibusIndividualUser.idoBase.retry_password_count >= 3 && ibusIndividualUser.idoBase.retry_password_count <= 5)
                {
                    // lumessage.errorMsg = "Incorrect password. {0} more attempts remaining.";

                    lumessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1516);
                    lumessage.errorMsg = string.Format(lumessage.errorMsg, (6 - ibusIndividualUser.idoBase.retry_password_count));
                }

                blIndividualUser lblBase = new blIndividualUser(ibusIndividualUser);
                lblBase.Save();

                if (ibusIndividualUser.errorMsgList == null)
                    ibusIndividualUser.errorMsgList = new List<uMessage>();
                uMessage msg = new uMessage() { errorMsg = lumessage.errorMsg, errorMsgType = messageType.Error };
                ibusIndividualUser.errorMsgList.Add(msg);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }

            return ibusIndividualUser;
        }

        public void AfterLogin2FAOTP(string Mailid)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(Mailid))
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    ibusIndividualUser.idoBase.verified_email_id = Mailid;
                    AuthenticateEmployer2FAOTP();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void AuthenticateEmployer2FAOTP()
        {
            try
            {

                if (ibusIndividualUser != null)
                {

                    if (ibusIndividualUser.idoBase.two_fa_enabled == MasterConstants.YesConst)
                    {
                        if (ibusIndividualUser.idoBase.two_fa_mode_value == MasterConstants.two_fa_mode_email)
                        {
                            SendTFAOTPViaMail();
                        }
                        else if (ibusIndividualUser.idoBase.two_fa_mode_value == MasterConstants.two_fa_mode_sms)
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
                        //ibusIndividualUser.idoBase.last_login_datetime = ibusIndividualUser.idoBase.current_login_datetime;
                        //ibusIndividualUser.idoBase.current_login_datetime = DateTime.Now;
                        //ibusIndividualUser.idoBase.retry_password_count = 0;
                        //ibusIndividualUser.idoBase.is_locked = MasterConstants.NoConst;
                        //blBase lBase = new blBase(ibusIndividualUser);
                        //lBase.Save();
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
                GenerateTFAOTPAndSaveInIndividualContact();
                string email_id = string.Empty;
                if (ibusIndividualUser != null && ibusIndividualUser.idoBase != null)
                {
                   // email_id = ibusIndividualUser.idoBase.verified_email_id;
                    Galaxy.Common.UserInfo aUserInfo = ApplicationWrapper.SetStaticUserInfo();
                    //List<string> paramerters = GetParametersForEmailTo2FactorAuthenticationForLogin();
                    //cdoCommunicationTracking lcdoCommunicationTracking = EmailWrapper.SendEmail(email_id, paramerters, EmailTemplatesConstants.TwoFActorAuthentication, aUserInfo);
                    //InsertEmployerRegistrationEmailHistoryByCommunicationTracking(lcdoCommunicationTracking, DBInfo.iDBInfo.iUserInfo, abusEmployerRegistration);

                    blIndividualUserMail.SendTFAOTPViaMail(ibusIndividualUser, aUserInfo);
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
                GenerateTFAOTPAndSaveInIndividualContact();
                string email_id = string.Empty;
                if (ibusIndividualUser != null && ibusIndividualUser.idoBase != null)
                {
                    // email_id = ibusIndividualUser.idoBase.verified_email_id;
                    Galaxy.Common.UserInfo aUserInfo = ApplicationWrapper.SetStaticUserInfo();
                    //List<string> paramerters = GetParametersForEmailTo2FactorAuthenticationForLogin();
                    //cdoCommunicationTracking lcdoCommunicationTracking = EmailWrapper.SendEmail(email_id, paramerters, EmailTemplatesConstants.TwoFActorAuthentication, aUserInfo);
                    //InsertEmployerRegistrationEmailHistoryByCommunicationTracking(lcdoCommunicationTracking, DBInfo.iDBInfo.iUserInfo, abusEmployerRegistration);

                    blIndividualUserMail.ReSendTFAOTPViaMail(ibusIndividualUser, aUserInfo);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void GenerateTFAOTPAndSaveInIndividualContact()
        {
            try
            {
                if (ibusIndividualUser != null && ibusIndividualUser.idoBase != null)
                {
                    string otp = ApplicationWrapper.GetOneTimeOTPNumber();
                    ibusIndividualUser.idoBase.two_fa_passcode = otp;
                    ibusIndividualUser.idoBase.otp_sent_datetime = DateTime.Now;
                    ibusIndividualUser.idoBase.two_fa_verified_flag = MasterConstants.NoConst;
                    blBase lblbase = new blBase(ibusIndividualUser);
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
                if (ibusIndividualUser != null && ibusIndividualUser.idoBase != null)
                {
                    lstparamerters.Add("Individual");
                    lstparamerters.Add(ibusIndividualUser.idoBase.first_name + " " + ibusIndividualUser.idoBase.last_name);
                    lstparamerters.Add(ibusIndividualUser.idoBase.two_fa_passcode);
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

        public void Validate2FAOTP(string OTP, long ConatctId)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(OTP) && ConatctId > 0)
                {
                    ibusIndividualUser.idoBase.individual_user_id = ConatctId;
                    Validate2FAContactOTP(OTP);
                    if (ibusIndividualUser.errorMsgList != null && ibusIndividualUser.errorMsgList.Count > 0)
                    {
                        return;
                    }
                    else
                    {
                        ibusIndividualUser.idoBase.individual_user_id = ConatctId;
                        Open();
                        iDLBase.UpdateConfigValueDescription();
                    }
                }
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
                if (ibusIndividualUser != null && ibusIndividualUser.idoBase.individual_user_id > 0)
                {
                    Open();

                    if (ibusIndividualUser != null && !string.IsNullOrWhiteSpace(oTP) && !string.IsNullOrWhiteSpace(ibusIndividualUser.idoBase.two_fa_passcode))
                    {
                        if (!OTPExpiredornot(ibusIndividualUser.idoBase.otp_sent_datetime))
                        {
                            if (oTP == ibusIndividualUser.idoBase.two_fa_passcode)
                            {
                                SaveLoginAndSendMailConfirmation(true);
                                //ibusIndividualUser.idoBase.last_login_datetime = ibusIndividualUser.idoBase.current_login_datetime;
                                //ibusIndividualUser.idoBase.current_login_datetime = DateTime.Now;
                                //ibusIndividualUser.idoBase.two_fa_verified_flag = MasterConstants.YesConst;
                                //ibusIndividualUser.idoBase.retry_password_count = 0;
                                //ibusIndividualUser.idoBase.is_locked = MasterConstants.NoConst;
                                //blBase lBase = new blBase(ibusIndividualUser);
                                //lBase.Save();
                            }
                            else
                            {
                                ibusIndividualUser.errorMsgList = new List<uMessage>();
                                ibusIndividualUser.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1503) });
                            }
                        }
                        else
                        {
                            ibusIndividualUser.errorMsgList = new List<uMessage>();
                            ibusIndividualUser.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1521) });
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
        private void SaveLoginAndSendMailConfirmation(bool is_mailSend = false)
        {
            try
            {
                if (is_mailSend)
                {
                    SendMailForSuccessfullLogin();
                    ibusIndividualUser.idoBase.last_login_datetime = ibusIndividualUser.idoBase.current_login_datetime;
                    ibusIndividualUser.idoBase.current_login_datetime = DateTime.Now;
                    ibusIndividualUser.idoBase.retry_password_count = 0;
                    ibusIndividualUser.idoBase.is_locked = MasterConstants.NoConst;
                    blBase lBase = new blBase(ibusIndividualUser);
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
                if (ibusIndividualUser != null && ibusIndividualUser.idoBase != null)
                {
                    email_id = ibusIndividualUser.idoBase.verified_email_id;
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
                if (ibusIndividualUser != null && ibusIndividualUser.idoBase != null)
                {
                    lstparamerters.Add(ApplicationWrapper.ConcatFullName(ibusIndividualUser.idoBase.first_name , ibusIndividualUser.idoBase.middle_name, ibusIndividualUser.idoBase.last_name));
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


        public void SentForgetOTpforgetPassword(string MailId)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(MailId))
                {
                    string Qruery = @"select ca.*from APP_INDIVIDUAL_USER CA with(nolock) where  ca.VERIFIED_EMAIL_ID = @VERIFIED_EMAIL_ID";

                    ibusIndividualUser = dlBase.Select<busIndividualUser>(Qruery,
                        new string[] { "@VERIFIED_EMAIL_ID" },
                        new object[] { MailId }).FirstOrDefault();

                    if (ibusIndividualUser != null && ibusIndividualUser.idoBase.individual_user_id > 0)
                    {
                        SentOTPtoUserforRegistration(ibusIndividualUser);

                        ibusIndividualUser.idoBase.otp = 0;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void ResentOTPforIndividualUser(string MailId)
        {
            try
            {
                if (!string.IsNullOrWhiteSpace(MailId))
                {
                    LoadIndividualUserByMailId(MailId);

                    if (ibusIndividualUser != null && ibusIndividualUser.idoBase.individual_user_id > 0)
                    {
                        ResentSentOTPtoUserforRegistration(ibusIndividualUser);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void ResentCodeforIndividualUser2FA(long data)
        {
            try
            {
                if (data > 0)
                {
                    ibusIndividualUser.idoBase.individual_user_id = data;
                    blBase lblbase = new blBase(ibusIndividualUser);
                    lblbase.Open();
                    if (ibusIndividualUser != null && ibusIndividualUser.idoBase.individual_user_id > 0)
                    {
                        if (ibusIndividualUser.idoBase.two_fa_mode_value == MasterConstants.two_fa_mode_email)
                        {
                            ReSendTFAOTPViaMail();
                        }
                        else if (ibusIndividualUser.idoBase.two_fa_mode_value == MasterConstants.two_fa_mode_sms)
                        {
                            //SendOTPViaSMS(lbusEmployerContacts);
                        }
                        else
                        {
                            ReSendTFAOTPViaMail();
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
                    lentIntStringData.Data2 = MasterConstants.CommonOTPValidation.Individual_Common_Configuration_Const;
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
        public void OpenIndividualUser()
        {
            try
            {
                if (ibusIndividualUser?.idoBase?.individual_user_id > 0)
                {
                    Open();
                    ibusIndividualUser.ientPhotoFile = LoadPhototFile(ibusIndividualUser.idoBase.photo_file_id);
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

        public void SaveIndividualUser()
        {
            try
            {
                if (ibusIndividualUser != null && ibusIndividualUser.idoBase != null)
                {
                    ValidateIndividualUserSave();
                    if (ibusIndividualUser.errorMsgList == null || ibusIndividualUser.errorMsgList.Count == 0)
                    {
                        Save();
                        SavePhotoFileForIndividualUser();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }


        private void SavePhotoFileForIndividualUser()
        {

            try
            {
                ibusIndividualUser.errorMsgList = new List<uMessage>();
                if (ibusIndividualUser != null && ibusIndividualUser.idoBase != null &&
                    ibusIndividualUser.idoBase.individual_user_id > 0 &&
                    ibusIndividualUser.ientPhotoFile != null)
                {
                    ibusIndividualUser.ientPhotoFile = ApplicationWrapper.SaveAndWritePhotoFile(ibusIndividualUser.idoBase.individual_user_id, ibusIndividualUser.ientPhotoFile, ibusIndividualUser.ientPhotoFile.PhotoFileId);

                    if (ibusIndividualUser.ientPhotoFile != null &&
                        ibusIndividualUser.ientPhotoFile.PhotoFileId > 0)
                    {
                        ibusIndividualUser.idoBase.photo_file_id = ibusIndividualUser.ientPhotoFile.PhotoFileId;
                        blBase lblBase = new blBase(ibusIndividualUser);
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

       
            private void ValidateIndividualUserSave()
            {
                try
                {
                    if (ibusIndividualUser.errorMsgList == null)
                    {
                    ibusIndividualUser.errorMsgList = new List<uMessage>();
                    }
                CheckIfIndividualUserContactEmailIdAlreadyExists();
                CheckIfIndividualUserContactPhoneNumberAlreadyExists();
                }
                catch (Exception ex)
                {
                    ErrorLog.Instance.WriteErrorLog(ex);
                    throw ex;
                }
            }

        private void CheckIfIndividualUserContactPhoneNumberAlreadyExists()
        {
            try
            {
                cdoIndividualUser lcdoIndividualUser = dlBase.Select<cdoIndividualUser>(new string[] { "INDIVIDUAL_USER_ID", "NEW_MOBILE_NO" }, new string[] { "!=", "=" }, new object[] { ibusIndividualUser.idoBase.individual_user_id, ibusIndividualUser.idoBase.new_mobile_no }).ToList().FirstOrDefault();
                if (lcdoIndividualUser != null)
                {
                    ibusIndividualUser.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(2010) });
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void CheckIfIndividualUserContactEmailIdAlreadyExists()
        {
            try
            {
                cdoIndividualUser lcdoIndividualUser = dlBase.Select<cdoIndividualUser>(new string[] { "INDIVIDUAL_USER_ID", "NEW_EMAIL_ID" }, new string[] { "!=", "=" }, new object[] { ibusIndividualUser.idoBase.individual_user_id, ibusIndividualUser.idoBase.new_email_id }).ToList().FirstOrDefault();
                if (lcdoIndividualUser != null)
                {
                    ibusIndividualUser.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(3008) });
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }


        public void SendOTPToIndividualUserContactNo()
        {
            try
            {

                string otp = ApplicationWrapper.GetOneTimeOTPNumber();
                ibusIndividualUser.idoBase.otp = Convert.ToInt64(otp);
                ibusIndividualUser.idoBase.otp_sent_datetime = DateTime.Now;
                ibusIndividualUser.idoBase.otp_verified = MasterConstants.NoConst;
                Save();
                //SendMessagetoIndividualUserNo

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void VerifyOTPforIndividualUserNO()
        {
            try
            {
                if (ibusIndividualUser.idoBase.individual_user_id > 0)
                {
                    Open();
                    if (ibusIndividualUser.errorMsgList == null)
                    {
                        ibusIndividualUser.errorMsgList = new List<uMessage>();
                    }

                    // Initialize user info if null
                    if (ibusIndividualUser.userInfo == null)
                    {
                        ibusIndividualUser.userInfo = DBInfo.iDBInfo.iUserInfo;
                    }


                    if (ibusIndividualUser != null &&
                        ibusIndividualUser.idoBase != null &&
                        ibusIndividualUser.idoBase.temp_otp != null)
                    {
                        // Check if the OTP is correct and has not been verified yet
                        if (ibusIndividualUser.idoBase.otp > 0 &&
                            ibusIndividualUser.idoBase.otp_verified == MasterConstants.NoConst)
                        {
                            if (!OTPExpiredornot(ibusIndividualUser.idoBase.otp_sent_datetime))
                            {
                                if (ibusIndividualUser.idoBase.otp == ibusIndividualUser.idoBase.temp_otp)
                                {
                                    // Mark OTP as verified
                                    ibusIndividualUser.idoBase.otp_verified = MasterConstants.YesConst;
                                    ibusIndividualUser.idoBase.verified_mobile_no = ibusIndividualUser.idoBase.new_mobile_no;
                                    Save();
                                }
                                else
                                {
                                    // Add error message for incorrect OTP
                                    ibusIndividualUser.errorMsgList.Add(new uMessage()
                                    {
                                        errorMsgType = messageType.Error,
                                        errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1503)
                                    });
                                }
                            }
                            else
                            {
                                // Add error message for incorrect OTP
                                ibusIndividualUser.errorMsgList.Add(new uMessage()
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

        public void ChangePasswordForIndividualUser(List<string> encryption_token)
        {
            try
            {

                if (ibusIndividualUser.errorMsgList == null)
                {
                    ibusIndividualUser.errorMsgList = new List<uMessage>();
                }

                // Initialize user info if null
                if (ibusIndividualUser.userInfo == null)
                {
                    ibusIndividualUser.userInfo = DBInfo.iDBInfo.iUserInfo;
                }

                // Variables for new and confirm passwords
                string current_password = string.Empty;
                string new_password = string.Empty;
                string confirm_password = string.Empty;

                if (ibusIndividualUser != null && ibusIndividualUser.idoBase != null)
                {
                    // Check if the current, new, and confirm passwords are not empty
                    if (!string.IsNullOrWhiteSpace(ibusIndividualUser.idoBase.current_password) &&
                        !string.IsNullOrWhiteSpace(ibusIndividualUser.idoBase.new_password) &&
                        !string.IsNullOrWhiteSpace(ibusIndividualUser.idoBase.confirm_password))
                    {
                        current_password = ibusIndividualUser.idoBase.current_password;
                        new_password = ibusIndividualUser.idoBase.new_password;
                        confirm_password = ibusIndividualUser.idoBase.confirm_password;

                        if (encryption_token != null && encryption_token.Count == 2)
                        {
                            current_password = AESEncryption.AESDecrypt(current_password, encryption_token);
                            new_password = AESEncryption.AESDecrypt(new_password, encryption_token);
                            confirm_password = AESEncryption.AESDecrypt(confirm_password, encryption_token);
                        }

                        // Verify the current password
                        string storedPassword = AESEncryption.AESDecrypt22(ibusIndividualUser.idoBase.password);
                        if (storedPassword == current_password)
                        {
                            // Check if the new password and confirm password match
                            if (new_password == confirm_password)
                            {
                                // Encrypt and save the new password
                                ibusIndividualUser.idoBase.password = AESEncryption.AESEncrypt22(new_password);
                                ibusIndividualUser.idoBase.password_last_changed_date = DateTime.Now;
                                Save();
                            }
                            else
                            {
                                // Add error message for password mismatch
                                ibusIndividualUser.errorMsgList.Add(new uMessage()
                                {
                                    errorMsgType = messageType.Error,
                                    errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1504)
                                });
                            }
                        }
                        else
                        {
                            // string errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1518);

                            ibusIndividualUser.errorMsgList.Add(new uMessage()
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

        public void ResetPasswordForIndividualUser()
        {
            try
            {

                if (ibusIndividualUser != null)
                {
                    Thread SecondThread = null;
                    SecondThread = new Thread(
                   new ThreadStart(() => SendEmailToIndividualUserForRestPassword(ibusIndividualUser.userInfo, ibusIndividualUser)));
                    SecondThread.IsBackground = true;
                    SecondThread.Start();
                    ibusIndividualUser.infoMessge = new uMessage();
                    ibusIndividualUser.infoMessge.errorMsg = "Reset link has been sent to the Email of the Individual User .";

                }


            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }

        public void SendEmailToIndividualUserForRestPassword(Galaxy.Common.UserInfo aUserInfo, busIndividualUser abusIndividualUser)
        {
            try
            {
                abusIndividualUser = GenerateOTPAndSaveinIndividualUser(abusIndividualUser);
                string email_id = string.Empty;
                if (abusIndividualUser != null && abusIndividualUser.idoBase != null)
                {
                    email_id = abusIndividualUser.idoBase.new_email_id;
                    aUserInfo = ApplicationWrapper.SetStaticUserInfo();
                    List<string> paramerters = GetParametersForEmailToIndividualUser(abusIndividualUser);
                    EmailWrapper.SendEmail(email_id, paramerters, EmailTemplatesConstants.IndividualUserContactResetpasswordMail, aUserInfo);
                    //InsertAgentRegistrationEmailHistoryByCommunicationTracking(lcdoCommunicationTracking, aUserInfo, aAgentContacts);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }

        }
        private busIndividualUser GenerateOTPAndSaveinIndividualUser(busIndividualUser abusIndividualUser)
        {
            try
            {
                if (abusIndividualUser != null && abusIndividualUser.idoBase != null)
                {
                    string otp = ApplicationWrapper.GetOneTimeOTPNumber();
                    abusIndividualUser.idoBase.otp = Convert.ToInt64(otp);
                    abusIndividualUser.idoBase.url_sent_datetime = DateTime.Now;
                    abusIndividualUser.idoBase.otp_sent_datetime = DateTime.Now;
                    abusIndividualUser.idoBase.otp_verified = MasterConstants.NoConst;
                    blBase lblbase = new blBase(abusIndividualUser);
                    lblbase.Save();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return abusIndividualUser;
        }
        private List<string> GetParametersForEmailToIndividualUser(busIndividualUser abusIndividualUser)
        {
            List<string> lstparamerters = new List<string>();
            try
            {
                if (abusIndividualUser != null && abusIndividualUser.idoBase != null)
                {
                    lstparamerters.Add(ApplicationWrapper.ConcatFullName(ibusIndividualUser.idoBase.first_name, ibusIndividualUser.idoBase.middle_name, ibusIndividualUser.idoBase.last_name));
                    lstparamerters.Add(abusIndividualUser.idoBase.otp.ToString());
                    lstparamerters.Add(GeneratePasswordResetLinkForIndividualUser(abusIndividualUser));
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
        private string GeneratePasswordResetLinkForIndividualUser(busIndividualUser abusIndividualUser)
        {
            string link = string.Empty;
            try
            {
                string url = ConfigurationManager.AppSettings["ResetPasswordIndividualURL"];
                if (!string.IsNullOrWhiteSpace(url))
                {
                    string encrypted_reference_type = AESEncryption.AESEncrypt22(MasterConstants.ReferenceType.Individual);
                    //cdoIndividualUser lcdoAgentcdoIndividualUser = dlBase.Select<cdoIndividualUser>(new string[] { "EMPLOYER_ID" }, new string[] { "=" }, new object[] { ibusIndividualUser.idoBase.individual_user_id }).FirstOrDefault();

                    string encrypted_employer_contact_id = string.Empty;
                    string encrypted_employer_mail_id = string.Empty;
                    if (abusIndividualUser != null && abusIndividualUser.idoBase != null)
                    {
                        encrypted_employer_contact_id = AESEncryption.AESEncrypt22(abusIndividualUser.idoBase.individual_user_id.ToString());
                        encrypted_employer_mail_id = AESEncryption.AESEncrypt22(abusIndividualUser.idoBase.new_email_id);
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
        public void UploadContactPhoto()
        {
            try
            {

                ibusIndividualUser.errorMsgList = new List<uMessage>();
                if (ibusIndividualUser != null && ibusIndividualUser.idoBase != null &&
                    ibusIndividualUser.idoBase.individual_user_id > 0 &&
                    ibusIndividualUser.ientPhotoFile != null)
                {
                    ibusIndividualUser.ientPhotoFile = ApplicationWrapper.SaveAndWritePhotoFile(ibusIndividualUser.idoBase.individual_user_id, ibusIndividualUser.ientPhotoFile, ibusIndividualUser.ientPhotoFile.PhotoFileId);

                    if (ibusIndividualUser.ientPhotoFile != null &&
                        ibusIndividualUser.ientPhotoFile.PhotoFileId > 0)
                    {
                        ibusIndividualUser.idoBase.photo_file_id = ibusIndividualUser.ientPhotoFile.PhotoFileId;
                        blBase lblBase = new blBase(ibusIndividualUser);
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
        public string ValidateEmployerNoandMailAfterChangedMailForLogin(busIndividualUser abusIndividualUser)
        {
            string errmsg = string.Empty;
            try
            {
                if (!string.IsNullOrWhiteSpace(ibusIndividualUser.idoBase.verified_email_id))
                {
                    string Qruery = @"select ca.*from APP_INDIVIDUAL_USER CA with(nolock) where  ca.NEW_EMAIL_ID = @NEW_EMAIL_ID";

                    busIndividualUser lbusIndividualUser = dlBase.Select<busIndividualUser>(Qruery,
                        new string[] { "@NEW_EMAIL_ID" },
                        new object[] { ibusIndividualUser.idoBase.verified_email_id }).FirstOrDefault();

                     if (lbusIndividualUser != null) 
                    {
                        //ibusIndividualUser.infoMessge = new uMessage();
                        //ibusIndividualUser.infoMessge.errorMsg = "MALCH
                        errmsg = "OTPSend";
                        SendEmailToIndividualUserForLoginEmailVerify(ibusIndividualUser.userInfo, lbusIndividualUser);
                    }
                    else
                    {
                        errmsg = AdminWrapper.GetMessageBasedOnMessageNo(3011);
                    }
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
            return errmsg;
        }
        public void SendEmailToIndividualUserForLoginEmailVerify(Galaxy.Common.UserInfo aUserInfo, busIndividualUser abusIndividualUser)
        {
            try
            {
                abusIndividualUser = GenerateOTPAndSaveinIndividualUser(abusIndividualUser);
                string email_id = string.Empty;
                if (abusIndividualUser != null && abusIndividualUser.idoBase != null)
                {                  
                    email_id = abusIndividualUser.idoBase.new_email_id;
                    aUserInfo = ApplicationWrapper.SetStaticUserInfo();
                    List<string> paramerters = GetParametersForEmailVerifyToIndividualUser(abusIndividualUser);
                    EmailWrapper.SendEmail(email_id, paramerters, EmailTemplatesConstants.VerificationEmailForLogin, aUserInfo);
                    //InsertAgentRegistrationEmailHistoryByCommunicationTracking(lcdoCommunicationTracking, aUserInfo, aAgentContacts);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }

        }
        private List<string> GetParametersForEmailVerifyToIndividualUser(busIndividualUser abusIndividualUser)
        {
            List<string> lstparamerters = new List<string>();
            try
            {
                if (abusIndividualUser != null && abusIndividualUser.idoBase != null)
                {
                    lstparamerters.Add(ApplicationWrapper.ConcatFullName(ibusIndividualUser.idoBase.first_name, ibusIndividualUser.idoBase.middle_name, ibusIndividualUser.idoBase.last_name));
                    lstparamerters.Add(abusIndividualUser.idoBase.otp.ToString());
                    //lstparamerters.Add(GeneratePasswordResetLinkForIndividualUserEmailVerify(abusIndividualUser));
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

        public void OpenIndividualUserWithChilds()
        {
            try
            {
                if (ibusIndividualUser != null && ibusIndividualUser.idoBase != null &&
                    ibusIndividualUser.idoBase.individual_user_id > 0)
                {
                    Open();

                    DataSet ds = dlBase.SelectSP(IndividualUserConstants.SP.Application_Count, new string[] { "@INDIVIDUAL_USER_ID" }, new object[] { ibusIndividualUser.idoBase.individual_user_id });
                    if (ds?.Tables?.Count > 0)
                    {
                        if (ds.Tables[0]?.Rows?.Count > 0)
                        {
                            DataRow rw = ds.Tables[0].Rows[0];

                            double Total_application = 0;
                            double Total_approved = 0;
                            double Total_rejected = 0;
                            double Total_pending = 0;

                            if (rw["TOTAL_APPLIED"] != DBNull.Value)
                            {
                                double.TryParse(Convert.ToString(rw["TOTAL_APPLIED"]), out Total_application);

                            }

                            if (rw["TOTAL_PENDING"] != DBNull.Value)
                            {
                                double.TryParse(Convert.ToString(rw["TOTAL_PENDING"]), out Total_pending);

                            }

                            if (rw["TOTAL_REJECTED"] != DBNull.Value)
                            {
                                double.TryParse(Convert.ToString(rw["TOTAL_REJECTED"]), out Total_rejected);

                            }

                            if (rw["TOTAL_APPROVED"] != DBNull.Value)
                            {
                                double.TryParse(Convert.ToString(rw["TOTAL_APPROVED"]), out Total_approved);

                            }
                            ibusIndividualUser.idoBase.total_application_count = Convert.ToInt64(Total_application);
                            ibusIndividualUser.idoBase.total_approved_count = Convert.ToInt64(Total_approved);
                            ibusIndividualUser.idoBase.total_rejected_count = Convert.ToInt64(Total_rejected);
                            if (Total_application > 0 && Total_approved > 0)
                            {
                                ibusIndividualUser.idoBase.approved_Percentage = Convert.ToInt64((Total_approved / Total_application) * 100);

                            }
                            if (Total_application > 0 && Total_rejected > 0)
                            {
                                ibusIndividualUser.idoBase.reject_Percentage = Convert.ToInt64((Total_rejected / Total_application) * 100);
                            }

                            if (Total_application > 0 && Total_pending > 0)
                            {
                                ibusIndividualUser.idoBase.pending_Percentage = Convert.ToInt64((Total_pending / Total_application) * 100);
                            }
                        }
                    }

                        
                }
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }

        public static cdoIndividualUser GetIndividualUserByColumnNameAndValue(string fieldName, object value)
        {
            return dlBase.Select<cdoIndividualUser>(new string[] { fieldName }, new string[] { "=" }, new object[] { value }).FirstOrDefault();
        }

        public static cdoIndividualUser GetIndividualUserById(long institution_id)
        {
            return GetIndividualUserByColumnNameAndValue("INDIVIDUAL_USER_ID", institution_id);
        }
    }
}
