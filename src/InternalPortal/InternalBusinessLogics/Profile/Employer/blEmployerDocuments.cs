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
    public class blEmployerDocuments : blBase
    {
        public blEmployerDocuments(busEmployerDocuments abusEmployerDocuments) : base(abusEmployerDocuments)
        {
            ibusEmployerDocuments = abusEmployerDocuments;
            iDLBase = new dlBase(abusEmployerDocuments.idoBase);
        }

        [DataMember]
        public busEmployerDocuments ibusEmployerDocuments { get; private set; }
        public long iPreviousDocumentFileId;

        public override busBase BeforeSave()
        {
            base.BeforeSave();
            if (ibusEmployerDocuments.idoBase.iOldColumnValues != null && ibusEmployerDocuments.idoBase.iOldColumnValues.Count > 0)
            {
                iPreviousDocumentFileId = Convert.ToInt64(ibusEmployerDocuments.idoBase.iOldColumnValues["DOCUMENT_FILE_ID"]);
            }
            ApplicationWrapper.SetUserInfo();
            return ibusEmployerDocuments;
        }


        public void AfterSave()
        {
            try
            {
                if (iPreviousDocumentFileId != ibusEmployerDocuments.idoBase.document_file_id)
                {
                    UpdateEmployerDocumentHistory();
                }
               
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void UpdateEmployerDocumentHistory()
        {
            try
            {
                busEmployerDocumentsHistory lbusEmployerDocumentsHistory = new busEmployerDocumentsHistory();
                lbusEmployerDocumentsHistory.idoBase.employer_id =ibusEmployerDocuments.idoBase.employer_id;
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
                blEmployerDocumentsHistory lblEmployerDocumentsHistory = new blEmployerDocumentsHistory(lbusEmployerDocumentsHistory);
                lblEmployerDocumentsHistory.SaveEmployerDocumentHistory();
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }

        
        public void SaveEmployerDocument()
        {
            try
            {
                if (ibusEmployerDocuments?.idoBase != null)
                {
                    Save();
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
                        ibusEmployerDocuments.ientDocumentFile = new srvMasterServiceUtility().OpenDocumentFile(ibusEmployerDocuments.idoBase.document_file_id);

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

        public void LoadEmployerDocumentFile()
        {
            try
            {
                if (ibusEmployerDocuments != null && ibusEmployerDocuments.idoBase.document_file_id >0)
                {
                    if (ibusEmployerDocuments.ientDocumentFile == null)
                        ibusEmployerDocuments.ientDocumentFile = new entDocumentFile();

                    InternalServiceLogic lInternalServiceLogic = new InternalServiceLogic();
                    ibusEmployerDocuments.ientDocumentFile = lInternalServiceLogic.OpenDocumentFile(ibusEmployerDocuments.idoBase.document_file_id);

                    //ibusEmployerRegistrationDocument.ientDocumentFile.FileContent = blDMS.DownloadDocumentFromContentVerse(Convert.ToInt64(ibusEmployerRegistrationDocument.idoBase.dms_ref_no));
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
