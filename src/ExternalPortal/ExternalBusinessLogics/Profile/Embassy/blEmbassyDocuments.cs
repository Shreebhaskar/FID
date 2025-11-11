using AdminUtility;
using ApplicationConstants;
using ApplicationEntity;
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
    public class blEmbassyDocuments : blBase
    {
        public blEmbassyDocuments(busEmbassyDocuments abusEmbassyDocuments) : base(abusEmbassyDocuments)
        {
            ibusEmbassyDocuments = abusEmbassyDocuments;
            iDLBase = new dlBase(abusEmbassyDocuments.idoBase);
        }


        public long iPreviousDocumentFileId;
        public override busBase BeforeSave()
        {

            //base.BeforeSave();
            //if (ibusEmbassyDocuments.idoBase.iOldColumnValues != null && ibusEmbassyDocuments.idoBase.iOldColumnValues.Count > 0)
            //{
            //    iPreviousDocumentFileId = Convert.ToInt64(ibusEmbassyDocuments.idoBase.iOldColumnValues["DOCUMENT_FILE_ID"]);
            //}
            ApplicationWrapper.SetUserInfo();
            return ibusEmbassyDocuments;
        }

        //public void AfterSave()
        //{
        //    try
        //    {
        //        if (iPreviousDocumentFileId != ibusEmbassyDocuments.idoBase.document_file_id)
        //        {
        //            UpdateEmbassyDocumentHistory();
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}

        private void UpdateEmbassyDocumentHistory()
        {
            try
            {
                busEmbassyDocumentsHistory lbusEmbassyDocumentsHistory = new busEmbassyDocumentsHistory();
                lbusEmbassyDocumentsHistory.idoBase.embassy_id = ibusEmbassyDocuments.idoBase.embassy_id;
                lbusEmbassyDocumentsHistory.idoBase.document_type_value = ibusEmbassyDocuments.idoBase.document_type_value;
                lbusEmbassyDocumentsHistory.idoBase.is_mandatory = ibusEmbassyDocuments.idoBase.is_mandatory;
                lbusEmbassyDocumentsHistory.idoBase.document_file_id = ibusEmbassyDocuments.idoBase.document_file_id;
                lbusEmbassyDocumentsHistory.idoBase.dms_ref_no = ibusEmbassyDocuments.idoBase.dms_ref_no;
                lbusEmbassyDocumentsHistory.idoBase.expiry_date = ibusEmbassyDocuments.idoBase.expiry_date;
                //lbusEmbassyDocumentsHistory.idoBase.is_verified = ibusEmbassyDocuments.idoBase.is_verified;
                //lbusEmbassyDocumentsHistory.idoBase.verified_by = ibusEmbassyDocuments.idoBase.verified_by;
                //lbusEmbassyDocumentsHistory.idoBase.verified_date = ibusEmbassyDocuments.idoBase.verified_date;
                //lbusEmbassyDocumentsHistory.idoBase.reference_id = ibusEmbassyDocuments.idoBase.reference_id;
                lbusEmbassyDocumentsHistory.idoBase.uploaded_date = ibusEmbassyDocuments.idoBase.uploaded_date;
                lbusEmbassyDocumentsHistory.idoBase.document_size = ibusEmbassyDocuments.ientDocumentFile.DocumentSize;
                lbusEmbassyDocumentsHistory.idoBase.document_type = ibusEmbassyDocuments.ientDocumentFile.DocumentType;
                lbusEmbassyDocumentsHistory.idoBase.document_file_name = ibusEmbassyDocuments.ientDocumentFile.DocumentFileName;
                lbusEmbassyDocumentsHistory.userInfo = DBInfo.iDBInfo.iUserInfo;
                blEmbassyDocumentsHistory lblEmbassyDocumentsHistory = new blEmbassyDocumentsHistory(lbusEmbassyDocumentsHistory);
                lblEmbassyDocumentsHistory.SaveEmbassyDocumentHistory();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [DataMember]
        public busEmbassyDocuments ibusEmbassyDocuments { get; private set; }

        public void SaveEmbassyDocument()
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

        public void UploadEmbassyDocument()
        {
            try
            {
                if (ibusEmbassyDocuments?.idoBase != null)
                {
                    //cdoEmbassyDocuments lcdoEmbassyDocuments = dlBase.Select<cdoEmbassyDocuments>(
                    //           new string[] { "DOCUMENT_TYPE_VALUE", "EMBASSY_ID" }, new string[] { "=", "=" },
                    //           new object[] { ibusEmbassyDocuments.idoBase.document_type_value, ibusEmbassyDocuments.idoBase.embassy_id }).FirstOrDefault();
                    //if (lcdoEmbassyDocuments == null)
                    //{
                    //    ibusEmbassyDocuments = new busEmbassyDocuments();
                    //}
                    //else
                    //{
                    //    ibusEmbassyDocuments = new busEmbassyDocuments();
                    //    ibusEmbassyDocuments.idoBase = lcdoEmbassyDocuments;
                    //}
                    if (ibusEmbassyDocuments.idoBase != null)
                    {
                        ibusEmbassyDocuments.idoBase.uploaded_date = DateTime.Now;
                        if (ibusEmbassyDocuments.idoBase.embassy_document_id > 0)
                        {
                            if (ibusEmbassyDocuments.ientDocumentFile != null)
                            {
                                ibusEmbassyDocuments.ientDocumentFile = new srvMasterServiceUtility().SaveDocumentFile(ibusEmbassyDocuments.ientDocumentFile);

                                ibusEmbassyDocuments.idoBase.document_file_id = ibusEmbassyDocuments.ientDocumentFile.DocumentFileId;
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

        public void LoadEmbassyDocument()
        {
            try
            {

                if (ibusEmbassyDocuments != null && ibusEmbassyDocuments.idoBase.embassy_document_id > 0)
                {
                    Open();

                    if (ibusEmbassyDocuments.ientDocumentFile == null)
                        ibusEmbassyDocuments.ientDocumentFile = new entDocumentFile();
                    if (ibusEmbassyDocuments.idoBase.document_file_id > 0)
                    {
                        ibusEmbassyDocuments.ientDocumentFile = new srvMasterServiceUtility().OpenPortalDocumentFile(ibusEmbassyDocuments.idoBase.document_file_id);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public byte[] ViewEmbassyDocument()
        {
            byte[] lbyte = new byte[0];
            try
            {

                if (ibusEmbassyDocuments != null && ibusEmbassyDocuments.idoBase.embassy_document_id > 0)
                {
                    Open();

                    if (ibusEmbassyDocuments.ientDocumentFile == null)
                        ibusEmbassyDocuments.ientDocumentFile = new entDocumentFile();
                    if (ibusEmbassyDocuments.idoBase.document_file_id > 0)
                    {
                        ibusEmbassyDocuments.ientDocumentFile = new srvMasterServiceUtility().OpenPortalDocumentFile(ibusEmbassyDocuments.idoBase.document_file_id);
                        string Base64String = string.Empty;
                        if (ibusEmbassyDocuments.ientDocumentFile != null && ibusEmbassyDocuments.ientDocumentFile.FileContent != null)
                        {
                            Base64String = ibusEmbassyDocuments.ientDocumentFile.FileContent;
                            if (ibusEmbassyDocuments.ientDocumentFile.FileContent.Split(',').Count() >= 2)
                            {
                                Base64String = ibusEmbassyDocuments.ientDocumentFile.FileContent.Split(',')[1];
                            }
                            else
                            {
                                Base64String = ibusEmbassyDocuments.ientDocumentFile.FileContent.Split(',')[0];
                            }
                        }
                        else
                        {
                            Base64String = blDMS.DownloadDocumentFromContentVerse(Convert.ToInt64(ibusEmbassyDocuments.idoBase.dms_ref_no));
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

        internal void LoadEmbassyDocumentFile()
        {
            try
            {
                if (ibusEmbassyDocuments != null && ibusEmbassyDocuments.idoBase.document_file_id > 0)
                {
                    if (ibusEmbassyDocuments.ientDocumentFile == null)
                        ibusEmbassyDocuments.ientDocumentFile = new entDocumentFile();

                    PortalRegistrationLogic lPortalRegistrationLogic = new PortalRegistrationLogic();
                    ibusEmbassyDocuments.ientDocumentFile = lPortalRegistrationLogic.OpenDocumentFile(ibusEmbassyDocuments.idoBase.document_file_id);

                    //ibusEmbassyRegistrationDocument.ientDocumentFile.FileContent = blDMS.DownloadDocumentFromContentVerse(Convert.ToInt64(ibusEmbassyRegistrationDocument.idoBase.dms_ref_no));
                }


            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }


        public void CheckIfEmbassyTinNumberAlreadyExists()
        {
            try
            {
                string query = @"Select * from APP_EMBASSY_DOCUMENTS  Ad with(nolock)
                          left join APP_EMBASSY aa on AA.EMBASSY_ID=Ad.EMBASSY_ID 
                             where DOCUMENT_TYPE_VALUE='TINLT'and aa.STATUS_VALUE='ACTIV'and DOCUMENT_REF_NO = @DOCUMENT_REF_NO";


                busEmbassyDocuments lcdoEmbassyDocuments = dlBase.Select<busEmbassyDocuments>(
                    query,
                    new string[] { "@DOCUMENT_REF_NO" },
                    new object[] { ibusEmbassyDocuments.idoBase.document_ref_no }
                ).FirstOrDefault();

                if (lcdoEmbassyDocuments != null && lcdoEmbassyDocuments.idoBase.embassy_document_id > 0)
                {
                    if (lcdoEmbassyDocuments.idoBase != null && lcdoEmbassyDocuments.idoBase.expiry_date != null)
                    {
                        DateTime expiryDate = Convert.ToDateTime(lcdoEmbassyDocuments.idoBase.expiry_date);

                        if (expiryDate <= DateTime.Now) // If expiry date is today or yesterday
                        {
                            if (ibusEmbassyDocuments.errorMsgList == null)
                                ibusEmbassyDocuments.errorMsgList = new List<uMessage>();
                            uMessage luMessage = new uMessage();
                            luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1522); // Entered TIN already used by another Agent.
                            luMessage.errorMsgType = messageType.Error;
                            ibusEmbassyDocuments.errorMsgList.Add(luMessage);
                        }
                    }
                    else
                    {
                        if (ibusEmbassyDocuments.errorMsgList == null)
                            ibusEmbassyDocuments.errorMsgList = new List<uMessage>();
                        uMessage luMessage = new uMessage();
                        luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1522); // Entered TIN already used by another Agent.
                        luMessage.errorMsgType = messageType.Error;
                        ibusEmbassyDocuments.errorMsgList.Add(luMessage);
                    }



                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
        public void SendMailForEmbassyForgetReferenceNUmber(string BRR_No, string TIN_NO, string Email_id)
        {
            busEmbassyDocuments lbusEmbassyDocuments = new busEmbassyDocuments();
            try
            {

                if (BRR_No != null && TIN_NO != null && Email_id != null)
                {
                    string query = @"Select top 1 * from APP_EMBASSY_DOCUMENTS WITH(NOLOCK) where DOCUMENT_TYPE_VALUE=@DOCUMENT_TYPE_VALUE  and DOCUMENT_REF_NO = @DOCUMENT_REF_NO order by  embassy_document_id desc";

                    cdoEmbassyDocuments lcdoEmbassyDocuments = dlBase.Select<cdoEmbassyDocuments>(query, new string[] { "@DOCUMENT_REF_NO", "@DOCUMENT_TYPE_VALUE" }, new object[] { BRR_No, "BURGN" }).FirstOrDefault();
                    cdoEmbassyDocuments lcdoEmbassyDocuments1 = dlBase.Select<cdoEmbassyDocuments>(query, new string[] { "@DOCUMENT_REF_NO", "@DOCUMENT_TYPE_VALUE" }, new object[] { TIN_NO, "TINLT" }).FirstOrDefault();
                    cdoEmbassyContacts lcdoEmbassyContacts = dlBase.Select<cdoEmbassyContacts>(new string[]
                   { "CONTACT_MAIL_ID" }, new string[] { "=" }, new object[]
                  { Email_id }).FirstOrDefault();

                    if (lcdoEmbassyDocuments == null)
                    {
                        //if (ibusEmbassyDocuments.errorMsgList == null)
                        ibusEmbassyDocuments.errorMsgList ??= new List<uMessage>();
                        uMessage luMessage = new uMessage();
                        luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1526); // please enter valid buisness registation nmber // wrong message number 
                        luMessage.errorMsgType = messageType.Error;
                        ibusEmbassyDocuments.errorMsgList.Add(luMessage);
                    }
                    else if (lcdoEmbassyDocuments1 == null)
                    {
                        //if (ibusEmbassyDocuments.errorMsgList == null)
                        ibusEmbassyDocuments.errorMsgList ??= new List<uMessage>();
                        uMessage luMessage = new uMessage();
                        luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1527); // please enter valid tin number // wrong message number 
                        luMessage.errorMsgType = messageType.Error;
                        ibusEmbassyDocuments.errorMsgList.Add(luMessage);
                    }
                    else if (lcdoEmbassyDocuments != null && lcdoEmbassyDocuments != null)
                    {
                        if (lcdoEmbassyContacts != null)
                        {

                            if (lcdoEmbassyDocuments.embassy_id == lcdoEmbassyContacts.embassy_id && lcdoEmbassyContacts.embassy_id == lcdoEmbassyDocuments1.embassy_id)
                            {
                                if (lcdoEmbassyDocuments.embassy_id != null && lcdoEmbassyDocuments1.embassy_id != null && lcdoEmbassyDocuments.embassy_id == lcdoEmbassyDocuments1.embassy_id)
                                {

                                    SendMailForEmbassyForgetReferenceNUmber(lcdoEmbassyDocuments, lcdoEmbassyContacts);
                                }
                            }
                        }
                        else
                        {
                            uMessage luMessage = new uMessage();
                            luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(3011);
                            luMessage.errorMsgType = messageType.Error;
                            ibusEmbassyDocuments.errorMsgList.Add(luMessage);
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
        private void SendMailForEmbassyForgetReferenceNUmber(cdoEmbassyDocuments acdoEmbassyDocuments, cdoEmbassyContacts acdoEmbassyContacts)
        {
            try
            {
                cdoEmbassy lcdoEmbassy = dlBase.Select<cdoEmbassy>(new string[] { "Embassy_ID" }, new string[] { "=" }, new object[] { acdoEmbassyDocuments.embassy_id }).FirstOrDefault();
                // GenerateOTPAndSaveinAgentContact();
                List<string> attachme = new List<string>();
                string email_id = string.Empty;
                string CCemail_id = string.Empty;
                ibusEmbassyDocuments.idoBase = acdoEmbassyDocuments;
                if (ibusEmbassyDocuments != null && ibusEmbassyDocuments.idoBase != null)
                {
                    CCemail_id = lcdoEmbassy.email_id;
                    email_id = acdoEmbassyContacts.contact_mail_id;
                    Galaxy.Common.UserInfo aUserInfo = ApplicationWrapper.SetStaticUserInfo();
                    List<string> paramerters = GetParametersForEmailToEmbassyForgetReferenceNUmber(acdoEmbassyDocuments, acdoEmbassyContacts);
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
        private List<string> GetParametersForEmailToEmbassyForgetReferenceNUmber(cdoEmbassyDocuments acdoEmbassyDocuments, cdoEmbassyContacts acdoEmbassyContacts)
        {
            List<string> lstparamerters = new List<string>();
            try
            {
                cdoEmbassy lcdoEmbassy = dlBase.Select<cdoEmbassy>(new string[] { "Embassy_ID" }, new string[] { "=" }, new object[] { acdoEmbassyDocuments.embassy_id }).FirstOrDefault();
                if (acdoEmbassyDocuments != null && acdoEmbassyContacts != null)
                {
                    lstparamerters.Add(acdoEmbassyContacts.contact_first_name + " " + acdoEmbassyContacts.contact_sur_name);
                    lstparamerters.Add(lcdoEmbassy.embassy_no);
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

        public void CheckIfEmbassyBRNNumberAlreadyExists()
        {
            try
            {
                string query = @"Select * from APP_EMBASSY_DOCUMENTS  Ad with(nolock)
                          left join APP_EMBASSY aa on AA.EMBASSY_ID=Ad.EMBASSY_ID 
                             where DOCUMENT_TYPE_VALUE='BURGN'and aa.STATUS_VALUE='ACTIV'and DOCUMENT_REF_NO = @DOCUMENT_REF_NO";


                busEmbassyDocuments lcdoEmbassyDocuments = dlBase.Select<busEmbassyDocuments>(
                    query,
                    new string[] { "@DOCUMENT_REF_NO" },
                    new object[] { ibusEmbassyDocuments.idoBase.document_ref_no }
                ).FirstOrDefault();

                if (lcdoEmbassyDocuments != null && lcdoEmbassyDocuments.idoBase.embassy_document_id > 0)
                {
                    if (lcdoEmbassyDocuments.idoBase != null && lcdoEmbassyDocuments.idoBase.expiry_date != null)
                    {
                        DateTime expiryDate = Convert.ToDateTime(lcdoEmbassyDocuments.idoBase.expiry_date);

                        if (expiryDate <= DateTime.Now) // If expiry date is today or yesterday
                        {
                            if (ibusEmbassyDocuments.errorMsgList == null)
                                ibusEmbassyDocuments.errorMsgList = new List<uMessage>();
                            uMessage luMessage = new uMessage();
                            luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1532); // Entered TIN already used by another Agent.
                            luMessage.errorMsgType = messageType.Error;
                            ibusEmbassyDocuments.errorMsgList.Add(luMessage);
                        }
                    }
                    else
                    {
                        if (ibusEmbassyDocuments.errorMsgList == null)
                            ibusEmbassyDocuments.errorMsgList = new List<uMessage>();
                        uMessage luMessage = new uMessage();
                        luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1532); // Entered TIN already used by another Agent.
                        luMessage.errorMsgType = messageType.Error;
                        ibusEmbassyDocuments.errorMsgList.Add(luMessage);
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
