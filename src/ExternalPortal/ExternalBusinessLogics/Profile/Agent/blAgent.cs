using AdminUtility;
using ApplicationConstants;
using ApplicationEntity;
using ApplicationObjects;
using ApplicationServiceUtility;
using ApplicationUtility;
using CommonEntity;
using ExternalServiceLogics;
using Galaxy.BaseModules;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using Galaxy.SecurityServices;
using Google.Protobuf.WellKnownTypes;
using ITGCommonServiceContract;
using Master.Entity;
using Microsoft.AspNetCore.Authorization;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;
using System.Web;
using static ApplicationConstants.AgentConstants;
using static ApplicationConstants.MasterConstants;

namespace ExternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blAgent : blBase
    {
        public blAgent(busAgent abusAgent) : base(abusAgent)
        {
            ibusAgent = abusAgent;
            iDLBase = new dlBase(abusAgent.idoBase);
        }

        [DataMember]
        public busAgent ibusAgent { get; private set; }

        static object _RefNoNoLock = new object();


        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }
        public string GenerateAgentNo()
        {
            lock (_RefNoNoLock)
            {
                if (string.IsNullOrEmpty(ibusAgent.idoBase.agent_no))
                {
                    DataSet dt = dlBase.SelectSP(AgentRegistrationConstants.SP.RefNo_SP, new string[] { "@CONFIG_ID", "@CONFIG_CONSTANT", "@METADATANAME" },
                                new object[] { AgentRegistrationConstants.ReferenceNoConst.RefNo_Config_ID, AgentRegistrationConstants.ReferenceNoConst.RefNo_Config_Constatnt, AgentRegistrationConstants.ReferenceNoConst.RefNo_Config_MetaData });
                    if (dt != null && dt.Tables[0].Rows.Count > 0)
                    {
                        ibusAgent.idoBase.agent_no = dt.Tables[0].Rows[0][0].ToString();
                    }
                }
                return ibusAgent.idoBase.agent_no;
            }
        }


        public string ValidateAgentNoforLogin()
        {
            string errmsg = string.Empty;
            try
            {
                cdoAgent lcdoAgent = dlBase.Select<cdoAgent>(new string[] { "AGENT_NO" }, new string[] { "=" }, new object[]
                    { ibusAgent.idoBase.agent_no }).FirstOrDefault();

                if (lcdoAgent == null)
                {
                    errmsg = AdminWrapper.GetMessageBasedOnMessageNo(1511);
                }
                else
                {
                    if (lcdoAgent.status_value == EmployerConstants.EmployerStatus.inactive_status_value)
                    {
                        errmsg = AdminWrapper.GetMessageBasedOnMessageNo(1533);
                    }
                }                    
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return errmsg;
        }

        public string ValidateAgentNoandMailforLogin(busAgentContact abusAgentContacts)
        {
            string errmsg = string.Empty;
            try
            {
                if (ibusAgent.idoBase.agent_no != null && abusAgentContacts.idoBase.verified_email_id != null)
                {
                    string Qruery = @"select ca.*from APP_Agent_CONTACT CA with(nolock)  join APP_Agent em with(nolock) on em.Agent_ID = ca.Agent_ID
                        where em.AGENT_NO = @AGENT_NO and ca.VERIFIED_EMAIL_ID = @VERIFIED_EMAIL_ID";

                    busAgentContact lbusAgentContacts = dlBase.Select<busAgentContact>(Qruery,
                        new string[] { "@AGENT_NO", "@VERIFIED_EMAIL_ID" },
                        new object[] { ibusAgent.idoBase.agent_no, abusAgentContacts.idoBase.verified_email_id }
                        ).FirstOrDefault();



                    if (lbusAgentContacts != null)
                    {
                        if (lbusAgentContacts.idoBase.verified_email_id == abusAgentContacts.idoBase.verified_email_id)
                        {
                            if (lbusAgentContacts.idoBase.contact_mail_id != abusAgentContacts.idoBase.verified_email_id)
                            {
                                errmsg = AdminWrapper.GetMessageBasedOnMessageNo(2520);
                            }
                            else
                            {
                                if (lbusAgentContacts.idoBase.agent_contact_id > 0 && !string.IsNullOrWhiteSpace(lbusAgentContacts.idoBase.status_value) &&
                                 string.Equals(lbusAgentContacts.idoBase.status_value, MasterConstants.common.InActiveStatus))
                                {
                                    errmsg = AdminWrapper.GetMessageBasedOnMessageNo(1508);
                                }
                                //else if (lbusAgentContacts.idoBase.agent_contact_id > 0 && !string.IsNullOrWhiteSpace(lbusAgentContacts.idoBase.is_locked) &&
                                //    string.Equals(lbusAgentContacts.idoBase.is_locked, MasterConstants.YesConst))
                                //{
                                //    errmsg = AdminWrapper.GetMessageBasedOnMessageNo(1509);
                                //}
                            }
                        }



                    }
                    else
                    {
                        if (lbusAgentContacts == null)
                        {
                            errmsg = ValidateAgentNoandMailAfterChangedMailForLogin(abusAgentContacts);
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

        public busAgentContact ValidateAgentNoandMailPasswordforLogin(entPortalLogin request)
        {
            string errmsg = string.Empty;
            busAgentContact lbusAgentContacts = new busAgentContact();
            try
            {
                if (request != null)
                {
                    if (ApplicationWrapper.IsEmail(request.Emailid))
                    {
                        lbusAgentContacts.idoBase.verified_email_id = request.Emailid;

                        string Qruery = @"select ca.*from APP_Agent_CONTACT CA with(nolock)   join APP_Agent em with(nolock) on em.Agent_ID = ca.Agent_ID
                            where em.AGENT_NO = @AGENT_NO and ca.VERIFIED_EMAIL_ID = @VERIFIED_EMAIL_ID";

                        lbusAgentContacts = dlBase.Select<busAgentContact>(Qruery,
                            new string[] { "@AGENT_NO", "@VERIFIED_EMAIL_ID" },
                            new object[] { request.Refno, lbusAgentContacts.idoBase.verified_email_id }
                            ).FirstOrDefault();

                        if (lbusAgentContacts != null)
                        {
                            if (lbusAgentContacts.idoBase.agent_contact_id > 0 && !string.IsNullOrWhiteSpace(lbusAgentContacts.idoBase.is_locked) &&
                            string.Equals(lbusAgentContacts.idoBase.is_locked, MasterConstants.YesConst))
                            {
                                errmsg = AdminWrapper.GetMessageBasedOnMessageNo(1509);
                                lbusAgentContacts.errorMsgList = new List<uMessage>();
                                lbusAgentContacts.errorMsgList.Add(new uMessage() { errorMsg = errmsg, errorMsgType = messageType.Error });
                                return lbusAgentContacts;
                            }
                            if (lbusAgentContacts.idoBase.password != null)
                            {
                                string contactpasswordindb = AESEncryption.AESDecrypt22(lbusAgentContacts.idoBase.password);
                                string decryptpassword = request.Password;
                                if (request.Token.Count > 0)
                                {
                                    decryptpassword = AESEncryption.AESDecrypt(request.Password, request.Token.ToList());
                                }

                                if (!string.Equals(contactpasswordindb, decryptpassword))
                                {
                                    return ValidateIncorrectPassword(lbusAgentContacts);
                                }
                                else
                                {
                                    //if (!string.IsNullOrWhiteSpace(request.CaptchaResponse))
                                    //{
                                        entStringData ldata = new entStringData();
                                        //Testing in Prod
                                        //PortalRegistrationLogic llogics = new PortalRegistrationLogic();
                                        //entStringData ldata = llogics.ValidateCaptchaforLogin(request.CaptchaResponse);
                                        if (string.IsNullOrWhiteSpace(ldata.Data))
                                        {
                                            AfterLogin2FAOTP(request.Emailid);
                                        }
                                        else
                                        {
                                            if (lbusAgentContacts.errorMsgList == null)
                                                lbusAgentContacts.errorMsgList = new List<uMessage>();
                                            uMessage msg = new uMessage() { errorMsg = ldata.Data, errorMsgType = messageType.Error };
                                            lbusAgentContacts.errorMsgList.Add(msg);
                                            return lbusAgentContacts;
                                        }
                                  //  }
                                    //else
                                    //{
                                    //    errmsg = AdminWrapper.GetMessageBasedOnMessageNo(1507);
                                    //    if (lbusAgentContacts.errorMsgList == null)
                                    //        lbusAgentContacts.errorMsgList = new List<uMessage>();
                                    //    uMessage msg = new uMessage() { errorMsg = errmsg, errorMsgType = messageType.Error };
                                    //    lbusAgentContacts.errorMsgList.Add(msg);
                                    //    return lbusAgentContacts;
                                    //}
                                }
                            }
                            else
                            {
                                errmsg = AdminWrapper.GetMessageBasedOnMessageNo(1528); // set message no
                                if (lbusAgentContacts.errorMsgList == null)
                                    lbusAgentContacts.errorMsgList = new List<uMessage>();
                                uMessage msg = new uMessage() { errorMsg = errmsg, errorMsgType = messageType.Error };
                                lbusAgentContacts.errorMsgList.Add(msg);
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
            return lbusAgentContacts;
        }

        private static busAgentContact ValidateIncorrectPassword(busAgentContact lbusAgentContacts)
        {
            try
            {
                uMessage lumessage = new uMessage();
                if (lbusAgentContacts.idoBase.retry_password_count == 6)
                {
                    lbusAgentContacts.idoBase.is_locked = MasterConstants.YesConst;

                    // Incorrect password. Your accoount is locked. Please click on Forget Password to unlock and create a new password.
                    lumessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1517);
                    // lumessage.errorMsg = string.Format(lumessage.errorMsg, 6, 6);
                    lumessage.errorMsgType = messageType.Error;
                    blAgentContact alblBases = new blAgentContact(lbusAgentContacts);
                    alblBases.Save();
                    lbusAgentContacts.errorMsgList = new List<uMessage>();
                    lbusAgentContacts.errorMsgList.Add(lumessage);
                    return lbusAgentContacts;
                }
                lbusAgentContacts.idoBase.retry_password_count += 1;

                if (lbusAgentContacts.idoBase.retry_password_count == 6)
                {

                    lbusAgentContacts.idoBase.is_locked = MasterConstants.YesConst;

                    //Incorrect password. This is your last attempt. Please try again carefully.
                    lumessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1517);
                    lumessage.errorMsgType = messageType.Error;
                    blAgentContact lblAgentContact = new blAgentContact(lbusAgentContacts);
                    lblAgentContact.Save();
                    lbusAgentContacts.errorMsgList = new List<uMessage>();
                    lbusAgentContacts.errorMsgList.Add(lumessage);
                    return lbusAgentContacts;
                }
                else if (lbusAgentContacts.idoBase.retry_password_count >= 1 && lbusAgentContacts.idoBase.retry_password_count < 3)
                {
                    // lumessage.errorMsg = "Incorrect password. Please try again.";

                    lumessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1514);
                }
                else if (lbusAgentContacts.idoBase.retry_password_count >= 3 && lbusAgentContacts.idoBase.retry_password_count <= 5)
                {
                    // lumessage.errorMsg = "Incorrect password. {0} more attempts remaining.";

                    lumessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1516);
                    lumessage.errorMsg = string.Format(lumessage.errorMsg, (6 - lbusAgentContacts.idoBase.retry_password_count));
                }

                blAgentContact lblBases = new blAgentContact(lbusAgentContacts);
                lblBases.Save();

                if (lbusAgentContacts.errorMsgList == null)
                    lbusAgentContacts.errorMsgList = new List<uMessage>();
                uMessage msg = new uMessage() { errorMsg = lumessage.errorMsg, errorMsgType = messageType.Error };
                lbusAgentContacts.errorMsgList.Add(msg);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }

            return lbusAgentContacts;
        }

        public busAgent GetAgentByAgentRefoNo()
        {
            busAgent lbusAgent = new busAgent();
            try
            {
                if (ibusAgent != null && ibusAgent.idoBase != null && !string.IsNullOrEmpty(ibusAgent.idoBase.agent_no))
                {
                    lbusAgent = dlBase.Select<busAgent>(new string[] { "AGENT_NO" }, new string[] { "=" }, new object[] { ibusAgent.idoBase.agent_no }).FirstOrDefault();
                    if (lbusAgent == null)
                    {
                        lbusAgent = new busAgent();
                        lbusAgent.errorMsgList = new List<uMessage>();
                        lbusAgent.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(2017) });
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lbusAgent;
        }

        public void AfterLogin2FAOTP(string Mailid)
        {
            busAgentContact lbusAgentContact = new busAgentContact();
            try
            {
                if (!string.IsNullOrWhiteSpace(Mailid))
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
                    lbusAgentContact.idoBase.verified_email_id = Mailid;
                    blAgentContact lblAgentContact = new blAgentContact(lbusAgentContact);
                    lblAgentContact.AuthenticateAgent2FAOTP();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
        public busAgentContact Validate2FAOTP(string OTP, long ConatctId)
        {
            busAgentContact lbusAgentContact = new busAgentContact();
            try
            {
                if (!string.IsNullOrWhiteSpace(OTP) && ConatctId > 0)
                {
                    lbusAgentContact.idoBase.agent_contact_id = ConatctId;
                    blAgentContact lblAgentContact = new blAgentContact(lbusAgentContact);
                    lblAgentContact.Validate2FAContactOTP(OTP);
                    if (lbusAgentContact.errorMsgList != null && lbusAgentContact.errorMsgList.Count > 0)
                    {

                        ibusAgent.errorMsgList = new List<uMessage>();
                        ibusAgent.errorMsgList.AddRange(lbusAgentContact.errorMsgList);
                    }
                    else
                    {
                        ibusAgent.idoBase.agent_id = lbusAgentContact.idoBase.agent_id;
                        Open();
                        LoadAllAgentChilds();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lbusAgentContact;
        }
        public void LoadAllAgentChilds()
        {
            try
            {
                if (ibusAgent?.idoBase?.agent_id > 0)
                {
                    DataSet ds = dlBase.SelectSP(AgentConstants.AgentSP.APP_INT_SP_GetAllChildsOfAgent, new string[] { "@Agent_ID" }, new object[] { ibusAgent.idoBase.agent_id });
                    if (ds?.Tables?.Count > 0)
                    {
                        if (ds.Tables[0]?.Rows?.Count > 0)
                        {
                            ibusAgent.ilstbusAgentContact = blBase.GetList<busAgentContact>(ds.Tables[0]);
                            foreach (busAgentContact lbusAgentContact in ibusAgent.ilstbusAgentContact)
                            {
                                lbusAgentContact.ientAddress = LoadAddress(lbusAgentContact.idoBase.address_id);
                            }
                        }
                        if (ds.Tables[1]?.Rows?.Count > 0)
                        {
                            ibusAgent.ilstbusAgentDocuments = blBase.GetList<busAgentDocuments>(ds.Tables[1]);
                            foreach (busAgentDocuments doc in ibusAgent.ilstbusAgentDocuments)
                            {
                                blAgentDocuments lblAgentDocuments = new blAgentDocuments(doc);
                                lblAgentDocuments.LoadAgentDocumentFile();
                            }
                        }
                        //if (ds.Tables[2]?.Rows?.Count > 0)
                        //{
                        //    ibusAgent.ilstbusEmployerAgentLink = blBase.GetList<busEmployerAgentLink>(ds.Tables[2]);
                        //    if (ds.Tables[3]?.Rows?.Count > 0)
                        //    {
                        //        List<busAgent> lstbusAgent = blBase.GetList<busAgent>(ds.Tables[3]);
                        //        foreach (busEmployerAgentLink lbusEmployerAgentLink in ibusEmployer.ilstbusEmployerAgentLink)
                        //        {
                        //            lbusEmployerAgentLink.ibusAgent = lstbusAgent.Where(x => x.idoBase.agent_id == lbusEmployerAgentLink.idoBase.agent_id).ToList().FirstOrDefault();
                        //        }
                        //    }
                        //}
                        if (ds.Tables[3]?.Rows?.Count > 0)
                        {
                            ibusAgent.ilstbusEmployer = blBase.GetList<busEmployer>(ds.Tables[3]);
                        }
                    }
                    if (ibusAgent.idoBase.address_id > 0)
                    {
                        ibusAgent.ientAddress = LoadAddress(ibusAgent.idoBase.address_id);
                    }
                    if (ibusAgent.idoBase.photo_file_id > 0)
                    {
                        ibusAgent.ientPhotoFile = LoadPhotoFile(ibusAgent.idoBase.photo_file_id);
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

        public void SaveAgent()
        {
            busAgent lbusAgent = new busAgent();
            try
            {
                ValidateMandatoryFeildForAgent();
                CheckIfAgentOrganizationNameAlreadyExist();
                //CheckIfAgentEmailIDAlreadyExist();
                //CheckIfAgentContactNumberAlreadyExist();

                if (ibusAgent.errorMsgList.Count == 0)
                {
                    SavePhotoFileForAgent();
                    //Save Address
                    SaveAddressForAgent();
                    if (ibusAgent.ientAddress != null && ibusAgent.ientAddress.AddressId > 0)
                    {
                        ibusAgent.idoBase.address_id = ibusAgent.ientAddress.AddressId;
                    }
                    if (ibusAgent.ientPhotoFile != null &&
                            ibusAgent.ientPhotoFile.PhotoFileId > 0)
                    {
                        ibusAgent.idoBase.photo_file_id = ibusAgent.ientPhotoFile.PhotoFileId;
                    }

                    Save();
                    //if (ibusAgent != null && ibusAgent.infoMessge != null)
                    //{
                    //    if (ibusAgent.infoMessge.errorMsg.Contains("No"))
                    //    {
                    //        if (ibusAgent.ientPhotoFile.Msg != null && (ibusAgent.ientPhotoFile.Msg.InfoMessage.MsgDescription.Contains("opened") || ibusAgent.ientPhotoFile.Msg.InfoMessage.MsgDescription.Contains("No")))
                    //        {
                    //            if (!ibusAgent.ientAddress.Msg.InfoMessage.MsgDescription.Contains("No"))
                    //            {
                    //                ibusAgent.infoMessge.errorMsg = ibusAgent.ientAddress.Msg.InfoMessage.MsgDescription;
                    //            }
                    //        }
                    //        else
                    //        {
                    //            if (ibusAgent.ientPhotoFile.Msg != null)
                    //            {
                    //                ibusAgent.infoMessge.errorMsg = ibusAgent.ientPhotoFile.Msg.InfoMessage.MsgDescription;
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


        public void SaveAddressForAgent()
        {
            try
            {

                ibusAgent.errorMsgList = new List<uMessage>();
                if (ibusAgent != null && ibusAgent.idoBase != null &&
                    ibusAgent.idoBase.agent_id > 0 &&
                    ibusAgent.ientAddress != null)
                {
                    ibusAgent.ientAddress = new srvMasterServiceUtility().SavePortalAddress(ibusAgent.ientAddress);

                    //if (ibusAgent.ientAddress != null &&
                    //    ibusAgent.ientAddress.AddressId > 0)
                    //{
                    //    ibusAgent.idoBase.address_id = ibusAgent.ientAddress.AddressId;
                    //    blBase lblBase = new blBase(ibusAgent);
                    //    lblBase.Save();
                    //}
                    if (ibusAgent.ientPhotoFile != null && ibusAgent.ientPhotoFile.Msg != null && ibusAgent.ientPhotoFile.Msg.InfoMessage != null)
                    {
                        ibusAgent.infoMessge = new uMessage();
                        ibusAgent.infoMessge.errorMsg = ibusAgent.ientPhotoFile.Msg.InfoMessage.MsgDescription;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void SavePhotoFileForAgent()
        {
            try
            {
                ibusAgent.errorMsgList = new List<uMessage>();
                if (ibusAgent != null && ibusAgent.idoBase != null &&
                    ibusAgent.idoBase.agent_id > 0 &&
                    ibusAgent.ientPhotoFile != null)
                {
                    ibusAgent.ientPhotoFile = ApplicationWrapper.SaveAndWritePhotoFile(ibusAgent.idoBase.agent_id, ibusAgent.ientPhotoFile, ibusAgent.ientPhotoFile.PhotoFileId);

                    //if (ibusAgent.ientPhotoFile != null &&
                    //    ibusAgent.ientPhotoFile.PhotoFileId > 0)
                    //{
                    //    ibusAgent.idoBase.photo_file_id = ibusAgent.ientPhotoFile.PhotoFileId;
                    //    blBase lblBase = new blBase(ibusAgent);
                    //    lblBase.Save();
                    //}

                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void OpenAgentWithChilds()
        {
            try
            {
                if (ibusAgent?.idoBase?.agent_id > 0)
                {
                    Open();
                    LoadAllAgentChilds();
                    CalculateDocumentExpiryDays();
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
                if (ibusAgent.ilstbusAgentDocuments != null && ibusAgent.ilstbusAgentDocuments.Count > 0)
                {
                    foreach (var obj in ibusAgent.ilstbusAgentDocuments)
                    {
                        if (obj?.idoBase?.expiry_date != null)
                        {
                            long expiryday = ((long)(obj.idoBase.expiry_date.Value - ibusAgent.idoBase.registration_date).TotalDays);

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
        public void ValidateMandatoryFeildForAgent()
        {
            try
            {

                ibusAgent.errorMsgList = new List<uMessage>();
                if (string.IsNullOrWhiteSpace(ibusAgent.idoBase.organization_name))
                {

                    ibusAgent.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(Convert.ToInt32(MessageConstant.OrganizationName)) });
                }

                else if (string.IsNullOrWhiteSpace(ibusAgent.idoBase.email_id))
                {
                    ibusAgent.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(Convert.ToInt32(MessageConstant.EmailID)) });

                }
                else if (string.IsNullOrWhiteSpace(ibusAgent.idoBase.contact_number))
                {
                    ibusAgent.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(Convert.ToInt32(MessageConstant.ContactNumber)) });
                }


            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }

        public void CheckIfAgentOrganizationNameAlreadyExist()
        {
            try
            {
                cdoAgent lcdoAgent = dlBase.Select<cdoAgent>(new string[] { "AGENT_ID", "ORGANIZATION_NAME" }, new string[] { "!=", "=" }, new object[] { ibusAgent.idoBase.agent_id, ibusAgent.idoBase.organization_name }).FirstOrDefault();

                if (lcdoAgent != null && lcdoAgent.agent_id > 0)
                {
                    if (ibusAgent.errorMsgList == null || ibusAgent.errorMsgList.Count == 0)
                    {
                        ibusAgent.errorMsgList = new List<uMessage>();
                        if (lcdoAgent.organization_name == ibusAgent.idoBase.organization_name)
                        {
                            ibusAgent.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(Convert.ToInt32(MessageConstant.OrganizationNameAlredayExist)) });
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

        public void CheckIfAgentEmailIDAlreadyExist()
        {
            try
            {
                cdoAgent lcdoAgent = dlBase.Select<cdoAgent>(new string[] { "AGENT_ID", "EMAIL_ID" }, new string[] { "!=", "=" }, new object[] { ibusAgent.idoBase.agent_id, ibusAgent.idoBase.email_id }).FirstOrDefault();

                if (lcdoAgent != null && lcdoAgent.agent_id > 0)
                {
                    if (ibusAgent.errorMsgList == null || ibusAgent.errorMsgList.Count == 0)
                    {
                        ibusAgent.errorMsgList = new List<uMessage>();

                        if (lcdoAgent.email_id == ibusAgent.idoBase.email_id)
                        {

                            ibusAgent.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(Convert.ToInt32(MessageConstant.EmailIDAlreadyExist)) });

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

        public void CheckIfAgentContactNumberAlreadyExist()
        {
            try
            {
                cdoAgent lcdoAgent = dlBase.Select<cdoAgent>(new string[] { "AGENT_ID", "CONTACT_NUMBER" }, new string[] { "!=", "=" }, new object[] { ibusAgent.idoBase.agent_id, ibusAgent.idoBase.contact_number }).FirstOrDefault();
                if (lcdoAgent != null && lcdoAgent.agent_id > 0)
                {
                    if (ibusAgent.errorMsgList == null || ibusAgent.errorMsgList.Count == 0)
                    {
                        ibusAgent.errorMsgList = new List<uMessage>();
                        if (lcdoAgent.contact_number == ibusAgent.idoBase.contact_number)
                        {

                            ibusAgent.errorMsgList.Add(new uMessage() { errorMsgType = messageType.Error, errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(Convert.ToInt32(MessageConstant.ContactNumberAlreadyExist)) });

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
        public string ValidateAgentNoandMailAfterChangedMailForLogin(busAgentContact abusAgentContacts)
        {
            string errmsg = string.Empty;
            try
            {
                if (ibusAgent.idoBase.agent_no != null && abusAgentContacts.idoBase.verified_email_id != null)
                {
                    string Qruery = @"select ca.*from APP_Agent_CONTACT CA with(nolock)  join APP_Agent em with(nolock) on em.Agent_ID = ca.Agent_ID
                        where em.AGENT_NO = @AGENT_NO and ca.CONTACT_MAIL_ID = @CONTACT_MAIL_ID";

                    busAgentContact lbusAgentContacts = dlBase.Select<busAgentContact>(Qruery,
                        new string[] { "@AGENT_NO", "@CONTACT_MAIL_ID" },
                        new object[] { ibusAgent.idoBase.agent_no, abusAgentContacts.idoBase.verified_email_id }
                        ).FirstOrDefault();

                    if (lbusAgentContacts != null)
                    {
                        //ibusEmployer.infoMessge = new uMessage();
                        //ibusEmployer.infoMessge.errorMsg = "MALCH";  
                        if (lbusAgentContacts.idoBase.contact_mail_id == abusAgentContacts.idoBase.verified_email_id)
                        {
                            //ibusAgent.infoMessge = new uMessage();
                            //ibusAgent.infoMessge.errorMsg = "MALCH";  
                            errmsg = "OTPSend";
                            SendEmailToAgentContactForEmailVerification(ibusAgent.userInfo, lbusAgentContacts);
                        }
                        else
                        {
                            errmsg = AdminWrapper.GetMessageBasedOnMessageNo(1510);
                        }
                    }
                    else
                    {
                        errmsg = AdminWrapper.GetMessageBasedOnMessageNo(1510);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return errmsg;
        }
        private void SendEmailToAgentContactForEmailVerification(UserInfo aUserInfo, busAgentContact abusAgentContact)
        {
            try
            {
                busAgentContact lbusAgentContacts = GenerateOTPAndSaveinAgentContact(aUserInfo, abusAgentContact);
                string email_id = string.Empty;
                if (lbusAgentContacts != null && lbusAgentContacts.idoBase != null)
                {
                    email_id = lbusAgentContacts.idoBase.contact_mail_id;
                    aUserInfo = ApplicationWrapper.SetStaticUserInfo();
                    //List<string> paramerters = GetParametersForEmailToAgentContactForApproved(lbusAgentContacts);
                    //EmailWrapper.SendEmail(email_id, paramerters, EmailTemplatesConstants.VerificationEmailForLogin, aUserInfo);
                    //InsertAgentEmailHistoryByCommunicationTracking(lcdoCommunicationTracking, aUserInfo, abusagent);
                    blAgentRegistrationEmail.VerifyAgentContactEmail(aUserInfo, lbusAgentContacts, email_id);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
        }
        private busAgentContact GenerateOTPAndSaveinAgentContact(UserInfo aUserInfo, busAgentContact abusAgentContact)
        {
            busAgentContact lbusAgentContacts = new busAgentContact();
            try
            {

                //cdoAgent lcdoAgent = dlBase.Select<cdoAgent>(new string[] { "AGENT_ID" }, new string[] { "=" }, new object[] { abusAgentContact.idoBase.agent_id }).FirstOrDefault();
                lbusAgentContacts = dlBase.Select<busAgentContact>(@"select AGC.* from APP_Agent_CONTACT AGC with(nolock) left join APP_Agent AGT with(nolock) on AGT.Agent_ID = AGC.Agent_ID where AGT.AGENT_ID = @Agent_ID and AGC.AGENT_CONTACT_ID=@AGENT_CONTACT_ID", new string[] { "@Agent_ID", "@AGENT_CONTACT_ID" }, new object[] { abusAgentContact.idoBase.agent_id, abusAgentContact.idoBase.agent_contact_id }).LastOrDefault();
                if (lbusAgentContacts != null && lbusAgentContacts.idoBase != null)
                {
                    string otp = ApplicationWrapper.GetOneTimeOTPNumber();
                    lbusAgentContacts.idoBase.otp = Convert.ToInt64(otp);
                    lbusAgentContacts.idoBase.otp_sent_datetime = DateTime.Now;
                    lbusAgentContacts.idoBase.url_sent_datetime = DateTime.Now;
                    lbusAgentContacts.idoBase.otp_verified = MasterConstants.NoConst;

                    blAgentContact lblAgentContacts = new blAgentContact(lbusAgentContacts);
                    lblAgentContacts.Save();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lbusAgentContacts;
        }
        private List<string> GetParametersForEmailToAgentContactForApproved(busAgentContact abusAgentContacts)
        {
            List<string> lstparamerters = new List<string>();
            try
            {
                cdoAgent lcdoAgent = dlBase.Select<cdoAgent>(new string[] { "AGENT_ID" }, new string[] { "=" }, new object[] { abusAgentContacts.idoBase.agent_id }).FirstOrDefault();
                if (abusAgentContacts != null && abusAgentContacts.idoBase != null)
                {
                    lstparamerters.Add(abusAgentContacts.idoBase.contact_first_name + " " + abusAgentContacts.idoBase.contact_sur_name);

                    lstparamerters.Add(abusAgentContacts.idoBase.otp.ToString());
                    //lstparamerters.Add(GeneratePasswordCreationLinkForAgentContact(lcdoAgent, abusAgentContacts));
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

        public entEmployerList LoadEmployerBasedonAgentID()
        {
            entEmployerList lentEmployerList = new entEmployerList();
            try
            {
                List<busEmployerAgentLink> lstbusEmployerAgentLink = new List<busEmployerAgentLink>();
                lstbusEmployerAgentLink = dlBase.Select<busEmployerAgentLink>(new string[] { "AGENT_ID" }, new string[] { "=" }, new object[] { ibusAgent.idoBase.agent_id }).ToList();

                if (lstbusEmployerAgentLink != null && lstbusEmployerAgentLink.Count > 0)
                {
                    foreach (var obj in lstbusEmployerAgentLink)
                    {
                        if(obj.idoBase.status_value==EmployerConstants.EmployerStatus.active_status_value)
                        {
                            if(obj.idoBase.end_date!=null)
                            {
                                if(obj.idoBase.end_date.Value.Date>=DateTime.Now.Date)
                                {
                                    busEmployer lbusEmployer = new busEmployer();
                                    lbusEmployer.idoBase.employer_id = obj.idoBase.employer_id;
                                    blEmployer lblEmployer = new blEmployer(lbusEmployer);
                                    lblEmployer.Open();

                                    ibusAgent.ilstbusEmployer.Add(lbusEmployer);
                                }
                            }
                            else
                            {
                                busEmployer lbusEmployer = new busEmployer();
                                lbusEmployer.idoBase.employer_id = obj.idoBase.employer_id;
                                blEmployer lblEmployer = new blEmployer(lbusEmployer);
                                lblEmployer.Open();

                                ibusAgent.ilstbusEmployer.Add(lbusEmployer);
                            }
                        }  
                    }
                    if (ibusAgent.ilstbusEmployer != null && ibusAgent.ilstbusEmployer.Count > 0)
                    {
                        foreach (var employer in ibusAgent.ilstbusEmployer)
                        {
                            lentEmployerList.PlstentEmployer.Add(employer.GetProto());
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return lentEmployerList;
        }

        //private string GeneratePasswordCreationLinkForAgentContact(cdoAgent abusAgent, busAgentContact abusAgentContacts)
        //{
        //    string link = string.Empty;
        //    try
        //    {

        //        string url = ConfigurationManager.AppSettings["ValidateAgentOTPURL"];
        //        if (!string.IsNullOrWhiteSpace(url))
        //        {
        //            string encrypted_organization_name = AESEncryption.AESEncrypt22(abusAgent.organization_name);
        //            string encrypted_Agent_contact_id = string.Empty;
        //            string encrypted_Agent_mail_id = string.Empty;
        //            if (abusAgentContacts != null && abusAgentContacts.idoBase != null)
        //            {
        //                encrypted_Agent_contact_id = AESEncryption.AESEncrypt22(abusAgentContacts.idoBase.agent_contact_id.ToString());
        //                encrypted_Agent_mail_id = AESEncryption.AESEncrypt22(abusAgentContacts.idoBase.contact_mail_id);
        //            }
        //            var uriBuilder = new UriBuilder(url);
        //            var query = HttpUtility.ParseQueryString(uriBuilder.Query);
        //            query.Add("OrganizationName", encrypted_organization_name);
        //            query.Add("AgentContactId", encrypted_Agent_contact_id);
        //            query.Add("AgentMailId", encrypted_Agent_mail_id);
        //            uriBuilder.Query = query.ToString();
        //            link = string.Concat(url, uriBuilder.Query);
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        ErrorLog.Instance.WriteErrorLog(ex);
        //    }
        //    return link;
        //}

    }
}
