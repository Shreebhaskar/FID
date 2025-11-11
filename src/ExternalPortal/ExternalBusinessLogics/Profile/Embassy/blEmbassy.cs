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
using ITGCommonServiceContract;
using Master.Entity;
using Microsoft.Extensions.Logging;
using Microsoft.VisualBasic;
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
    public class blEmbassy : blBase
    {
        public blEmbassy(busEmbassy abusEmbassy) : base(abusEmbassy)
        {
            ibusEmbassy = abusEmbassy;
            iDLBase = new dlBase(abusEmbassy.idoBase);
        }

        [DataMember]
        public busEmbassy ibusEmbassy { get; private set; }

        static object _RefNoNoLock = new object();


        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }
        public string GenerateEmbassyNo()
        {
            lock (_RefNoNoLock)
            {
                if (string.IsNullOrEmpty(ibusEmbassy.idoBase.embassy_no))
                {
                    DataSet dt = dlBase.SelectSP(EmbassyRegistrationConstants.SP.RefNo_SP, new string[] { "@CONFIG_ID", "@CONFIG_CONSTANT", "@METADATANAME" },
                                new object[] { EmbassyRegistrationConstants.ReferenceNoConst.RefNo_Config_ID, EmbassyRegistrationConstants.ReferenceNoConst.RefNo_Config_Constatnt, EmbassyRegistrationConstants.ReferenceNoConst.RefNo_Config_MetaData });
                    if (dt != null && dt.Tables[0].Rows.Count > 0)
                    {
                        ibusEmbassy.idoBase.embassy_no = dt.Tables[0].Rows[0][0].ToString();
                    }
                }
                return ibusEmbassy.idoBase.embassy_no;
            }
        }

        public string ValidateEmbassyNoforLogin()
        {
            string errmsg = string.Empty;
            try
            {
                cdoEmbassy lcdoEmbassy = dlBase.Select<cdoEmbassy>(new string[] { "EMBASSY_NO" }, new string[] { "="}, new object[]
                    { ibusEmbassy.idoBase.embassy_no.Trim()}).FirstOrDefault();

                if (lcdoEmbassy == null)
                {
                    errmsg = AdminWrapper.GetMessageBasedOnMessageNo(4525);
                }
                else
                {
                    if (lcdoEmbassy.status_value == EmbassyConstants.EmbassyStatus.inactive_status_value)
                    {
                        errmsg = AdminWrapper.GetMessageBasedOnMessageNo(4526);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return errmsg;
        }

        public string ValidateEmbassyNoandMailforLogin(busEmbassyContacts abusEmbassyContacts)
        {
            string errmsg = string.Empty;
            try
            {
                if (!string.IsNullOrWhiteSpace(ibusEmbassy.idoBase.embassy_no) && !string.IsNullOrWhiteSpace(abusEmbassyContacts.idoBase.verified_email_id))
                {
                    string Qruery = "select ca.*from APP_EMBASSY_CONTACTS CA with(nolock)  join APP_EMBASSY em with(nolock) on em.EMBASSY_ID = ca.EMBASSY_ID " +
                        "where em.EMBASSY_NO = @EMBASSY_NO and ca.VERIFIED_EMAIL_ID = @VERIFIED_EMAIL_ID";

                    busEmbassyContacts lbusEmbassyContacts = dlBase.Select<busEmbassyContacts>(Qruery,
                        new string[] { "@EMBASSY_NO", "@VERIFIED_EMAIL_ID" },
                        new object[] { ibusEmbassy.idoBase.embassy_no, abusEmbassyContacts.idoBase.verified_email_id }
                        ).FirstOrDefault();

                    if (lbusEmbassyContacts != null)
                    {
                        if (lbusEmbassyContacts.idoBase.verified_email_id == abusEmbassyContacts.idoBase.verified_email_id)
                        {
                            if (lbusEmbassyContacts.idoBase.contact_mail_id != abusEmbassyContacts.idoBase.verified_email_id)
                            {
                                errmsg = AdminWrapper.GetMessageBasedOnMessageNo(2520);
                            }
                            else
                            {
                                if (lbusEmbassyContacts.idoBase.embassy_contact_id > 0 && !string.IsNullOrWhiteSpace(lbusEmbassyContacts.idoBase.status_value) &&
                                    string.Equals(lbusEmbassyContacts.idoBase.status_value, MasterConstants.common.InActiveStatus))
                                {
                                    errmsg = AdminWrapper.GetMessageBasedOnMessageNo(1508);
                                }
                                //else if (lbusEmbassyContacts.idoBase.embassy_contact_id > 0 && !string.IsNullOrWhiteSpace(lbusEmbassyContacts.idoBase.is_locked) &&
                                //    string.Equals(lbusEmbassyContacts.idoBase.is_locked, MasterConstants.YesConst))
                                //{
                                //    errmsg = AdminWrapper.GetMessageBasedOnMessageNo(1509);
                                //}
                            }
                        }
                    
                    }
                    else
                    {
                        if (lbusEmbassyContacts == null)
                        {
                            errmsg = ValidateEmbassyNoandMailAfterChangedMailForLogin(abusEmbassyContacts);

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

        public busEmbassyContacts ValidateEmbassyNoandMailPasswordforLogin(entPortalLogin request)
        {
            string errmsg = string.Empty;
            busEmbassyContacts lbusEmbassyContacts = new busEmbassyContacts();
            try
            {
                if (request != null)
                {
                    if (ApplicationWrapper.IsEmail(request.Emailid))
                    {
                        lbusEmbassyContacts.idoBase.verified_email_id = request.Emailid;

                        string Qruery = @"select ca.*from APP_EMBASSY_CONTACTS CA with(nolock) join APP_EMBASSY em with(nolock) on em.EMBASSY_ID = ca.EMBASSY_ID 
                        where em.EMBASSY_NO = @EMBASSY_NO and ca.VERIFIED_EMAIL_ID = @VERIFIED_EMAIL_ID";

                        lbusEmbassyContacts = dlBase.Select<busEmbassyContacts>(Qruery,
                            new string[] { "@EMBASSY_NO", "@VERIFIED_EMAIL_ID" },
                            new object[] { request.Refno, lbusEmbassyContacts.idoBase.verified_email_id }
                            ).FirstOrDefault();

                        if (lbusEmbassyContacts != null)
                        {
                            if (lbusEmbassyContacts.idoBase.embassy_contact_id > 0 && !string.IsNullOrWhiteSpace(lbusEmbassyContacts.idoBase.is_locked) &&
                            string.Equals(lbusEmbassyContacts.idoBase.is_locked, MasterConstants.YesConst))
                            {
                                errmsg = AdminWrapper.GetMessageBasedOnMessageNo(1509);
                                lbusEmbassyContacts.errorMsgList = new List<uMessage>();
                                lbusEmbassyContacts.errorMsgList.Add(new uMessage() { errorMsg = errmsg ,errorMsgType = messageType.Error});
                                return lbusEmbassyContacts;
                            }
                           
                            if (lbusEmbassyContacts.idoBase.password != null)
                            {
                                string contactpasswordindb = AESEncryption.AESDecrypt22(lbusEmbassyContacts.idoBase.password);

                                string decryptpassword = request.Password;
                                if (request.Token.Count > 0)
                                {
                                    decryptpassword = AESEncryption.AESDecrypt(request.Password, request.Token.ToList());
                                }

                                if (!string.Equals(contactpasswordindb, decryptpassword))
                                {
                                    return ValidateIncorrectPassword(lbusEmbassyContacts);
                                }
                                else
                                {
                                //    if (!string.IsNullOrWhiteSpace(request.CaptchaResponse))
                                //    {
                                        entStringData ldata = new entStringData();
                                        //Testing in Prod
                                        //PortalRegistrationLogic llogics = new PortalRegistrationLogic();
                                        //entStringData  ldata =  llogics.ValidateCaptchaforLogin(request.CaptchaResponse);
                                        if (string.IsNullOrWhiteSpace(ldata.Data))
                                        {
                                            AfterLogin2FAOTP(request.Emailid);
                                        }
                                        else
                                        {
                                            if (lbusEmbassyContacts.errorMsgList == null)
                                                lbusEmbassyContacts.errorMsgList = new List<uMessage>();
                                            uMessage msg = new uMessage() { errorMsg = ldata.Data, errorMsgType = messageType.Error };
                                            lbusEmbassyContacts.errorMsgList.Add(msg);
                                            return lbusEmbassyContacts;
                                        }
                                    //}
                                    //else
                                    //{
                                    //    errmsg = AdminWrapper.GetMessageBasedOnMessageNo(1507);
                                    //    if (lbusEmbassyContacts.errorMsgList == null)
                                    //        lbusEmbassyContacts.errorMsgList = new List<uMessage>();
                                    //    uMessage msg = new uMessage() { errorMsg = errmsg, errorMsgType = messageType.Error };
                                    //    lbusEmbassyContacts.errorMsgList.Add(msg);
                                    //    return lbusEmbassyContacts;
                                    //}
                                }
                            }
                            else
                            {
                                errmsg = AdminWrapper.GetMessageBasedOnMessageNo(1528); // set message no
                                if (lbusEmbassyContacts.errorMsgList == null)
                                    lbusEmbassyContacts.errorMsgList = new List<uMessage>();
                                uMessage msg = new uMessage() { errorMsg = errmsg, errorMsgType = messageType.Error };
                                lbusEmbassyContacts.errorMsgList.Add(msg);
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
            return lbusEmbassyContacts;
        }

        private static busEmbassyContacts ValidateIncorrectPassword(busEmbassyContacts lbusEmbassyContacts)
        {
            try
            {
                uMessage lumessage = new uMessage();
                if (lbusEmbassyContacts.idoBase.retry_password_count == 6)
                {
                    lbusEmbassyContacts.idoBase.is_locked = MasterConstants.YesConst;

                    // Incorrect password. Your accoount is locked. Please click on Forget Password to unlock and create a new password.
                    lumessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1517);
                    // lumessage.errorMsg = string.Format(lumessage.errorMsg, 6, 6);
                    lumessage.errorMsgType = messageType.Error;
                    blEmbassyContacts lblBases = new blEmbassyContacts(lbusEmbassyContacts);
                    lblBases.Save();
                    lbusEmbassyContacts.errorMsgList = new List<uMessage>();
                    lbusEmbassyContacts.errorMsgList.Add(lumessage);
                    return lbusEmbassyContacts;
                }
                lbusEmbassyContacts.idoBase.retry_password_count += 1;

                if (lbusEmbassyContacts.idoBase.retry_password_count == 6)
                {

                    lbusEmbassyContacts.idoBase.is_locked = MasterConstants.YesConst;
                    //Incorrect password. This is your last attempt. Please try again carefully.
                    lumessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1517);
                    lumessage.errorMsgType = messageType.Error;
                    blEmbassyContacts llblBases = new blEmbassyContacts(lbusEmbassyContacts);
                    llblBases.Save();
                    lbusEmbassyContacts.errorMsgList = new List<uMessage>();
                    lbusEmbassyContacts.errorMsgList.Add(lumessage);
                    return lbusEmbassyContacts;
                }
                else if (lbusEmbassyContacts.idoBase.retry_password_count >= 1 && lbusEmbassyContacts.idoBase.retry_password_count < 3)
                {
                    // lumessage.errorMsg = "Incorrect password. Please try again.";

                    lumessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1514);
                }
                else if (lbusEmbassyContacts.idoBase.retry_password_count >= 3 && lbusEmbassyContacts.idoBase.retry_password_count <= 5)
                {
                    // lumessage.errorMsg = "Incorrect password. {0} more attempts remaining.";

                    lumessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1516);
                    lumessage.errorMsg = string.Format(lumessage.errorMsg, (6 - lbusEmbassyContacts.idoBase.retry_password_count));
                }

                blEmbassyContacts lblEmbassyContacts = new blEmbassyContacts(lbusEmbassyContacts);
                lblEmbassyContacts.Save();

                if (lbusEmbassyContacts.errorMsgList == null)
                    lbusEmbassyContacts.errorMsgList = new List<uMessage>();
                uMessage msg = new uMessage() { errorMsg = lumessage.errorMsg, errorMsgType = messageType.Error };
                lbusEmbassyContacts.errorMsgList.Add(msg);
            }
            catch(Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lbusEmbassyContacts;
        }

        public void AfterLogin2FAOTP(string Mailid)
        {
            busEmbassyContacts lbusEmbassyContacts = new busEmbassyContacts();
            try
            {
                if (!string.IsNullOrWhiteSpace(Mailid))
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    lbusEmbassyContacts.idoBase.verified_email_id = Mailid;
                    blEmbassyContacts lblEmbassyContacts = new blEmbassyContacts(lbusEmbassyContacts);
                    lblEmbassyContacts.AuthenticateEmbassy2FAOTP();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
      

        public busEmbassyContacts Validate2FAOTP(string OTP,long ConatctId)
        {
            busEmbassyContacts lbusEmbassyContacts = new busEmbassyContacts();
            try
            {
                if(!string.IsNullOrWhiteSpace(OTP) && ConatctId>0)
                {
                    lbusEmbassyContacts.idoBase.embassy_contact_id = ConatctId;
                    blEmbassyContacts lblEmbassyContacts = new blEmbassyContacts(lbusEmbassyContacts);
                    lblEmbassyContacts.Validate2FAContactOTP(OTP);
                    if(lbusEmbassyContacts.errorMsgList!=null && lbusEmbassyContacts.errorMsgList.Count>0)
                    {

                        ibusEmbassy.errorMsgList = new List<uMessage>();
                        ibusEmbassy.errorMsgList.AddRange(lbusEmbassyContacts.errorMsgList);
                    }
                    else
                    {
                        ibusEmbassy.idoBase.embassy_id = lbusEmbassyContacts.idoBase.embassy_id;
                        Open();
                        LoadAllEmbassyChilds();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lbusEmbassyContacts;
        }



        #region Embassy Company Profile

        public void OpenEmbassyWithChilds()
        {
            try
            {
                if (ibusEmbassy?.idoBase?.embassy_id > 0)
                {
                    Open();

                    if (ibusEmbassy.idoBase.status_value == EmbassyConstants.EmbassyStatus.inactive_status_value)
                    {
                        ibusEmbassy.errorMsgList = new List<uMessage>();
                        ibusEmbassy.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(4026) });
                    }
                    if(ibusEmbassy.errorMsgList==null || ibusEmbassy.errorMsgList.Count == 0)
                    {
                        LoadAllEmbassyChilds();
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

        public void LoadEmbassyWithChildsByRefNo()
        {
            try
            {
                if (ibusEmbassy?.idoBase?.embassy_no != null)
                {

                    cdoEmbassy lcdoEmbassy = dlBase.Select<cdoEmbassy>(
                               new string[] { "EMBASSY_NO" }, new string[] { "=" },
                               new object[] { ibusEmbassy.idoBase.embassy_no }).FirstOrDefault();

                    if (lcdoEmbassy != null)
                    {
                        ibusEmbassy.idoBase = lcdoEmbassy;
                        LoadAllEmbassyChilds();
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
                if (ibusEmbassy.ilstbusEmbassyDocuments != null && ibusEmbassy.ilstbusEmbassyDocuments.Count > 0)
                {
                    foreach (var obj in ibusEmbassy.ilstbusEmbassyDocuments)
                    {
                        if (obj?.idoBase?.expiry_date != null)
                        {
                            long expiryday = ((long)(obj.idoBase.expiry_date.Value.Date - ibusEmbassy.idoBase.registration_date.Date).TotalDays);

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

        public void LoadAllEmbassyChilds()
        {
            try
            {
                if (ibusEmbassy?.idoBase?.embassy_id > 0)
                {
                    DataSet ds = dlBase.SelectSP(EmbassyConstants.EmbassySP.APP_INT_SP_GetAllChildsOfEmbassy, new string[] { "@EMBASSY_ID" }, new object[] { ibusEmbassy.idoBase.embassy_id });
                    if (ds?.Tables?.Count > 0)
                    {
                        if (ds.Tables[0]?.Rows?.Count > 0)
                        {
                            
                            ibusEmbassy.ilstbusEmbassyContacts = blBase.GetList<busEmbassyContacts>(ds.Tables[0]);
                            foreach (busEmbassyContacts lbusEmbassyContacts in ibusEmbassy.ilstbusEmbassyContacts)
                            {
                                blEmbassyContacts lblEmbassyContacts = new blEmbassyContacts(lbusEmbassyContacts);
                                lbusEmbassyContacts.ientAddress = LoadAddress(lbusEmbassyContacts.idoBase.address_id);
                                lblEmbassyContacts.LoadEmbassyContactPermitType();
                            }
                        }
                        if (ds.Tables[1]?.Rows?.Count > 0)
                        {
                            ibusEmbassy.ilstbusEmbassyDocuments = blBase.GetList<busEmbassyDocuments>(ds.Tables[1]);
                            if (ds.Tables[2]?.Rows?.Count > 0)
                            {
                               // ibusEmbassy.ilstbusEmbassyDocuments = blBase.GetList<busEmbassyDocuments>(ds.Tables[1]);
                                foreach (busEmbassyDocuments doc in ibusEmbassy.ilstbusEmbassyDocuments)
                                {
                                    foreach (DataRow rw in ds.Tables[2].Rows)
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
                                    blEmbassyDocuments lblEmbassyDocuments = new blEmbassyDocuments(doc);
                                    lblEmbassyDocuments.LoadEmbassyDocumentFile();
                                }
                            }

                        }
                        //if (ds.Tables[2]?.Rows?.Count > 0)
                        //{
                        //    ibusEmbassy.ilstbusEmbassyAgentLink = blBase.GetList<busEmbassyAgentLink>(ds.Tables[2]);
                        //    if (ds.Tables[3]?.Rows?.Count > 0)
                        //    {
                        //        List<busAgent> lstbusAgent = blBase.GetList<busAgent>(ds.Tables[3]);
                        //        foreach (busEmbassyAgentLink lbusEmbassyAgentLink in ibusEmbassy.ilstbusEmbassyAgentLink)
                        //        {
                        //            lbusEmbassyAgentLink.ibusAgent = lstbusAgent.Where(x => x.idoBase.agent_id == lbusEmbassyAgentLink.idoBase.agent_id).ToList().FirstOrDefault();
                        //        }
                        //    }
                        //}
                        //if (ds.Tables[3]?.Rows?.Count > 0)
                        //{
                        //    ibusEmbassy.ilstbusAgent = blBase.GetList<busAgent>(ds.Tables[3]);
                        //}
                    }
                    if (ibusEmbassy.idoBase.address_id > 0)
                    {
                        ibusEmbassy.ientAddress = LoadAddress(ibusEmbassy.idoBase.address_id);
                    }
                    if (ibusEmbassy.idoBase.photo_file_id > 0)
                    {
                        ibusEmbassy.ientPhotoFile = LoadPhotoFile(ibusEmbassy.idoBase.photo_file_id);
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

        public void SaveEmbassy()
        {
            try
            {
                ValidateMandatoryFeildForEmbassy();
                CheckIfEmbassyOrganizationNameAlreadyExist();
                //CheckIfEmbassyEmailIDAlreadyExist();
                //CheckIfEmbassyContactNumberAlreadyExist();

                if (ibusEmbassy.errorMsgList.Count == 0)
                {
                    //Save PhotoFile
                    SavePhotoFileForEmbassy();

                    //Save Address
                    SaveAddressForEmbassy();
                    if (ibusEmbassy.ientAddress != null && ibusEmbassy.ientAddress.AddressId > 0)
                    {
                        ibusEmbassy.idoBase.address_id = ibusEmbassy.ientAddress.AddressId;
                    }
                    if (ibusEmbassy.ientPhotoFile != null &&
                            ibusEmbassy.ientPhotoFile.PhotoFileId > 0)
                    {
                        ibusEmbassy.idoBase.photo_file_id = ibusEmbassy.ientPhotoFile.PhotoFileId;
                    }
                    Save();

                    //if (ibusEmbassy != null && ibusEmbassy.infoMessge != null)
                    //{
                    //    if (ibusEmbassy.infoMessge.errorMsg.Contains("No"))
                    //    {
                    //        if (ibusEmbassy.ientPhotoFile.Msg!=null&& (ibusEmbassy.ientPhotoFile.Msg.InfoMessage.MsgDescription.Contains("opened") || ibusEmbassy.ientPhotoFile.Msg.InfoMessage.MsgDescription.Contains("No")))
                    //        {
                    //            //if (!ibusEmbassy.ientAddress.Msg.InfoMessage.MsgDescription.Contains("No"))
                    //            //{
                    //            //    ibusEmbassy.infoMessge.errorMsg = ibusEmbassy.ientAddress.Msg.InfoMessage.MsgDescription;
                    //            //}
                    //        }
                    //        else
                    //        {
                    //            if (ibusEmbassy.ientPhotoFile.Msg != null)
                    //            {
                    //                ibusEmbassy.infoMessge.errorMsg = ibusEmbassy.ientPhotoFile.Msg.InfoMessage.MsgDescription;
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

        public void SaveAddressForEmbassy()
        {
            try
            {

                ibusEmbassy.errorMsgList = new List<uMessage>();
                if (ibusEmbassy != null && ibusEmbassy.idoBase != null &&
                    ibusEmbassy.idoBase.embassy_id > 0 &&
                    ibusEmbassy.ientAddress != null)
                {
                    ibusEmbassy.ientAddress = new srvMasterServiceUtility().SavePortalAddress(ibusEmbassy.ientAddress);

                    

                   
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }


        public void SavePhotoFileForEmbassy()
        {
            try
            {

                ibusEmbassy.errorMsgList = new List<uMessage>();
                if (ibusEmbassy != null && ibusEmbassy.idoBase != null &&
                    ibusEmbassy.idoBase.embassy_id > 0 &&
                    ibusEmbassy.ientPhotoFile != null)
                {
                    blEmbassyPhotoFile lblEmbassyPhotoFile = new blEmbassyPhotoFile(ibusEmbassy.ientPhotoFile);
                    ibusEmbassy.ientPhotoFile = lblEmbassyPhotoFile.SaveAndWritePhotoFile(ibusEmbassy.idoBase.embassy_id, ibusEmbassy.ientPhotoFile.PhotoFileId);

                    
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }



        #endregion

        public string ValidateEmbassyNoandMailAfterChangedMailForLogin(busEmbassyContacts abusEmbassyContacts)
        {
            string errmsg = string.Empty;
            try
            {
                if (ibusEmbassy.idoBase.embassy_no != null && abusEmbassyContacts.idoBase.verified_email_id != null)
                {
                    string Qruery = @"select ca.*from APP_EMBASSY_CONTACTS CA with(nolock)  join APP_EMBASSY em with(nolock) on em.EMBASSY_ID = ca.EMBASSY_ID
                        where em.EMBASSY_NO = @EMBASSY_NO and ca.CONTACT_MAIL_ID = @CONTACT_MAIL_ID";

                    busEmbassyContacts lbusEmbassyContacts = dlBase.Select<busEmbassyContacts>(Qruery,
                        new string[] { "@EMBASSY_NO", "@CONTACT_MAIL_ID" },
                        new object[] { ibusEmbassy.idoBase.embassy_no, abusEmbassyContacts.idoBase.verified_email_id }
                        ).FirstOrDefault();

                    if (lbusEmbassyContacts != null)
                    {
                        //ibusEmbassy.infoMessge = new uMessage();
                        //ibusEmbassy.infoMessge.errorMsg = "MALCH";  
                        if (lbusEmbassyContacts.idoBase.contact_mail_id == abusEmbassyContacts.idoBase.verified_email_id)
                        {
                            errmsg = "OTPSend";
                            SendEmailToEmbassyContactForEmailVerification(ibusEmbassy.userInfo, lbusEmbassyContacts);
                        }
                        else
                        {
                            errmsg = AdminWrapper.GetMessageBasedOnMessageNo(4524);
                        }
                    }
                    else
                    {
                        errmsg = AdminWrapper.GetMessageBasedOnMessageNo(4524);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return errmsg;
        }
        private void SendEmailToEmbassyContactForEmailVerification(Galaxy.Common.UserInfo aUserInfo, busEmbassyContacts abusEmbassyContacts)
        {
            try
            {
                busEmbassyContacts lbusEmbassyContacts = GenerateOTPAndSaveinEmbassyContact(aUserInfo, abusEmbassyContacts);
                string email_id = string.Empty;
                if (lbusEmbassyContacts != null && lbusEmbassyContacts.idoBase != null)
                {
                    email_id = lbusEmbassyContacts.idoBase.contact_mail_id;
                    //aUserInfo = ApplicationWrapper.SetStaticUserInfo();
                    blEmbassyRegistrationEmail.VerifyEmbassyContactEmail(aUserInfo, lbusEmbassyContacts, email_id);
                    //InsertAgentEmailHistoryByCommunicationTracking(lcdoCommunicationTracking, aUserInfo, abusagent);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

       

        private busEmbassyContacts GenerateOTPAndSaveinEmbassyContact(Galaxy.Common.UserInfo aUserInfo, busEmbassyContacts abusEmbassyContacts)
        {
            busEmbassyContacts lbusEmbassyContacts = new busEmbassyContacts();
            try
            {

               // cdoEmbassy lcdoEmbassy = dlBase.Select<cdoEmbassy>(new string[] { "EMBASSY_CONTACT_ID","EMBASSY_ID" }, new string[] { "=","=" }, new object[] { abusEmbassyContacts.idoBase.embassy_contact_id,abusEmbassyContacts.idoBase.embassy_id }).FirstOrDefault();

                lbusEmbassyContacts = dlBase.Select<busEmbassyContacts>(@"select AGC.* from APP_Embassy_CONTACTS AGC with(nolock) left join APP_Embassy 
                                                                                AGT with(nolock) on AGT.EMBASSY_ID = AGC.EMBASSY_ID where AGT.EMBASSY_ID = @EMBASSY_ID and AGC.EMBASSY_CONTACT_ID = @EMBASSY_CONTACT_ID", new string[] { "@EMBASSY_CONTACT_ID","@EMBASSY_ID" }, new object[] { abusEmbassyContacts.idoBase.embassy_contact_id,abusEmbassyContacts.idoBase.embassy_id }).FirstOrDefault();
                if (lbusEmbassyContacts != null && lbusEmbassyContacts.idoBase != null)
                {
                    string otp = ApplicationWrapper.GetOneTimeOTPNumber();
                    lbusEmbassyContacts.idoBase.otp = Convert.ToInt64(otp);
                    lbusEmbassyContacts.idoBase.url_sent_datetime = DateTime.Now;
                    lbusEmbassyContacts.idoBase.otp_verified = MasterConstants.NoConst;
                    lbusEmbassyContacts.idoBase.otp_sent_datetime= DateTime.Now;

                    blEmbassyContacts lblEmbassyContacts = new blEmbassyContacts(lbusEmbassyContacts);
                    lblEmbassyContacts.Save();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lbusEmbassyContacts;
        }
        private List<string> GetParametersForEmailToEmbassyContactForApproved(busEmbassyContacts abusEmbassyContacts)
        {
            List<string> lstparamerters = new List<string>();
            try
            {
                cdoEmbassy lcdoEmbassy = dlBase.Select<cdoEmbassy>(new string[] { "Embassy_ID" }, new string[] { "=" }, new object[] { abusEmbassyContacts.idoBase.embassy_id }).FirstOrDefault();
                if (abusEmbassyContacts != null && abusEmbassyContacts.idoBase != null)
                {
                    lstparamerters.Add(abusEmbassyContacts.idoBase.contact_first_name + " " + abusEmbassyContacts.idoBase.contact_sur_name);                   
                    lstparamerters.Add(abusEmbassyContacts.idoBase.otp.ToString());
                   // lstparamerters.Add(GeneratePasswordCreationLinkForEmbassyContact(lcdoEmbassy, abusEmbassyContacts));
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
        public void ValidateMandatoryFeildForEmbassy()
        {
            try
            {

                ibusEmbassy.errorMsgList = new List<uMessage>();
                if (string.IsNullOrWhiteSpace(ibusEmbassy.idoBase.organization_name))
                {

                    ibusEmbassy.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(Convert.ToInt32(MessageConstant.OrganizationName)) });
                }

                else if (string.IsNullOrWhiteSpace(ibusEmbassy.idoBase.email_id))
                {
                    ibusEmbassy.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(Convert.ToInt32(MessageConstant.EmailID)) });

                }
                else if (string.IsNullOrWhiteSpace(ibusEmbassy.idoBase.contact_number))
                {
                    ibusEmbassy.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(Convert.ToInt32(MessageConstant.ContactNumber)) });
                }


            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }
        public void CheckIfEmbassyOrganizationNameAlreadyExist()
        {
            try
            {
                cdoEmbassy lcdoEmbassy = dlBase.Select<cdoEmbassy>(new string[] { "EMBASSY_ID", "ORGANIZATION_NAME" }, new string[] { "!=", "=" }, new object[] { ibusEmbassy.idoBase.embassy_id, ibusEmbassy.idoBase.organization_name }).FirstOrDefault();

                if (lcdoEmbassy != null && lcdoEmbassy.embassy_id > 0)
                {
                    if (ibusEmbassy.errorMsgList == null || ibusEmbassy.errorMsgList.Count == 0)
                    {
                        ibusEmbassy.errorMsgList = new List<uMessage>();
                        if (lcdoEmbassy.organization_name == ibusEmbassy.idoBase.organization_name)
                        {
                            ibusEmbassy.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(4503) });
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
        public void CheckIfEmbassyEmailIDAlreadyExist()
        {
            try
            {
                cdoEmbassy lcdoEmbassy = dlBase.Select<cdoEmbassy>(new string[] { "EMBASSY_ID", "EMAIL_ID" }, new string[] { "!=", "=" }, new object[] { ibusEmbassy.idoBase.embassy_id, ibusEmbassy.idoBase.email_id }).FirstOrDefault();

                if (lcdoEmbassy != null && lcdoEmbassy.embassy_id > 0)
                {
                    if (ibusEmbassy.errorMsgList == null || ibusEmbassy.errorMsgList.Count == 0)
                    {
                        ibusEmbassy.errorMsgList = new List<uMessage>();

                        if (lcdoEmbassy.email_id == ibusEmbassy.idoBase.email_id)
                        {

                            ibusEmbassy.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(4511) });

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
        public void CheckIfEmbassyContactNumberAlreadyExist()
        {
            try
            {
                cdoEmbassy lcdoEmbassy = dlBase.Select<cdoEmbassy>(new string[] { "EMBASSY_ID", "CONTACT_NUMBER" }, new string[] { "!=", "=" }, new object[] { ibusEmbassy.idoBase.embassy_id, ibusEmbassy.idoBase.contact_number }).FirstOrDefault();
                if (lcdoEmbassy != null && lcdoEmbassy.embassy_id > 0)
                {
                    if (ibusEmbassy.errorMsgList == null || ibusEmbassy.errorMsgList.Count == 0)
                    {
                        ibusEmbassy.errorMsgList = new List<uMessage>();
                        if (lcdoEmbassy.contact_number == ibusEmbassy.idoBase.contact_number)
                        {

                            ibusEmbassy.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(4510) });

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

        private void CheckEmbassyIsqualifiedOrNot(long applied_for_embassy_id, ref string is_qualified)
        {
            try
            {
                if (applied_for_embassy_id > 0)
                {

                    DataSet lldtset = dlBase.SelectSP("APP_SP_CHECK_IF_QUALIFIED_EMBASSY_OR_NOT", new string[] { "@embassy_id" },
                    new object[] { applied_for_embassy_id });

                    if (lldtset != null && lldtset.Tables.Count > 0 && lldtset.Tables[0].Rows.Count > 0 && lldtset.Tables[0].Rows[0][0] != DBNull.Value &&
                        !string.IsNullOrWhiteSpace(lldtset.Tables[0].Rows[0][0].ToString()))
                    {
                        is_qualified = lldtset.Tables[0].Rows[0][0].ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
       
    }

}
