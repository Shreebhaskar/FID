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
using System.Buffers.Text;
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
    public class blEmbassyRegistrationDocument : blBase
    {
        public string FileContent { get; set; }
        public long FolderId { get; set; }
        public blEmbassyRegistrationDocument(busEmbassyRegistrationDocument abusEmbassyRegistrationDocument) : base(abusEmbassyRegistrationDocument)
        {
            ibusEmbassyRegistrationDocument = abusEmbassyRegistrationDocument;
            iDLBase = new dlBase(abusEmbassyRegistrationDocument.idoBase);
        }

        [DataMember]
        public busEmbassyRegistrationDocument ibusEmbassyRegistrationDocument { get; private set; }

        public List<busEmbassyRegistrationDocument> SaveEmbassyRegistrationDocument()
        {
            List<busEmbassyRegistrationDocument> lstbusEmbassyRegistrationDocument = new List<busEmbassyRegistrationDocument>();
            try
            {
                if (ibusEmbassyRegistrationDocument != null && ibusEmbassyRegistrationDocument.idoBase != null && 
                    ibusEmbassyRegistrationDocument.idoBase.embassy_registration_document_id > 0)
                {
                    ibusEmbassyRegistrationDocument.idoBase.verified_by = ibusEmbassyRegistrationDocument.userInfo.userLoginID;
                    ibusEmbassyRegistrationDocument.idoBase.verified_date = DateTime.Now;
                    ibusEmbassyRegistrationDocument.idoBase.is_verified = MasterConstants.YesConst;
                    Save();
                    SaveEmbassyRegistrationDocumentRejectionReason();
                    lstbusEmbassyRegistrationDocument = LoadAllEmbassyRegistrationDocuments();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lstbusEmbassyRegistrationDocument;
        }

        private List<busEmbassyRegistrationDocument> LoadAllEmbassyRegistrationDocuments()
        {
            List<busEmbassyRegistrationDocument> lstbusEmbassyRegistrationDocument = new List<busEmbassyRegistrationDocument>();
            try
            {
                DataSet lDataSet = dlBase.SelectSP(EmbassyRegistrationConstants.SP.APP_SP_LoadAllEmbassyRegistrationDocuments, new string[] { "@EMBASSY_REGISTRATION_ID" }, new object[] { ibusEmbassyRegistrationDocument.idoBase.embassy_registration_id });
                if (lDataSet != null && lDataSet.Tables != null && lDataSet.Tables.Count > 0 && lDataSet.Tables[0] != null && lDataSet.Tables[0].Rows != null && lDataSet.Tables[0].Rows.Count > 0)
                {
                    lstbusEmbassyRegistrationDocument = blBase.GetList<busEmbassyRegistrationDocument>(lDataSet.Tables[0]);
                    List<busEmbassyRegistrationDocumentRejectionReason> lstbusEmbassyRegistrationDocumentRejectionReason = new List<busEmbassyRegistrationDocumentRejectionReason>();
                    if (lDataSet.Tables.Count > 1 && lDataSet.Tables[1] != null && lDataSet.Tables[1].Rows != null && lDataSet.Tables[1].Rows.Count > 0)
                    {
                        lstbusEmbassyRegistrationDocumentRejectionReason = blBase.GetList<busEmbassyRegistrationDocumentRejectionReason>(lDataSet.Tables[1]);
                    }
                    if (lstbusEmbassyRegistrationDocument != null && lstbusEmbassyRegistrationDocument.Count > 0 && lstbusEmbassyRegistrationDocumentRejectionReason != null && lstbusEmbassyRegistrationDocumentRejectionReason.Count > 0)
                    {
                        foreach (var item in lstbusEmbassyRegistrationDocument)
                        {
                            if (item.idoBase.document_file_id > 0)
                            {
                                item.ientDocumentFile = new srvMasterServiceUtility().OpenDocumentFile(item.idoBase.document_file_id);
                            }
                            item.idoBase.verified_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(item.idoBase.verified_by);
                            item.ilstbusEmbassyRegistrationDocumentRejectionReason = lstbusEmbassyRegistrationDocumentRejectionReason.Where(x => x.idoBase.embassy_registration_document_id == item.idoBase.embassy_registration_document_id).OrderBy(x => x.idoBase.embassy_registration_document_rejection_reason_id).ToList();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lstbusEmbassyRegistrationDocument;
        }

        private void SaveEmbassyRegistrationDocumentRejectionReason()
        {
            try
            {
                if (ibusEmbassyRegistrationDocument.ilstbusEmbassyRegistrationDocumentRejectionReason != null && ibusEmbassyRegistrationDocument.ilstbusEmbassyRegistrationDocumentRejectionReason.Count > 0)
                {
                    string reason_as_json = JsonUtility.SerializeObject(ibusEmbassyRegistrationDocument.ilstbusEmbassyRegistrationDocumentRejectionReason);
                    if (!string.IsNullOrEmpty(reason_as_json) && ibusEmbassyRegistrationDocument.idoBase.embassy_registration_document_id > 0 && 
                        ibusEmbassyRegistrationDocument.userInfo != null)
                    {
                        DataSet ldataSet = dlBase.SelectSP(EmbassyRegistrationConstants.SP.APP_SP_SaveEmbassyRegistrationDocumentRejectionReason,
                            new string[] { "@EMBASSY_REGISTRATION_DOCUMENT_ID", "@REASON_AS_JSON", "@USER_LOGIN_ID" },
                            new object[] { ibusEmbassyRegistrationDocument.idoBase.embassy_registration_document_id, reason_as_json, 
                                ibusEmbassyRegistrationDocument.userInfo.userLoginID });
                    }
                }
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
                if (ibusEmbassyRegistrationDocument != null && ibusEmbassyRegistrationDocument.idoBase.document_file_id >0)
                {
                    if (ibusEmbassyRegistrationDocument.ientDocumentFile == null)
                        ibusEmbassyRegistrationDocument.ientDocumentFile = new entDocumentFile();

                    InternalServiceLogic lInternalServiceLogic = new InternalServiceLogic();
                    ibusEmbassyRegistrationDocument.ientDocumentFile = lInternalServiceLogic.OpenDocumentFile(ibusEmbassyRegistrationDocument.idoBase.document_file_id);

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
            byte[] lbyte =null;
            try
            {
                
                if (ibusEmbassyRegistrationDocument != null && ibusEmbassyRegistrationDocument.idoBase.embassy_registration_document_id >0)
                {                    
                    Open();

                    if (ibusEmbassyRegistrationDocument.ientDocumentFile == null)
                        ibusEmbassyRegistrationDocument.ientDocumentFile = new entDocumentFile();
                    if(ibusEmbassyRegistrationDocument.idoBase.document_file_id > 0)
                    {
                        ibusEmbassyRegistrationDocument.ientDocumentFile = new srvMasterServiceUtility().OpenDocumentFile(ibusEmbassyRegistrationDocument.idoBase.document_file_id);
                        string Base64String = string.Empty;
                        if (ibusEmbassyRegistrationDocument.ientDocumentFile != null && ibusEmbassyRegistrationDocument.ientDocumentFile.FileContent != null)
                        {
                            Base64String = ibusEmbassyRegistrationDocument.ientDocumentFile.FileContent;
                            if (ibusEmbassyRegistrationDocument.ientDocumentFile.FileContent.Split(',').Count() >= 2)
                            {
                                Base64String = ibusEmbassyRegistrationDocument.ientDocumentFile.FileContent.Split(',')[1];
                            }
                            else
                            {
                                Base64String = ibusEmbassyRegistrationDocument.ientDocumentFile.FileContent.Split(',')[0];
                            }
                        }
                        else
                        {
                            Base64String = blDMS.DownloadDocumentFromContentVerse(Convert.ToInt64(ibusEmbassyRegistrationDocument.idoBase.dms_ref_no));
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

        public void OpenEmbassyRegistrationDocument()
        {
            try
            {
                if (ibusEmbassyRegistrationDocument != null && ibusEmbassyRegistrationDocument.idoBase != null && ibusEmbassyRegistrationDocument.idoBase.embassy_registration_document_id > 0)
                {
                    Open();

                    if (ibusEmbassyRegistrationDocument.ientDocumentFile == null)
                        ibusEmbassyRegistrationDocument.ientDocumentFile = new entDocumentFile();
                    if (ibusEmbassyRegistrationDocument.idoBase.document_file_id > 0)
                    {
                        ibusEmbassyRegistrationDocument.ientDocumentFile = new srvMasterServiceUtility().OpenDocumentFile(ibusEmbassyRegistrationDocument.idoBase.document_file_id);
                    }
                    ibusEmbassyRegistrationDocument.idoBase.verified_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(ibusEmbassyRegistrationDocument.idoBase.verified_by);
                    LoadEmbassyRegistrationDocumentRejectionReason();
                }

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void LoadEmbassyRegistrationDocumentRejectionReason()
        {
            try
            {
                if (ibusEmbassyRegistrationDocument != null && ibusEmbassyRegistrationDocument.idoBase != null && ibusEmbassyRegistrationDocument.idoBase.embassy_registration_document_id > 0)
                {
                    List<busEmbassyRegistrationDocumentRejectionReason> llstbusEmbassyRegistrationDocumentRejectionReason = dlBase.Select<busEmbassyRegistrationDocumentRejectionReason>(new string[] { "EMBASSY_REGISTRATION_DOCUMENT_ID" }, new string[] { "=" }, new object[] { ibusEmbassyRegistrationDocument.idoBase.embassy_registration_document_id });
                    if (llstbusEmbassyRegistrationDocumentRejectionReason != null && llstbusEmbassyRegistrationDocumentRejectionReason.Count > 0)
                    {
                        ibusEmbassyRegistrationDocument.ilstbusEmbassyRegistrationDocumentRejectionReason = llstbusEmbassyRegistrationDocumentRejectionReason;
                    }
                    else
                    {
                        LoadInitialEmbassyRegistrationDocumentRejectionReason();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void LoadInitialEmbassyRegistrationDocumentRejectionReason()
        {
            try
            {
                entconfigValueList lentconfigValueList = AdminWrapper.GetAllConfigValuesByConfigId(EmbassyRegistrationConstants.EmbassyRegistration.document_rejection_reason_id);
                if (lentconfigValueList != null && lentconfigValueList.IlistConfigValue != null && lentconfigValueList.IlistConfigValue.Count > 0)
                {
                    if (ibusEmbassyRegistrationDocument.ilstbusEmbassyRegistrationDocumentRejectionReason == null)
                    {
                        ibusEmbassyRegistrationDocument.ilstbusEmbassyRegistrationDocumentRejectionReason = new List<busEmbassyRegistrationDocumentRejectionReason>();
                    }
                    foreach (entConfigValue lentConfigValue in lentconfigValueList.IlistConfigValue)
                    {
                        busEmbassyRegistrationDocumentRejectionReason lbusEmbassyRegistrationDocumentRejectionReason = new busEmbassyRegistrationDocumentRejectionReason();
                        lbusEmbassyRegistrationDocumentRejectionReason.idoBase.reason_value = lentConfigValue.ConfigConstant;
                        lbusEmbassyRegistrationDocumentRejectionReason.idoBase.reason_description = lentConfigValue.ConfigConstDescription;
                        lbusEmbassyRegistrationDocumentRejectionReason.idoBase.embassy_registration_document_id = ibusEmbassyRegistrationDocument.idoBase.embassy_registration_document_id;
                        ibusEmbassyRegistrationDocument.ilstbusEmbassyRegistrationDocumentRejectionReason.Add(lbusEmbassyRegistrationDocumentRejectionReason);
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
