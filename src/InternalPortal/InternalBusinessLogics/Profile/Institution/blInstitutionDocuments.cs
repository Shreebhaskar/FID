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
    public class blInstitutionDocuments : blBase
    {
        public blInstitutionDocuments(busInstitutionDocuments abusInstitutionDocuments) : base(abusInstitutionDocuments)
        {
            ibusInstitutionDocuments = abusInstitutionDocuments;
            iDLBase = new dlBase(abusInstitutionDocuments.idoBase);
        }

        [DataMember]
        public busInstitutionDocuments ibusInstitutionDocuments { get; private set; }
        public long iPreviousDocumentFileId;

        public override busBase BeforeSave()
        {
            base.BeforeSave();
            if (ibusInstitutionDocuments.idoBase.iOldColumnValues != null && ibusInstitutionDocuments.idoBase.iOldColumnValues.Count > 0)
            {
                iPreviousDocumentFileId = Convert.ToInt64(ibusInstitutionDocuments.idoBase.iOldColumnValues["DOCUMENT_FILE_ID"]);
            }
            ApplicationWrapper.SetUserInfo();
            return ibusInstitutionDocuments;
        }


        public void AfterSave()
        {
            try
            {
                if (iPreviousDocumentFileId != ibusInstitutionDocuments.idoBase.document_file_id)
                {
                    UpdateInstitutionDocumentHistory();
                }
               
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void UpdateInstitutionDocumentHistory()
        {
            try
            {
                busInstitutionDocumentsHistory lbusInstitutionDocumentsHistory = new busInstitutionDocumentsHistory();
                lbusInstitutionDocumentsHistory.idoBase.institution_id =ibusInstitutionDocuments.idoBase.institution_id;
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
                blInstitutionDocumentsHistory lblInstitutionDocumentsHistory = new blInstitutionDocumentsHistory(lbusInstitutionDocumentsHistory);
                lblInstitutionDocumentsHistory.SaveInstitutionDocumentHistory();
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }

        
        public void SaveInstitutionDocument()
        {
            try
            {
                if (ibusInstitutionDocuments?.idoBase != null)
                {
                    Save();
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
                        ibusInstitutionDocuments.ientDocumentFile = new srvMasterServiceUtility().OpenDocumentFile(ibusInstitutionDocuments.idoBase.document_file_id);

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

        public void LoadInstitutionDocumentFile()
        {
            try
            {
                if (ibusInstitutionDocuments != null && ibusInstitutionDocuments.idoBase.document_file_id >0)
                {
                    if (ibusInstitutionDocuments.ientDocumentFile == null)
                        ibusInstitutionDocuments.ientDocumentFile = new entDocumentFile();

                    InternalServiceLogic lInternalServiceLogic = new InternalServiceLogic();
                    ibusInstitutionDocuments.ientDocumentFile = lInternalServiceLogic.OpenDocumentFile(ibusInstitutionDocuments.idoBase.document_file_id);

                    //ibusInstitutionRegistrationDocument.ientDocumentFile.FileContent = blDMS.DownloadDocumentFromContentVerse(Convert.ToInt64(ibusInstitutionRegistrationDocument.idoBase.dms_ref_no));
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
