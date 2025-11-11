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
    public class blEmbassyRegistrationDocument : blBase
    {
        public blEmbassyRegistrationDocument(busEmbassyRegistrationDocument abusEmbassyRegistrationDocument) : base(abusEmbassyRegistrationDocument)
        {
            ibusEmbassyRegistrationDocument = abusEmbassyRegistrationDocument;
            iDLBase = new dlBase(abusEmbassyRegistrationDocument.idoBase);
        }
        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }
        public string FileContent { get; set; }
        public long FolderId { get; set; }

        [DataMember]
        public busEmbassyRegistrationDocument ibusEmbassyRegistrationDocument { get; private set; }

        public void SaveEmbassyRegistrationDocument()
        {
            string json = JsonConvert.SerializeObject(ibusEmbassyRegistrationDocument);

            try
            {
                if (ibusEmbassyRegistrationDocument != null && ibusEmbassyRegistrationDocument.idoBase != null && ibusEmbassyRegistrationDocument.idoBase.embassy_registration_id > 0)
                {
                    busEmbassyRegistration lbusEmbassyRegistration = new busEmbassyRegistration();
                    lbusEmbassyRegistration.idoBase.embassy_registration_id = ibusEmbassyRegistrationDocument.idoBase.embassy_registration_id;
                    blEmbassyRegistration lblEmbassyRegistration = new blEmbassyRegistration(lbusEmbassyRegistration);
                    lblEmbassyRegistration.Refresh();

                    busEmbassyRegistrationDocument lbusEmbassyRegistrationDocument = ValidateAlreadyDocumentUploadedornot();
                    if (lbusEmbassyRegistrationDocument == null || lbusEmbassyRegistrationDocument.idoBase.embassy_registration_document_id == 0)
                    {

                        FolderId = ibusEmbassyRegistrationDocument.idoBase.DMSFolderID;
                        ibusEmbassyRegistrationDocument.idoBase.document_type_id = EmbassyRegistrationConstants.EmbassyRegistration.document_type_id;
                        ibusEmbassyRegistrationDocument.idoBase.is_verified = MasterConstants.NoConst;
                        ibusEmbassyRegistrationDocument.idoBase.uploaded_date = DateTime.Now;
                        Save();

                        if (ibusEmbassyRegistrationDocument.idoBase.embassy_registration_document_id > 0)
                        {
                            if (ibusEmbassyRegistrationDocument.ientDocumentFile != null)
                            {
                                ibusEmbassyRegistrationDocument.ientDocumentFile.ReferenceTypeId = MasterConstants.ReferenceType.ReferenceType_id;
                                ibusEmbassyRegistrationDocument.ientDocumentFile.ReferenceTypeValue = MasterConstants.ReferenceType.Embassy_Registration;
                                ibusEmbassyRegistrationDocument.ientDocumentFile.SourceId = ibusEmbassyRegistrationDocument.idoBase.embassy_registration_id;
                                ibusEmbassyRegistrationDocument.ientDocumentFile.SourceReferenceNo = lbusEmbassyRegistration.idoBase.registration_ref_no;
                                //FileContent = ibusEmbassyRegistrationDocument.ientDocumentFile.FileContent;
                                //ibusEmbassyRegistrationDocument.ientDocumentFile.FileContent = string.Empty;
                                PortalRegistrationLogic lExternalServiceLogics = new PortalRegistrationLogic();
                                ibusEmbassyRegistrationDocument.ientDocumentFile = lExternalServiceLogics.SaveDocumentFile(ibusEmbassyRegistrationDocument.ientDocumentFile);

                                if (ibusEmbassyRegistrationDocument.ientDocumentFile != null && ibusEmbassyRegistrationDocument.ientDocumentFile.DocumentFileId > 0)
                                {
                                    ibusEmbassyRegistrationDocument.idoBase.document_file_id = ibusEmbassyRegistrationDocument.ientDocumentFile.DocumentFileId;
                                    ibusEmbassyRegistrationDocument.idoBase.document_status_id = PermitApplicationConstants.PermitApplication.document_status_id;
                                    ibusEmbassyRegistrationDocument.idoBase.comment = "Y";

                                    Save();

                                    iDLBase.UpdateConfigValueDescription();

                                   // ibusEmbassyRegistrationDocument.idoBase.dms_ref_no = UploadDocumenttoContentVerse();
                                    //Save();
                                    return;
                                }
                            }
                        }
                    }
                    else
                    {
                        if (lbusEmbassyRegistrationDocument.idoBase.embassy_registration_document_id > 0 && string.IsNullOrWhiteSpace(lbusEmbassyRegistrationDocument.idoBase.dms_ref_no) &&
                           lbusEmbassyRegistrationDocument.idoBase.document_file_id > 0)
                        {
                            FolderId = ibusEmbassyRegistrationDocument.idoBase.DMSFolderID;
                            FileContent = ibusEmbassyRegistrationDocument.ientDocumentFile.FileContent;
                            ibusEmbassyRegistrationDocument = lbusEmbassyRegistrationDocument;
                            ibusEmbassyRegistrationDocument.idoBase.DMSFolderID = FolderId;
                            ibusEmbassyRegistrationDocument.ientDocumentFile.ReferenceTypeId = MasterConstants.ReferenceType.ReferenceType_id;
                            ibusEmbassyRegistrationDocument.ientDocumentFile.ReferenceTypeValue = MasterConstants.ReferenceType.Embassy_Registration;
                            PortalRegistrationLogic lExternalServiceLogics = new PortalRegistrationLogic();
                            ibusEmbassyRegistrationDocument.ientDocumentFile = lExternalServiceLogics.OpenDocumentFile(ibusEmbassyRegistrationDocument.idoBase.document_file_id);
                            ibusEmbassyRegistrationDocument.ientDocumentFile.FileContent = FileContent;
                            iDLBase.UpdateConfigValueDescription();
                            //ibusEmbassyRegistrationDocument.idoBase.dms_ref_no = UploadDocumenttoContentVerse();
                            ibusEmbassyRegistrationDocument.idoBase.comment = "Y";
                            ibusEmbassyRegistrationDocument.idoBase.document_status_id = PermitApplicationConstants.PermitApplication.document_status_id;

                            Save();
                            return;
                        }
                        else if (lbusEmbassyRegistrationDocument.idoBase.embassy_registration_document_id > 0 && !string.IsNullOrWhiteSpace(lbusEmbassyRegistrationDocument.idoBase.dms_ref_no) &&
                           lbusEmbassyRegistrationDocument.idoBase.document_file_id > 0)
                        {
                            ibusEmbassyRegistrationDocument = lbusEmbassyRegistrationDocument;
                            PortalRegistrationLogic lExternalServiceLogics = new PortalRegistrationLogic();
                            ibusEmbassyRegistrationDocument.ientDocumentFile = lExternalServiceLogics.OpenDocumentFile(ibusEmbassyRegistrationDocument.idoBase.document_file_id);
                            ibusEmbassyRegistrationDocument.idoBase.comment = "Y";
                            return;
                        }
                    }
                }
               
                ibusEmbassyRegistrationDocument.idoBase.comment = "N";
            }
            catch (Exception ex)
            {
                DBInfo.iDBInfo.RollbackTransaction();
                ibusEmbassyRegistrationDocument = JsonConvert.DeserializeObject<busEmbassyRegistrationDocument>(json);
                ibusEmbassyRegistrationDocument.idoBase.comment = "N";
                ErrorLog.Instance.WriteErrorLog(ex);
                //return;
                // throw ex;
            }
        }

        private busEmbassyRegistrationDocument ValidateAlreadyDocumentUploadedornot()
        {
            try
            {
                cdoEmbassyRegistrationDocument lcdodocument = dlBase.Select<cdoEmbassyRegistrationDocument>(
                    new string[] { "DOCUMENT_TYPE_VALUE", "EMBASSY_REGISTRATION_ID" },
                    new string[] { "=", "=" },
                    new object[] { ibusEmbassyRegistrationDocument.idoBase.document_type_value, ibusEmbassyRegistrationDocument.idoBase.embassy_registration_id }).FirstOrDefault();

                if (lcdodocument != null && lcdodocument.embassy_registration_document_id > 0)
                {
                    busEmbassyRegistrationDocument lbusEmbassyRegistrationDocument = new busEmbassyRegistrationDocument();
                    lbusEmbassyRegistrationDocument.idoBase = lcdodocument;
                    return lbusEmbassyRegistrationDocument;
                }
                return null;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        internal void LoadEmbassyRegDocumentFile()
        {
            try
            {
                if (ibusEmbassyRegistrationDocument != null && ibusEmbassyRegistrationDocument.idoBase.document_file_id>0)
                {
                    if (ibusEmbassyRegistrationDocument.ientDocumentFile == null)
                        ibusEmbassyRegistrationDocument.ientDocumentFile = new entDocumentFile();

                    PortalRegistrationLogic lExternalServiceLogics = new PortalRegistrationLogic();
                    ibusEmbassyRegistrationDocument.ientDocumentFile = lExternalServiceLogics.OpenDocumentFile(ibusEmbassyRegistrationDocument.idoBase.document_file_id);

                    //ibusEmbassyRegistrationDocument.ientDocumentFile.FileContent = blDMS.DownloadDocumentFromContentVerse(Convert.ToInt64(ibusEmbassyRegistrationDocument.idoBase.dms_ref_no));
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

                    string Doc_Type = AdminWrapper.GetMetadataValueBasedOnMetadataName(MasterConstants.DMS.ReferenceType.ReferenceType_id, MasterConstants.DMS.ReferenceType.Embassy_Registration,
                        MasterConstants.DMS.ReferenceType.DMS_DocumentType_Meta_data);

                    lstDOC.Add(FileContent);

                    List<object> objs = new List<object>();
                    objs.Add(string.IsNullOrWhiteSpace(ibusEmbassyRegistrationDocument.idoBase.document_ref_no) ? "" : ibusEmbassyRegistrationDocument.idoBase.document_ref_no);
                    objs.Add(ibusEmbassyRegistrationDocument.idoBase.document_type_description);
                    objs.Add(ibusEmbassyRegistrationDocument.idoBase.expiry_date == null ? "" : ibusEmbassyRegistrationDocument.idoBase.expiry_date);
                    objs.Add(DateTime.Today);

                    if (!string.IsNullOrWhiteSpace(ibusEmbassyRegistrationDocument.ientDocumentFile.DocumentFileName))
                    {
                        // ibusEmbassyRegistrationDocument.ientDocumentFile.DocumentFileName = ibusEmbassyRegistrationDocument.ientDocumentFile.DocumentFileName +"."+ ibusEmbassyRegistrationDocument.ientDocumentFile.DocumentType;
                        string DMS_REF_NO1 = blDMS.UploadDocumenttoContentVerse(ibusEmbassyRegistrationDocument.ientDocumentFile.DocumentFileName, lstDOC, FolderId, Doc_Type, objs);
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

        public byte[] ViewEmbassyRegistrationDocument()
        {
            byte[] lbyte = null;
            try
            {

                if (ibusEmbassyRegistrationDocument != null && ibusEmbassyRegistrationDocument.idoBase.embassy_registration_document_id > 0)
                {
                    Open();

                    if (ibusEmbassyRegistrationDocument.ientDocumentFile == null)
                        ibusEmbassyRegistrationDocument.ientDocumentFile = new entDocumentFile();
                    if (ibusEmbassyRegistrationDocument.idoBase.document_file_id > 0)
                    {
                        ibusEmbassyRegistrationDocument.ientDocumentFile = new srvMasterServiceUtility().OpenDocumentFile(ibusEmbassyRegistrationDocument.idoBase.document_file_id);
                        string Base64String = string.Empty;
                        if (string.IsNullOrWhiteSpace(ibusEmbassyRegistrationDocument.idoBase.dms_ref_no))
                        {
                            Base64String = blDMS.DownloadDocumentFromContentVerse(Convert.ToInt64(ibusEmbassyRegistrationDocument.idoBase.dms_ref_no));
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

                    Doc_Type = AdminWrapper.GetMetadataValueBasedOnMetadataName(MasterConstants.DMS.ReferenceType.ReferenceType_id, MasterConstants.DMS.ReferenceType.Embassy_Registration,
                       MasterConstants.DMS.ReferenceType.DMS_DocumentType_Meta_data);

                    lstDOC.Add(FileContent);

                    objs.Add(string.IsNullOrWhiteSpace(ibusEmbassyRegistrationDocument.idoBase.document_ref_no) ? "" : ibusEmbassyRegistrationDocument.idoBase.document_ref_no);
                    objs.Add(ibusEmbassyRegistrationDocument.idoBase.document_type_description);
                    objs.Add(ibusEmbassyRegistrationDocument.idoBase.expiry_date == null ? "" : ibusEmbassyRegistrationDocument.idoBase.expiry_date);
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
                lentIntStringData.Data2 = MasterConstants.DMS.ReferenceType.Embassy_Registration;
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
