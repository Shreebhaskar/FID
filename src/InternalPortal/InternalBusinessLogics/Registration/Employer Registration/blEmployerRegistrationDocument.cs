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
    public class blEmployerRegistrationDocument : blBase
    {
        public string FileContent { get; set; }
        public long FolderId { get; set; }
        public blEmployerRegistrationDocument(busEmployerRegistrationDocument abusEmployerRegistrationDocument) : base(abusEmployerRegistrationDocument)
        {
            ibusEmployerRegistrationDocument = abusEmployerRegistrationDocument;
            iDLBase = new dlBase(abusEmployerRegistrationDocument.idoBase);
        }

        [DataMember]
        public busEmployerRegistrationDocument ibusEmployerRegistrationDocument { get; private set; }

        public List<busEmployerRegistrationDocument> SaveEmployerRegistrationDocument()
        {
            List<busEmployerRegistrationDocument> lstbusEmployerRegistrationDocument = new List<busEmployerRegistrationDocument>();
            try
            {
                if (ibusEmployerRegistrationDocument != null && ibusEmployerRegistrationDocument.idoBase != null && 
                    ibusEmployerRegistrationDocument.idoBase.employer_registration_document_id > 0)
                {
                    ibusEmployerRegistrationDocument.idoBase.verified_by = ibusEmployerRegistrationDocument.userInfo.userLoginID;
                    ibusEmployerRegistrationDocument.idoBase.verified_date = DateTime.Now;
                    ibusEmployerRegistrationDocument.idoBase.is_verified = MasterConstants.YesConst;
                    Save();
                    SaveEmployerRegistrationDocumentRejectionReason();
                    lstbusEmployerRegistrationDocument = LoadAllEmployerRegistrationDocuments();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lstbusEmployerRegistrationDocument;
        }

        private List<busEmployerRegistrationDocument> LoadAllEmployerRegistrationDocuments()
        {
            List<busEmployerRegistrationDocument> lstbusEmployerRegistrationDocument = new List<busEmployerRegistrationDocument>();
            try
            {
                DataSet lDataSet = dlBase.SelectSP(EmployerRegistrationConstants.SP.APP_SP_LoadAllEmployerRegistrationDocuments, new string[] { "@EMPLOYER_REGISTRATION_ID" }, new object[] { ibusEmployerRegistrationDocument.idoBase.employer_registration_id });
                if (lDataSet != null && lDataSet.Tables != null && lDataSet.Tables.Count > 0 && lDataSet.Tables[0] != null && lDataSet.Tables[0].Rows != null && lDataSet.Tables[0].Rows.Count > 0)
                {
                    lstbusEmployerRegistrationDocument = blBase.GetList<busEmployerRegistrationDocument>(lDataSet.Tables[0]);
                    List<busEmployerRegistrationDocumentRejectionReason> lstbusEmployerRegistrationDocumentRejectionReason = new List<busEmployerRegistrationDocumentRejectionReason>();
                    if (lDataSet.Tables.Count > 1 && lDataSet.Tables[1] != null && lDataSet.Tables[1].Rows != null && lDataSet.Tables[1].Rows.Count > 0)
                    {
                        lstbusEmployerRegistrationDocumentRejectionReason = blBase.GetList<busEmployerRegistrationDocumentRejectionReason>(lDataSet.Tables[1]);
                    }
                    if (lstbusEmployerRegistrationDocument != null && lstbusEmployerRegistrationDocument.Count > 0 && lstbusEmployerRegistrationDocumentRejectionReason != null && lstbusEmployerRegistrationDocumentRejectionReason.Count > 0)
                    {
                        foreach (var item in lstbusEmployerRegistrationDocument)
                        {
                            if (item.idoBase.document_file_id > 0)
                            {
                                item.ientDocumentFile = new srvMasterServiceUtility().OpenDocumentFile(item.idoBase.document_file_id);
                            }
                            item.idoBase.verified_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(item.idoBase.verified_by);
                            item.ilstbusEmployerRegistrationDocumentRejectionReason = lstbusEmployerRegistrationDocumentRejectionReason.Where(x => x.idoBase.employer_registration_document_id == item.idoBase.employer_registration_document_id).OrderBy(x => x.idoBase.employer_registration_document_rejection_reason_id).ToList();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lstbusEmployerRegistrationDocument;
        }

        private void SaveEmployerRegistrationDocumentRejectionReason()
        {
            try
            {
                if (ibusEmployerRegistrationDocument.ilstbusEmployerRegistrationDocumentRejectionReason != null && ibusEmployerRegistrationDocument.ilstbusEmployerRegistrationDocumentRejectionReason.Count > 0)
                {
                    string reason_as_json = JsonUtility.SerializeObject(ibusEmployerRegistrationDocument.ilstbusEmployerRegistrationDocumentRejectionReason);
                    if (!string.IsNullOrEmpty(reason_as_json) && ibusEmployerRegistrationDocument.idoBase.employer_registration_document_id > 0 && 
                        ibusEmployerRegistrationDocument.userInfo != null)
                    {
                        DataSet ldataSet = dlBase.SelectSP(EmployerRegistrationConstants.SP.APP_SP_SaveEmployerRegistrationDocumentRejectionReason,
                            new string[] { "@EMPLOYER_REGISTRATION_DOCUMENT_ID", "@REASON_AS_JSON", "@USER_LOGIN_ID" },
                            new object[] { ibusEmployerRegistrationDocument.idoBase.employer_registration_document_id, reason_as_json, 
                                ibusEmployerRegistrationDocument.userInfo.userLoginID });
                    }
                }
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
                if (ibusEmployerRegistrationDocument != null && ibusEmployerRegistrationDocument.idoBase.document_file_id >0)
                {
                    if (ibusEmployerRegistrationDocument.ientDocumentFile == null)
                        ibusEmployerRegistrationDocument.ientDocumentFile = new entDocumentFile();

                    InternalServiceLogic lInternalServiceLogic = new InternalServiceLogic();
                    ibusEmployerRegistrationDocument.ientDocumentFile = lInternalServiceLogic.OpenDocumentFile(ibusEmployerRegistrationDocument.idoBase.document_file_id);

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
                        string Base64String = string.Empty;
                        if (ibusEmployerRegistrationDocument.ientDocumentFile != null && ibusEmployerRegistrationDocument.ientDocumentFile.FileContent != null)
                        {
                            Base64String = ibusEmployerRegistrationDocument.ientDocumentFile.FileContent;
                            if (ibusEmployerRegistrationDocument.ientDocumentFile.FileContent.Split(',').Count() >= 2)
                            {
                                Base64String = ibusEmployerRegistrationDocument.ientDocumentFile.FileContent.Split(',')[1];
                            }
                            else
                            {
                                Base64String = ibusEmployerRegistrationDocument.ientDocumentFile.FileContent.Split(',')[0];
                            }
                        }
                        else
                        {
                            Base64String = blDMS.DownloadDocumentFromContentVerse(Convert.ToInt64(ibusEmployerRegistrationDocument.idoBase.dms_ref_no));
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

        public void OpenEmployerRegistrationDocument()
        {
            try
            {
                if (ibusEmployerRegistrationDocument != null && ibusEmployerRegistrationDocument.idoBase != null && ibusEmployerRegistrationDocument.idoBase.employer_registration_document_id > 0)
                {
                    Open();

                    if (ibusEmployerRegistrationDocument.ientDocumentFile == null)
                        ibusEmployerRegistrationDocument.ientDocumentFile = new entDocumentFile();
                    if (ibusEmployerRegistrationDocument.idoBase.document_file_id > 0)
                    {
                        ibusEmployerRegistrationDocument.ientDocumentFile = new srvMasterServiceUtility().OpenDocumentFile(ibusEmployerRegistrationDocument.idoBase.document_file_id);
                    }
                    ibusEmployerRegistrationDocument.idoBase.verified_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(ibusEmployerRegistrationDocument.idoBase.verified_by);
                    LoadEmployerRegistrationDocumentRejectionReason();
                }

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void LoadEmployerRegistrationDocumentRejectionReason()
        {
            try
            {
                if (ibusEmployerRegistrationDocument != null && ibusEmployerRegistrationDocument.idoBase != null && ibusEmployerRegistrationDocument.idoBase.employer_registration_document_id > 0)
                {
                    List<busEmployerRegistrationDocumentRejectionReason> llstbusEmployerRegistrationDocumentRejectionReason = dlBase.Select<busEmployerRegistrationDocumentRejectionReason>(new string[] { "EMPLOYER_REGISTRATION_DOCUMENT_ID" }, new string[] { "=" }, new object[] { ibusEmployerRegistrationDocument.idoBase.employer_registration_document_id });
                    if (llstbusEmployerRegistrationDocumentRejectionReason != null && llstbusEmployerRegistrationDocumentRejectionReason.Count > 0)
                    {
                        ibusEmployerRegistrationDocument.ilstbusEmployerRegistrationDocumentRejectionReason = llstbusEmployerRegistrationDocumentRejectionReason;
                    }
                    else
                    {
                        LoadInitialEmployerRegistrationDocumentRejectionReason();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void LoadInitialEmployerRegistrationDocumentRejectionReason()
        {
            try
            {
                entconfigValueList lentconfigValueList = AdminWrapper.GetAllConfigValuesByConfigId(EmployerRegistrationConstants.EmployerRegistration.document_rejection_reason_id);
                if (lentconfigValueList != null && lentconfigValueList.IlistConfigValue != null && lentconfigValueList.IlistConfigValue.Count > 0)
                {
                    if (ibusEmployerRegistrationDocument.ilstbusEmployerRegistrationDocumentRejectionReason == null)
                    {
                        ibusEmployerRegistrationDocument.ilstbusEmployerRegistrationDocumentRejectionReason = new List<busEmployerRegistrationDocumentRejectionReason>();
                    }
                    foreach (entConfigValue lentConfigValue in lentconfigValueList.IlistConfigValue)
                    {
                        busEmployerRegistrationDocumentRejectionReason lbusEmployerRegistrationDocumentRejectionReason = new busEmployerRegistrationDocumentRejectionReason();
                        lbusEmployerRegistrationDocumentRejectionReason.idoBase.reason_value = lentConfigValue.ConfigConstant;
                        lbusEmployerRegistrationDocumentRejectionReason.idoBase.reason_description = lentConfigValue.ConfigConstDescription;
                        lbusEmployerRegistrationDocumentRejectionReason.idoBase.employer_registration_document_id = ibusEmployerRegistrationDocument.idoBase.employer_registration_document_id;
                        ibusEmployerRegistrationDocument.ilstbusEmployerRegistrationDocumentRejectionReason.Add(lbusEmployerRegistrationDocumentRejectionReason);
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
