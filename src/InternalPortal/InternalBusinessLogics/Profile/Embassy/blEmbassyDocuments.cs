using ApplicationObjects;
using ApplicationServiceUtility;
using ApplicationUtility;
using DMSRestAPIIntegration;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using InternalServiceLogics;
using Master.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;

namespace InternalBusinessLogics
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

        [DataMember]
        public busEmbassyDocuments ibusEmbassyDocuments { get; private set; }
        public long iPreviousDocumentFileId;

        public override busBase BeforeSave()
        {
            base.BeforeSave();
            if (ibusEmbassyDocuments.idoBase.iOldColumnValues != null && ibusEmbassyDocuments.idoBase.iOldColumnValues.Count > 0)
            {
                iPreviousDocumentFileId = Convert.ToInt64(ibusEmbassyDocuments.idoBase.iOldColumnValues["DOCUMENT_FILE_ID"]);
            }
            ApplicationWrapper.SetUserInfo();
            return ibusEmbassyDocuments;
        }


        public void AfterSave()
        {
            try
            {
                if (iPreviousDocumentFileId != ibusEmbassyDocuments.idoBase.document_file_id)
                {
                    UpdateEmbassyDocumentHistory();
                }
               
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void UpdateEmbassyDocumentHistory()
        {
            try
            {
                busEmbassyDocumentsHistory lbusEmbassyDocumentsHistory = new busEmbassyDocumentsHistory();
                lbusEmbassyDocumentsHistory.idoBase.embassy_id =ibusEmbassyDocuments.idoBase.embassy_id;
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
                blEmbassyDocumentsHistory lblEmbassyDocumentsHistory = new blEmbassyDocumentsHistory(lbusEmbassyDocumentsHistory);
                lblEmbassyDocumentsHistory.SaveEmbassyDocumentHistory();
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }

        
        public void SaveEmbassyDocument()
        {
            try
            {
                if (ibusEmbassyDocuments?.idoBase != null)
                {
                    Save();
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
                        ibusEmbassyDocuments.ientDocumentFile = new srvMasterServiceUtility().OpenDocumentFile(ibusEmbassyDocuments.idoBase.document_file_id);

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

        public void LoadEmbassyDocumentFile()
        {
            try
            {
                if (ibusEmbassyDocuments != null && ibusEmbassyDocuments.idoBase.document_file_id >0)
                {
                    if (ibusEmbassyDocuments.ientDocumentFile == null)
                        ibusEmbassyDocuments.ientDocumentFile = new entDocumentFile();

                    InternalServiceLogic lInternalServiceLogic = new InternalServiceLogic();
                    ibusEmbassyDocuments.ientDocumentFile = lInternalServiceLogic.OpenDocumentFile(ibusEmbassyDocuments.idoBase.document_file_id);

                    //ibusEmbassyRegistrationDocument.ientDocumentFile.FileContent = blDMS.DownloadDocumentFromContentVerse(Convert.ToInt64(ibusEmbassyRegistrationDocument.idoBase.dms_ref_no));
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
