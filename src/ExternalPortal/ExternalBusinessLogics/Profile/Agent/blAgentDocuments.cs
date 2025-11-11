using AdminUtility;
using ApplicationConstants;
using ApplicationObjects;
using ApplicationServiceUtility;
using ApplicationUtility;
using DMSRestAPIIntegration;
using ExternalServiceLogics;
using Galaxy.BaseModules;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using Galaxy.DBUtility;
using Master.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;

namespace ExternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blAgentDocuments : blBase
    {
        public blAgentDocuments(busAgentDocuments abusAgentDocuments) : base(abusAgentDocuments)
        {
            ibusAgentDocuments = abusAgentDocuments;
            iDLBase = new dlBase(abusAgentDocuments.idoBase);
        }


        public long iPreviousDocumentFileId;

        [DataMember]
        public busAgentDocuments ibusAgentDocuments { get; private set; }


        public override busBase BeforeSave()
        {
            //base.BeforeSave();
            //if (ibusAgentDocuments.idoBase.iOldColumnValues != null && ibusAgentDocuments.idoBase.iOldColumnValues.Count > 0)
            //{
            //    iPreviousDocumentFileId = Convert.ToInt64(ibusAgentDocuments.idoBase.iOldColumnValues["DOCUMENT_FILE_ID"]);
            //}
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }
        //public void AfterSave()
        //{
        //    try
        //    {
        //        if (iPreviousDocumentFileId != ibusAgentDocuments.idoBase.document_file_id)
        //        {
        //            UpdateAgentDocumentHistory();
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}

        private void UpdateAgentDocumentHistory()
        {
            try
            {
                busAgentDocumentsHistory lbusAgentDocumentsHistory = new busAgentDocumentsHistory();
                lbusAgentDocumentsHistory.idoBase.agent_id = ibusAgentDocuments.idoBase.agent_id;
                lbusAgentDocumentsHistory.idoBase.document_type_value = ibusAgentDocuments.idoBase.document_type_value;
                lbusAgentDocumentsHistory.idoBase.is_mandatory = ibusAgentDocuments.idoBase.is_mandatory;
                lbusAgentDocumentsHistory.idoBase.document_file_id = ibusAgentDocuments.idoBase.document_file_id;
                lbusAgentDocumentsHistory.idoBase.dms_ref_no = ibusAgentDocuments.idoBase.dms_ref_no;
                lbusAgentDocumentsHistory.idoBase.expiry_date = ibusAgentDocuments.idoBase.expiry_date;
                //lbusEmployerDocumentsHistory.idoBase.is_verified = ibusEmployerDocuments.idoBase.is_verified;
                //lbusEmployerDocumentsHistory.idoBase.verified_by = ibusEmployerDocuments.idoBase.verified_by;
                //lbusEmployerDocumentsHistory.idoBase.verified_date = ibusEmployerDocuments.idoBase.verified_date;
                //lbusEmployerDocumentsHistory.idoBase.reference_id = ibusEmployerDocuments.idoBase.reference_id;
                lbusAgentDocumentsHistory.idoBase.uploaded_date = ibusAgentDocuments.idoBase.uploaded_date;
                lbusAgentDocumentsHistory.idoBase.document_size = ibusAgentDocuments.ientDocumentFile.DocumentSize;
                lbusAgentDocumentsHistory.idoBase.document_type = ibusAgentDocuments.ientDocumentFile.DocumentType;
                lbusAgentDocumentsHistory.idoBase.document_file_name = ibusAgentDocuments.ientDocumentFile.DocumentFileName;
                lbusAgentDocumentsHistory.userInfo = DBInfo.iDBInfo.iUserInfo;
                blAgentDocumentsHistory lblAgentDocumentsHistory = new blAgentDocumentsHistory(lbusAgentDocumentsHistory);
                lblAgentDocumentsHistory.SaveAgentDocumentsHistory();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void SaveAgentDocument()
        {
            try
            {
                Save();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void UploadAgentDocument()
        {
            try
            {
                if (ibusAgentDocuments?.idoBase != null)
                {
                    //cdoAgentDocuments lcdoAgentDocuments = dlBase.Select<cdoAgentDocuments>(
                    //           new string[] { "DOCUMENT_TYPE_VALUE", "EMPLOYER_ID" }, new string[] { "=", "=" },
                    //           new object[] { ibusAgentDocuments.idoBase.document_type_value, ibusAgentDocuments.idoBase.agent_id }).FirstOrDefault();
                    //if (lcdoAgentDocuments == null)
                    //{
                    //    ibusAgentDocuments = new busAgentDocuments();
                    //}
                    //else
                    //{
                    //    ibusAgentDocuments = new busAgentDocuments();
                    //    ibusAgentDocuments.idoBase = lcdoAgentDocuments;
                    //}
                    if (ibusAgentDocuments.idoBase != null)
                    {
                        ibusAgentDocuments.idoBase.uploaded_date=DateTime.Now;
                        if (ibusAgentDocuments.idoBase.agent_document_id > 0)
                        {
                            if (ibusAgentDocuments.ientDocumentFile != null)
                            {
                                ibusAgentDocuments.ientDocumentFile = new srvMasterServiceUtility().SaveDocumentFile(ibusAgentDocuments.ientDocumentFile);

                                ibusAgentDocuments.idoBase.document_file_id = ibusAgentDocuments.ientDocumentFile.DocumentFileId;
                            }
                        }
                        Save();
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void LoadAgentDocument()
        {
            try
            {
                if (ibusAgentDocuments != null && ibusAgentDocuments.idoBase.agent_document_id > 0)
                {
                    Open();

                    if (ibusAgentDocuments.ientDocumentFile == null)
                        ibusAgentDocuments.ientDocumentFile = new entDocumentFile();
                    if (ibusAgentDocuments.idoBase.document_file_id > 0)
                    {
                        ibusAgentDocuments.ientDocumentFile = new srvMasterServiceUtility().OpenPortalDocumentFile(ibusAgentDocuments.idoBase.document_file_id);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public byte[] ViewAgentDocument()
        {
            byte[] lbyte = new byte[0];
            try
            {

                if (ibusAgentDocuments != null && ibusAgentDocuments.idoBase.agent_document_id > 0)
                {
                    Open();

                    if (ibusAgentDocuments.ientDocumentFile == null)
                        ibusAgentDocuments.ientDocumentFile = new entDocumentFile();
                    if (ibusAgentDocuments.idoBase.document_file_id > 0)
                    {
                        ibusAgentDocuments.ientDocumentFile = new srvMasterServiceUtility().OpenPortalDocumentFile(ibusAgentDocuments.idoBase.document_file_id);
                        string Base64String = string.Empty;
                        if (ibusAgentDocuments.ientDocumentFile != null && ibusAgentDocuments.ientDocumentFile.FileContent != null)
                        {
                            Base64String = ibusAgentDocuments.ientDocumentFile.FileContent;
                            if (ibusAgentDocuments.ientDocumentFile.FileContent.Split(',').Count() >= 2)
                            {
                                Base64String = ibusAgentDocuments.ientDocumentFile.FileContent.Split(',')[1];
                            }
                            else
                            {
                                Base64String = ibusAgentDocuments.ientDocumentFile.FileContent.Split(',')[0];
                            }
                        }
                        else
                        {
                            Base64String = blDMS.DownloadDocumentFromContentVerse(Convert.ToInt64(ibusAgentDocuments.idoBase.dms_ref_no));
                        }
                        lbyte = Convert.FromBase64String(Base64String);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return lbyte;
        }

        internal void LoadAgentDocumentFile()
        {
            try
            {
                if (ibusAgentDocuments != null && ibusAgentDocuments.idoBase.document_file_id > 0)
                {
                    if (ibusAgentDocuments.ientDocumentFile == null)
                        ibusAgentDocuments.ientDocumentFile = new entDocumentFile();

                    PortalRegistrationLogic lPortalRegistrationLogic = new PortalRegistrationLogic();
                    ibusAgentDocuments.ientDocumentFile = lPortalRegistrationLogic.OpenDocumentFile(ibusAgentDocuments.idoBase.document_file_id);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void CheckIfAgentTinNumberAlreadyExists()
        {

            try
            {
                string query = @"Select * from APP_AGENT_DOCUMENTS  Ad with(nolock)
                     left join App_Agent aa WITH(NOLOCK) on AA.AGENT_ID=Ad.AGENT_ID 
                   where DOCUMENT_TYPE_VALUE='TINLT'and aa.STATUS_VALUE='ACTIV'and DOCUMENT_REF_NO = @DOCUMENT_REF_NO";


                busAgentDocuments lcdoAgentDocument = dlBase.Select<busAgentDocuments>(
                    query,
                    new string[] { "@DOCUMENT_REF_NO" },
                    new object[] { ibusAgentDocuments.idoBase.document_ref_no }
                ).FirstOrDefault();

                if (lcdoAgentDocument != null && lcdoAgentDocument.idoBase.agent_document_id > 0)
                {
                    //if (lcdoAgentDocument.idoBase != null && lcdoAgentDocument.idoBase.expiry_date != null)
                    //{
                    //    DateTime expiryDate = Convert.ToDateTime(lcdoAgentDocument.idoBase.expiry_date);

                    //    if (expiryDate <= DateTime.Now) // If expiry date is today or yesterday
                    //    {
                    //        if (ibusAgentDocuments.errorMsgList == null)
                    //            ibusAgentDocuments.errorMsgList = new List<uMessage>();
                    //        uMessage luMessage = new uMessage();
                    //        luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1522); // Entered TIN already used by another Agent.
                    //        luMessage.errorMsgType = messageType.Error;
                    //        ibusAgentDocuments.errorMsgList.Add(luMessage);
                    //    }
                    //}
                    //else
                    //{
                        if (ibusAgentDocuments.errorMsgList == null)
                            ibusAgentDocuments.errorMsgList = new List<uMessage>();
                        uMessage luMessage = new uMessage();
                        luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1522); // Entered TIN already used by another Agent.
                        luMessage.errorMsgType = messageType.Error;
                        ibusAgentDocuments.errorMsgList.Add(luMessage);
                    //}


                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void SendMailForAgentForgotReferenceNUmber(string BRR_No, string TIN_NO, string Email_id)
        {
            busAgentDocuments lbusAgentDocuments = new busAgentDocuments();
            try
            {
                if (BRR_No != null && TIN_NO != null && Email_id != null)
                {

                    string query = @"Select  top 1 * from APP_AGENT_DOCUMENTS WITH(NOLOCK)  where DOCUMENT_TYPE_VALUE=@DOCUMENT_TYPE_VALUE  
                                     and DOCUMENT_REF_NO = @DOCUMENT_REF_NO order by agent_document_id desc";

                    cdoAgentDocuments lcdoAgentDocuments = dlBase.Select<cdoAgentDocuments>(query, new string[] { "@DOCUMENT_REF_NO", "@DOCUMENT_TYPE_VALUE" }, new object[] { BRR_No, "BURGN" }).FirstOrDefault();
                    cdoAgentDocuments lcdoAgentDocuments1 = dlBase.Select<cdoAgentDocuments>(query, new string[] { "@DOCUMENT_REF_NO", "@DOCUMENT_TYPE_VALUE" }, new object[] { TIN_NO, "TINLT" }).FirstOrDefault();
                    cdoAgentContact lcdoAgentContact = dlBase.Select<cdoAgentContact>(new string[] { "CONTACT_MAIL_ID" }, new string[] { "=" }, new object[] { Email_id }).FirstOrDefault();

                    if (lcdoAgentDocuments == null)
                    {
                        //if (ibusEmployerDocuments.errorMsgList == null)
                        ibusAgentDocuments.errorMsgList ??= new List<uMessage>();
                        uMessage luMessage = new uMessage();
                        luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1526); // please enter valid buisness registation nmber 
                        luMessage.errorMsgType = messageType.Error;
                        ibusAgentDocuments.errorMsgList.Add(luMessage);
                    }
                    else if (lcdoAgentDocuments1 == null)
                    {
                        //if (ibusEmployerDocuments.errorMsgList == null)
                        ibusAgentDocuments.errorMsgList ??= new List<uMessage>();
                        uMessage luMessage = new uMessage();
                        luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1527); // please enter valid tin number 
                        luMessage.errorMsgType = messageType.Error;
                        ibusAgentDocuments.errorMsgList.Add(luMessage);
                    }

                    else if (lcdoAgentDocuments != null && lcdoAgentDocuments1 != null)
                    {
                        if (lcdoAgentContact != null)
                        {
                            if (lcdoAgentDocuments.agent_id == lcdoAgentContact.agent_id && lcdoAgentContact.agent_id == lcdoAgentDocuments1.agent_id)
                            {
                                if (lcdoAgentDocuments.agent_id != null && lcdoAgentDocuments1.agent_id != null && lcdoAgentDocuments1.agent_id == lcdoAgentDocuments.agent_id)
                                {

                                    SendMailForAgentForgotReferenceNUmber(lcdoAgentDocuments1, lcdoAgentContact);
                                }
                            }
                        }
                        else
                        {
                            if (ibusAgentDocuments.errorMsgList == null)
                                ibusAgentDocuments.errorMsgList = new List<uMessage>();
                            uMessage luMessage = new uMessage();
                            luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(3011); // Entered TIN already used by another Agent.
                            luMessage.errorMsgType = messageType.Error;
                            ibusAgentDocuments.errorMsgList.Add(luMessage);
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
        private void SendMailForAgentForgotReferenceNUmber(cdoAgentDocuments acdoAgentDocuments, cdoAgentContact acdoAgentContacts)
        {
            try
            {
                cdoAgent lcdoAgent = dlBase.Select<cdoAgent>(new string[] { "Agent_ID" }, new string[] { "=" }, new object[] { acdoAgentDocuments.agent_id }).FirstOrDefault();
                // GenerateOTPAndSaveinAgentContact();
                List<string> attachme = new List<string>();
                string email_id = string.Empty;
                string CCemail_id = string.Empty;
                ibusAgentDocuments.idoBase = acdoAgentDocuments;
                if (ibusAgentDocuments != null && ibusAgentDocuments.idoBase != null)
                {
                    CCemail_id = lcdoAgent.email_id;
                    email_id = acdoAgentContacts.contact_mail_id;
                    Galaxy.Common.UserInfo aUserInfo = ApplicationWrapper.SetStaticUserInfo();
                    List<string> paramerters = GetParametersForEmailToAgentForgotReferenceNUmber(acdoAgentDocuments, acdoAgentContacts);
                    cdoCommunicationTracking lcdoCommunicationTracking = EmailWrapper.SendEmail(email_id, paramerters, EmailTemplatesConstants.MailForForgotReferenceNumber, aUserInfo, attachme, CCemail_id);
                    //InsertAgentRegistrationEmailHistoryByCommunicationTracking(lcdoCommunicationTracking, DBInfo.iDBInfo.iUserInfo, abusAgentRegistration);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
        private List<string> GetParametersForEmailToAgentForgotReferenceNUmber(cdoAgentDocuments acdoAgentDocuments, cdoAgentContact acdoAgentContacts)
        {
            List<string> lstparamerters = new List<string>();
            try
            {
                cdoAgent lcdoAgent = dlBase.Select<cdoAgent>(new string[] { "Agent_ID" }, new string[] { "=" }, new object[] { acdoAgentDocuments.agent_id }).FirstOrDefault();
                if (acdoAgentContacts != null && acdoAgentContacts != null)
                {
                    lstparamerters.Add(acdoAgentContacts.contact_first_name + " " + acdoAgentContacts.contact_sur_name);
                    lstparamerters.Add(lcdoAgent.agent_no);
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

        public void CheckIfAgentBRNNumberAlreadyExists()
        {
            try
            {
                string query = @"Select * from APP_AGENT_DOCUMENTS  Ad with(nolock)
                     left join App_Agent aa WITH(NOLOCK) on AA.AGENT_ID=Ad.AGENT_ID 
                   where DOCUMENT_TYPE_VALUE='BURGN'and aa.STATUS_VALUE='ACTIV'and DOCUMENT_REF_NO = @DOCUMENT_REF_NO";


                busAgentDocuments lcdoAgentDocument = dlBase.Select<busAgentDocuments>(
                    query,
                    new string[] { "@DOCUMENT_REF_NO" },
                    new object[] { ibusAgentDocuments.idoBase.document_ref_no }
                ).FirstOrDefault();

                if (lcdoAgentDocument != null && lcdoAgentDocument.idoBase.agent_document_id > 0)
                {
                    //if (lcdoAgentDocument.idoBase != null && lcdoAgentDocument.idoBase.expiry_date != null)
                    //{
                    //    DateTime expiryDate = Convert.ToDateTime(lcdoAgentDocument.idoBase.expiry_date);

                    //    if (expiryDate <= DateTime.Now) // If expiry date is today or yesterday
                    //    {
                    //        if (ibusAgentDocuments.errorMsgList == null)
                    //            ibusAgentDocuments.errorMsgList = new List<uMessage>();
                    //        uMessage luMessage = new uMessage();
                    //        luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1532); // Entered BRN already used by another Agent.
                    //        luMessage.errorMsgType = messageType.Error;
                    //        ibusAgentDocuments.errorMsgList.Add(luMessage);
                    //    }
                    //}
                    //else
                    //{
                        if (ibusAgentDocuments.errorMsgList == null)
                            ibusAgentDocuments.errorMsgList = new List<uMessage>();
                        uMessage luMessage = new uMessage();
                        luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1532); // Entered BRN already used by another Agent.
                        luMessage.errorMsgType = messageType.Error;
                        ibusAgentDocuments.errorMsgList.Add(luMessage);
                    //}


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

