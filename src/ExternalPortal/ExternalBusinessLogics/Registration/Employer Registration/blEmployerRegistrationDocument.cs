using AdminUtility;
using ApplicationConstants;
using ApplicationObjects;
using ApplicationServiceUtility;
using ApplicationUtility;
using DMSRestAPIIntegration;
using ExternalServiceLogics;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using Galaxy.DBUtility;
using ITGAdminServiceContract;
using ITGCommonServiceContract;
using Master.Entity;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace ExternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blEmployerRegistrationDocument : blBase
    {
        public string FileContent { get; set; }
        public long FolderId { get; set; }
        public blEmployerRegistrationDocument(busEmployerRegistrationDocument abusEmployerRegistrationDocument) : base(abusEmployerRegistrationDocument)
        {
            ibusEmployerRegistrationDocument = abusEmployerRegistrationDocument;
            iDLBase = new dlBase(abusEmployerRegistrationDocument.idoBase);
        }
        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }
        [DataMember]
        public busEmployerRegistrationDocument ibusEmployerRegistrationDocument { get; private set; }

        public void SaveEmployerRegistrationDocument()
        {
            string json = JsonConvert.SerializeObject(ibusEmployerRegistrationDocument);

            try
            {
                if (ibusEmployerRegistrationDocument != null && ibusEmployerRegistrationDocument.idoBase != null && ibusEmployerRegistrationDocument.idoBase.employer_registration_id > 0)
                {
                    busEmployerRegistration lbusEmployerRegistration = new busEmployerRegistration();
                    lbusEmployerRegistration.idoBase.employer_registration_id = ibusEmployerRegistrationDocument.idoBase.employer_registration_id;
                    blEmployerRegistration lblEmployerRegistration = new blEmployerRegistration(lbusEmployerRegistration);
                    lblEmployerRegistration.Refresh();

                    busEmployerRegistrationDocument lbusEmployerRegistrationDocument = ValidateAlreadyDocumentUploadedornot() ;
                    if (lbusEmployerRegistrationDocument == null || lbusEmployerRegistrationDocument.idoBase.employer_registration_document_id==0)
                    {
                        FolderId = ibusEmployerRegistrationDocument.idoBase.DMSFolderID;
                        ibusEmployerRegistrationDocument.idoBase.document_type_id = EmployerRegistrationConstants.EmployerRegistration.document_type_id;
                        ibusEmployerRegistrationDocument.idoBase.is_verified = MasterConstants.NoConst;
                        ibusEmployerRegistrationDocument.idoBase.uploaded_date = DateTime.Now;
                     
                        
                        Save();

                        if (ibusEmployerRegistrationDocument.idoBase.employer_registration_document_id > 0)
                        {
                            if (ibusEmployerRegistrationDocument.ientDocumentFile != null)
                            {
                                ibusEmployerRegistrationDocument.ientDocumentFile.ReferenceTypeId = MasterConstants.ReferenceType.ReferenceType_id;
                                ibusEmployerRegistrationDocument.ientDocumentFile.ReferenceTypeValue = MasterConstants.ReferenceType.Employer_Registration;
                                ibusEmployerRegistrationDocument.ientDocumentFile.SourceId = ibusEmployerRegistrationDocument.idoBase.employer_registration_document_id;
                                ibusEmployerRegistrationDocument.ientDocumentFile.SourceReferenceNo = lbusEmployerRegistration.idoBase.registration_ref_no;
                                FileContent = ibusEmployerRegistrationDocument.ientDocumentFile.FileContent;
                                //ibusEmployerRegistrationDocument.ientDocumentFile.FileContent = string.Empty;
                                PortalRegistrationLogic lExternalServiceLogics = new PortalRegistrationLogic();
                                ibusEmployerRegistrationDocument.ientDocumentFile = lExternalServiceLogics.SaveDocumentFile(ibusEmployerRegistrationDocument.ientDocumentFile);

                                if (ibusEmployerRegistrationDocument.ientDocumentFile != null && ibusEmployerRegistrationDocument.ientDocumentFile.DocumentFileId > 0)
                                {
                                    ibusEmployerRegistrationDocument.idoBase.document_file_id = ibusEmployerRegistrationDocument.ientDocumentFile.DocumentFileId;
                                    //ibusEmployerRegistrationDocument.idoBase.dms_ref_no = UploadDocumenttoContentVerse();
                                    ibusEmployerRegistrationDocument.idoBase.comment = "Y";
                                    ibusEmployerRegistrationDocument.idoBase.document_status_id = PermitApplicationConstants.PermitApplication.document_status_id;
                                    Save();
                                    iDLBase.UpdateConfigValueDescription();
                                   return;
                                }
                            }
                        }
                    }
                    else
                    {
                        if(lbusEmployerRegistrationDocument.idoBase.employer_registration_document_id>0 && string.IsNullOrWhiteSpace( lbusEmployerRegistrationDocument.idoBase.dms_ref_no ) &&
                           lbusEmployerRegistrationDocument.idoBase.document_file_id >0)
                        {
                            FolderId = ibusEmployerRegistrationDocument.idoBase.DMSFolderID;
                            //FileContent = ibusEmployerRegistrationDocument.ientDocumentFile.FileContent;
                            ibusEmployerRegistrationDocument = lbusEmployerRegistrationDocument;
                            ibusEmployerRegistrationDocument.idoBase.DMSFolderID = FolderId;
                            
                            PortalRegistrationLogic lExternalServiceLogics = new PortalRegistrationLogic();
                            ibusEmployerRegistrationDocument.ientDocumentFile = lExternalServiceLogics.OpenDocumentFile(ibusEmployerRegistrationDocument.idoBase.document_file_id);
                            //ibusEmployerRegistrationDocument.ientDocumentFile.FileContent = FileContent;
                            iDLBase.UpdateConfigValueDescription();
                            //ibusEmployerRegistrationDocument.idoBase.dms_ref_no = UploadDocumenttoContentVerse();
                            ibusEmployerRegistrationDocument.ientDocumentFile.ReferenceTypeId = MasterConstants.ReferenceType.ReferenceType_id;
                            ibusEmployerRegistrationDocument.ientDocumentFile.ReferenceTypeValue = MasterConstants.ReferenceType.Employer_Registration;
                            ibusEmployerRegistrationDocument.idoBase.document_status_id = PermitApplicationConstants.PermitApplication.document_status_id;
                            ibusEmployerRegistrationDocument.ientDocumentFile.SourceId = ibusEmployerRegistrationDocument.idoBase.employer_registration_document_id;
                            Save();
                            ibusEmployerRegistrationDocument.idoBase.comment = "Y";
                            return;
                        }
                        else if (lbusEmployerRegistrationDocument.idoBase.employer_registration_document_id > 0 && !string.IsNullOrWhiteSpace(lbusEmployerRegistrationDocument.idoBase.dms_ref_no) &&
                           lbusEmployerRegistrationDocument.idoBase.document_file_id > 0)
                        {
                            ibusEmployerRegistrationDocument = lbusEmployerRegistrationDocument;
                            PortalRegistrationLogic lExternalServiceLogics = new PortalRegistrationLogic();
                            ibusEmployerRegistrationDocument.ientDocumentFile = lExternalServiceLogics.OpenDocumentFile(ibusEmployerRegistrationDocument.idoBase.document_file_id);
                            ibusEmployerRegistrationDocument.idoBase.comment = "Y";
                            return;
                        }
                    }
                }
                ibusEmployerRegistrationDocument.idoBase.comment = "N";
            }
            catch (Exception ex)
            {
                DBInfo.iDBInfo.RollbackTransaction();
                ibusEmployerRegistrationDocument = JsonConvert.DeserializeObject<busEmployerRegistrationDocument>(json);
                ibusEmployerRegistrationDocument.idoBase.comment = "N";
                ErrorLog.Instance.WriteErrorLog(ex);
                //return;
                // throw ex;
            }
        }

        private busEmployerRegistrationDocument ValidateAlreadyDocumentUploadedornot()
        {
            try
            {
                cdoEmployerRegistrationDocument lcdodocument = dlBase.Select<cdoEmployerRegistrationDocument>(
                    new string[] { "DOCUMENT_TYPE_VALUE", "EMPLOYER_REGISTRATION_ID" },
                    new string[] { "=","="},
                    new object[] {ibusEmployerRegistrationDocument.idoBase.document_type_value,ibusEmployerRegistrationDocument.idoBase.employer_registration_id }).FirstOrDefault();

                if(lcdodocument != null && lcdodocument.employer_registration_document_id>0)
                {
                    busEmployerRegistrationDocument lbusEmployerRegistrationDocument = new busEmployerRegistrationDocument();
                    lbusEmployerRegistrationDocument.idoBase = lcdodocument;
                    return lbusEmployerRegistrationDocument;
                }
                return null;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        internal void LoadEmployerRegDocumentFile()
        {
            try
            {
                if (ibusEmployerRegistrationDocument != null && ibusEmployerRegistrationDocument.idoBase.document_file_id>0)
                {
                    if (ibusEmployerRegistrationDocument.ientDocumentFile == null)
                        ibusEmployerRegistrationDocument.ientDocumentFile = new entDocumentFile();

                    PortalRegistrationLogic lExternalServiceLogics = new PortalRegistrationLogic();
                    ibusEmployerRegistrationDocument.ientDocumentFile = lExternalServiceLogics.OpenDocumentFile(ibusEmployerRegistrationDocument.idoBase.document_file_id);

                    //ibusEmployerRegistrationDocument.ientDocumentFile.FileContent = blDMS.DownloadDocumentFromContentVerse(Convert.ToInt64(ibusEmployerRegistrationDocument.idoBase.dms_ref_no));
                }


            }
            catch (Exception ex)
            {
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
                    objs.Add(string.IsNullOrWhiteSpace(ibusEmployerRegistrationDocument.idoBase.document_ref_no) ? "" : ibusEmployerRegistrationDocument.idoBase.document_ref_no);
                    objs.Add(ibusEmployerRegistrationDocument.idoBase.document_type_description);
                    objs.Add(ibusEmployerRegistrationDocument.idoBase.expiry_date == null ? "" : ibusEmployerRegistrationDocument.idoBase.expiry_date);
                    objs.Add(DateTime.Today);

                    if (!string.IsNullOrWhiteSpace(ibusEmployerRegistrationDocument.ientDocumentFile.DocumentFileName))
                    {
                        // ibusEmployerRegistrationDocument.ientDocumentFile.DocumentFileName = ibusEmployerRegistrationDocument.ientDocumentFile.DocumentFileName +"."+ ibusEmployerRegistrationDocument.ientDocumentFile.DocumentType;
                        string DMS_REF_NO1 = blDMS.UploadDocumenttoContentVerse(ibusEmployerRegistrationDocument.ientDocumentFile.DocumentFileName, lstDOC, FolderId, Doc_Type, objs);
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

        public byte[] ViewEmployerRegistrationDocument()
        {
            byte[] lbyte =null;
            try
            {
                
                if (ibusEmployerRegistrationDocument != null && ibusEmployerRegistrationDocument.idoBase.employer_registration_document_id >0)
                {                    
                    Open();

                    if (ibusEmployerRegistrationDocument.ientDocumentFile == null)
                        ibusEmployerRegistrationDocument.ientDocumentFile = new entDocumentFile();
                    if(ibusEmployerRegistrationDocument.idoBase.document_file_id > 0)
                    {
                        ibusEmployerRegistrationDocument.ientDocumentFile = new srvMasterServiceUtility().OpenDocumentFile(ibusEmployerRegistrationDocument.idoBase.document_file_id);
                        string Base64String = blDMS.DownloadDocumentFromContentVerse(Convert.ToInt64(ibusEmployerRegistrationDocument.idoBase.dms_ref_no));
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

        public void LoadInfoforContentverseUpload(ref string Doc_Type,ref List<string> lstDOC, ref List<object> objs,ref long Nodeid)
        {
            try
            {
                string DMS_REF_NO = string.Empty;
                if (!string.IsNullOrWhiteSpace(FileContent))
                {
                    if (FileContent.Split(",").Count() > 1)
                    {
                        FileContent = FileContent.Split(",")[1];
                    }

                    Doc_Type = AdminWrapper.GetMetadataValueBasedOnMetadataName(MasterConstants.DMS.ReferenceType.ReferenceType_id, MasterConstants.DMS.ReferenceType.Employer_Registration,
                       MasterConstants.DMS.ReferenceType.DMS_DocumentType_Meta_data);

                    lstDOC.Add(FileContent);

                    objs.Add(string.IsNullOrWhiteSpace(ibusEmployerRegistrationDocument.idoBase.document_ref_no) ? "" : ibusEmployerRegistrationDocument.idoBase.document_ref_no);
                    objs.Add(ibusEmployerRegistrationDocument.idoBase.document_type_description);
                    objs.Add(ibusEmployerRegistrationDocument.idoBase.expiry_date == null ? "" : ibusEmployerRegistrationDocument.idoBase.expiry_date);
                    objs.Add(DateTime.Today);
                   // Loadinfo_forDMSFolder();

                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public long Loadinfo_forDMSFolder()
        {
            try
            {
                long NodeId = 0;

                entIntStringData lentIntStringData = new entIntStringData();
                lentIntStringData.Data1 = MasterConstants.DMS.ReferenceType.ReferenceType_id;
                lentIntStringData.Data2 = MasterConstants.DMS.ReferenceType.Employer_Registration;
                entConfigMetaDataList lentConfigMetaDataList = AdminWrapper.GetMetadatasUsingConfigIdAndConfigConst(lentIntStringData);
                // Console.WriteLine(1);
                if (lentConfigMetaDataList != null && lentConfigMetaDataList.IlistentConfigMetaData != null && lentConfigMetaDataList.IlistentConfigMetaData.Count > 0)
                {
                    // Console.WriteLine(2);
                    entConfigMetaData lentConfigMetaData = lentConfigMetaDataList.IlistentConfigMetaData.Where(x => x.MetaDataName == MasterConstants.DMS.ReferenceType.DMS_DrawerID__Meta_data).FirstOrDefault();

                    if (lentConfigMetaData != null && lentConfigMetaData.ConfigMetaDataId > 0 && !string.IsNullOrWhiteSpace(lentConfigMetaData.MetaDataValue))
                    {
                        //  Console.WriteLine(3);
                        long.TryParse(lentConfigMetaData.MetaDataValue, out NodeId);

                    }
                    // Console.WriteLine(7);
                }
                return NodeId;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
    }
}
