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
using System.Runtime.Intrinsics.X86;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ExternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blInstitutionRegistrationDocument : blBase
    {
        public blInstitutionRegistrationDocument(busInstitutionRegistrationDocument abusInstitutionRegistrationDocument) : base(abusInstitutionRegistrationDocument)
        {
            ibusInstitutionRegistrationDocument = abusInstitutionRegistrationDocument;
            iDLBase = new dlBase(abusInstitutionRegistrationDocument.idoBase);
        }
        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }
        public string FileContent { get; set; }
        public long FolderId { get; set; }

        [DataMember]
        public busInstitutionRegistrationDocument ibusInstitutionRegistrationDocument { get; private set; }

        public void SaveInstitutionRegistrationDocument()
        {
            string json = JsonConvert.SerializeObject(ibusInstitutionRegistrationDocument);

            try
            {
                if (ibusInstitutionRegistrationDocument != null && ibusInstitutionRegistrationDocument.idoBase != null && ibusInstitutionRegistrationDocument.idoBase.institution_registration_id > 0)
                {
                    busInstitutionRegistration lbusInstitutionRegistration = new busInstitutionRegistration();
                    lbusInstitutionRegistration.idoBase.institution_registration_id = ibusInstitutionRegistrationDocument.idoBase.institution_registration_id;
                    blInstitutionRegistration lblInstitutionRegistration = new blInstitutionRegistration(lbusInstitutionRegistration);
                    lblInstitutionRegistration.Refresh();

                    busInstitutionRegistrationDocument lbusInstitutionRegistrationDocument = ValidateAlreadyDocumentUploadedornot();
                    if (lbusInstitutionRegistrationDocument == null || lbusInstitutionRegistrationDocument.idoBase.institution_registration_document_id == 0)
                    {

                        FolderId = ibusInstitutionRegistrationDocument.idoBase.DMSFolderID;
                        ibusInstitutionRegistrationDocument.idoBase.document_type_id = InstitutionRegistrationConstants.InstitutionRegistration.document_type_id;
                        ibusInstitutionRegistrationDocument.idoBase.is_verified = MasterConstants.NoConst;
                        ibusInstitutionRegistrationDocument.idoBase.uploaded_date = DateTime.Now;
                        Save();

                        if (ibusInstitutionRegistrationDocument.idoBase.institution_registration_document_id > 0)
                        {
                            if (ibusInstitutionRegistrationDocument.ientDocumentFile != null)
                            {
                                ibusInstitutionRegistrationDocument.ientDocumentFile.ReferenceTypeId = MasterConstants.ReferenceType.ReferenceType_id;
                                ibusInstitutionRegistrationDocument.ientDocumentFile.ReferenceTypeValue = MasterConstants.ReferenceType.Institution_Registration;
                                ibusInstitutionRegistrationDocument.ientDocumentFile.SourceId = ibusInstitutionRegistrationDocument.idoBase.institution_registration_id;
                                ibusInstitutionRegistrationDocument.ientDocumentFile.SourceReferenceNo = lbusInstitutionRegistration.idoBase.registration_ref_no;
                                //FileContent = ibusInstitutionRegistrationDocument.ientDocumentFile.FileContent;
                                //ibusInstitutionRegistrationDocument.ientDocumentFile.FileContent = string.Empty;
                                PortalRegistrationLogic lExternalServiceLogics = new PortalRegistrationLogic();
                                ibusInstitutionRegistrationDocument.ientDocumentFile = lExternalServiceLogics.SaveDocumentFile(ibusInstitutionRegistrationDocument.ientDocumentFile);

                                if (ibusInstitutionRegistrationDocument.ientDocumentFile != null && ibusInstitutionRegistrationDocument.ientDocumentFile.DocumentFileId > 0)
                                {
                                    ibusInstitutionRegistrationDocument.idoBase.document_file_id = ibusInstitutionRegistrationDocument.ientDocumentFile.DocumentFileId;
                                    ibusInstitutionRegistrationDocument.idoBase.document_status_id = PermitApplicationConstants.PermitApplication.document_status_id;
                                    ibusInstitutionRegistrationDocument.idoBase.comment = "Y";

                                    Save();

                                    iDLBase.UpdateConfigValueDescription();

                                   // ibusInstitutionRegistrationDocument.idoBase.dms_ref_no = UploadDocumenttoContentVerse();
                                    //Save();
                                    return;
                                }
                            }
                        }
                    }
                    else
                    {
                        if (lbusInstitutionRegistrationDocument.idoBase.institution_registration_document_id > 0 && string.IsNullOrWhiteSpace(lbusInstitutionRegistrationDocument.idoBase.dms_ref_no) &&
                           lbusInstitutionRegistrationDocument.idoBase.document_file_id > 0)
                        {
                            FolderId = ibusInstitutionRegistrationDocument.idoBase.DMSFolderID;
                            FileContent = ibusInstitutionRegistrationDocument.ientDocumentFile.FileContent;
                            ibusInstitutionRegistrationDocument = lbusInstitutionRegistrationDocument;
                            ibusInstitutionRegistrationDocument.idoBase.DMSFolderID = FolderId;
                            ibusInstitutionRegistrationDocument.ientDocumentFile.ReferenceTypeId = MasterConstants.ReferenceType.ReferenceType_id;
                            ibusInstitutionRegistrationDocument.ientDocumentFile.ReferenceTypeValue = MasterConstants.ReferenceType.Institution_Registration;
                            PortalRegistrationLogic lExternalServiceLogics = new PortalRegistrationLogic();
                            ibusInstitutionRegistrationDocument.ientDocumentFile = lExternalServiceLogics.OpenDocumentFile(ibusInstitutionRegistrationDocument.idoBase.document_file_id);
                            ibusInstitutionRegistrationDocument.ientDocumentFile.FileContent = FileContent;
                            iDLBase.UpdateConfigValueDescription();
                            //ibusInstitutionRegistrationDocument.idoBase.dms_ref_no = UploadDocumenttoContentVerse();
                            ibusInstitutionRegistrationDocument.idoBase.comment = "Y";
                            ibusInstitutionRegistrationDocument.idoBase.document_status_id = PermitApplicationConstants.PermitApplication.document_status_id;

                            Save();
                            return;
                        }
                        else if (lbusInstitutionRegistrationDocument.idoBase.institution_registration_document_id > 0 && !string.IsNullOrWhiteSpace(lbusInstitutionRegistrationDocument.idoBase.dms_ref_no) &&
                           lbusInstitutionRegistrationDocument.idoBase.document_file_id > 0)
                        {
                            ibusInstitutionRegistrationDocument = lbusInstitutionRegistrationDocument;
                            PortalRegistrationLogic lExternalServiceLogics = new PortalRegistrationLogic();
                            ibusInstitutionRegistrationDocument.ientDocumentFile = lExternalServiceLogics.OpenDocumentFile(ibusInstitutionRegistrationDocument.idoBase.document_file_id);
                            ibusInstitutionRegistrationDocument.idoBase.comment = "Y";
                            return;
                        }
                    }
                }
               
                ibusInstitutionRegistrationDocument.idoBase.comment = "N";
            }
            catch (Exception ex)
            {
                DBInfo.iDBInfo.RollbackTransaction();
                ibusInstitutionRegistrationDocument = JsonConvert.DeserializeObject<busInstitutionRegistrationDocument>(json);
                ibusInstitutionRegistrationDocument.idoBase.comment = "N";
                ErrorLog.Instance.WriteErrorLog(ex);
                //return;
                // throw ex;
            }
        }

        private busInstitutionRegistrationDocument ValidateAlreadyDocumentUploadedornot()
        {
            try
            {
                cdoInstitutionRegistrationDocument lcdodocument = dlBase.Select<cdoInstitutionRegistrationDocument>(
                    new string[] { "DOCUMENT_TYPE_VALUE", "INSTITUTION_REGISTRATION_ID" },
                    new string[] { "=", "=" },
                    new object[] { ibusInstitutionRegistrationDocument.idoBase.document_type_value, ibusInstitutionRegistrationDocument.idoBase.institution_registration_id }).FirstOrDefault();

                if (lcdodocument != null && lcdodocument.institution_registration_document_id > 0)
                {
                    busInstitutionRegistrationDocument lbusInstitutionRegistrationDocument = new busInstitutionRegistrationDocument();
                    lbusInstitutionRegistrationDocument.idoBase = lcdodocument;
                    return lbusInstitutionRegistrationDocument;
                }
                return null;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        internal void LoadInstitutionRegDocumentFile()
        {
            try
            {
                if (ibusInstitutionRegistrationDocument != null && ibusInstitutionRegistrationDocument.idoBase.document_file_id>0)
                {
                    if (ibusInstitutionRegistrationDocument.ientDocumentFile == null)
                        ibusInstitutionRegistrationDocument.ientDocumentFile = new entDocumentFile();

                    PortalRegistrationLogic lExternalServiceLogics = new PortalRegistrationLogic();
                    ibusInstitutionRegistrationDocument.ientDocumentFile = lExternalServiceLogics.OpenDocumentFile(ibusInstitutionRegistrationDocument.idoBase.document_file_id);

                    //ibusInstitutionRegistrationDocument.ientDocumentFile.FileContent = blDMS.DownloadDocumentFromContentVerse(Convert.ToInt64(ibusInstitutionRegistrationDocument.idoBase.dms_ref_no));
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

                    string Doc_Type = AdminWrapper.GetMetadataValueBasedOnMetadataName(MasterConstants.DMS.ReferenceType.ReferenceType_id, MasterConstants.DMS.ReferenceType.Institution_Registration,
                        MasterConstants.DMS.ReferenceType.DMS_DocumentType_Meta_data);

                    lstDOC.Add(FileContent);

                    List<object> objs = new List<object>();
                    objs.Add(string.IsNullOrWhiteSpace(ibusInstitutionRegistrationDocument.idoBase.document_ref_no) ? "" : ibusInstitutionRegistrationDocument.idoBase.document_ref_no);
                    objs.Add(ibusInstitutionRegistrationDocument.idoBase.document_type_description);
                    objs.Add(ibusInstitutionRegistrationDocument.idoBase.expiry_date == null ? "" : ibusInstitutionRegistrationDocument.idoBase.expiry_date);
                    objs.Add(DateTime.Today);

                    if (!string.IsNullOrWhiteSpace(ibusInstitutionRegistrationDocument.ientDocumentFile.DocumentFileName))
                    {
                        // ibusInstitutionRegistrationDocument.ientDocumentFile.DocumentFileName = ibusInstitutionRegistrationDocument.ientDocumentFile.DocumentFileName +"."+ ibusInstitutionRegistrationDocument.ientDocumentFile.DocumentType;
                        string DMS_REF_NO1 = blDMS.UploadDocumenttoContentVerse(ibusInstitutionRegistrationDocument.ientDocumentFile.DocumentFileName, lstDOC, FolderId, Doc_Type, objs);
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

        public byte[] ViewInstitutionRegistrationDocument()
        {
            byte[] lbyte = null;
            try
            {

                if (ibusInstitutionRegistrationDocument != null && ibusInstitutionRegistrationDocument.idoBase.institution_registration_document_id > 0)
                {
                    Open();

                    if (ibusInstitutionRegistrationDocument.ientDocumentFile == null)
                        ibusInstitutionRegistrationDocument.ientDocumentFile = new entDocumentFile();
                    if (ibusInstitutionRegistrationDocument.idoBase.document_file_id > 0)
                    {
                        ibusInstitutionRegistrationDocument.ientDocumentFile = new srvMasterServiceUtility().OpenDocumentFile(ibusInstitutionRegistrationDocument.idoBase.document_file_id);
                        string Base64String = string.Empty;
                        if (string.IsNullOrWhiteSpace(ibusInstitutionRegistrationDocument.idoBase.dms_ref_no))
                        {
                            Base64String = blDMS.DownloadDocumentFromContentVerse(Convert.ToInt64(ibusInstitutionRegistrationDocument.idoBase.dms_ref_no));
                            lbyte = Convert.FromBase64String(Base64String);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return lbyte;
        }

        public void LoadInfoforContentverseUpload(ref string Doc_Type, ref List<string> lstDOC, ref List<object> objs, ref long Nodeid)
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

                    Doc_Type = AdminWrapper.GetMetadataValueBasedOnMetadataName(MasterConstants.DMS.ReferenceType.ReferenceType_id, MasterConstants.DMS.ReferenceType.Institution_Registration,
                       MasterConstants.DMS.ReferenceType.DMS_DocumentType_Meta_data);

                    lstDOC.Add(FileContent);

                    objs.Add(string.IsNullOrWhiteSpace(ibusInstitutionRegistrationDocument.idoBase.document_ref_no) ? "" : ibusInstitutionRegistrationDocument.idoBase.document_ref_no);
                    objs.Add(ibusInstitutionRegistrationDocument.idoBase.document_type_description);
                    objs.Add(ibusInstitutionRegistrationDocument.idoBase.expiry_date == null ? "" : ibusInstitutionRegistrationDocument.idoBase.expiry_date);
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
                lentIntStringData.Data2 = MasterConstants.DMS.ReferenceType.Institution_Registration;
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
