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
using System.Text.Json;

namespace InternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blInstitutionRegistrationDocument : blBase
    {
        public string FileContent { get; set; }
        public long FolderId { get; set; }
        public blInstitutionRegistrationDocument(busInstitutionRegistrationDocument abusInstitutionRegistrationDocument) : base(abusInstitutionRegistrationDocument)
        {
            ibusInstitutionRegistrationDocument = abusInstitutionRegistrationDocument;
            iDLBase = new dlBase(abusInstitutionRegistrationDocument.idoBase);
        }

        [DataMember]
        public busInstitutionRegistrationDocument ibusInstitutionRegistrationDocument { get; private set; }

        public List<busInstitutionRegistrationDocument> SaveInstitutionRegistrationDocument()
        {
            List<busInstitutionRegistrationDocument> lstbusInstitutionRegistrationDocument = new List<busInstitutionRegistrationDocument>();
            try
            {
                if (ibusInstitutionRegistrationDocument != null && ibusInstitutionRegistrationDocument.idoBase != null &&
                    ibusInstitutionRegistrationDocument.idoBase.institution_registration_document_id > 0)
                {
                    ibusInstitutionRegistrationDocument.idoBase.verified_by = ibusInstitutionRegistrationDocument.userInfo.userLoginID;
                    ibusInstitutionRegistrationDocument.idoBase.verified_date = DateTime.Now;
                    ibusInstitutionRegistrationDocument.idoBase.is_verified = MasterConstants.YesConst;
                    Save();
                    SaveInstitutionRegistrationDocumentRejectionReason();
                    lstbusInstitutionRegistrationDocument = LoadAllInstitutionRegistrationDocuments();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lstbusInstitutionRegistrationDocument;
        }

        private List<busInstitutionRegistrationDocument> LoadAllInstitutionRegistrationDocuments()
        {
            List<busInstitutionRegistrationDocument> lstbusInstitutionRegistrationDocument = new List<busInstitutionRegistrationDocument>();
            try
            {
                DataSet lDataSet = dlBase.SelectSP(InstitutionRegistrationConstants.SP.APP_SP_LoadAllInstitutionRegistrationDocuments, new string[] { "@INSTITUTION_REGISTRATION_ID" }, new object[] { ibusInstitutionRegistrationDocument.idoBase.institution_registration_id });
                if (lDataSet != null && lDataSet.Tables != null && lDataSet.Tables.Count > 0 && lDataSet.Tables[0] != null && lDataSet.Tables[0].Rows != null && lDataSet.Tables[0].Rows.Count > 0)
                {
                    lstbusInstitutionRegistrationDocument = blBase.GetList<busInstitutionRegistrationDocument>(lDataSet.Tables[0]);
                    List<busInstitutionRegistrationDocumentRejectionReason> lstbusInstitutionRegistrationDocumentRejectionReason = new List<busInstitutionRegistrationDocumentRejectionReason>();
                    if (lDataSet.Tables.Count > 1 && lDataSet.Tables[1] != null && lDataSet.Tables[1].Rows != null && lDataSet.Tables[1].Rows.Count > 0)
                    {
                        lstbusInstitutionRegistrationDocumentRejectionReason = blBase.GetList<busInstitutionRegistrationDocumentRejectionReason>(lDataSet.Tables[1]);
                    }
                    if (lstbusInstitutionRegistrationDocument != null && lstbusInstitutionRegistrationDocument.Count > 0 && lstbusInstitutionRegistrationDocumentRejectionReason != null && lstbusInstitutionRegistrationDocumentRejectionReason.Count > 0)
                    {
                        foreach (var item in lstbusInstitutionRegistrationDocument)
                        {
                            if (item.idoBase.document_file_id > 0)
                            {
                                item.ientDocumentFile = new srvMasterServiceUtility().OpenDocumentFile(item.idoBase.document_file_id);
                            }
                            item.idoBase.verified_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(item.idoBase.verified_by);
                            item.ilstbusInstitutionRegistrationDocumentRejectionReason = lstbusInstitutionRegistrationDocumentRejectionReason.Where(x => x.idoBase.institution_registration_document_id == item.idoBase.institution_registration_document_id).OrderBy(x => x.idoBase.institution_registration_document_rejection_reason_id).ToList();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lstbusInstitutionRegistrationDocument;
        }

        private void SaveInstitutionRegistrationDocumentRejectionReason()
        {
            try
            {

                if (ibusInstitutionRegistrationDocument.ilstbusInstitutionRegistrationDocumentRejectionReason != null && ibusInstitutionRegistrationDocument.ilstbusInstitutionRegistrationDocumentRejectionReason.Count > 0)
                {
                    string reason_as_json = System.Text.Json.JsonSerializer.Serialize(ibusInstitutionRegistrationDocument.ilstbusInstitutionRegistrationDocumentRejectionReason);
                    if (!string.IsNullOrEmpty(reason_as_json) && ibusInstitutionRegistrationDocument.idoBase.institution_registration_document_id > 0 &&
                        ibusInstitutionRegistrationDocument.userInfo != null)
                    {
                        DataSet ldataSet = dlBase.SelectSP(InstitutionRegistrationConstants.SP.APP_SP_SaveInstitutionRegistrationDocumentRejectionReason,
                            new string[] { "@INSTITUTION_REGISTRATION_DOCUMENT_ID", "@REASON_AS_JSON", "@USER_LOGIN_ID" },
                            new object[] { ibusInstitutionRegistrationDocument.idoBase.institution_registration_document_id, reason_as_json,
                                ibusInstitutionRegistrationDocument.userInfo.userLoginID });
                    }
                }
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
                if (ibusInstitutionRegistrationDocument != null && ibusInstitutionRegistrationDocument.idoBase.document_file_id > 0)
                {
                    if (ibusInstitutionRegistrationDocument.ientDocumentFile == null)
                        ibusInstitutionRegistrationDocument.ientDocumentFile = new entDocumentFile();

                    InternalServiceLogic lInternalServiceLogic = new InternalServiceLogic();
                    ibusInstitutionRegistrationDocument.ientDocumentFile = lInternalServiceLogic.OpenDocumentFile(ibusInstitutionRegistrationDocument.idoBase.document_file_id);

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
                        if (ibusInstitutionRegistrationDocument.ientDocumentFile != null && ibusInstitutionRegistrationDocument.ientDocumentFile.FileContent != null)
                        {
                            Base64String = ibusInstitutionRegistrationDocument.ientDocumentFile.FileContent;
                            if (ibusInstitutionRegistrationDocument.ientDocumentFile.FileContent.Split(',').Count() >= 2)
                            {
                                Base64String = ibusInstitutionRegistrationDocument.ientDocumentFile.FileContent.Split(',')[1];
                            }
                            else
                            {
                                Base64String = ibusInstitutionRegistrationDocument.ientDocumentFile.FileContent.Split(',')[0];
                            }
                        }
                        else
                        {
                            Base64String = blDMS.DownloadDocumentFromContentVerse(Convert.ToInt64(ibusInstitutionRegistrationDocument.idoBase.dms_ref_no));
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

        public void OpenInstitutionRegistrationDocument()
        {
            try
            {
                if (ibusInstitutionRegistrationDocument != null && ibusInstitutionRegistrationDocument.idoBase != null && ibusInstitutionRegistrationDocument.idoBase.institution_registration_document_id > 0)
                {
                    Open();

                    if (ibusInstitutionRegistrationDocument.ientDocumentFile == null)
                        ibusInstitutionRegistrationDocument.ientDocumentFile = new entDocumentFile();
                    if (ibusInstitutionRegistrationDocument.idoBase.document_file_id > 0)
                    {
                        ibusInstitutionRegistrationDocument.ientDocumentFile = new srvMasterServiceUtility().OpenDocumentFile(ibusInstitutionRegistrationDocument.idoBase.document_file_id);
                    }
                    ibusInstitutionRegistrationDocument.idoBase.verified_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(ibusInstitutionRegistrationDocument.idoBase.verified_by);
                    LoadInstitutionRegistrationDocumentRejectionReason();
                }

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void LoadInstitutionRegistrationDocumentRejectionReason()
        {
            try
            {
                if (ibusInstitutionRegistrationDocument != null && ibusInstitutionRegistrationDocument.idoBase != null && ibusInstitutionRegistrationDocument.idoBase.institution_registration_document_id > 0)
                {
                    List<busInstitutionRegistrationDocumentRejectionReason> llstbusInstitutionRegistrationDocumentRejectionReason = dlBase.Select<busInstitutionRegistrationDocumentRejectionReason>(new string[] { "INSTITUTION_REGISTRATION_DOCUMENT_ID" }, new string[] { "=" }, new object[] { ibusInstitutionRegistrationDocument.idoBase.institution_registration_document_id });
                    if (llstbusInstitutionRegistrationDocumentRejectionReason != null && llstbusInstitutionRegistrationDocumentRejectionReason.Count > 0)
                    {
                        ibusInstitutionRegistrationDocument.ilstbusInstitutionRegistrationDocumentRejectionReason = llstbusInstitutionRegistrationDocumentRejectionReason;
                    }
                    else
                    {
                        LoadInitialInstitutionRegistrationDocumentRejectionReason();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void LoadInitialInstitutionRegistrationDocumentRejectionReason()
        {
            try
            {
                entconfigValueList lentconfigValueList = AdminWrapper.GetAllConfigValuesByConfigId(InstitutionRegistrationConstants.InstitutionRegistration.document_rejection_reason_id);
                if (lentconfigValueList != null && lentconfigValueList.IlistConfigValue != null && lentconfigValueList.IlistConfigValue.Count > 0)
                {
                    if (ibusInstitutionRegistrationDocument.ilstbusInstitutionRegistrationDocumentRejectionReason == null)
                    {
                        ibusInstitutionRegistrationDocument.ilstbusInstitutionRegistrationDocumentRejectionReason = new List<busInstitutionRegistrationDocumentRejectionReason>();
                    }
                    foreach (entConfigValue lentConfigValue in lentconfigValueList.IlistConfigValue)
                    {
                        busInstitutionRegistrationDocumentRejectionReason lbusInstitutionRegistrationDocumentRejectionReason = new busInstitutionRegistrationDocumentRejectionReason();
                        lbusInstitutionRegistrationDocumentRejectionReason.idoBase.reason_value = lentConfigValue.ConfigConstant;
                        lbusInstitutionRegistrationDocumentRejectionReason.idoBase.reason_description = lentConfigValue.ConfigConstDescription;
                        lbusInstitutionRegistrationDocumentRejectionReason.idoBase.institution_registration_document_id = ibusInstitutionRegistrationDocument.idoBase.institution_registration_document_id;
                        ibusInstitutionRegistrationDocument.ilstbusInstitutionRegistrationDocumentRejectionReason.Add(lbusInstitutionRegistrationDocumentRejectionReason);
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
