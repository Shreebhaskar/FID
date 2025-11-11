using AdminUtility;
using ApplicationConstants;
using ApplicationObjects;
using DMSRestAPIIntegration;
using ExternalServiceLogics;
using Galaxy.BaseObjectLogics;
using Galaxy.Common;
using Galaxy.DBUtility;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace InternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blAppealApplicationDocuments : blBase
    {
        public string FileContent { get; set; }
        public long FolderId { get; set; }

        public blAppealApplicationDocuments(busAppealApplicationDocuments abusAppealApplicationDocuments) : base(abusAppealApplicationDocuments)
        {
            ibusAppealApplicationDocuments = abusAppealApplicationDocuments;
            iDLBase = new dlBase(abusAppealApplicationDocuments.idoBase);
        }

        [DataMember]
        public busAppealApplicationDocuments ibusAppealApplicationDocuments { get; private set; }

        internal void UploadDocument()
        {
            try
            {
                if (ibusAppealApplicationDocuments != null && ibusAppealApplicationDocuments.idoBase != null && ibusAppealApplicationDocuments.idoBase.appeal_application_id > 0)
                {
                    busAppealApplicationDocuments lbusAppealApplicationDocuments = ValidateAlreadyDocumentUploadedornot();
                    if (lbusAppealApplicationDocuments == null || lbusAppealApplicationDocuments.idoBase.app_appeal_application_documents_id == 0)
                    {
                        //FolderId = ibusAppealApplicationDocuments.idoBase.DMSFolderID;
                        ibusAppealApplicationDocuments.idoBase.document_type_id = EmployerRegistrationConstants.EmployerRegistration.document_type_id;
                        //ibusAppealApplicationDocuments.idoBase.is_verified = MasterConstants.NoConst;
                        ibusAppealApplicationDocuments.idoBase.uploaded_date = DateTime.Now;
                        Save();

                        if (ibusAppealApplicationDocuments.idoBase.app_appeal_application_documents_id > 0)
                        {
                            if (ibusAppealApplicationDocuments.ientDocumentFile != null)
                            {
                                ibusAppealApplicationDocuments.ientDocumentFile.ReferenceTypeId = MasterConstants.ReferenceType.ReferenceType_id;
                                ibusAppealApplicationDocuments.ientDocumentFile.ReferenceTypeValue = MasterConstants.ReferenceType.Employer_Registration;
                                FileContent = ibusAppealApplicationDocuments.ientDocumentFile.FileContent;
                                ibusAppealApplicationDocuments.ientDocumentFile.FileContent = string.Empty;
                                PortalRegistrationLogic lExternalServiceLogics = new PortalRegistrationLogic();
                                ibusAppealApplicationDocuments.ientDocumentFile = lExternalServiceLogics.SaveDocumentFile(ibusAppealApplicationDocuments.ientDocumentFile);

                                if (ibusAppealApplicationDocuments.ientDocumentFile != null && ibusAppealApplicationDocuments.ientDocumentFile.DocumentFileId > 0)
                                {
                                    ibusAppealApplicationDocuments.idoBase.document_file_id = ibusAppealApplicationDocuments.ientDocumentFile.DocumentFileId;
                                    Save();

                                    iDLBase.UpdateConfigValueDescription();

                                    ibusAppealApplicationDocuments.idoBase.dms_ref_no = UploadDocumenttoContentVerse();
                                    Save();
                                    //ibusAppealApplicationDocuments.idoBase.comment = "Y";
                                    return;
                                }
                            }
                        }
                    }
                    else
                    {
                        if (lbusAppealApplicationDocuments.idoBase.app_appeal_application_documents_id > 0 && string.IsNullOrWhiteSpace(lbusAppealApplicationDocuments.idoBase.dms_ref_no) &&
                           lbusAppealApplicationDocuments.idoBase.document_file_id > 0)
                        {
                            //FolderId = ibusAppealApplicationDocuments.idoBase.DMSFolderID;
                            FileContent = ibusAppealApplicationDocuments.ientDocumentFile.FileContent;
                            ibusAppealApplicationDocuments = lbusAppealApplicationDocuments;
                            //ibusAppealApplicationDocuments.idoBase.DMSFolderID = FolderId;

                            PortalRegistrationLogic lExternalServiceLogics = new PortalRegistrationLogic();
                            ibusAppealApplicationDocuments.ientDocumentFile = lExternalServiceLogics.OpenDocumentFile(ibusAppealApplicationDocuments.idoBase.document_file_id);
                            ibusAppealApplicationDocuments.ientDocumentFile.FileContent = FileContent;
                            iDLBase.UpdateConfigValueDescription();
                            ibusAppealApplicationDocuments.idoBase.dms_ref_no = UploadDocumenttoContentVerse();
                            Save();
                            return;
                        }
                        else if (lbusAppealApplicationDocuments.idoBase.app_appeal_application_documents_id > 0 && !string.IsNullOrWhiteSpace(lbusAppealApplicationDocuments.idoBase.dms_ref_no) &&
                           lbusAppealApplicationDocuments.idoBase.document_file_id > 0)
                        {
                            ibusAppealApplicationDocuments = lbusAppealApplicationDocuments;
                            PortalRegistrationLogic lExternalServiceLogics = new PortalRegistrationLogic();
                            ibusAppealApplicationDocuments.ientDocumentFile = lExternalServiceLogics.OpenDocumentFile(ibusAppealApplicationDocuments.idoBase.document_file_id);
                            return;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                DBInfo.iDBInfo.RollbackTransaction();                
                ErrorLog.Instance.WriteErrorLog(ex);
                //return;
                //throw ex;
            }
        }

        private busAppealApplicationDocuments ValidateAlreadyDocumentUploadedornot()
        {
            try
            {
                cdoAppealApplicationDocuments lcdodocument = dlBase.Select<cdoAppealApplicationDocuments>(
                    new string[] { "DOCUMENT_TYPE_VALUE", "APPEAL_APPLICATION_ID" },
                    new string[] { "=", "=" },
                    new object[] { ibusAppealApplicationDocuments.idoBase.document_type_value, ibusAppealApplicationDocuments.idoBase.appeal_application_id }).FirstOrDefault();

                if (lcdodocument != null && lcdodocument.app_appeal_application_documents_id > 0)
                {
                    busAppealApplicationDocuments lbusAppealApplicationDocuments = new busAppealApplicationDocuments();
                    lbusAppealApplicationDocuments.idoBase = lcdodocument;
                    return lbusAppealApplicationDocuments;
                }
                return null;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public string UploadDocumenttoContentVerse()
        {
            try
            {
                string DMS_REF_NO = string.Empty;
                List<string> lstDOC = new List<string>();
                if (!string.IsNullOrWhiteSpace(FileContent))
                {
                    if (FileContent.Split(",").Count() > 1)
                    {
                        FileContent = FileContent.Split(",")[1];
                    }

                    string Doc_Type = AdminWrapper.GetMetadataValueBasedOnMetadataName(MasterConstants.DMS.ReferenceType.ReferenceType_id, MasterConstants.DMS.ReferenceType.Employer_Registration,
                        MasterConstants.DMS.ReferenceType.DMS_DocumentType_Meta_data);

                    lstDOC.Add(FileContent);

                    List<object> objs = new List<object>();
                    objs.Add(string.IsNullOrWhiteSpace(ibusAppealApplicationDocuments.idoBase.document_ref_no) ? "" : ibusAppealApplicationDocuments.idoBase.document_ref_no);
                    objs.Add(ibusAppealApplicationDocuments.idoBase.document_type_description);
                    objs.Add(ibusAppealApplicationDocuments.idoBase.expiry_date == null ? "" : ibusAppealApplicationDocuments.idoBase.expiry_date);
                    objs.Add(DateTime.Today);

                    if (!string.IsNullOrWhiteSpace(ibusAppealApplicationDocuments.ientDocumentFile.DocumentFileName))
                    {
                        // ibusAppealApplicationDocuments.ientDocumentFile.DocumentFileName = ibusAppealApplicationDocuments.ientDocumentFile.DocumentFileName +"."+ ibusAppealApplicationDocuments.ientDocumentFile.DocumentType;
                        string DMS_REF_NO1 = blDMS.UploadDocumenttoContentVerse(ibusAppealApplicationDocuments.ientDocumentFile.DocumentFileName, lstDOC, FolderId, Doc_Type, objs);
                        var josn = JsonConvert.DeserializeObject<JToken>(DMS_REF_NO1);
                        DMS_REF_NO = josn["docStatusCode"].ToString();
                    }


                }
                return DMS_REF_NO;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void SaveAppealApplicationDocument()
        {
            throw new NotImplementedException();
        }

        public byte[] ViewAppealApplicationDocument()
        {
            throw new NotImplementedException();
        }
    }
}
