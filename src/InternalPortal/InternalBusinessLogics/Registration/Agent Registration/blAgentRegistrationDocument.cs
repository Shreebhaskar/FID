using AdminUtility;
using ApplicationConstants;
using ApplicationObjects;
using ApplicationServiceUtility;
using DMSRestAPIIntegration;
using Galaxy.BaseObjectLogics;
using Galaxy.Common;
using Galaxy.DBUtility;
using InternalServiceLogics;
using ITGAdminServiceContract;
using Master.Entity;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace InternalBusinessLogics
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

        public string FileContent { get; set; }
        public long FolderId { get; set; }

        [DataMember]
        public busAgentRegistrationDocument ibusAgentRegistrationDocument { get; private set; }

        public List<busAgentRegistrationDocument> SaveAgentRegistrationDocument()
        {
            List<busAgentRegistrationDocument> lstbusAgentRegistrationDocument = new List<busAgentRegistrationDocument>();
            try
            {
                if (ibusAgentRegistrationDocument != null && ibusAgentRegistrationDocument.idoBase != null && ibusAgentRegistrationDocument.idoBase.agent_registration_document_id > 0)
                {
                    ibusAgentRegistrationDocument.idoBase.verified_by = ibusAgentRegistrationDocument.userInfo.userLoginID;
                    ibusAgentRegistrationDocument.idoBase.verified_date = DateTime.Now;
                    ibusAgentRegistrationDocument.idoBase.is_verified = MasterConstants.YesConst;
                    Save();
                    SaveAgentRegistrationDocumentRejectionReason();
                    lstbusAgentRegistrationDocument = LoadAllAgentRegistrationDocuments();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lstbusAgentRegistrationDocument;
        }

        private List<busAgentRegistrationDocument> LoadAllAgentRegistrationDocuments()
        {
            List<busAgentRegistrationDocument> lstbusAgentRegistrationDocument = new List<busAgentRegistrationDocument>();
            try
            {
                DataSet lDataSet = dlBase.SelectSP(AgentRegistrationConstants.SP.APP_SP_LoadAllAgentRegistrationDocuments, new string[] { "@AGENT_REGISTRATION_ID" }, new object[] { ibusAgentRegistrationDocument.idoBase.agent_registration_id });
                if (lDataSet != null && lDataSet.Tables != null && lDataSet.Tables.Count > 0 && lDataSet.Tables[0] != null && lDataSet.Tables[0].Rows != null && lDataSet.Tables[0].Rows.Count > 0)
                {
                    lstbusAgentRegistrationDocument = blBase.GetList<busAgentRegistrationDocument>(lDataSet.Tables[0]);
                    List<busAgentRegistrationDocumentRejectionReason> lstbusAgentRegistrationDocumentRejectionReason = new List<busAgentRegistrationDocumentRejectionReason>();
                    if (lDataSet.Tables.Count > 1 && lDataSet.Tables[1] != null && lDataSet.Tables[1].Rows != null && lDataSet.Tables[1].Rows.Count > 0)
                    {
                        lstbusAgentRegistrationDocumentRejectionReason = blBase.GetList<busAgentRegistrationDocumentRejectionReason>(lDataSet.Tables[1]);
                    }
                    if (lstbusAgentRegistrationDocument != null && lstbusAgentRegistrationDocument.Count > 0 && lstbusAgentRegistrationDocumentRejectionReason != null && lstbusAgentRegistrationDocumentRejectionReason.Count > 0)
                    {
                        foreach (var item in lstbusAgentRegistrationDocument)
                        {
                            if (item.idoBase.document_file_id > 0)
                            {
                                item.ientDocumentFile = new srvMasterServiceUtility().OpenDocumentFile(item.idoBase.document_file_id);
                            }
                            item.idoBase.verified_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(item.idoBase.verified_by);
                            item.ilstbusAgentRegistrationDocumentRejectionReason = lstbusAgentRegistrationDocumentRejectionReason.Where(x => x.idoBase.agent_registration_document_id == item.idoBase.agent_registration_document_id).OrderBy(x => x.idoBase.agent_registration_document_rejection_reason_id).ToList();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lstbusAgentRegistrationDocument;
        }

        private void SaveAgentRegistrationDocumentRejectionReason()
        {
            try
            {
                if (ibusAgentRegistrationDocument.ilstbusAgentRegistrationDocumentRejectionReason != null && ibusAgentRegistrationDocument.ilstbusAgentRegistrationDocumentRejectionReason.Count > 0)
                {
                    string reason_as_json = JsonUtility.SerializeObject(ibusAgentRegistrationDocument.ilstbusAgentRegistrationDocumentRejectionReason);
                    if(!string.IsNullOrEmpty(reason_as_json) && ibusAgentRegistrationDocument.idoBase.agent_registration_document_id > 0 && ibusAgentRegistrationDocument.userInfo != null)
                    {
                        DataSet ldataSet = dlBase.SelectSP(AgentRegistrationConstants.SP.APP_SP_SaveAgentRegistrationDocumentRejectionReason,
                            new string[] { "@AGENT_REGISTRATION_DOCUMENT_ID", "@REASON_AS_JSON", "@USER_LOGIN_ID" },
                            new object[] { ibusAgentRegistrationDocument.idoBase.agent_registration_document_id, reason_as_json, ibusAgentRegistrationDocument.userInfo.userLoginID });
                    }
                }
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
                if (ibusAgentRegistrationDocument != null && ibusAgentRegistrationDocument.idoBase.document_file_id >0)
                {
                    if (ibusAgentRegistrationDocument.ientDocumentFile == null)
                        ibusAgentRegistrationDocument.ientDocumentFile = new entDocumentFile();

                    InternalServiceLogic lInternalServiceLogic = new InternalServiceLogic();
                    ibusAgentRegistrationDocument.ientDocumentFile = lInternalServiceLogic.OpenDocumentFile(ibusAgentRegistrationDocument.idoBase.document_file_id);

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
                       // string Base64String = blDMS.DownloadDocumentFromContentVerse(Convert.ToInt64(ibusAgentRegistrationDocument.idoBase.dms_ref_no));

                        string Base64String = string.Empty;
                        if (ibusAgentRegistrationDocument.ientDocumentFile != null && ibusAgentRegistrationDocument.ientDocumentFile.FileContent != null)
                        {
                            Base64String = ibusAgentRegistrationDocument.ientDocumentFile.FileContent;
                            if (ibusAgentRegistrationDocument.ientDocumentFile.FileContent.Split(',').Count() >= 2)
                            {
                                Base64String = ibusAgentRegistrationDocument.ientDocumentFile.FileContent.Split(',')[1];
                            }
                            else
                            {
                                Base64String = ibusAgentRegistrationDocument.ientDocumentFile.FileContent.Split(',')[0];
                            }
                        }
                        else
                        {
                            Base64String = blDMS.DownloadDocumentFromContentVerse(Convert.ToInt64(ibusAgentRegistrationDocument.idoBase.dms_ref_no));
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

        public void OpenAgentRegistrationDocument()
        {
            try
            {
                if (ibusAgentRegistrationDocument != null && ibusAgentRegistrationDocument.idoBase != null && ibusAgentRegistrationDocument.idoBase.agent_registration_document_id > 0)
                {
                    Open();

                    if (ibusAgentRegistrationDocument.ientDocumentFile == null)
                        ibusAgentRegistrationDocument.ientDocumentFile = new entDocumentFile();
                    if (ibusAgentRegistrationDocument.idoBase.document_file_id > 0)
                    {
                        ibusAgentRegistrationDocument.ientDocumentFile = new srvMasterServiceUtility().OpenDocumentFile(ibusAgentRegistrationDocument.idoBase.document_file_id);
                    }
                    ibusAgentRegistrationDocument.idoBase.verified_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(ibusAgentRegistrationDocument.idoBase.verified_by);
                    LoadAgentRegistrationDocumentRejectionReason();
                }

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void LoadAgentRegistrationDocumentRejectionReason()
        {
            try
            {
                if (ibusAgentRegistrationDocument != null && ibusAgentRegistrationDocument.idoBase != null && ibusAgentRegistrationDocument.idoBase.agent_registration_document_id > 0)
                {
                    List<busAgentRegistrationDocumentRejectionReason> llstbusAgentRegistrationDocumentRejectionReason = dlBase.Select<busAgentRegistrationDocumentRejectionReason>(new string[] { "AGENT_REGISTRATION_DOCUMENT_ID" }, new string[] { "=" }, new object[] { ibusAgentRegistrationDocument.idoBase.agent_registration_document_id });
                    if (llstbusAgentRegistrationDocumentRejectionReason != null && llstbusAgentRegistrationDocumentRejectionReason.Count > 0)
                    {
                        ibusAgentRegistrationDocument.ilstbusAgentRegistrationDocumentRejectionReason = llstbusAgentRegistrationDocumentRejectionReason;
                    }
                    else
                    {
                        LoadInitialAgentRegistrationDocumentRejectionReason();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void LoadInitialAgentRegistrationDocumentRejectionReason()
        {
            try
            {
                entconfigValueList lentconfigValueList = AdminWrapper.GetAllConfigValuesByConfigId(AgentRegistrationConstants.AgentRegistration.document_rejection_reason_id);
                if (lentconfigValueList != null && lentconfigValueList.IlistConfigValue != null && lentconfigValueList.IlistConfigValue.Count > 0)
                {
                    if (ibusAgentRegistrationDocument.ilstbusAgentRegistrationDocumentRejectionReason == null)
                    {
                        ibusAgentRegistrationDocument.ilstbusAgentRegistrationDocumentRejectionReason = new List<busAgentRegistrationDocumentRejectionReason>();
                    }
                    foreach (entConfigValue lentConfigValue in lentconfigValueList.IlistConfigValue)
                    {
                        busAgentRegistrationDocumentRejectionReason lbusAgentRegistrationDocumentRejectionReason = new busAgentRegistrationDocumentRejectionReason();
                        lbusAgentRegistrationDocumentRejectionReason.idoBase.reason_value = lentConfigValue.ConfigConstant;
                        lbusAgentRegistrationDocumentRejectionReason.idoBase.reason_description = lentConfigValue.ConfigConstDescription;
                        lbusAgentRegistrationDocumentRejectionReason.idoBase.agent_registration_document_id = ibusAgentRegistrationDocument.idoBase.agent_registration_document_id;
                        ibusAgentRegistrationDocument.ilstbusAgentRegistrationDocumentRejectionReason.Add(lbusAgentRegistrationDocumentRejectionReason);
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
