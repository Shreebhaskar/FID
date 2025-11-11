using AdminUtility;
using ApplicationConstants;
using ApplicationObjects;
using ApplicationServiceUtility;
using ApplicationUtility;
using CommonEntity;
using DocumentFormat.OpenXml.Office2016.Excel;
using DocumentFormat.OpenXml.Spreadsheet;
using ExternalServiceLogics;
using Galaxy.BaseModules;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using Galaxy.DBUtility;
using Galaxy.SecurityServices;
using Grpc.Core;
using ITGCommonServiceContract;
using Master.Entity;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.VisualBasic;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;

namespace ExternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blEmployer : blBase
    {
        public blEmployer(busEmployer abusEmployer) : base(abusEmployer)
        {
            ibusEmployer = abusEmployer;
            iDLBase = new dlBase(abusEmployer.idoBase);
        }

        [DataMember]
        public busEmployer ibusEmployer { get; private set; }

        static object _RefNoNoLock = new object();


        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }
        public string GenerateEmployerNo()
        {
            lock (_RefNoNoLock)
            {
                if (string.IsNullOrEmpty(ibusEmployer.idoBase.employer_no))
                {
                    DataSet dt = dlBase.SelectSP(EmployerRegistrationConstants.SP.RefNo_SP, new string[] { "@CONFIG_ID", "@CONFIG_CONSTANT", "@METADATANAME" },
                                new object[] { EmployerRegistrationConstants.ReferenceNoConst.RefNo_Config_ID, EmployerRegistrationConstants.ReferenceNoConst.RefNo_Config_Constatnt, EmployerRegistrationConstants.ReferenceNoConst.RefNo_Config_MetaData });
                    if (dt != null && dt.Tables[0].Rows.Count > 0)
                    {
                        ibusEmployer.idoBase.employer_no = dt.Tables[0].Rows[0][0].ToString();
                    }
                }
                return ibusEmployer.idoBase.employer_no;
            }
        }

        public string ValidateEmployerNoforLogin()
        {
            string errmsg = string.Empty;
            try
            {
                cdoEmployer lcdoEmployer = dlBase.Select<cdoEmployer>(new string[] { "EMPLOYER_NO" }, new string[] { "=" }, new object[]
                    { ibusEmployer.idoBase.employer_no.Trim()}).FirstOrDefault();

                if (lcdoEmployer == null)
                {
                    errmsg = AdminWrapper.GetMessageBasedOnMessageNo(1506);
                }
                else
                {
                    if (lcdoEmployer.status_value == EmployerConstants.EmployerStatus.inactive_status_value)
                    {
                        errmsg = AdminWrapper.GetMessageBasedOnMessageNo(1534);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return errmsg;
        }

        public string ValidateEmployerNoandMailforLogin(busEmployerContacts abusEmployerContacts)
        {
            string errmsg = string.Empty;
            try
            {
                if (!string.IsNullOrWhiteSpace(ibusEmployer.idoBase.employer_no) && !string.IsNullOrWhiteSpace(abusEmployerContacts.idoBase.verified_email_id))
                {
                    string Qruery = "select ca.*from APP_EMPLOYER_CONTACTS CA with(nolock)  join APP_EMPLOYER em with(nolock) on em.EMPLOYER_ID = ca.EMPLOYER_ID " +
                        "where em.EMPLOYER_NO = @EMPLOYER_NO and ca.VERIFIED_EMAIL_ID = @VERIFIED_EMAIL_ID";

                    busEmployerContacts lbusEmployerContacts = dlBase.Select<busEmployerContacts>(Qruery,
                        new string[] { "@EMPLOYER_NO", "@VERIFIED_EMAIL_ID" },
                        new object[] { ibusEmployer.idoBase.employer_no, abusEmployerContacts.idoBase.verified_email_id }
                        ).FirstOrDefault();

                    if (lbusEmployerContacts != null)
                    {
                        if (lbusEmployerContacts.idoBase.verified_email_id == abusEmployerContacts.idoBase.verified_email_id)
                        {
                            if (lbusEmployerContacts.idoBase.contact_mail_id != abusEmployerContacts.idoBase.verified_email_id)
                            {
                                errmsg = AdminWrapper.GetMessageBasedOnMessageNo(2520);
                            }
                            else
                            {
                                if (lbusEmployerContacts.idoBase.employer_contact_id > 0 && !string.IsNullOrWhiteSpace(lbusEmployerContacts.idoBase.status_value) &&
                                    string.Equals(lbusEmployerContacts.idoBase.status_value, MasterConstants.common.InActiveStatus))
                                {
                                    errmsg = AdminWrapper.GetMessageBasedOnMessageNo(1508);
                                }
                                //else if (lbusEmployerContacts.idoBase.employer_contact_id > 0 && !string.IsNullOrWhiteSpace(lbusEmployerContacts.idoBase.is_locked) &&
                                //    string.Equals(lbusEmployerContacts.idoBase.is_locked, MasterConstants.YesConst))
                                //{
                                //    errmsg = AdminWrapper.GetMessageBasedOnMessageNo(1509);
                                //}
                            }
                        }

                    }
                    else
                    {
                        if (lbusEmployerContacts == null)
                        {
                            errmsg = ValidateEmployerNoandMailAfterChangedMailForLogin(abusEmployerContacts);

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

        public async Task<string> ValidateLocationforEmployerLogin(entPortalLogin login, IHttpContextAccessor context)
        {
            string allowedCountry = "India";

            string userIp = context.HttpContext.Connection.RemoteIpAddress?.ToString();

            string userIps = context.HttpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault()
                ?? context.HttpContext.Connection.RemoteIpAddress?.ToString();

            //using (var client = new HttpClient())
            //{
            //    string url = $"https://ipapi.co/{userIp}/json/";
            //    var response = await client.GetStringAsync(url);
            //    var json = JObject.Parse(response);
            //    return json["country_name"]?.ToString(); // e.g., "India"
            //}

            var country = await GetCountryFromIpAsync(userIps);

            if (country != null && !country.Equals(allowedCountry, StringComparison.OrdinalIgnoreCase))
            {
                context.HttpContext.Response.StatusCode = StatusCodes.Status403Forbidden;
                // context.HttpContext.Response.StatusCode.wr("Access denied: not allowed outside India.");
                
            }
            return string.Empty;
        }

        private async Task<string> GetCountryFromIpAsync(string ip)
        {
            using (var client = new HttpClient())
            {
                string url = $"https://ipapi.co/{ip}/json/";
                var response = await client.GetStringAsync(url);
                var json = Newtonsoft.Json.Linq.JObject.Parse(response);
                return json["country_name"]?.ToString();
            }
        }


        public busEmployerContacts ValidateEmployerNoandMailPasswordforLogin(entPortalLogin request)
        {
            string errmsg = string.Empty;
            busEmployerContacts lbusEmployerContacts = new busEmployerContacts();
            try
            {
                if (request != null)
                {
                    if (ApplicationWrapper.IsEmail(request.Emailid))
                    {
                        lbusEmployerContacts.idoBase.verified_email_id = request.Emailid;

                        string Qruery = @"select ca.*from APP_EMPLOYER_CONTACTS CA with(nolock) join APP_EMPLOYER em with(nolock) on em.EMPLOYER_ID = ca.EMPLOYER_ID 
                        where em.EMPLOYER_NO = @EMPLOYER_NO and ca.VERIFIED_EMAIL_ID = @VERIFIED_EMAIL_ID";

                        lbusEmployerContacts = dlBase.Select<busEmployerContacts>(Qruery,
                            new string[] { "@EMPLOYER_NO", "@VERIFIED_EMAIL_ID" },
                            new object[] { request.Refno, lbusEmployerContacts.idoBase.verified_email_id }
                            ).FirstOrDefault();

                        if (lbusEmployerContacts != null)
                        {
                            if (lbusEmployerContacts.idoBase.employer_contact_id > 0 && !string.IsNullOrWhiteSpace(lbusEmployerContacts.idoBase.is_locked) &&
                            string.Equals(lbusEmployerContacts.idoBase.is_locked, MasterConstants.YesConst))
                            {
                                errmsg = AdminWrapper.GetMessageBasedOnMessageNo(1509);
                                lbusEmployerContacts.errorMsgList = new List<uMessage>();
                                lbusEmployerContacts.errorMsgList.Add(new uMessage() { errorMsg = errmsg, errorMsgType = messageType.Error });
                                return lbusEmployerContacts;
                            }

                            if (lbusEmployerContacts.idoBase.password != null)
                            {
                                string contactpasswordindb = AESEncryption.AESDecrypt22(lbusEmployerContacts.idoBase.password);

                                string decryptpassword = request.Password;
                                if (request.Token.Count > 0)
                                {
                                    decryptpassword = AESEncryption.AESDecrypt(request.Password, request.Token.ToList());
                                }

                                if (!string.Equals(contactpasswordindb, decryptpassword))
                                {
                                    return ValidateIncorrectPassword(lbusEmployerContacts);
                                }

                                else
                                {
                                    //  if (!string.IsNullOrWhiteSpace(request.CaptchaResponse))
                                    // {
                                    entStringData ldata = new entStringData();
                                    //Testing in Prod
                                   //PortalRegistrationLogic llogics = new PortalRegistrationLogic();
                                   // entStringData ldata = llogics.ValidateCaptchaforLogin(request.CaptchaResponse);
                                    if (string.IsNullOrWhiteSpace(ldata.Data))
                                    {
                                        AfterLogin2FAOTP(request.Emailid);
                                    }
                                    else
                                    {
                                        if (lbusEmployerContacts.errorMsgList == null)
                                            lbusEmployerContacts.errorMsgList = new List<uMessage>();
                                        uMessage msg = new uMessage() { errorMsg = ldata.Data, errorMsgType = messageType.Error };
                                        lbusEmployerContacts.errorMsgList.Add(msg);
                                        return lbusEmployerContacts;
                                    }
                                    //}
                                    //else
                                    //{
                                    //    errmsg = AdminWrapper.GetMessageBasedOnMessageNo(1507);
                                    //    if (lbusEmployerContacts.errorMsgList == null)
                                    //        lbusEmployerContacts.errorMsgList = new List<uMessage>();
                                    //    uMessage msg = new uMessage() { errorMsg = errmsg, errorMsgType = messageType.Error };
                                    //    lbusEmployerContacts.errorMsgList.Add(msg);
                                    //    return lbusEmployerContacts;
                                    //}
                                    // }
                                }
                            }
                            else
                            {
                                errmsg = AdminWrapper.GetMessageBasedOnMessageNo(1528); // set message no
                                if (lbusEmployerContacts.errorMsgList == null)
                                    lbusEmployerContacts.errorMsgList = new List<uMessage>();
                                uMessage msg = new uMessage() { errorMsg = errmsg, errorMsgType = messageType.Error };
                                lbusEmployerContacts.errorMsgList.Add(msg);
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
            return lbusEmployerContacts;
        }

        private static busEmployerContacts ValidateIncorrectPassword(busEmployerContacts lbusEmployerContacts)
        {
            try
            {
                uMessage lumessage = new uMessage();
                if (lbusEmployerContacts.idoBase.retry_password_count == 6)
                {
                    lbusEmployerContacts.idoBase.is_locked = MasterConstants.YesConst;

                    // Incorrect password. Your accoount is locked. Please click on Forget Password to unlock and create a new password.
                    lumessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1517);
                    // lumessage.errorMsg = string.Format(lumessage.errorMsg, 6, 6);
                    lumessage.errorMsgType = messageType.Error;
                    blEmployerContacts lblBases = new blEmployerContacts(lbusEmployerContacts);
                    lblBases.Save();
                    lbusEmployerContacts.errorMsgList = new List<uMessage>();
                    lbusEmployerContacts.errorMsgList.Add(lumessage);
                    return lbusEmployerContacts;
                }
                lbusEmployerContacts.idoBase.retry_password_count += 1;

                if (lbusEmployerContacts.idoBase.retry_password_count == 6)
                {

                    lbusEmployerContacts.idoBase.is_locked = MasterConstants.YesConst;
                    //Incorrect password. This is your last attempt. Please try again carefully.
                    lumessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1517);
                    lumessage.errorMsgType = messageType.Error;
                    blEmployerContacts llblBases = new blEmployerContacts(lbusEmployerContacts);
                    llblBases.Save();
                    lbusEmployerContacts.errorMsgList = new List<uMessage>();
                    lbusEmployerContacts.errorMsgList.Add(lumessage);
                    return lbusEmployerContacts;
                }
                else if (lbusEmployerContacts.idoBase.retry_password_count >= 1 && lbusEmployerContacts.idoBase.retry_password_count < 3)
                {
                    // lumessage.errorMsg = "Incorrect password. Please try again.";

                    lumessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1514);
                }
                else if (lbusEmployerContacts.idoBase.retry_password_count >= 3 && lbusEmployerContacts.idoBase.retry_password_count <= 5)
                {
                    // lumessage.errorMsg = "Incorrect password. {0} more attempts remaining.";

                    lumessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1516);
                    lumessage.errorMsg = string.Format(lumessage.errorMsg, (6 - lbusEmployerContacts.idoBase.retry_password_count));
                }

                blEmployerContacts lblEmployerContacts = new blEmployerContacts(lbusEmployerContacts);
                lblEmployerContacts.Save();

                if (lbusEmployerContacts.errorMsgList == null)
                    lbusEmployerContacts.errorMsgList = new List<uMessage>();
                uMessage msg = new uMessage() { errorMsg = lumessage.errorMsg, errorMsgType = messageType.Error };
                lbusEmployerContacts.errorMsgList.Add(msg);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lbusEmployerContacts;
        }

        public void AfterLogin2FAOTP(string Mailid)
        {
            busEmployerContacts lbusEmployerContacts = new busEmployerContacts();
            try
            {
                if (!string.IsNullOrWhiteSpace(Mailid))
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    lbusEmployerContacts.idoBase.verified_email_id = Mailid;
                    blEmployerContacts lblEmployerContacts = new blEmployerContacts(lbusEmployerContacts);
                    lblEmployerContacts.AuthenticateEmployer2FAOTP();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }


        public busEmployerContacts Validate2FAOTP(string OTP, long ConatctId)
        {
            busEmployerContacts lbusEmployerContacts = new busEmployerContacts();
            try
            {
                if (!string.IsNullOrWhiteSpace(OTP) && ConatctId > 0)
                {
                    lbusEmployerContacts.idoBase.employer_contact_id = ConatctId;
                    blEmployerContacts lblEmployerContacts = new blEmployerContacts(lbusEmployerContacts);
                    lblEmployerContacts.Validate2FAContactOTP(OTP);
                    if (lbusEmployerContacts.errorMsgList != null && lbusEmployerContacts.errorMsgList.Count > 0)
                    {

                        ibusEmployer.errorMsgList = new List<uMessage>();
                        ibusEmployer.errorMsgList.AddRange(lbusEmployerContacts.errorMsgList);
                    }
                    else
                    {
                        ibusEmployer.idoBase.employer_id = lbusEmployerContacts.idoBase.employer_id;
                        Open();
                        LoadAllEmployerChilds();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lbusEmployerContacts;
        }



        #region Employer Company Profile

        public void OpenEmployerWithChilds()
        {
            try
            {
                if (ibusEmployer?.idoBase?.employer_id > 0)
                {
                    Open();

                    if (ibusEmployer.idoBase.status_value == EmployerConstants.EmployerStatus.inactive_status_value)
                    {
                        ibusEmployer.errorMsgList = new List<uMessage>();
                        ibusEmployer.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1535) });
                    }
                    if (ibusEmployer.errorMsgList == null || ibusEmployer.errorMsgList.Count == 0)
                    {
                        LoadAllEmployerChilds();
                        CalculateDocumentExpiryDays();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void LoadEmployerWithChildsByRefNo()
        {
            try
            {
                if (ibusEmployer?.idoBase?.employer_no != null)
                {

                    cdoEmployer lcdoEmployer = dlBase.Select<cdoEmployer>(
                               new string[] { "EMPLOYER_NO" }, new string[] { "=" },
                               new object[] { ibusEmployer.idoBase.employer_no }).FirstOrDefault();

                    if (lcdoEmployer != null)
                    {
                        ibusEmployer.idoBase = lcdoEmployer;
                        LoadAllEmployerChilds();
                        CalculateDocumentExpiryDays();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void CalculateDocumentExpiryDays()
        {
            try
            {
                if (ibusEmployer.ilstbusEmployerDocuments != null && ibusEmployer.ilstbusEmployerDocuments.Count > 0)
                {
                    foreach (var obj in ibusEmployer.ilstbusEmployerDocuments)
                    {
                        if (obj?.idoBase?.expiry_date != null)
                        {
                            long expiryday = ((long)(obj.idoBase.expiry_date.Value.Date - ibusEmployer.idoBase.registration_date.Date).TotalDays);

                            if (expiryday > 0)
                            {
                                obj.idoBase.str_expiry_comment = string.Format("{0} Days Valid From Registered", expiryday);
                            }
                            else
                            {
                                obj.idoBase.str_expiry_comment = string.Format("Expired");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void LoadAllEmployerChilds()
        {
            try
            {
                if (ibusEmployer?.idoBase?.employer_id > 0)
                {
                    DataSet ds = dlBase.SelectSP(EmployerConstants.EmployerSP.APP_INT_SP_GetAllChildsOfEmployer, new string[] { "@EMPLOYER_ID" }, new object[] { ibusEmployer.idoBase.employer_id });
                    if (ds?.Tables?.Count > 0)
                    {
                        if (ds.Tables[0]?.Rows?.Count > 0)
                        {
                            ibusEmployer.ilstbusEmployerContacts = blBase.GetList<busEmployerContacts>(ds.Tables[0]);
                            foreach (busEmployerContacts lbusEmployerContacts in ibusEmployer.ilstbusEmployerContacts)
                            {
                                lbusEmployerContacts.ientAddress = LoadAddress(lbusEmployerContacts.idoBase.address_id);
                            }
                        }
                        if (ds.Tables[1]?.Rows?.Count > 0)
                        {
                            ibusEmployer.ilstbusEmployerDocuments = blBase.GetList<busEmployerDocuments>(ds.Tables[1]);
                            if (ds.Tables[4]?.Rows?.Count > 0)
                            {
                                // ibusEmployer.ilstbusEmployerDocuments = blBase.GetList<busEmployerDocuments>(ds.Tables[1]);
                                foreach (busEmployerDocuments doc in ibusEmployer.ilstbusEmployerDocuments)
                                {
                                    foreach (DataRow rw in ds.Tables[4].Rows)
                                    {
                                        if (doc.idoBase.document_type_value == rw["CONFIG_CONSTANT"].ToString())
                                        {
                                            if (MasterConstants.YesConst == Convert.ToString(rw["ForForeignShareHolder"]).ToString())
                                            {

                                                doc.idoBase.isforForigner = true;

                                            }
                                            else
                                            {
                                                doc.idoBase.isforForigner = false;
                                            }
                                            break;
                                        }
                                    }
                                    //blEmployerDocuments lblEmployerDocuments = new blEmployerDocuments(doc);
                                    //lblEmployerDocuments.LoadEmployerDocumentFile();
                                }
                            }
                        }
                        
                        if (ds.Tables[2]?.Rows?.Count > 0)
                        {
                            ibusEmployer.ilstbusEmployerAgentLink = blBase.GetList<busEmployerAgentLink>(ds.Tables[2]);
                            if (ds.Tables[3]?.Rows?.Count > 0 && ds.Tables[6]?.Rows?.Count > 0)
                            {
                                List<busAgent> lstbusAgent = blBase.GetList<busAgent>(ds.Tables[3]);
                                List<busEmployerAgentLinkPermitType> lstbusEmployerAgentLinkPermitType = blBase.GetList<busEmployerAgentLinkPermitType>(ds.Tables[6]);
                                
                                foreach (busEmployerAgentLink lbusEmployerAgentLink in ibusEmployer.ilstbusEmployerAgentLink)
                                {
                                    lbusEmployerAgentLink.ibusAgent = lstbusAgent.Where(x => x.idoBase.agent_id == lbusEmployerAgentLink.idoBase.agent_id).ToList().FirstOrDefault();

                                    lbusEmployerAgentLink.ilstbusEmployerAgentLinkPermitType = lstbusEmployerAgentLinkPermitType.Where(x => x.idoBase.employer_agent_link_id == lbusEmployerAgentLink.idoBase.employer_agent_link_id).ToList();
                                }
                            }
                        }
                        if (ds.Tables[3]?.Rows?.Count > 0)
                        {
                            ibusEmployer.ilstbusAgent = blBase.GetList<busAgent>(ds.Tables[3]);
                        }
                    }
                    if (ibusEmployer.idoBase.address_id > 0)
                    {
                        ibusEmployer.ientAddress = LoadAddress(ibusEmployer.idoBase.address_id);
                    }
                    if (ibusEmployer.idoBase.photo_file_id > 0)
                    {
                        //ibusEmployer.ientPhotoFile = LoadPhotoFile(ibusEmployer.idoBase.photo_file_id);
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

        public void SaveEmployer()
        {
            try
            {
                ValidateMandatoryFeildForEmployer();
                CheckIfEmployerOrganizationNameAlreadyExist();
                //CheckIfEmployerEmailIDAlreadyExist();
                //CheckIfEmployerContactNumberAlreadyExist();

                if (ibusEmployer.errorMsgList.Count == 0)
                {
                    //Save PhotoFile
                    SavePhotoFileForEmployer();

                    //Save Address
                    SaveAddressForEmployer();
                    if (ibusEmployer.ientAddress != null && ibusEmployer.ientAddress.AddressId > 0)
                    {
                        ibusEmployer.idoBase.address_id = ibusEmployer.ientAddress.AddressId;
                    }
                    if (ibusEmployer.ientPhotoFile != null &&
                            ibusEmployer.ientPhotoFile.PhotoFileId > 0)
                    {
                        ibusEmployer.idoBase.photo_file_id = ibusEmployer.ientPhotoFile.PhotoFileId;
                    }
                    Save();

                    //if (ibusEmployer != null && ibusEmployer.infoMessge != null)
                    //{
                    //    if (ibusEmployer.infoMessge.errorMsg.Contains("No"))
                    //    {
                    //        if (ibusEmployer.ientPhotoFile.Msg!=null&& (ibusEmployer.ientPhotoFile.Msg.InfoMessage.MsgDescription.Contains("opened") || ibusEmployer.ientPhotoFile.Msg.InfoMessage.MsgDescription.Contains("No")))
                    //        {
                    //            //if (!ibusEmployer.ientAddress.Msg.InfoMessage.MsgDescription.Contains("No"))
                    //            //{
                    //            //    ibusEmployer.infoMessge.errorMsg = ibusEmployer.ientAddress.Msg.InfoMessage.MsgDescription;
                    //            //}
                    //        }
                    //        else
                    //        {
                    //            if (ibusEmployer.ientPhotoFile.Msg != null)
                    //            {
                    //                ibusEmployer.infoMessge.errorMsg = ibusEmployer.ientPhotoFile.Msg.InfoMessage.MsgDescription;
                    //            }
                    //        }
                    //    }
                    //}
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void SaveAddressForEmployer()
        {
            try
            {

                ibusEmployer.errorMsgList = new List<uMessage>();
                if (ibusEmployer != null && ibusEmployer.idoBase != null &&
                    ibusEmployer.idoBase.employer_id > 0 &&
                    ibusEmployer.ientAddress != null)
                {
                    ibusEmployer.ientAddress = new srvMasterServiceUtility().SavePortalAddress(ibusEmployer.ientAddress);




                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }


        public void SavePhotoFileForEmployer()
        {
            try
            {

                ibusEmployer.errorMsgList = new List<uMessage>();
                if (ibusEmployer != null && ibusEmployer.idoBase != null &&
                    ibusEmployer.idoBase.employer_id > 0 &&
                    ibusEmployer.ientPhotoFile != null)
                {
                    blEmployerPhotoFile lblEmployerPhotoFile = new blEmployerPhotoFile(ibusEmployer.ientPhotoFile);
                    ibusEmployer.ientPhotoFile = lblEmployerPhotoFile.SaveAndWritePhotoFile(ibusEmployer.idoBase.employer_id, ibusEmployer.ientPhotoFile.PhotoFileId);


                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }



        #endregion

        public string ValidateEmployerNoandMailAfterChangedMailForLogin(busEmployerContacts abusEmployerContacts)
        {
            string errmsg = string.Empty;
            try
            {
                if (ibusEmployer.idoBase.employer_no != null && abusEmployerContacts.idoBase.verified_email_id != null)
                {
                    string Qruery = @"select ca.*from APP_EMPLOYER_CONTACTS CA with(nolock)  join APP_EMPLOYER em with(nolock) on em.EMPLOYER_ID = ca.EMPLOYER_ID
                        where em.EMPLOYER_NO = @EMPLOYER_NO and ca.CONTACT_MAIL_ID = @CONTACT_MAIL_ID";

                    busEmployerContacts lbusEmployerContacts = dlBase.Select<busEmployerContacts>(Qruery,
                        new string[] { "@EMPLOYER_NO", "@CONTACT_MAIL_ID" },
                        new object[] { ibusEmployer.idoBase.employer_no, abusEmployerContacts.idoBase.verified_email_id }
                        ).FirstOrDefault();

                    if (lbusEmployerContacts != null)
                    {
                        //ibusEmployer.infoMessge = new uMessage();
                        //ibusEmployer.infoMessge.errorMsg = "MALCH";  
                        if (lbusEmployerContacts.idoBase.contact_mail_id == abusEmployerContacts.idoBase.verified_email_id)
                        {
                            errmsg = "OTPSend";
                            SendEmailToEmployerContactForEmailVerification(ibusEmployer.userInfo, lbusEmployerContacts);
                        }
                        else
                        {
                            errmsg = AdminWrapper.GetMessageBasedOnMessageNo(1505);
                        }
                    }
                    else
                    {
                        errmsg = AdminWrapper.GetMessageBasedOnMessageNo(1505);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return errmsg;
        }
        private void SendEmailToEmployerContactForEmailVerification(Galaxy.Common.UserInfo aUserInfo, busEmployerContacts abusEmployerContacts)
        {
            try
            {
                busEmployerContacts lbusEmployerContacts = GenerateOTPAndSaveinEmployerContact(aUserInfo, abusEmployerContacts);
                string email_id = string.Empty;
                if (lbusEmployerContacts != null && lbusEmployerContacts.idoBase != null)
                {
                    email_id = lbusEmployerContacts.idoBase.contact_mail_id;
                    //aUserInfo = ApplicationWrapper.SetStaticUserInfo();
                    blEmployerRegistrationEmail.VerifyEmployerContactEmail(aUserInfo, lbusEmployerContacts, email_id);
                    //InsertAgentEmailHistoryByCommunicationTracking(lcdoCommunicationTracking, aUserInfo, abusagent);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }



        private busEmployerContacts GenerateOTPAndSaveinEmployerContact(Galaxy.Common.UserInfo aUserInfo, busEmployerContacts abusEmployerContacts)
        {
            busEmployerContacts lbusEmployerContacts = new busEmployerContacts();
            try
            {

                // cdoEmployer lcdoEmployer = dlBase.Select<cdoEmployer>(new string[] { "EMPLOYER_CONTACT_ID","EMPLOYER_ID" }, new string[] { "=","=" }, new object[] { abusEmployerContacts.idoBase.employer_contact_id,abusEmployerContacts.idoBase.employer_id }).FirstOrDefault();

                lbusEmployerContacts = dlBase.Select<busEmployerContacts>(@"select AGC.* from APP_Employer_CONTACTS AGC with(nolock) left join APP_Employer 
                                                                                AGT with(nolock) on AGT.EMPLOYER_ID = AGC.EMPLOYER_ID where AGT.EMPLOYER_ID = @EMPLOYER_ID and AGC.EMPLOYER_CONTACT_ID = @EMPLOYER_CONTACT_ID", new string[] { "@EMPLOYER_CONTACT_ID", "@EMPLOYER_ID" }, new object[] { abusEmployerContacts.idoBase.employer_contact_id, abusEmployerContacts.idoBase.employer_id }).FirstOrDefault();
                if (lbusEmployerContacts != null && lbusEmployerContacts.idoBase != null)
                {
                    string otp = ApplicationWrapper.GetOneTimeOTPNumber();
                    lbusEmployerContacts.idoBase.otp = Convert.ToInt64(otp);
                    lbusEmployerContacts.idoBase.url_sent_datetime = DateTime.Now;
                    lbusEmployerContacts.idoBase.otp_verified = MasterConstants.NoConst;
                    lbusEmployerContacts.idoBase.otp_sent_datetime = DateTime.Now;

                    blEmployerContacts lblEmployerContacts = new blEmployerContacts(lbusEmployerContacts);
                    lblEmployerContacts.Save();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lbusEmployerContacts;
        }
        private List<string> GetParametersForEmailToEmployerContactForApproved(busEmployerContacts abusEmployerContacts)
        {
            List<string> lstparamerters = new List<string>();
            try
            {
                cdoEmployer lcdoEmployer = dlBase.Select<cdoEmployer>(new string[] { "Employer_ID" }, new string[] { "=" }, new object[] { abusEmployerContacts.idoBase.employer_id }).FirstOrDefault();
                if (abusEmployerContacts != null && abusEmployerContacts.idoBase != null)
                {
                    lstparamerters.Add(abusEmployerContacts.idoBase.contact_first_name + " " + abusEmployerContacts.idoBase.contact_sur_name);
                    lstparamerters.Add(abusEmployerContacts.idoBase.otp.ToString());
                    // lstparamerters.Add(GeneratePasswordCreationLinkForEmployerContact(lcdoEmployer, abusEmployerContacts));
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
        public void ValidateMandatoryFeildForEmployer()
        {
            try
            {

                ibusEmployer.errorMsgList = new List<uMessage>();
                if (string.IsNullOrWhiteSpace(ibusEmployer.idoBase.organization_name))
                {

                    ibusEmployer.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(Convert.ToInt32(MessageConstant.OrganizationName)) });
                }

                else if (string.IsNullOrWhiteSpace(ibusEmployer.idoBase.email_id))
                {
                    ibusEmployer.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(Convert.ToInt32(MessageConstant.EmailID)) });

                }
                else if (string.IsNullOrWhiteSpace(ibusEmployer.idoBase.contact_number))
                {
                    ibusEmployer.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(Convert.ToInt32(MessageConstant.ContactNumber)) });
                }


            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }
        public void CheckIfEmployerOrganizationNameAlreadyExist()
        {
            try
            {
                cdoEmployer lcdoEmployer = dlBase.Select<cdoEmployer>(new string[] { "EMPLOYER_ID", "ORGANIZATION_NAME" }, new string[] { "!=", "=" }, new object[] { ibusEmployer.idoBase.employer_id, ibusEmployer.idoBase.organization_name }).FirstOrDefault();

                if (lcdoEmployer != null && lcdoEmployer.employer_id > 0)
                {
                    if (ibusEmployer.errorMsgList == null || ibusEmployer.errorMsgList.Count == 0)
                    {
                        ibusEmployer.errorMsgList = new List<uMessage>();
                        if (lcdoEmployer.organization_name == ibusEmployer.idoBase.organization_name)
                        {
                            ibusEmployer.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(2003) });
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
        public void CheckIfEmployerEmailIDAlreadyExist()
        {
            try
            {
                cdoEmployer lcdoEmployer = dlBase.Select<cdoEmployer>(new string[] { "EMPLOYER_ID", "EMAIL_ID" }, new string[] { "!=", "=" }, new object[] { ibusEmployer.idoBase.employer_id, ibusEmployer.idoBase.email_id }).FirstOrDefault();

                if (lcdoEmployer != null && lcdoEmployer.employer_id > 0)
                {
                    if (ibusEmployer.errorMsgList == null || ibusEmployer.errorMsgList.Count == 0)
                    {
                        ibusEmployer.errorMsgList = new List<uMessage>();

                        if (lcdoEmployer.email_id == ibusEmployer.idoBase.email_id)
                        {

                            ibusEmployer.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(2011) });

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
        public void CheckIfEmployerContactNumberAlreadyExist()
        {
            try
            {
                cdoEmployer lcdoEmployer = dlBase.Select<cdoEmployer>(new string[] { "EMPLOYER_ID", "CONTACT_NUMBER" }, new string[] { "!=", "=" }, new object[] { ibusEmployer.idoBase.employer_id, ibusEmployer.idoBase.contact_number }).FirstOrDefault();
                if (lcdoEmployer != null && lcdoEmployer.employer_id > 0)
                {
                    if (ibusEmployer.errorMsgList == null || ibusEmployer.errorMsgList.Count == 0)
                    {
                        ibusEmployer.errorMsgList = new List<uMessage>();
                        if (lcdoEmployer.contact_number == ibusEmployer.idoBase.contact_number)
                        {

                            ibusEmployer.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(2010) });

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

        static object _IsQualifiedNoNoLock = new object();
        private void CheckEmployerIsqualifiedOrNot(long applied_for_employer_id, ref string is_qualified)
        {
            _IsQualifiedNoNoLock = new object();
            try
            {
                if (applied_for_employer_id > 0)
                {
                    lock (_IsQualifiedNoNoLock)
                    {
                        DataSet lldtset = dlBase.SelectSP("APP_SP_CHECK_IF_QUALIFIED_EMPLOYER_OR_NOT", new string[] { "@employer_id" },
                    new object[] { applied_for_employer_id });

                        if (lldtset != null && lldtset.Tables.Count > 0 && lldtset.Tables[0].Rows.Count > 0 && lldtset.Tables[0].Rows[0][0] != DBNull.Value &&
                            !string.IsNullOrWhiteSpace(lldtset.Tables[0].Rows[0][0].ToString()))
                        {
                            is_qualified = lldtset.Tables[0].Rows[0][0].ToString();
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
        public override busBase AfterOpen()
        {
            try
            {
                string is_qualified = "N";
                if (ibusEmployer.idoBase.employer_id > 0)
                {
                    CheckEmployerIsqualifiedOrNot(ibusEmployer.idoBase.employer_id, ref is_qualified);
                }
                ibusEmployer.idoBase.is_qualified_employer = is_qualified;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return base.AfterOpen();
        }
        public entStringData OpenEmployer()
        {
            entStringData lentStringData =new entStringData();
            try
            {
                if(ibusEmployer.idoBase.employer_id > 0)
                {
                    Open();
                   busEmployerContacts lbusEmployerContacts=new busEmployerContacts();
                    lbusEmployerContacts.idoBase.employer_id = ibusEmployer.idoBase.employer_id;
                    blEmployerContacts lblEmployerContacts = new blEmployerContacts(lbusEmployerContacts);
                    //lblEmployerContacts.OpenEmployerContacts();
                }

            }
            catch (Exception ex)
            {
                throw ex;
            }
            return lentStringData;
        }

    }

}
