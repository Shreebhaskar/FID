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
    public class blEmployerDocuments : blBase
    {
        public blEmployerDocuments(busEmployerDocuments abusEmployerDocuments) : base(abusEmployerDocuments)
        {
            ibusEmployerDocuments = abusEmployerDocuments;
            iDLBase = new dlBase(abusEmployerDocuments.idoBase);
        }


        public long iPreviousDocumentFileId;
        public override busBase BeforeSave()
        {

            //base.BeforeSave();
            //if (ibusEmployerDocuments.idoBase.iOldColumnValues != null && ibusEmployerDocuments.idoBase.iOldColumnValues.Count > 0)
            //{
            //    iPreviousDocumentFileId = Convert.ToInt64(ibusEmployerDocuments.idoBase.iOldColumnValues["DOCUMENT_FILE_ID"]);
            //}
            ApplicationWrapper.SetUserInfo();
            return ibusEmployerDocuments;
        }

        //public void AfterSave()
        //{
        //    try
        //    {
        //        if (iPreviousDocumentFileId != ibusEmployerDocuments.idoBase.document_file_id)
        //        {
        //            UpdateEmployerDocumentHistory();
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}

        private void UpdateEmployerDocumentHistory()
        {
            try
            {
                busEmployerDocumentsHistory lbusEmployerDocumentsHistory = new busEmployerDocumentsHistory();
                lbusEmployerDocumentsHistory.idoBase.employer_id = ibusEmployerDocuments.idoBase.employer_id;
                lbusEmployerDocumentsHistory.idoBase.document_type_value = ibusEmployerDocuments.idoBase.document_type_value;
                lbusEmployerDocumentsHistory.idoBase.is_mandatory = ibusEmployerDocuments.idoBase.is_mandatory;
                lbusEmployerDocumentsHistory.idoBase.document_file_id = ibusEmployerDocuments.idoBase.document_file_id;
                lbusEmployerDocumentsHistory.idoBase.dms_ref_no = ibusEmployerDocuments.idoBase.dms_ref_no;
                lbusEmployerDocumentsHistory.idoBase.expiry_date = ibusEmployerDocuments.idoBase.expiry_date;
                //lbusEmployerDocumentsHistory.idoBase.is_verified = ibusEmployerDocuments.idoBase.is_verified;
                //lbusEmployerDocumentsHistory.idoBase.verified_by = ibusEmployerDocuments.idoBase.verified_by;
                //lbusEmployerDocumentsHistory.idoBase.verified_date = ibusEmployerDocuments.idoBase.verified_date;
                //lbusEmployerDocumentsHistory.idoBase.reference_id = ibusEmployerDocuments.idoBase.reference_id;
                lbusEmployerDocumentsHistory.idoBase.uploaded_date = ibusEmployerDocuments.idoBase.uploaded_date;
                lbusEmployerDocumentsHistory.idoBase.document_size = ibusEmployerDocuments.ientDocumentFile.DocumentSize;
                lbusEmployerDocumentsHistory.idoBase.document_type = ibusEmployerDocuments.ientDocumentFile.DocumentType;
                lbusEmployerDocumentsHistory.idoBase.document_file_name = ibusEmployerDocuments.ientDocumentFile.DocumentFileName;
                lbusEmployerDocumentsHistory.userInfo = DBInfo.iDBInfo.iUserInfo;
                blEmployerDocumentsHistory lblEmployerDocumentsHistory = new blEmployerDocumentsHistory(lbusEmployerDocumentsHistory);
                lblEmployerDocumentsHistory.SaveEmployerDocumentHistory();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        [DataMember]
        public busEmployerDocuments ibusEmployerDocuments { get; private set; }

        public void SaveEmployerDocument()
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

        public void UploadEmployerDocument()
        {
            try
            {
                if (ibusEmployerDocuments?.idoBase != null)
                {
                    //cdoEmployerDocuments lcdoEmployerDocuments = dlBase.Select<cdoEmployerDocuments>(
                    //           new string[] { "DOCUMENT_TYPE_VALUE", "EMPLOYER_ID" }, new string[] { "=", "=" },
                    //           new object[] { ibusEmployerDocuments.idoBase.document_type_value, ibusEmployerDocuments.idoBase.employer_id }).FirstOrDefault();
                    //if (lcdoEmployerDocuments == null)
                    //{
                    //    ibusEmployerDocuments = new busEmployerDocuments();
                    //}
                    //else
                    //{
                    //    ibusEmployerDocuments = new busEmployerDocuments();
                    //    ibusEmployerDocuments.idoBase = lcdoEmployerDocuments;
                    //}
                    if (ibusEmployerDocuments.idoBase != null)
                    {
                        ibusEmployerDocuments.idoBase.uploaded_date = DateTime.Now;
                        if (ibusEmployerDocuments.idoBase.employer_document_id > 0)
                        {
                            if (ibusEmployerDocuments.ientDocumentFile != null)
                            {
                                ibusEmployerDocuments.ientDocumentFile = new srvMasterServiceUtility().SaveDocumentFile(ibusEmployerDocuments.ientDocumentFile);

                                ibusEmployerDocuments.idoBase.document_file_id = ibusEmployerDocuments.ientDocumentFile.DocumentFileId;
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

        public void LoadEmployerDocument()
        {
            try
            {

                if (ibusEmployerDocuments != null && ibusEmployerDocuments.idoBase.employer_document_id > 0)
                {
                    Open();

                    if (ibusEmployerDocuments.ientDocumentFile == null)
                        ibusEmployerDocuments.ientDocumentFile = new entDocumentFile();
                    if (ibusEmployerDocuments.idoBase.document_file_id > 0)
                    {
                        ibusEmployerDocuments.ientDocumentFile = new srvMasterServiceUtility().OpenPortalDocumentFile(ibusEmployerDocuments.idoBase.document_file_id);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public byte[] ViewEmployerDocument()
        {
            byte[] lbyte = new byte[0];
            try
            {

                if (ibusEmployerDocuments != null && ibusEmployerDocuments.idoBase.employer_document_id > 0)
                {
                    Open();

                    if (ibusEmployerDocuments.ientDocumentFile == null)
                        ibusEmployerDocuments.ientDocumentFile = new entDocumentFile();
                    if (ibusEmployerDocuments.idoBase.document_file_id > 0)
                    {
                        ibusEmployerDocuments.ientDocumentFile = new srvMasterServiceUtility().OpenPortalDocumentFile(ibusEmployerDocuments.idoBase.document_file_id);
                        string Base64String = string.Empty;
                        if (ibusEmployerDocuments.ientDocumentFile != null && ibusEmployerDocuments.ientDocumentFile.FileContent != null)
                        {
                            Base64String = ibusEmployerDocuments.ientDocumentFile.FileContent;
                            if (ibusEmployerDocuments.ientDocumentFile.FileContent.Split(',').Count() >= 2)
                            {
                                Base64String = ibusEmployerDocuments.ientDocumentFile.FileContent.Split(',')[1];
                            }
                            else
                            {
                                Base64String = ibusEmployerDocuments.ientDocumentFile.FileContent.Split(',')[0];
                            }
                        }
                        else
                        {
                            Base64String = blDMS.DownloadDocumentFromContentVerse(Convert.ToInt64(ibusEmployerDocuments.idoBase.dms_ref_no));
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

        internal void LoadEmployerDocumentFile()
        {
            try
            {
                if (ibusEmployerDocuments != null && ibusEmployerDocuments.idoBase.document_file_id > 0)
                {
                    if (ibusEmployerDocuments.ientDocumentFile == null)
                        ibusEmployerDocuments.ientDocumentFile = new entDocumentFile();

                    PortalRegistrationLogic lPortalRegistrationLogic = new PortalRegistrationLogic();
                    ibusEmployerDocuments.ientDocumentFile = lPortalRegistrationLogic.OpenDocumentFile(ibusEmployerDocuments.idoBase.document_file_id);

                    //ibusEmployerRegistrationDocument.ientDocumentFile.FileContent = blDMS.DownloadDocumentFromContentVerse(Convert.ToInt64(ibusEmployerRegistrationDocument.idoBase.dms_ref_no));
                }


            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }


        public void CheckIfEmployerTinNumberAlreadyExists()
        {
            try
            {
                string query = @"Select * from APP_EMPLOYER_DOCUMENTS  Ad with(nolock)
                          left join APP_EMPLOYER aa on AA.EMPLOYER_ID=Ad.EMPLOYER_ID 
                             where DOCUMENT_TYPE_VALUE='TINLT'and aa.STATUS_VALUE='ACTIV'and DOCUMENT_REF_NO = @DOCUMENT_REF_NO";


                busEmployerDocuments lcdoEmployerDocuments = dlBase.Select<busEmployerDocuments>(
                    query,
                    new string[] { "@DOCUMENT_REF_NO" },
                    new object[] { ibusEmployerDocuments.idoBase.document_ref_no }
                ).FirstOrDefault();

                if (lcdoEmployerDocuments != null && lcdoEmployerDocuments.idoBase.employer_document_id > 0)
                {
                    //if (lcdoEmployerDocuments.idoBase != null && lcdoEmployerDocuments.idoBase.expiry_date != null)
                    //{
                    //    DateTime expiryDate = Convert.ToDateTime(lcdoEmployerDocuments.idoBase.expiry_date);

                    //    if (expiryDate <= DateTime.Now) // If expiry date is today or yesterday
                    //    {
                    //        if (ibusEmployerDocuments.errorMsgList == null)
                    //            ibusEmployerDocuments.errorMsgList = new List<uMessage>();
                    //        uMessage luMessage = new uMessage();
                    //        luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1522); // Entered TIN already used by another Agent.
                    //        luMessage.errorMsgType = messageType.Error;
                    //        ibusEmployerDocuments.errorMsgList.Add(luMessage);
                    //    }
                    //}
                    //else
                    //{
                        if (ibusEmployerDocuments.errorMsgList == null)
                            ibusEmployerDocuments.errorMsgList = new List<uMessage>();
                        uMessage luMessage = new uMessage();
                        luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1522); // Entered TIN already used by another Agent.
                        luMessage.errorMsgType = messageType.Error;
                        ibusEmployerDocuments.errorMsgList.Add(luMessage);
                    //}



                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
        public void SendMailForEmployerForgetReferenceNUmber(string BRR_No, string TIN_NO, string Email_id)
        {
            busEmployerDocuments lbusEmployerDocuments = new busEmployerDocuments();
            try
            {

                if (BRR_No != null && TIN_NO != null && Email_id != null)
                {
                    string query = @"Select top 1 * from APP_EMPLOYER_DOCUMENTS WITH(NOLOCK) where DOCUMENT_TYPE_VALUE=@DOCUMENT_TYPE_VALUE  and DOCUMENT_REF_NO = @DOCUMENT_REF_NO order by  employer_document_id desc";

                    cdoEmployerDocuments lcdoEmployerDocuments = dlBase.Select<cdoEmployerDocuments>(query, new string[] { "@DOCUMENT_REF_NO", "@DOCUMENT_TYPE_VALUE" }, new object[] { BRR_No, "BURGN" }).FirstOrDefault();
                    cdoEmployerDocuments lcdoEmployerDocuments1 = dlBase.Select<cdoEmployerDocuments>(query, new string[] { "@DOCUMENT_REF_NO", "@DOCUMENT_TYPE_VALUE" }, new object[] { TIN_NO, "TINLT" }).FirstOrDefault();
                    cdoEmployerContacts lcdoEmployerContacts = dlBase.Select<cdoEmployerContacts>(new string[]
                   { "CONTACT_MAIL_ID" }, new string[] { "=" }, new object[]
                  { Email_id }).FirstOrDefault();

                    if (lcdoEmployerDocuments == null)
                    {
                        //if (ibusEmployerDocuments.errorMsgList == null)
                        ibusEmployerDocuments.errorMsgList ??= new List<uMessage>();
                        uMessage luMessage = new uMessage();
                        luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1526); // please enter valid buisness registation nmber // wrong message number 
                        luMessage.errorMsgType = messageType.Error;
                        ibusEmployerDocuments.errorMsgList.Add(luMessage);
                    }
                    else if (lcdoEmployerDocuments1 == null)
                    {
                        //if (ibusEmployerDocuments.errorMsgList == null)
                        ibusEmployerDocuments.errorMsgList ??= new List<uMessage>();
                        uMessage luMessage = new uMessage();
                        luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1527); // please enter valid tin number // wrong message number 
                        luMessage.errorMsgType = messageType.Error;
                        ibusEmployerDocuments.errorMsgList.Add(luMessage);
                    }
                    else if (lcdoEmployerDocuments != null && lcdoEmployerDocuments != null)
                    {
                        if (lcdoEmployerContacts != null)
                        {

                            if (lcdoEmployerDocuments.employer_id == lcdoEmployerContacts.employer_id && lcdoEmployerContacts.employer_id == lcdoEmployerDocuments1.employer_id)
                            {
                                if (lcdoEmployerDocuments.employer_id != null && lcdoEmployerDocuments1.employer_id != null && lcdoEmployerDocuments.employer_id == lcdoEmployerDocuments1.employer_id)
                                {

                                    SendMailForEmployerForgetReferenceNUmber(lcdoEmployerDocuments, lcdoEmployerContacts);
                                }
                            }
                        }
                        else
                        {
                            uMessage luMessage = new uMessage();
                            luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(3011);
                            luMessage.errorMsgType = messageType.Error;
                            ibusEmployerDocuments.errorMsgList.Add(luMessage);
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
        private void SendMailForEmployerForgetReferenceNUmber(cdoEmployerDocuments acdoEmployerDocuments, cdoEmployerContacts acdoEmployerContacts)
        {
            try
            {
                cdoEmployer lcdoEmployer = dlBase.Select<cdoEmployer>(new string[] { "Employer_ID" }, new string[] { "=" }, new object[] { acdoEmployerDocuments.employer_id }).FirstOrDefault();
                // GenerateOTPAndSaveinAgentContact();
                List<string> attachme = new List<string>();
                string email_id = string.Empty;
                string CCemail_id = string.Empty;
                ibusEmployerDocuments.idoBase = acdoEmployerDocuments;
                if (ibusEmployerDocuments != null && ibusEmployerDocuments.idoBase != null)
                {
                    CCemail_id = lcdoEmployer.email_id;
                    email_id = acdoEmployerContacts.contact_mail_id;
                    Galaxy.Common.UserInfo aUserInfo = ApplicationWrapper.SetStaticUserInfo();
                    List<string> paramerters = GetParametersForEmailToEmployerForgetReferenceNUmber(acdoEmployerDocuments, acdoEmployerContacts);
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
        private List<string> GetParametersForEmailToEmployerForgetReferenceNUmber(cdoEmployerDocuments acdoEmployerDocuments, cdoEmployerContacts acdoEmployerContacts)
        {
            List<string> lstparamerters = new List<string>();
            try
            {
                cdoEmployer lcdoEmployer = dlBase.Select<cdoEmployer>(new string[] { "Employer_ID" }, new string[] { "=" }, new object[] { acdoEmployerDocuments.employer_id }).FirstOrDefault();
                if (acdoEmployerDocuments != null && acdoEmployerContacts != null)
                {
                    lstparamerters.Add(acdoEmployerContacts.contact_first_name + " " + acdoEmployerContacts.contact_sur_name);
                    lstparamerters.Add(lcdoEmployer.employer_no);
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

        public void CheckIfEmployerBRNNumberAlreadyExists()
        {
            try
            {
                string query = @"Select * from APP_EMPLOYER_DOCUMENTS  Ad with(nolock)
                          left join APP_EMPLOYER aa on AA.EMPLOYER_ID=Ad.EMPLOYER_ID 
                             where DOCUMENT_TYPE_VALUE='BURGN'and aa.STATUS_VALUE='ACTIV'and DOCUMENT_REF_NO = @DOCUMENT_REF_NO";


                busEmployerDocuments lcdoEmployerDocuments = dlBase.Select<busEmployerDocuments>(
                    query,
                    new string[] { "@DOCUMENT_REF_NO" },
                    new object[] { ibusEmployerDocuments.idoBase.document_ref_no }
                ).FirstOrDefault();

                if (lcdoEmployerDocuments != null && lcdoEmployerDocuments.idoBase.employer_document_id > 0)
                {
                    //if (lcdoEmployerDocuments.idoBase != null && lcdoEmployerDocuments.idoBase.expiry_date != null)
                    //{
                    //    DateTime expiryDate = Convert.ToDateTime(lcdoEmployerDocuments.idoBase.expiry_date);

                    //    if (expiryDate <= DateTime.Now) // If expiry date is today or yesterday
                    //    {
                    //        if (ibusEmployerDocuments.errorMsgList == null)
                    //            ibusEmployerDocuments.errorMsgList = new List<uMessage>();
                    //        uMessage luMessage = new uMessage();
                    //        luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1532); // Entered TIN already used by another Agent.
                    //        luMessage.errorMsgType = messageType.Error;
                    //        ibusEmployerDocuments.errorMsgList.Add(luMessage);
                    //    }
                    //}
                    //else
                    //{
                        if (ibusEmployerDocuments.errorMsgList == null)
                            ibusEmployerDocuments.errorMsgList = new List<uMessage>();
                        uMessage luMessage = new uMessage();
                        luMessage.errorMsg = AdminWrapper.GetMessageBasedOnMessageNo(1532); // Entered TIN already used by another Agent.
                        luMessage.errorMsgType = messageType.Error;
                        ibusEmployerDocuments.errorMsgList.Add(luMessage);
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
