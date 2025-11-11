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
    public class blInstitution : blBase
    {
        public blInstitution(busInstitution abusInstitution) : base(abusInstitution)
        {
            ibusInstitution = abusInstitution;
            iDLBase = new dlBase(abusInstitution.idoBase);
        }

        [DataMember]
        public busInstitution ibusInstitution { get; private set; }

        static object _RefNoNoLock = new object();


        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }
        public string GenerateInstitutionNo()
        {
            lock (_RefNoNoLock)
            {
                if (string.IsNullOrEmpty(ibusInstitution.idoBase.institution_no))
                {
                    DataSet dt = dlBase.SelectSP(InstitutionRegistrationConstants.SP.RefNo_SP, new string[] { "@CONFIG_ID", "@CONFIG_CONSTANT", "@METADATANAME" },
                                new object[] { InstitutionRegistrationConstants.ReferenceNoConst.RefNo_Config_ID, InstitutionRegistrationConstants.ReferenceNoConst.RefNo_Config_Constatnt, InstitutionRegistrationConstants.ReferenceNoConst.RefNo_Config_MetaData });
                    if (dt != null && dt.Tables[0].Rows.Count > 0)
                    {
                        ibusInstitution.idoBase.institution_no = dt.Tables[0].Rows[0][0].ToString();
                    }
                }
                return ibusInstitution.idoBase.institution_no;
            }
        }

        public string ValidateInstitutionNoforLogin()
        {
            string errmsg = string.Empty;
            try
            {
                cdoInstitution lcdoInstitution = dlBase.Select<cdoInstitution>(new string[] { "INSTITUTION_NO" }, new string[] { "="}, new object[]
                    { ibusInstitution.idoBase.institution_no.Trim()}).FirstOrDefault();

                if (lcdoInstitution == null)
                {
                    errmsg = AdminWrapper.GetMessageBasedOnMessageNo(5024);
                }
                else
                {
                    if (lcdoInstitution.status_value == InstitutionConstants.InstitutionStatus.inactive_status_value)
                    {
                        errmsg = AdminWrapper.GetMessageBasedOnMessageNo(5025);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return errmsg;
        }

        public string ValidateInstitutionNoandMailforLogin(busInstitutionContacts abusInstitutionContacts)
        {
            string errmsg = string.Empty;
            try
            {
                if (!string.IsNullOrWhiteSpace(ibusInstitution.idoBase.institution_no) && !string.IsNullOrWhiteSpace(abusInstitutionContacts.idoBase.verified_email_id))
                {
                    string Qruery = "select ca.*from APP_INSTITUTION_CONTACTS CA with(nolock)  join APP_INSTITUTION em with(nolock) on em.INSTITUTION_ID = ca.INSTITUTION_ID " +
                        "where em.INSTITUTION_NO = @INSTITUTION_NO and ca.VERIFIED_EMAIL_ID = @VERIFIED_EMAIL_ID";

                    busInstitutionContacts lbusInstitutionContacts = dlBase.Select<busInstitutionContacts>(Qruery,
                        new string[] { "@INSTITUTION_NO", "@VERIFIED_EMAIL_ID" },
                        new object[] { ibusInstitution.idoBase.institution_no, abusInstitutionContacts.idoBase.verified_email_id }
                        ).FirstOrDefault();

                    if (lbusInstitutionContacts != null)
                    {
                        if (lbusInstitutionContacts.idoBase.verified_email_id == abusInstitutionContacts.idoBase.verified_email_id)
                        {
                            if (lbusInstitutionContacts.idoBase.contact_mail_id != abusInstitutionContacts.idoBase.verified_email_id)
                            {
                                errmsg = AdminWrapper.GetMessageBasedOnMessageNo(2520);
                            }
                            else
                            {
                                if (lbusInstitutionContacts.idoBase.institution_contact_id > 0 && !string.IsNullOrWhiteSpace(lbusInstitutionContacts.idoBase.status_value) &&
                                    string.Equals(lbusInstitutionContacts.idoBase.status_value, MasterConstants.common.InActiveStatus))
                                {
                                    errmsg = AdminWrapper.GetMessageBasedOnMessageNo(1508);
                                }
                                //else if (lbusInstitutionContacts.idoBase.institution_contact_id > 0 && !string.IsNullOrWhiteSpace(lbusInstitutionContacts.idoBase.is_locked) &&
                                //    string.Equals(lbusInstitutionContacts.idoBase.is_locked, MasterConstants.YesConst))
                                //{
                                //    errmsg = AdminWrapper.GetMessageBasedOnMessageNo(1509);
                                //}
                            }
                        }
                    
                    }
                    else
                    {
                        if (lbusInstitutionContacts == null)
                        {
                            errmsg = ValidateInstitutionNoandMailAfterChangedMailForLogin(abusInstitutionContacts);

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

        public busInstitutionContacts ValidateInstitutionNoandMailPasswordforLogin(entPortalLogin request)
        {
            string errmsg = string.Empty;
            busInstitutionContacts lbusInstitutionContacts = new busInstitutionContacts();
            try
            {
                if (request != null)
                {
                    if (ApplicationWrapper.IsEmail(request.Emailid))
                    {
                        lbusInstitutionContacts.idoBase.verified_email_id = request.Emailid;

                        string Qruery = @"select ca.*from APP_INSTITUTION_CONTACTS CA with(nolock) join APP_INSTITUTION em with(nolock) on em.INSTITUTION_ID = ca.INSTITUTION_ID 
                        where em.INSTITUTION_NO = @INSTITUTION_NO and ca.VERIFIED_EMAIL_ID = @VERIFIED_EMAIL_ID";

                        lbusInstitutionContacts = dlBase.Select<busInstitutionContacts>(Qruery,
                            new string[] { "@INSTITUTION_NO", "@VERIFIED_EMAIL_ID" },
                            new object[] { request.Refno, lbusInstitutionContacts.idoBase.verified_email_id }
                            ).FirstOrDefault();

                        if (lbusInstitutionContacts != null)
                        {
                            if (lbusInstitutionContacts.idoBase.institution_contact_id > 0 && !string.IsNullOrWhiteSpace(lbusInstitutionContacts.idoBase.is_locked) &&
                            string.Equals(lbusInstitutionContacts.idoBase.is_locked, MasterConstants.YesConst))
                            {
                                errmsg = AdminWrapper.GetMessageBasedOnMessageNo(1509);
                                lbusInstitutionContacts.errorMsgList = new List<uMessage>();
                                lbusInstitutionContacts.errorMsgList.Add(new uMessage() { errorMsg = errmsg ,errorMsgType = messageType.Error});
                                return lbusInstitutionContacts;
                            }
                           
                            if (lbusInstitutionContacts.idoBase.password != null)
                            {
                                string contactpasswordindb = AESEncryption.AESDecrypt22(lbusInstitutionContacts.idoBase.password);

                                string decryptpassword = request.Password;
                                if (request.Token.Count > 0)
                                {
                                    decryptpassword = AESEncryption.AESDecrypt(request.Password, request.Token.ToList());
                                }

                                if (!string.Equals(contactpasswordindb, decryptpassword))
                                {
                                    return ValidateIncorrectPassword(lbusInstitutionContacts);
                                }
                                else
                                {
                                    //if (!string.IsNullOrWhiteSpace(request.CaptchaResponse))
                                    //{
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
                                            if (lbusInstitutionContacts.errorMsgList == null)
                                                lbusInstitutionContacts.errorMsgList = new List<uMessage>();
                                            uMessage msg = new uMessage() { errorMsg = ldata.Data, errorMsgType = messageType.Error };
                                            lbusInstitutionContacts.errorMsgList.Add(msg);
                                            return lbusInstitutionContacts;
                                        }
                                    //}
                                    //else
                                    //{
                                    //    errmsg = AdminWrapper.GetMessageBasedOnMessageNo(1507);
                                    //    if (lbusInstitutionContacts.errorMsgList == null)
                                    //        lbusInstitutionContacts.errorMsgList = new List<uMessage>();
                                    //    uMessage msg = new uMessage() { errorMsg = errmsg, errorMsgType = messageType.Error };
                                    //    lbusInstitutionContacts.errorMsgList.Add(msg);
                                    //    return lbusInstitutionContacts;
                                    //}
                                }
                            }
                            else
                            {
                                errmsg = AdminWrapper.GetMessageBasedOnMessageNo(1528); // set message no
                                if (lbusInstitutionContacts.errorMsgList == null)
                                    lbusInstitutionContacts.errorMsgList = new List<uMessage>();
                                uMessage msg = new uMessage() { errorMsg = errmsg, errorMsgType = messageType.Error };
                                lbusInstitutionContacts.errorMsgList.Add(msg);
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
            return lbusInstitutionContacts;
        }

        private static busInstitutionContacts ValidateIncorrectPassword(busInstitutionContacts lbusInstitutionContacts)
        {
            try
            {
                uMessage lumessage = new uMessage();
                if (lbusInstitutionContacts.idoBase.retry_password_count == 6)
                {
                    lbusInstitutionContacts.idoBase.is_locked = MasterConstants.YesConst;

                    // Incorrect password. Your accoount is locked. Please click on Forget Password to unlock and create a new password.
                    lumessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1517);
                    // lumessage.errorMsg = string.Format(lumessage.errorMsg, 6, 6);
                    lumessage.errorMsgType = messageType.Error;
                    blInstitutionContacts lblBases = new blInstitutionContacts(lbusInstitutionContacts);
                    lblBases.Save();
                    lbusInstitutionContacts.errorMsgList = new List<uMessage>();
                    lbusInstitutionContacts.errorMsgList.Add(lumessage);
                    return lbusInstitutionContacts;
                }
                lbusInstitutionContacts.idoBase.retry_password_count += 1;

                if (lbusInstitutionContacts.idoBase.retry_password_count == 6)
                {

                    lbusInstitutionContacts.idoBase.is_locked = MasterConstants.YesConst;
                    //Incorrect password. This is your last attempt. Please try again carefully.
                    lumessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1517);
                    lumessage.errorMsgType = messageType.Error;
                    blInstitutionContacts llblBases = new blInstitutionContacts(lbusInstitutionContacts);
                    llblBases.Save();
                    lbusInstitutionContacts.errorMsgList = new List<uMessage>();
                    lbusInstitutionContacts.errorMsgList.Add(lumessage);
                    return lbusInstitutionContacts;
                }
                else if (lbusInstitutionContacts.idoBase.retry_password_count >= 1 && lbusInstitutionContacts.idoBase.retry_password_count < 3)
                {
                    // lumessage.errorMsg = "Incorrect password. Please try again.";

                    lumessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1514);
                }
                else if (lbusInstitutionContacts.idoBase.retry_password_count >= 3 && lbusInstitutionContacts.idoBase.retry_password_count <= 5)
                {
                    // lumessage.errorMsg = "Incorrect password. {0} more attempts remaining.";

                    lumessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1516);
                    lumessage.errorMsg = string.Format(lumessage.errorMsg, (6 - lbusInstitutionContacts.idoBase.retry_password_count));
                }

                blInstitutionContacts lblInstitutionContacts = new blInstitutionContacts(lbusInstitutionContacts);
                lblInstitutionContacts.Save();

                if (lbusInstitutionContacts.errorMsgList == null)
                    lbusInstitutionContacts.errorMsgList = new List<uMessage>();
                uMessage msg = new uMessage() { errorMsg = lumessage.errorMsg, errorMsgType = messageType.Error };
                lbusInstitutionContacts.errorMsgList.Add(msg);
            }
            catch(Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lbusInstitutionContacts;
        }

        public void AfterLogin2FAOTP(string Mailid)
        {
            busInstitutionContacts lbusInstitutionContacts = new busInstitutionContacts();
            try
            {
                if (!string.IsNullOrWhiteSpace(Mailid))
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    lbusInstitutionContacts.idoBase.verified_email_id = Mailid;
                    blInstitutionContacts lblInstitutionContacts = new blInstitutionContacts(lbusInstitutionContacts);
                    lblInstitutionContacts.AuthenticateInstitution2FAOTP();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
      

        public busInstitutionContacts Validate2FAOTP(string OTP,long ConatctId)
        {
            busInstitutionContacts lbusInstitutionContacts = new busInstitutionContacts();
            try
            {
                if(!string.IsNullOrWhiteSpace(OTP) && ConatctId>0)
                {
                    lbusInstitutionContacts.idoBase.institution_contact_id = ConatctId;
                    blInstitutionContacts lblInstitutionContacts = new blInstitutionContacts(lbusInstitutionContacts);
                    lblInstitutionContacts.Validate2FAContactOTP(OTP);
                    if(lbusInstitutionContacts.errorMsgList!=null && lbusInstitutionContacts.errorMsgList.Count>0)
                    {

                        ibusInstitution.errorMsgList = new List<uMessage>();
                        ibusInstitution.errorMsgList.AddRange(lbusInstitutionContacts.errorMsgList);
                    }
                    else
                    {
                        ibusInstitution.idoBase.institution_id = lbusInstitutionContacts.idoBase.institution_id;
                        Open();
                        LoadAllInstitutionChilds();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lbusInstitutionContacts;
        }



        #region Institution Company Profile

        public void OpenInstitutionWithChilds()
        {
            try
            {
                if (ibusInstitution?.idoBase?.institution_id > 0)
                {
                    Open();

                    if (ibusInstitution.idoBase.status_value == InstitutionConstants.InstitutionStatus.inactive_status_value)
                    {
                        ibusInstitution.errorMsgList = new List<uMessage>();
                        ibusInstitution.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5025) });
                    }
                    if(ibusInstitution.errorMsgList==null || ibusInstitution.errorMsgList.Count == 0)
                    {
                        LoadAllInstitutionChilds();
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

        public void LoadInstitutionWithChildsByRefNo()
        {
            try
            {
                if (ibusInstitution?.idoBase?.institution_no != null)
                {

                    cdoInstitution lcdoInstitution = dlBase.Select<cdoInstitution>(
                               new string[] { "INSTITUTION_NO" }, new string[] { "=" },
                               new object[] { ibusInstitution.idoBase.institution_no }).FirstOrDefault();

                    if (lcdoInstitution != null)
                    {
                        ibusInstitution.idoBase = lcdoInstitution;
                        LoadAllInstitutionChilds();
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
                if (ibusInstitution.ilstbusInstitutionDocuments != null && ibusInstitution.ilstbusInstitutionDocuments.Count > 0)
                {
                    foreach (var obj in ibusInstitution.ilstbusInstitutionDocuments)
                    {
                        if (obj?.idoBase?.expiry_date != null)
                        {
                            long expiryday = ((long)(obj.idoBase.expiry_date.Value.Date - ibusInstitution.idoBase.registration_date.Date).TotalDays);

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

        public void LoadAllInstitutionChilds()
        {
            try
            {
                if (ibusInstitution?.idoBase?.institution_id > 0)
                {
                    DataSet ds = dlBase.SelectSP(InstitutionConstants.InstitutionSP.APP_INT_SP_GetAllChildsOfInstitution, new string[] { "@INSTITUTION_ID" }, new object[] { ibusInstitution.idoBase.institution_id });
                    if (ds?.Tables?.Count > 0)
                    {
                        if (ds.Tables[0]?.Rows?.Count > 0)
                        {
                            ibusInstitution.ilstbusInstitutionContacts = blBase.GetList<busInstitutionContacts>(ds.Tables[0]);

                            foreach (busInstitutionContacts lbusInstitutionContacts in ibusInstitution.ilstbusInstitutionContacts)
                            {
                                blInstitutionContacts lblInstitutionContacts = new blInstitutionContacts(lbusInstitutionContacts);
                                lbusInstitutionContacts.ientAddress = LoadAddress(lbusInstitutionContacts.idoBase.address_id);
                                lblInstitutionContacts.LoadInstitutionContactPermitType();
                            }
                        }
                        if (ds.Tables[1]?.Rows?.Count > 0)
                        {
                            ibusInstitution.ilstbusInstitutionDocuments = blBase.GetList<busInstitutionDocuments>(ds.Tables[1]);
                            if (ds.Tables[2]?.Rows?.Count > 0)
                            {
                               // ibusInstitution.ilstbusInstitutionDocuments = blBase.GetList<busInstitutionDocuments>(ds.Tables[1]);
                                foreach (busInstitutionDocuments doc in ibusInstitution.ilstbusInstitutionDocuments)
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
                                    blInstitutionDocuments lblInstitutionDocuments = new blInstitutionDocuments(doc);
                                    lblInstitutionDocuments.LoadInstitutionDocumentFile();
                                }
                            }

                        }
                    }
                    if (ibusInstitution.idoBase.address_id > 0)
                    {
                        ibusInstitution.ientAddress = LoadAddress(ibusInstitution.idoBase.address_id);
                    }
                    if (ibusInstitution.idoBase.photo_file_id > 0)
                    {
                        ibusInstitution.ientPhotoFile = LoadPhotoFile(ibusInstitution.idoBase.photo_file_id);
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

        public void SaveInstitution()
        {
            try
            {
                ValidateMandatoryFeildForInstitution();
                CheckIfInstitutionOrganizationNameAlreadyExist();
                //CheckIfInstitutionEmailIDAlreadyExist();
                //CheckIfInstitutionContactNumberAlreadyExist();

                if (ibusInstitution.errorMsgList.Count == 0)
                {
                    //Save PhotoFile
                    SavePhotoFileForInstitution();

                    //Save Address
                    SaveAddressForInstitution();
                    if (ibusInstitution.ientAddress != null && ibusInstitution.ientAddress.AddressId > 0)
                    {
                        ibusInstitution.idoBase.address_id = ibusInstitution.ientAddress.AddressId;
                    }
                    if (ibusInstitution.ientPhotoFile != null &&
                            ibusInstitution.ientPhotoFile.PhotoFileId > 0)
                    {
                        ibusInstitution.idoBase.photo_file_id = ibusInstitution.ientPhotoFile.PhotoFileId;
                    }
                    Save();

                    //if (ibusInstitution != null && ibusInstitution.infoMessge != null)
                    //{
                    //    if (ibusInstitution.infoMessge.errorMsg.Contains("No"))
                    //    {
                    //        if (ibusInstitution.ientPhotoFile.Msg!=null&& (ibusInstitution.ientPhotoFile.Msg.InfoMessage.MsgDescription.Contains("opened") || ibusInstitution.ientPhotoFile.Msg.InfoMessage.MsgDescription.Contains("No")))
                    //        {
                    //            //if (!ibusInstitution.ientAddress.Msg.InfoMessage.MsgDescription.Contains("No"))
                    //            //{
                    //            //    ibusInstitution.infoMessge.errorMsg = ibusInstitution.ientAddress.Msg.InfoMessage.MsgDescription;
                    //            //}
                    //        }
                    //        else
                    //        {
                    //            if (ibusInstitution.ientPhotoFile.Msg != null)
                    //            {
                    //                ibusInstitution.infoMessge.errorMsg = ibusInstitution.ientPhotoFile.Msg.InfoMessage.MsgDescription;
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

        public void SaveAddressForInstitution()
        {
            try
            {

                ibusInstitution.errorMsgList = new List<uMessage>();
                if (ibusInstitution != null && ibusInstitution.idoBase != null &&
                    ibusInstitution.idoBase.institution_id > 0 &&
                    ibusInstitution.ientAddress != null)
                {
                    ibusInstitution.ientAddress = new srvMasterServiceUtility().SavePortalAddress(ibusInstitution.ientAddress);

                    

                   
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }


        public void SavePhotoFileForInstitution()
        {
            try
            {

                ibusInstitution.errorMsgList = new List<uMessage>();
                if (ibusInstitution != null && ibusInstitution.idoBase != null &&
                    ibusInstitution.idoBase.institution_id > 0 &&
                    ibusInstitution.ientPhotoFile != null)
                {
                    blInstitutionPhotoFile lblInstitutionPhotoFile = new blInstitutionPhotoFile(ibusInstitution.ientPhotoFile);
                    ibusInstitution.ientPhotoFile = lblInstitutionPhotoFile.SaveAndWritePhotoFile(ibusInstitution.idoBase.institution_id, ibusInstitution.ientPhotoFile.PhotoFileId);

                    
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }



        #endregion

        public string ValidateInstitutionNoandMailAfterChangedMailForLogin(busInstitutionContacts abusInstitutionContacts)
        {
            string errmsg = string.Empty;
            try
            {
                if (ibusInstitution.idoBase.institution_no != null && abusInstitutionContacts.idoBase.verified_email_id != null)
                {
                    string Qruery = @"select ca.*from APP_INSTITUTION_CONTACTS CA with(nolock)  join APP_INSTITUTION em with(nolock) on em.INSTITUTION_ID = ca.INSTITUTION_ID
                        where em.INSTITUTION_NO = @INSTITUTION_NO and ca.CONTACT_MAIL_ID = @CONTACT_MAIL_ID";

                    busInstitutionContacts lbusInstitutionContacts = dlBase.Select<busInstitutionContacts>(Qruery,
                        new string[] { "@INSTITUTION_NO", "@CONTACT_MAIL_ID" },
                        new object[] { ibusInstitution.idoBase.institution_no, abusInstitutionContacts.idoBase.verified_email_id }
                        ).FirstOrDefault();

                    if (lbusInstitutionContacts != null)
                    {
                        //ibusInstitution.infoMessge = new uMessage();
                        //ibusInstitution.infoMessge.errorMsg = "MALCH";  
                        if (lbusInstitutionContacts.idoBase.contact_mail_id == abusInstitutionContacts.idoBase.verified_email_id)
                        {
                            errmsg = "OTPSend";
                            SendEmailToInstitutionContactForEmailVerification(ibusInstitution.userInfo, lbusInstitutionContacts);
                        }
                        else
                        {
                            errmsg = AdminWrapper.GetMessageBasedOnMessageNo(5023);
                        }
                    }
                    else
                    {
                        errmsg = AdminWrapper.GetMessageBasedOnMessageNo(5023);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return errmsg;
        }
        private void SendEmailToInstitutionContactForEmailVerification(Galaxy.Common.UserInfo aUserInfo, busInstitutionContacts abusInstitutionContacts)
        {
            try
            {
                busInstitutionContacts lbusInstitutionContacts = GenerateOTPAndSaveinInstitutionContact(aUserInfo, abusInstitutionContacts);
                string email_id = string.Empty;
                if (lbusInstitutionContacts != null && lbusInstitutionContacts.idoBase != null)
                {
                    email_id = lbusInstitutionContacts.idoBase.contact_mail_id;
                    //aUserInfo = ApplicationWrapper.SetStaticUserInfo();
                    blInstitutionRegistrationEmail.VerifyInstitutionContactEmail(aUserInfo, lbusInstitutionContacts, email_id);
                    //InsertAgentEmailHistoryByCommunicationTracking(lcdoCommunicationTracking, aUserInfo, abusagent);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }

       

        private busInstitutionContacts GenerateOTPAndSaveinInstitutionContact(Galaxy.Common.UserInfo aUserInfo, busInstitutionContacts abusInstitutionContacts)
        {
            busInstitutionContacts lbusInstitutionContacts = new busInstitutionContacts();
            try
            {

               // cdoInstitution lcdoInstitution = dlBase.Select<cdoInstitution>(new string[] { "INSTITUTION_CONTACT_ID","INSTITUTION_ID" }, new string[] { "=","=" }, new object[] { abusInstitutionContacts.idoBase.institution_contact_id,abusInstitutionContacts.idoBase.institution_id }).FirstOrDefault();

                lbusInstitutionContacts = dlBase.Select<busInstitutionContacts>(@"select AGC.* from APP_Institution_CONTACTS AGC with(nolock) left join APP_Institution 
                                                                                AGT with(nolock) on AGT.INSTITUTION_ID = AGC.INSTITUTION_ID where AGT.INSTITUTION_ID = @INSTITUTION_ID and AGC.INSTITUTION_CONTACT_ID = @INSTITUTION_CONTACT_ID", new string[] { "@INSTITUTION_CONTACT_ID","@INSTITUTION_ID" }, new object[] { abusInstitutionContacts.idoBase.institution_contact_id,abusInstitutionContacts.idoBase.institution_id }).FirstOrDefault();
                if (lbusInstitutionContacts != null && lbusInstitutionContacts.idoBase != null)
                {
                    string otp = ApplicationWrapper.GetOneTimeOTPNumber();
                    lbusInstitutionContacts.idoBase.otp = Convert.ToInt64(otp);
                    lbusInstitutionContacts.idoBase.url_sent_datetime = DateTime.Now;
                    lbusInstitutionContacts.idoBase.otp_verified = MasterConstants.NoConst;
                    lbusInstitutionContacts.idoBase.otp_sent_datetime= DateTime.Now;

                    blInstitutionContacts lblInstitutionContacts = new blInstitutionContacts(lbusInstitutionContacts);
                    lblInstitutionContacts.Save();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lbusInstitutionContacts;
        }
        private List<string> GetParametersForEmailToInstitutionContactForApproved(busInstitutionContacts abusInstitutionContacts)
        {
            List<string> lstparamerters = new List<string>();
            try
            {
                cdoInstitution lcdoInstitution = dlBase.Select<cdoInstitution>(new string[] { "Institution_ID" }, new string[] { "=" }, new object[] { abusInstitutionContacts.idoBase.institution_id }).FirstOrDefault();
                if (abusInstitutionContacts != null && abusInstitutionContacts.idoBase != null)
                {
                    lstparamerters.Add(abusInstitutionContacts.idoBase.contact_first_name + " " + abusInstitutionContacts.idoBase.contact_sur_name);                   
                    lstparamerters.Add(abusInstitutionContacts.idoBase.otp.ToString());
                   // lstparamerters.Add(GeneratePasswordCreationLinkForInstitutionContact(lcdoInstitution, abusInstitutionContacts));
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
        public void ValidateMandatoryFeildForInstitution()
        {
            try
            {

                ibusInstitution.errorMsgList = new List<uMessage>();
                if (string.IsNullOrWhiteSpace(ibusInstitution.idoBase.organization_name))
                {

                    ibusInstitution.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(Convert.ToInt32(MessageConstant.OrganizationName)) });
                }

                else if (string.IsNullOrWhiteSpace(ibusInstitution.idoBase.email_id))
                {
                    ibusInstitution.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(Convert.ToInt32(MessageConstant.EmailID)) });

                }
                else if (string.IsNullOrWhiteSpace(ibusInstitution.idoBase.contact_number))
                {
                    ibusInstitution.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(Convert.ToInt32(MessageConstant.ContactNumber)) });
                }


            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }
        public void CheckIfInstitutionOrganizationNameAlreadyExist()
        {
            try
            {
                cdoInstitution lcdoInstitution = dlBase.Select<cdoInstitution>(new string[] { "INSTITUTION_ID", "ORGANIZATION_NAME" }, new string[] { "!=", "=" }, new object[] { ibusInstitution.idoBase.institution_id, ibusInstitution.idoBase.organization_name }).FirstOrDefault();

                if (lcdoInstitution != null && lcdoInstitution.institution_id > 0)
                {
                    if (ibusInstitution.errorMsgList == null || ibusInstitution.errorMsgList.Count == 0)
                    {
                        ibusInstitution.errorMsgList = new List<uMessage>();
                        if (lcdoInstitution.organization_name == ibusInstitution.idoBase.organization_name)
                        {
                            ibusInstitution.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5003) });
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
        public void CheckIfInstitutionEmailIDAlreadyExist()
        {
            try
            {
                cdoInstitution lcdoInstitution = dlBase.Select<cdoInstitution>(new string[] { "INSTITUTION_ID", "EMAIL_ID" }, new string[] { "!=", "=" }, new object[] { ibusInstitution.idoBase.institution_id, ibusInstitution.idoBase.email_id }).FirstOrDefault();

                if (lcdoInstitution != null && lcdoInstitution.institution_id > 0)
                {
                    if (ibusInstitution.errorMsgList == null || ibusInstitution.errorMsgList.Count == 0)
                    {
                        ibusInstitution.errorMsgList = new List<uMessage>();

                        if (lcdoInstitution.email_id == ibusInstitution.idoBase.email_id)
                        {

                            ibusInstitution.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5011) });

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
        public void CheckIfInstitutionContactNumberAlreadyExist()
        {
            try
            {
                cdoInstitution lcdoInstitution = dlBase.Select<cdoInstitution>(new string[] { "INSTITUTION_ID", "CONTACT_NUMBER" }, new string[] { "!=", "=" }, new object[] { ibusInstitution.idoBase.institution_id, ibusInstitution.idoBase.contact_number }).FirstOrDefault();
                if (lcdoInstitution != null && lcdoInstitution.institution_id > 0)
                {
                    if (ibusInstitution.errorMsgList == null || ibusInstitution.errorMsgList.Count == 0)
                    {
                        ibusInstitution.errorMsgList = new List<uMessage>();
                        if (lcdoInstitution.contact_number == ibusInstitution.idoBase.contact_number)
                        {

                            ibusInstitution.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(5010) });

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

        private void CheckInstitutionIsqualifiedOrNot(long applied_for_institution_id, ref string is_qualified)
        {
            try
            {
                if (applied_for_institution_id > 0)
                {

                    DataSet lldtset = dlBase.SelectSP("APP_SP_CHECK_IF_QUALIFIED_INSTITUTION_OR_NOT", new string[] { "@institution_id" },
                    new object[] { applied_for_institution_id });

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
