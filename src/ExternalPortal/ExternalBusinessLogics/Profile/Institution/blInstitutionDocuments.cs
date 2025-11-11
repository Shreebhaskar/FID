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
    public class blInstitutionDocuments : blBase
    {
        public blInstitutionDocuments(busInstitutionDocuments abusInstitutionDocuments) : base(abusInstitutionDocuments)
        {
            ibusInstitutionDocuments = abusInstitutionDocuments;
            iDLBase = new dlBase(abusInstitutionDocuments.idoBase);
        }


        public long iPreviousDocumentFileId;
        public override busBase BeforeSave()
        {

            //base.BeforeSave();
            //if (ibusInstitutionDocuments.idoBase.iOldColumnValues != null && ibusInstitutionDocuments.idoBase.iOldColumnValues.Count > 0)
            //{
            //    iPreviousDocumentFileId = Convert.ToInt64(ibusInstitutionDocuments.idoBase.iOldColumnValues["DOCUMENT_FILE_ID"]);
            //}
            ApplicationWrapper.SetUserInfo();
            return ibusInstitutionDocuments;
        }

        //public void AfterSave()
        //{
        //    try
        //    {
        //        if (iPreviousDocumentFileId != ibusInstitutionDocuments.idoBase.document_file_id)
        //        {
        //            UpdateInstitutionDocumentHistory();
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}

        private void UpdateInstitutionDocumentHistory()
        {
            try
            {
                busInstitutionDocumentsHistory lbusInstitutionDocumentsHistory = new busInstitutionDocumentsHistory();
                lbusInstitutionDocumentsHistory.idoBase.institution_id = ibusInstitutionDocuments.idoBase.institution_id;
                lbusInstitutionDocumentsHistory.idoBase.document_type_value = ibusInstitutionDocuments.idoBase.document_type_value;
                lbusInstitutionDocumentsHistory.idoBase.is_mandatory = ibusInstitutionDocuments.idoBase.is_mandatory;
                lbusInstitutionDocumentsHistory.idoBase.document_file_id = ibusInstitutionDocuments.idoBase.document_file_id;
                lbusInstitutionDocumentsHistory.idoBase.dms_ref_no = ibusInstitutionDocuments.idoBase.dms_ref_no;
                lbusInstitutionDocumentsHistory.idoBase.expiry_date = ibusInstitutionDocuments.idoBase.expiry_date;
                //lbusInstitutionDocumentsHistory.idoBase.is_verified = ibusInstitutionDocuments.idoBase.is_verified;
                //lbusInstitutionDocumentsHistory.idoBase.verified_by = ibusInstitutionDocuments.idoBase.verified_by;
                //lbusInstitutionDocumentsHistory.idoBase.verified_date = ibusInstitutionDocuments.idoBase.verified_date;
                //lbusInstitutionDocumentsHistory.idoBase.reference_id = ibusInstitutionDocuments.idoBase.reference_id;
                lbusInstitutionDocumentsHistory.idoBase.uploaded_date = ibusInstitutionDocuments.idoBase.uploaded_date;
                lbusInstitutionDocumentsHistory.idoBase.document_size = ibusInstitutionDocuments.ientDocumentFile.DocumentSize;
                lbusInstitutionDocumentsHistory.idoBase.document_type = ibusInstitutionDocuments.ientDocumentFile.DocumentType;
                lbusInstitutionDocumentsHistory.idoBase.document_file_name = ibusInstitutionDocuments.ientDocumentFile.DocumentFileName;
                lbusInstitutionDocumentsHistory.userInfo = DBInfo.iDBInfo.iUserInfo;
                blInstitutionDocumentsHistory lblInstitutionDocumentsHistory = new blInstitutionDocumentsHistory(lbusInstitutionDocumentsHistory);
                lblInstitutionDocumentsHistory.SaveInstitutionDocumentHistory();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [DataMember]
        public busInstitutionDocuments ibusInstitutionDocuments { get; private set; }

        public void SaveInstitutionDocument()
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

        public void UploadInstitutionDocument()
        {
            try
            {
                if (ibusInstitutionDocuments?.idoBase != null)
                {
                    //cdoInstitutionDocuments lcdoInstitutionDocuments = dlBase.Select<cdoInstitutionDocuments>(
                    //           new string[] { "DOCUMENT_TYPE_VALUE", "INSTITUTION_ID" }, new string[] { "=", "=" },
                    //           new object[] { ibusInstitutionDocuments.idoBase.document_type_value, ibusInstitutionDocuments.idoBase.institution_id }).FirstOrDefault();
                    //if (lcdoInstitutionDocuments == null)
                    //{
                    //    ibusInstitutionDocuments = new busInstitutionDocuments();
                    //}
                    //else
                    //{
                    //    ibusInstitutionDocuments = new busInstitutionDocuments();
                    //    ibusInstitutionDocuments.idoBase = lcdoInstitutionDocuments;
                    //}
                    if (ibusInstitutionDocuments.idoBase != null)
                    {
                        ibusInstitutionDocuments.idoBase.uploaded_date = DateTime.Now;
                        if (ibusInstitutionDocuments.idoBase.institution_document_id > 0)
                        {
                            if (ibusInstitutionDocuments.ientDocumentFile != null)
                            {
                                ibusInstitutionDocuments.ientDocumentFile = new srvMasterServiceUtility().SaveDocumentFile(ibusInstitutionDocuments.ientDocumentFile);

                                ibusInstitutionDocuments.idoBase.document_file_id = ibusInstitutionDocuments.ientDocumentFile.DocumentFileId;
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

        public void LoadInstitutionDocument()
        {
            try
            {

                if (ibusInstitutionDocuments != null && ibusInstitutionDocuments.idoBase.institution_document_id > 0)
                {
                    Open();

                    if (ibusInstitutionDocuments.ientDocumentFile == null)
                        ibusInstitutionDocuments.ientDocumentFile = new entDocumentFile();
                    if (ibusInstitutionDocuments.idoBase.document_file_id > 0)
                    {
                        ibusInstitutionDocuments.ientDocumentFile = new srvMasterServiceUtility().OpenPortalDocumentFile(ibusInstitutionDocuments.idoBase.document_file_id);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public byte[] ViewInstitutionDocument()
        {
            byte[] lbyte = new byte[0];
            try
            {

                if (ibusInstitutionDocuments != null && ibusInstitutionDocuments.idoBase.institution_document_id > 0)
                {
                    Open();

                    if (ibusInstitutionDocuments.ientDocumentFile == null)
                        ibusInstitutionDocuments.ientDocumentFile = new entDocumentFile();
                    if (ibusInstitutionDocuments.idoBase.document_file_id > 0)
                    {
                        ibusInstitutionDocuments.ientDocumentFile = new srvMasterServiceUtility().OpenPortalDocumentFile(ibusInstitutionDocuments.idoBase.document_file_id);
                        string Base64String = string.Empty;
                        if (ibusInstitutionDocuments.ientDocumentFile != null && ibusInstitutionDocuments.ientDocumentFile.FileContent != null)
                        {
                            Base64String = ibusInstitutionDocuments.ientDocumentFile.FileContent;
                            if (ibusInstitutionDocuments.ientDocumentFile.FileContent.Split(',').Count() >= 2)
                            {
                                Base64String = ibusInstitutionDocuments.ientDocumentFile.FileContent.Split(',')[1];
                            }
                            else
                            {
                                Base64String = ibusInstitutionDocuments.ientDocumentFile.FileContent.Split(',')[0];
                            }
                        }
                        else
                        {
                            Base64String = blDMS.DownloadDocumentFromContentVerse(Convert.ToInt64(ibusInstitutionDocuments.idoBase.dms_ref_no));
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

        internal void LoadInstitutionDocumentFile()
        {
            try
            {
                if (ibusInstitutionDocuments != null && ibusInstitutionDocuments.idoBase.document_file_id > 0)
                {
                    if (ibusInstitutionDocuments.ientDocumentFile == null)
                        ibusInstitutionDocuments.ientDocumentFile = new entDocumentFile();

                    PortalRegistrationLogic lPortalRegistrationLogic = new PortalRegistrationLogic();
                    ibusInstitutionDocuments.ientDocumentFile = lPortalRegistrationLogic.OpenDocumentFile(ibusInstitutionDocuments.idoBase.document_file_id);

                    //ibusInstitutionRegistrationDocument.ientDocumentFile.FileContent = blDMS.DownloadDocumentFromContentVerse(Convert.ToInt64(ibusInstitutionRegistrationDocument.idoBase.dms_ref_no));
                }


            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }


        public void CheckIfInstitutionTinNumberAlreadyExists()
        {
            try
            {
                string query = @"Select * from APP_INSTITUTION_DOCUMENTS  Ad with(nolock)
                          left join APP_INSTITUTION aa on AA.INSTITUTION_ID=Ad.INSTITUTION_ID 
                             where DOCUMENT_TYPE_VALUE='TINLT'and aa.STATUS_VALUE='ACTIV'and DOCUMENT_REF_NO = @DOCUMENT_REF_NO";


                busInstitutionDocuments lcdoInstitutionDocuments = dlBase.Select<busInstitutionDocuments>(
                    query,
                    new string[] { "@DOCUMENT_REF_NO" },
                    new object[] { ibusInstitutionDocuments.idoBase.document_ref_no }
                ).FirstOrDefault();

                if (lcdoInstitutionDocuments != null && lcdoInstitutionDocuments.idoBase.institution_document_id > 0)
                {
                    if (lcdoInstitutionDocuments.idoBase != null && lcdoInstitutionDocuments.idoBase.expiry_date != null)
                    {
                        DateTime expiryDate = Convert.ToDateTime(lcdoInstitutionDocuments.idoBase.expiry_date);

                        if (expiryDate <= DateTime.Now) // If expiry date is today or yesterday
                        {
                            if (ibusInstitutionDocuments.errorMsgList == null)
                                ibusInstitutionDocuments.errorMsgList = new List<uMessage>();
                            uMessage luMessage = new uMessage();
                            luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1522); // Entered TIN already used by another Agent.
                            luMessage.errorMsgType = messageType.Error;
                            ibusInstitutionDocuments.errorMsgList.Add(luMessage);
                        }
                    }
                    else
                    {
                        if (ibusInstitutionDocuments.errorMsgList == null)
                            ibusInstitutionDocuments.errorMsgList = new List<uMessage>();
                        uMessage luMessage = new uMessage();
                        luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1522); // Entered TIN already used by another Agent.
                        luMessage.errorMsgType = messageType.Error;
                        ibusInstitutionDocuments.errorMsgList.Add(luMessage);
                    }



                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
        public void SendMailForInstitutionForgetReferenceNUmber(string BRR_No, string TIN_NO, string Email_id)
        {
            busInstitutionDocuments lbusInstitutionDocuments = new busInstitutionDocuments();
            try
            {

                if (BRR_No != null && TIN_NO != null && Email_id != null)
                {
                    string query = @"Select top 1 * from APP_INSTITUTION_DOCUMENTS WITH(NOLOCK) where DOCUMENT_TYPE_VALUE=@DOCUMENT_TYPE_VALUE 
and DOCUMENT_REF_NO = @DOCUMENT_REF_NO order by  institution_document_id desc";

                    cdoInstitutionDocuments lcdoInstitutionDocuments =
                        dlBase.Select<cdoInstitutionDocuments>(query, new string[] { "@DOCUMENT_REF_NO", "@DOCUMENT_TYPE_VALUE" }, new object[] { BRR_No, "BURGN" }).FirstOrDefault();
                    cdoInstitutionDocuments lcdoInstitutionDocuments1 =
                        dlBase.Select<cdoInstitutionDocuments>(query, new string[] { "@DOCUMENT_REF_NO", "@DOCUMENT_TYPE_VALUE" }, new object[] { TIN_NO, "TINLT" }).FirstOrDefault();
                    cdoInstitutionContacts lcdoInstitutionContacts =
                        dlBase.Select<cdoInstitutionContacts>(new string[]
                   { "CONTACT_MAIL_ID" }, new string[] { "=" }, new object[]
                  { Email_id }).FirstOrDefault();

                    if (lcdoInstitutionDocuments == null)
                    {
                        //if (ibusInstitutionDocuments.errorMsgList == null)
                        ibusInstitutionDocuments.errorMsgList ??= new List<uMessage>();
                        uMessage luMessage = new uMessage();
                        luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1526); // please enter valid buisness registation nmber // wrong message number 
                        luMessage.errorMsgType = messageType.Error;
                        ibusInstitutionDocuments.errorMsgList.Add(luMessage);
                    }
                    else if (lcdoInstitutionDocuments1 == null)
                    {
                        //if (ibusInstitutionDocuments.errorMsgList == null)
                        ibusInstitutionDocuments.errorMsgList ??= new List<uMessage>();
                        uMessage luMessage = new uMessage();
                        luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1527); // please enter valid tin number // wrong message number 
                        luMessage.errorMsgType = messageType.Error;
                        ibusInstitutionDocuments.errorMsgList.Add(luMessage);
                    }
                    else if (lcdoInstitutionDocuments != null && lcdoInstitutionDocuments != null)
                    {
                        if (lcdoInstitutionContacts != null)
                        {

                            if (lcdoInstitutionDocuments.institution_id == lcdoInstitutionContacts.institution_id && lcdoInstitutionContacts.institution_id == lcdoInstitutionDocuments1.institution_id)
                            {
                                if (lcdoInstitutionDocuments.institution_id != null && lcdoInstitutionDocuments1.institution_id != null && lcdoInstitutionDocuments.institution_id == lcdoInstitutionDocuments1.institution_id)
                                {

                                    SendMailForInstitutionForgetReferenceNUmber(lcdoInstitutionDocuments, lcdoInstitutionContacts);
                                }
                            }
                        }
                        else
                        {
                            ibusInstitutionDocuments.errorMsgList ??= new List<uMessage>();
                            uMessage luMessage = new uMessage();
                            luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(3011);
                            luMessage.errorMsgType = messageType.Error;
                            ibusInstitutionDocuments.errorMsgList.Add(luMessage);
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
        private void SendMailForInstitutionForgetReferenceNUmber(cdoInstitutionDocuments acdoInstitutionDocuments, cdoInstitutionContacts acdoInstitutionContacts)
        {
            try
            {
                cdoInstitution lcdoInstitution = dlBase.Select<cdoInstitution>(new string[] { "Institution_ID" }, new string[] { "=" }, new object[] { acdoInstitutionDocuments.institution_id }).FirstOrDefault();
                // GenerateOTPAndSaveinAgentContact();
                List<string> attachme = new List<string>();
                string email_id = string.Empty;
                string CCemail_id = string.Empty;
                ibusInstitutionDocuments.idoBase = acdoInstitutionDocuments;
                if (ibusInstitutionDocuments != null && ibusInstitutionDocuments.idoBase != null)
                {
                    CCemail_id = lcdoInstitution.email_id;
                    email_id = acdoInstitutionContacts.contact_mail_id;
                    Galaxy.Common.UserInfo aUserInfo = ApplicationWrapper.SetStaticUserInfo();
                    List<string> paramerters = GetParametersForEmailToInstitutionForgetReferenceNUmber(acdoInstitutionDocuments, acdoInstitutionContacts);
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
        private List<string> GetParametersForEmailToInstitutionForgetReferenceNUmber(cdoInstitutionDocuments acdoInstitutionDocuments, cdoInstitutionContacts acdoInstitutionContacts)
        {
            List<string> lstparamerters = new List<string>();
            try
            {
                cdoInstitution lcdoInstitution = dlBase.Select<cdoInstitution>(new string[] { "Institution_ID" }, new string[] { "=" }, new object[] { acdoInstitutionDocuments.institution_id }).FirstOrDefault();
                if (acdoInstitutionDocuments != null && acdoInstitutionContacts != null)
                {
                    lstparamerters.Add(acdoInstitutionContacts.contact_first_name + " " + acdoInstitutionContacts.contact_sur_name);
                    lstparamerters.Add(lcdoInstitution.institution_no);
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

        public void CheckIfInstitutionBRNNumberAlreadyExists()
        {
            try
            {
                string query = @"Select * from APP_INSTITUTION_DOCUMENTS  Ad with(nolock)
                          left join APP_INSTITUTION aa on AA.INSTITUTION_ID=Ad.INSTITUTION_ID 
                             where DOCUMENT_TYPE_VALUE='BURGN'and aa.STATUS_VALUE='ACTIV'and DOCUMENT_REF_NO = @DOCUMENT_REF_NO";


                busInstitutionDocuments lcdoInstitutionDocuments = dlBase.Select<busInstitutionDocuments>(
                    query,
                    new string[] { "@DOCUMENT_REF_NO" },
                    new object[] { ibusInstitutionDocuments.idoBase.document_ref_no }
                ).FirstOrDefault();

                if (lcdoInstitutionDocuments != null && lcdoInstitutionDocuments.idoBase.institution_document_id > 0)
                {
                    if (lcdoInstitutionDocuments.idoBase != null && lcdoInstitutionDocuments.idoBase.expiry_date != null)
                    {
                        DateTime expiryDate = Convert.ToDateTime(lcdoInstitutionDocuments.idoBase.expiry_date);

                        if (expiryDate <= DateTime.Now) // If expiry date is today or yesterday
                        {
                            if (ibusInstitutionDocuments.errorMsgList == null)
                                ibusInstitutionDocuments.errorMsgList = new List<uMessage>();
                            uMessage luMessage = new uMessage();
                            luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1532); // Entered TIN already used by another Agent.
                            luMessage.errorMsgType = messageType.Error;
                            ibusInstitutionDocuments.errorMsgList.Add(luMessage);
                        }
                    }
                    else
                    {
                        if (ibusInstitutionDocuments.errorMsgList == null)
                            ibusInstitutionDocuments.errorMsgList = new List<uMessage>();
                        uMessage luMessage = new uMessage();
                        luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1532); // Entered TIN already used by another Agent.
                        luMessage.errorMsgType = messageType.Error;
                        ibusInstitutionDocuments.errorMsgList.Add(luMessage);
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
