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
    public class blAgentRegistrationDocument : blBase
    {
        public blAgentRegistrationDocument(busAgentRegistrationDocument abusAgentRegistrationDocument) : base(abusAgentRegistrationDocument)
        {
            ibusAgentRegistrationDocument = abusAgentRegistrationDocument;
            iDLBase = new dlBase(abusAgentRegistrationDocument.idoBase);
        }
        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }
        public string FileContent { get; set; }
        public long FolderId { get; set; }

        [DataMember]
        public busAgentRegistrationDocument ibusAgentRegistrationDocument { get; private set; }

        public void SaveAgentRegistrationDocument()
        {
            string json = JsonConvert.SerializeObject(ibusAgentRegistrationDocument);

            try
            {
                if (ibusAgentRegistrationDocument != null && ibusAgentRegistrationDocument.idoBase != null && ibusAgentRegistrationDocument.idoBase.agent_registration_id > 0)
                {
                    busAgentRegistration lbusAgentRegistration = new busAgentRegistration();
                    lbusAgentRegistration.idoBase.agent_registration_id = ibusAgentRegistrationDocument.idoBase.agent_registration_id;
                    blAgentRegistration lblAgentRegistration = new blAgentRegistration(lbusAgentRegistration);
                    lblAgentRegistration.Refresh();

                    busAgentRegistrationDocument lbusAgentRegistrationDocument = ValidateAlreadyDocumentUploadedornot();
                    if (lbusAgentRegistrationDocument == null || lbusAgentRegistrationDocument.idoBase.agent_registration_document_id == 0)
                    {

                        FolderId = ibusAgentRegistrationDocument.idoBase.DMSFolderID;
                        ibusAgentRegistrationDocument.idoBase.document_type_id = AgentRegistrationConstants.AgentRegistration.document_type_id;
                        ibusAgentRegistrationDocument.idoBase.is_verified = MasterConstants.NoConst;
                        ibusAgentRegistrationDocument.idoBase.uploaded_date = DateTime.Now;
                        Save();

                        if (ibusAgentRegistrationDocument.idoBase.agent_registration_document_id > 0)
                        {
                            if (ibusAgentRegistrationDocument.ientDocumentFile != null)
                            {
                                ibusAgentRegistrationDocument.ientDocumentFile.ReferenceTypeId = MasterConstants.ReferenceType.ReferenceType_id;
                                ibusAgentRegistrationDocument.ientDocumentFile.ReferenceTypeValue = MasterConstants.ReferenceType.Agent_Registration;
                                ibusAgentRegistrationDocument.ientDocumentFile.SourceId = ibusAgentRegistrationDocument.idoBase.agent_registration_id;
                                ibusAgentRegistrationDocument.ientDocumentFile.SourceReferenceNo = lbusAgentRegistration.idoBase.agent_registration_ref_no;
                                //FileContent = ibusAgentRegistrationDocument.ientDocumentFile.FileContent;
                                //ibusAgentRegistrationDocument.ientDocumentFile.FileContent = string.Empty;
                                PortalRegistrationLogic lExternalServiceLogics = new PortalRegistrationLogic();
                                ibusAgentRegistrationDocument.ientDocumentFile = lExternalServiceLogics.SaveDocumentFile(ibusAgentRegistrationDocument.ientDocumentFile);

                                if (ibusAgentRegistrationDocument.ientDocumentFile != null && ibusAgentRegistrationDocument.ientDocumentFile.DocumentFileId > 0)
                                {
                                    ibusAgentRegistrationDocument.idoBase.document_file_id = ibusAgentRegistrationDocument.ientDocumentFile.DocumentFileId;
                                    ibusAgentRegistrationDocument.idoBase.document_status_id = PermitApplicationConstants.PermitApplication.document_status_id;
                                    ibusAgentRegistrationDocument.idoBase.comment = "Y";

                                    Save();

                                    iDLBase.UpdateConfigValueDescription();

                                   // ibusAgentRegistrationDocument.idoBase.dms_ref_no = UploadDocumenttoContentVerse();
                                    //Save();
                                    return;
                                }
                            }
                        }
                    }
                    else
                    {
                        if (lbusAgentRegistrationDocument.idoBase.agent_registration_document_id > 0 && string.IsNullOrWhiteSpace(lbusAgentRegistrationDocument.idoBase.dms_ref_no) &&
                           lbusAgentRegistrationDocument.idoBase.document_file_id > 0)
                        {
                            FolderId = ibusAgentRegistrationDocument.idoBase.DMSFolderID;
                            FileContent = ibusAgentRegistrationDocument.ientDocumentFile.FileContent;
                            ibusAgentRegistrationDocument = lbusAgentRegistrationDocument;
                            ibusAgentRegistrationDocument.idoBase.DMSFolderID = FolderId;
                            ibusAgentRegistrationDocument.ientDocumentFile.ReferenceTypeId = MasterConstants.ReferenceType.ReferenceType_id;
                            ibusAgentRegistrationDocument.ientDocumentFile.ReferenceTypeValue = MasterConstants.ReferenceType.Agent_Registration;
                            PortalRegistrationLogic lExternalServiceLogics = new PortalRegistrationLogic();
                            ibusAgentRegistrationDocument.ientDocumentFile = lExternalServiceLogics.OpenDocumentFile(ibusAgentRegistrationDocument.idoBase.document_file_id);
                            ibusAgentRegistrationDocument.ientDocumentFile.FileContent = FileContent;
                            iDLBase.UpdateConfigValueDescription();
                            //ibusAgentRegistrationDocument.idoBase.dms_ref_no = UploadDocumenttoContentVerse();
                            ibusAgentRegistrationDocument.idoBase.comment = "Y";
                            ibusAgentRegistrationDocument.idoBase.document_status_id = PermitApplicationConstants.PermitApplication.document_status_id;

                            Save();
                            return;
                        }
                        else if (lbusAgentRegistrationDocument.idoBase.agent_registration_document_id > 0 && !string.IsNullOrWhiteSpace(lbusAgentRegistrationDocument.idoBase.dms_ref_no) &&
                           lbusAgentRegistrationDocument.idoBase.document_file_id > 0)
                        {
                            ibusAgentRegistrationDocument = lbusAgentRegistrationDocument;
                            PortalRegistrationLogic lExternalServiceLogics = new PortalRegistrationLogic();
                            ibusAgentRegistrationDocument.ientDocumentFile = lExternalServiceLogics.OpenDocumentFile(ibusAgentRegistrationDocument.idoBase.document_file_id);
                            ibusAgentRegistrationDocument.idoBase.comment = "Y";
                            return;
                        }
                    }
                }
               
                ibusAgentRegistrationDocument.idoBase.comment = "N";
            }
            catch (Exception ex)
            {
                DBInfo.iDBInfo.RollbackTransaction();
                ibusAgentRegistrationDocument = JsonConvert.DeserializeObject<busAgentRegistrationDocument>(json);
                ibusAgentRegistrationDocument.idoBase.comment = "N";
                ErrorLog.Instance.WriteErrorLog(ex);
                //return;
                // throw ex;
            }
        }

        private busAgentRegistrationDocument ValidateAlreadyDocumentUploadedornot()
        {
            try
            {
                cdoAgentRegistrationDocument lcdodocument = dlBase.Select<cdoAgentRegistrationDocument>(
                    new string[] { "DOCUMENT_TYPE_VALUE", "AGENT_REGISTRATION_ID" },
                    new string[] { "=", "=" },
                    new object[] { ibusAgentRegistrationDocument.idoBase.document_type_value, ibusAgentRegistrationDocument.idoBase.agent_registration_id }).FirstOrDefault();

                if (lcdodocument != null && lcdodocument.agent_registration_document_id > 0)
                {
                    busAgentRegistrationDocument lbusAgentRegistrationDocument = new busAgentRegistrationDocument();
                    lbusAgentRegistrationDocument.idoBase = lcdodocument;
                    return lbusAgentRegistrationDocument;
                }
                return null;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        internal void LoadAgentRegDocumentFile()
        {
            try
            {
                if (ibusAgentRegistrationDocument != null && ibusAgentRegistrationDocument.idoBase.document_file_id>0)
                {
                    if (ibusAgentRegistrationDocument.ientDocumentFile == null)
                        ibusAgentRegistrationDocument.ientDocumentFile = new entDocumentFile();

                    PortalRegistrationLogic lExternalServiceLogics = new PortalRegistrationLogic();
                    ibusAgentRegistrationDocument.ientDocumentFile = lExternalServiceLogics.OpenDocumentFile(ibusAgentRegistrationDocument.idoBase.document_file_id);

                    //ibusAgentRegistrationDocument.ientDocumentFile.FileContent = blDMS.DownloadDocumentFromContentVerse(Convert.ToInt64(ibusAgentRegistrationDocument.idoBase.dms_ref_no));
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

                    string Doc_Type = AdminWrapper.GetMetadataValueBasedOnMetadataName(MasterConstants.DMS.ReferenceType.ReferenceType_id, MasterConstants.DMS.ReferenceType.Agent_Registration,
                        MasterConstants.DMS.ReferenceType.DMS_DocumentType_Meta_data);

                    lstDOC.Add(FileContent);

                    List<object> objs = new List<object>();
                    objs.Add(string.IsNullOrWhiteSpace(ibusAgentRegistrationDocument.idoBase.document_ref_no) ? "" : ibusAgentRegistrationDocument.idoBase.document_ref_no);
                    objs.Add(ibusAgentRegistrationDocument.idoBase.document_type_description);
                    objs.Add(ibusAgentRegistrationDocument.idoBase.expiry_date == null ? "" : ibusAgentRegistrationDocument.idoBase.expiry_date);
                    objs.Add(DateTime.Today);

                    if (!string.IsNullOrWhiteSpace(ibusAgentRegistrationDocument.ientDocumentFile.DocumentFileName))
                    {
                        // ibusAgentRegistrationDocument.ientDocumentFile.DocumentFileName = ibusAgentRegistrationDocument.ientDocumentFile.DocumentFileName +"."+ ibusAgentRegistrationDocument.ientDocumentFile.DocumentType;
                        string DMS_REF_NO1 = blDMS.UploadDocumenttoContentVerse(ibusAgentRegistrationDocument.ientDocumentFile.DocumentFileName, lstDOC, FolderId, Doc_Type, objs);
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

        public byte[] ViewAgentRegistrationDocument()
        {
            byte[] lbyte = null;
            try
            {

                if (ibusAgentRegistrationDocument != null && ibusAgentRegistrationDocument.idoBase.agent_registration_document_id > 0)
                {
                    Open();

                    if (ibusAgentRegistrationDocument.ientDocumentFile == null)
                        ibusAgentRegistrationDocument.ientDocumentFile = new entDocumentFile();
                    if (ibusAgentRegistrationDocument.idoBase.document_file_id > 0)
                    {
                        ibusAgentRegistrationDocument.ientDocumentFile = new srvMasterServiceUtility().OpenDocumentFile(ibusAgentRegistrationDocument.idoBase.document_file_id);
                        string Base64String = string.Empty;
                        if (string.IsNullOrWhiteSpace(ibusAgentRegistrationDocument.idoBase.dms_ref_no))
                        {
                            Base64String = blDMS.DownloadDocumentFromContentVerse(Convert.ToInt64(ibusAgentRegistrationDocument.idoBase.dms_ref_no));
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

                    Doc_Type = AdminWrapper.GetMetadataValueBasedOnMetadataName(MasterConstants.DMS.ReferenceType.ReferenceType_id, MasterConstants.DMS.ReferenceType.Agent_Registration,
                       MasterConstants.DMS.ReferenceType.DMS_DocumentType_Meta_data);

                    lstDOC.Add(FileContent);

                    objs.Add(string.IsNullOrWhiteSpace(ibusAgentRegistrationDocument.idoBase.document_ref_no) ? "" : ibusAgentRegistrationDocument.idoBase.document_ref_no);
                    objs.Add(ibusAgentRegistrationDocument.idoBase.document_type_description);
                    objs.Add(ibusAgentRegistrationDocument.idoBase.expiry_date == null ? "" : ibusAgentRegistrationDocument.idoBase.expiry_date);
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
                lentIntStringData.Data2 = MasterConstants.DMS.ReferenceType.Agent_Registration;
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
