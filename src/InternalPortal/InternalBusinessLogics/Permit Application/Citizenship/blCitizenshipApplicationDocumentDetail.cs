using AdminUtility;
using ApplicationConstants;
using ApplicationObjects;
using ApplicationServiceUtility;
using ExternalServiceLogics;
using Galaxy.BaseObjectLogics;
using Galaxy.Common;
using ITGAdminServiceContract;
using Master.Entity;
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
    public class blCitizenshipApplicationDocumentDetail : blBase
    {
        public blCitizenshipApplicationDocumentDetail(busCitizenshipApplicationDocumentDetail abusCitizenshipApplicationDocumentDetail) : base(abusCitizenshipApplicationDocumentDetail)
        {
            ibusCitizenshipApplicationDocumentDetail = abusCitizenshipApplicationDocumentDetail;
            iDLBase = new dlBase(abusCitizenshipApplicationDocumentDetail.idoBase);
        }

        [DataMember]
        public busCitizenshipApplicationDocumentDetail ibusCitizenshipApplicationDocumentDetail { get; private set; }


        public void OpenCitizenshipAppDocumentDetail()
        {
            try
            {
                if (ibusCitizenshipApplicationDocumentDetail.idoBase != null && ibusCitizenshipApplicationDocumentDetail.idoBase.citizenship_application_document_detail_id > 0)
                {
                    Open();
                    LoadDocumentFile(ibusCitizenshipApplicationDocumentDetail.idoBase.document_file_id);
                    LoadCitizenshipApplicationDocumentRejectionReason();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
        public void OpenMailExemptionApplicationDocumentsDetail()
        {
            try
            {
                Open();
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }


        private void LoadCitizenshipApplicationDocumentRejectionReason()
        {
            try
            {
                if (ibusCitizenshipApplicationDocumentDetail != null && ibusCitizenshipApplicationDocumentDetail.idoBase != null && ibusCitizenshipApplicationDocumentDetail.idoBase.citizenship_application_document_detail_id > 0)
                {
                    List<cdoCitizenshipApplicationDocumentDetailRejectionReason> lstcdoCitizenshipApplicationDocumentDetailRejectionReason = dlBase.Select<cdoCitizenshipApplicationDocumentDetailRejectionReason>(new string[] { "CITIZENSHIP_APPLICATION_DOCUMENT_DETAIL_ID" }, new string[] { "=" }, new object[] { ibusCitizenshipApplicationDocumentDetail.idoBase.citizenship_application_document_detail_id });
                    if (lstcdoCitizenshipApplicationDocumentDetailRejectionReason != null && lstcdoCitizenshipApplicationDocumentDetailRejectionReason.Count > 0)
                    {
                        entconfigValueList lentconfigValueList = AdminWrapper.GetAllConfigValuesByConfigId(PermitApplicationConstants.PermitApplication.document_rejection_reason_id);
                        foreach (cdoCitizenshipApplicationDocumentDetailRejectionReason lcdoCitizenshipApplicationDocumentDetailRejectionReason in lstcdoCitizenshipApplicationDocumentDetailRejectionReason)
                        {
                            busCitizenshipApplicationDocumentDetailRejectionReason lbusCitizenshipApplicationDocumentDetailRejectionReason = new busCitizenshipApplicationDocumentDetailRejectionReason();
                            lbusCitizenshipApplicationDocumentDetailRejectionReason.idoBase = lcdoCitizenshipApplicationDocumentDetailRejectionReason;
                            entConfigValue lentConfigValue = lentconfigValueList.IlistConfigValue.Where(x => x.ConfigConstant == lcdoCitizenshipApplicationDocumentDetailRejectionReason.reason_value).FirstOrDefault();
                            lbusCitizenshipApplicationDocumentDetailRejectionReason.idoBase.reason_description = lentConfigValue != null ? lentConfigValue.ConfigConstDescription : "";
                            ibusCitizenshipApplicationDocumentDetail.ilstbusCitizenshipApplicationDocumentDetailRejectionReason.Add(lbusCitizenshipApplicationDocumentDetailRejectionReason);
                        }
                    }
                    else
                    {
                        LoadInitialCitizenshipApplicationRejectionReason();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void LoadInitialCitizenshipApplicationRejectionReason()
        {
            try
            {
                entconfigValueList lentconfigValueList = AdminWrapper.GetAllConfigValuesByConfigId(PermitApplicationConstants.PermitApplication.document_rejection_reason_id);
                if (lentconfigValueList != null && lentconfigValueList.IlistConfigValue != null && lentconfigValueList.IlistConfigValue.Count > 0)
                {
                    if (ibusCitizenshipApplicationDocumentDetail.ilstbusCitizenshipApplicationDocumentDetailRejectionReason == null)
                    {
                        ibusCitizenshipApplicationDocumentDetail.ilstbusCitizenshipApplicationDocumentDetailRejectionReason = new List<busCitizenshipApplicationDocumentDetailRejectionReason>();
                    }
                    foreach (entConfigValue lentConfigValue in lentconfigValueList.IlistConfigValue)
                    {
                        busCitizenshipApplicationDocumentDetailRejectionReason lbusCitizenshipApplicationDocumentDetailRejectionReason = new busCitizenshipApplicationDocumentDetailRejectionReason();
                        lbusCitizenshipApplicationDocumentDetailRejectionReason.idoBase.reason_value = lentConfigValue.ConfigConstant;
                        lbusCitizenshipApplicationDocumentDetailRejectionReason.idoBase.reason_description = lentConfigValue.ConfigConstDescription;
                        lbusCitizenshipApplicationDocumentDetailRejectionReason.idoBase.citizenship_application_document_detail_id = ibusCitizenshipApplicationDocumentDetail.idoBase.citizenship_application_document_detail_id;
                        ibusCitizenshipApplicationDocumentDetail.ilstbusCitizenshipApplicationDocumentDetailRejectionReason.Add(lbusCitizenshipApplicationDocumentDetailRejectionReason);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void LoadDocumentFile(long document_file_id)
        {
            entDocumentFile lentDocumentFile = new entDocumentFile();
            try
            {
                if (ibusCitizenshipApplicationDocumentDetail.ientDocumentFile == null)
                    ibusCitizenshipApplicationDocumentDetail.ientDocumentFile = new entDocumentFile();

                if (document_file_id > 0)
                {
                    ibusCitizenshipApplicationDocumentDetail.ientDocumentFile.DocumentFileId = document_file_id;
                    ibusCitizenshipApplicationDocumentDetail.ientDocumentFile = OpenDocumentFile(ibusCitizenshipApplicationDocumentDetail.ientDocumentFile.DocumentFileId);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }

        }


        public entDocumentFile OpenDocumentFile(long aentDocumentFile)
        {
            entDocumentFile lentDocumentFile = new entDocumentFile();
            try
            {
                if (aentDocumentFile > 0)
                {
                    PortalRegistrationLogic lPortalRegistrationLogic = new PortalRegistrationLogic();
                    lentDocumentFile = lPortalRegistrationLogic.OpenDocumentFile(aentDocumentFile);
                }
                return lentDocumentFile;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        internal void SaveCitizenshipApplicationDocumentDetail()
        {

            try
            {
                if (ibusCitizenshipApplicationDocumentDetail != null && ibusCitizenshipApplicationDocumentDetail.idoBase != null && ibusCitizenshipApplicationDocumentDetail.ientDocumentFile != null)
                {
                    ibusCitizenshipApplicationDocumentDetail.ientDocumentFile.ReferenceTypeId = MasterConstants.DMS.ReferenceType.ReferenceType_id;
                    //ibusWorkPermitApplicationDocumentsDetail.ientDocumentFile.ReferenceTypeValue = MasterConstants.DMS.ReferenceType.Work_Permit_Application;

                    if (!string.IsNullOrEmpty(ibusCitizenshipApplicationDocumentDetail.ientDocumentFile.FileContent))
                    {
                        PortalRegistrationLogic lPortalRegistrationLogic = new PortalRegistrationLogic();
                        ibusCitizenshipApplicationDocumentDetail.ientDocumentFile = lPortalRegistrationLogic.SaveDocumentFile(ibusCitizenshipApplicationDocumentDetail.ientDocumentFile);
                    }
                    if (ibusCitizenshipApplicationDocumentDetail.ientDocumentFile != null && ibusCitizenshipApplicationDocumentDetail.ientDocumentFile.DocumentFileId > 0)
                    {
                        ibusCitizenshipApplicationDocumentDetail.idoBase.document_file_id = ibusCitizenshipApplicationDocumentDetail.ientDocumentFile.DocumentFileId;
                        Save();
                    }


                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }

        }

        internal void SaveCitizenshipDocumentDetails()
        {
            try
            {
                if (ibusCitizenshipApplicationDocumentDetail != null && ibusCitizenshipApplicationDocumentDetail.idoBase != null && ibusCitizenshipApplicationDocumentDetail.ientDocumentFile != null)
                {
                    ibusCitizenshipApplicationDocumentDetail.ientDocumentFile.ReferenceTypeId = MasterConstants.DMS.ReferenceType.ReferenceType_id;
                    //ibusWorkPermitApplicationDocumentsDetail.ientDocumentFile.ReferenceTypeValue = MasterConstants.DMS.ReferenceType.Work_Permit_Application;

                    if (!string.IsNullOrEmpty(ibusCitizenshipApplicationDocumentDetail.ientDocumentFile.FileContent))
                    {
                        PortalRegistrationLogic lPortalRegistrationLogic = new PortalRegistrationLogic();
                        ibusCitizenshipApplicationDocumentDetail.ientDocumentFile = lPortalRegistrationLogic.SaveDocumentFile(ibusCitizenshipApplicationDocumentDetail.ientDocumentFile);
                    }
                    if (ibusCitizenshipApplicationDocumentDetail.ientDocumentFile != null && ibusCitizenshipApplicationDocumentDetail.ientDocumentFile.DocumentFileId > 0)
                    {
                        ibusCitizenshipApplicationDocumentDetail.idoBase.document_file_id = ibusCitizenshipApplicationDocumentDetail.ientDocumentFile.DocumentFileId;
                        Save();
                    }


                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void DeleteCitizenshipAppDocumentFile()
        {
            try
            {
                if (ibusCitizenshipApplicationDocumentDetail.errorMsgList == null)
                    ibusCitizenshipApplicationDocumentDetail.errorMsgList = new List<uMessage>();

                if (ibusCitizenshipApplicationDocumentDetail != null && ibusCitizenshipApplicationDocumentDetail.idoBase != null && ibusCitizenshipApplicationDocumentDetail.idoBase.citizenship_application_document_detail_id > 0)
                {
                    if (ibusCitizenshipApplicationDocumentDetail.ientDocumentFile != null && ibusCitizenshipApplicationDocumentDetail.ientDocumentFile.DocumentFileId > 0)
                    {
                        PortalRegistrationLogic lPortalRegistrationLogic = new PortalRegistrationLogic();
                        ibusCitizenshipApplicationDocumentDetail.ientDocumentFile = lPortalRegistrationLogic.DeleteDocumentFile(ibusCitizenshipApplicationDocumentDetail.ientDocumentFile.DocumentFileId);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void DeleteCitizenshipAppDocumentDetail()
        {
            try
            {
                if (ibusCitizenshipApplicationDocumentDetail.errorMsgList == null)
                    ibusCitizenshipApplicationDocumentDetail.errorMsgList = new List<uMessage>();

                if (ibusCitizenshipApplicationDocumentDetail != null && ibusCitizenshipApplicationDocumentDetail.idoBase != null && ibusCitizenshipApplicationDocumentDetail.idoBase.citizenship_application_document_detail_id > 0)
                {
                    Open();
                    HardDelete();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public List<busCitizenshipApplicationDocumentDetail> SaveCitizenshipApplicationDocumentsDetail()
        {
            List<busCitizenshipApplicationDocumentDetail> lstbusCitizenshipApplicationDocumentDetail = new List<busCitizenshipApplicationDocumentDetail>();
            try
            {
                if (ibusCitizenshipApplicationDocumentDetail != null && ibusCitizenshipApplicationDocumentDetail.idoBase != null && ibusCitizenshipApplicationDocumentDetail.idoBase.citizenship_application_document_detail_id > 0)
                {
                    ibusCitizenshipApplicationDocumentDetail.idoBase.changed_by = ibusCitizenshipApplicationDocumentDetail.userInfo.userLoginID;
                    Save();
                    SaveCitizenshipApplicationDocumentsDetailRejectionReason();
                    lstbusCitizenshipApplicationDocumentDetail = LoadAllcitizenshipApplicationDocumentsDetails();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lstbusCitizenshipApplicationDocumentDetail;
        }

        private void SaveCitizenshipApplicationDocumentsDetailRejectionReason()
        {
            try
            {
                if (ibusCitizenshipApplicationDocumentDetail.ilstbusCitizenshipApplicationDocumentDetailRejectionReason != null && ibusCitizenshipApplicationDocumentDetail.ilstbusCitizenshipApplicationDocumentDetailRejectionReason.Count > 0)
                {
                    string reason_as_json = JsonUtility.SerializeObject(ibusCitizenshipApplicationDocumentDetail.ilstbusCitizenshipApplicationDocumentDetailRejectionReason);
                    if (!string.IsNullOrEmpty(reason_as_json) && ibusCitizenshipApplicationDocumentDetail.idoBase.citizenship_application_document_detail_id > 0 && ibusCitizenshipApplicationDocumentDetail.userInfo != null)
                    {
                        DataSet ldataSet = dlBase.SelectSP(PermitApplicationConstants.SP_Name.APP_SP_SaveCitizenshipApplicationDocumentsDetailRejectionReason,
                            new string[] { "@STUDY_PERMIT_APPLICATION_DOCUMENT_DETAIL_ID", "@REASON_AS_JSON", "@USER_LOGIN_ID" },
                            new object[] { ibusCitizenshipApplicationDocumentDetail.idoBase.citizenship_application_document_detail_id, reason_as_json, ibusCitizenshipApplicationDocumentDetail.userInfo.userLoginID });
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private List<busCitizenshipApplicationDocumentDetail> LoadAllcitizenshipApplicationDocumentsDetails()
        {
            List<busCitizenshipApplicationDocumentDetail> lstbusCitizenshipApplicationDocumentDetail = new List<busCitizenshipApplicationDocumentDetail>();
            try
            {
                DataSet lDataSet = dlBase.SelectSP(PermitApplicationConstants.SP_Name.APP_SP_LoadAllcitizenshipApplicationDocumentsDetails, new string[] { "@CITIZENSHIP_APPLICATION_DOCUMENT_ID" }, new object[] { ibusCitizenshipApplicationDocumentDetail.idoBase.citizenship_application_document_id });
                if (lDataSet != null && lDataSet.Tables != null && lDataSet.Tables.Count > 0 && lDataSet.Tables[0] != null && lDataSet.Tables[0].Rows != null && lDataSet.Tables[0].Rows.Count > 0)
                {
                    lstbusCitizenshipApplicationDocumentDetail = blBase.GetList<busCitizenshipApplicationDocumentDetail>(lDataSet.Tables[0]);
                    List<busCitizenshipApplicationDocumentDetailRejectionReason> lstbusCitizenshipApplicationDocumentDetailRejectionReason = new List<busCitizenshipApplicationDocumentDetailRejectionReason>();
                    if (lDataSet.Tables.Count > 1 && lDataSet.Tables[1] != null && lDataSet.Tables[1].Rows != null && lDataSet.Tables[1].Rows.Count > 0)
                    {
                        lstbusCitizenshipApplicationDocumentDetailRejectionReason = blBase.GetList<busCitizenshipApplicationDocumentDetailRejectionReason>(lDataSet.Tables[1]);
                    }
                    if (lstbusCitizenshipApplicationDocumentDetailRejectionReason != null && lstbusCitizenshipApplicationDocumentDetailRejectionReason.Count > 0 && lstbusCitizenshipApplicationDocumentDetailRejectionReason != null && lstbusCitizenshipApplicationDocumentDetailRejectionReason.Count > 0)
                    {
                        foreach (var item in lstbusCitizenshipApplicationDocumentDetail)
                        {
                            if (item.idoBase.document_file_id > 0)
                            {
                                item.ientDocumentFile = new srvMasterServiceUtility().OpenDocumentFile(item.idoBase.document_file_id);
                            }
                            item.idoBase.changed_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(item.idoBase.changed_by);
                            item.ilstbusCitizenshipApplicationDocumentDetailRejectionReason = lstbusCitizenshipApplicationDocumentDetailRejectionReason.Where(x => x.idoBase.citizenship_application_document_detail_id == item.idoBase.citizenship_application_document_detail_id).OrderBy(x => x.idoBase.citizenship_application_document_detail_rejection_reason_id).ToList();

                            CalculateDocumentExpiryDays(item);

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lstbusCitizenshipApplicationDocumentDetail;
        }
        public void CalculateDocumentExpiryDays(busCitizenshipApplicationDocumentDetail abusCitizenshipApplicationDocumentDetail)
        {
            try
            {
                if (abusCitizenshipApplicationDocumentDetail?.idoBase?.issued_date != null)
                {
                    long obj = ((long)(abusCitizenshipApplicationDocumentDetail.idoBase.issued_date.Value.Date - DateTime.Now).TotalDays);

                    if (obj > 0)
                    {
                        abusCitizenshipApplicationDocumentDetail.idoBase.str_expiry_comment = string.Format("{0} Days To Expiry", obj);
                    }
                    else
                    {
                        abusCitizenshipApplicationDocumentDetail.idoBase.str_expiry_comment = string.Format("Expired");
                    }

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public List<busCitizenshipApplicationDocumentDetailRejectionReason> LoadMailCitizenshipApplicationDocumentRejectionReason()
        {
            List<busCitizenshipApplicationDocumentDetailRejectionReason> lstbusCitizenshipApplicationDocumentDetailRejectionReason = new List<busCitizenshipApplicationDocumentDetailRejectionReason>();

            try
            {
                if (ibusCitizenshipApplicationDocumentDetail != null &&
                    ibusCitizenshipApplicationDocumentDetail.idoBase != null &&
                    ibusCitizenshipApplicationDocumentDetail.idoBase.citizenship_application_document_detail_id > 0)
                {
                    lstbusCitizenshipApplicationDocumentDetailRejectionReason = dlBase.Select<busCitizenshipApplicationDocumentDetailRejectionReason>(
                        new string[] { "CITIZENSHIP_APPLICATION_DOCUMENT_DETAIL_ID" },
                        new string[] { "=" },
                        new object[] { ibusCitizenshipApplicationDocumentDetail.idoBase.citizenship_application_document_detail_id });

                    if (lstbusCitizenshipApplicationDocumentDetailRejectionReason != null && lstbusCitizenshipApplicationDocumentDetailRejectionReason.Count > 0)
                    {
                        ibusCitizenshipApplicationDocumentDetail.ilstbusCitizenshipApplicationDocumentDetailRejectionReason = lstbusCitizenshipApplicationDocumentDetailRejectionReason;
                    }
                }

                return lstbusCitizenshipApplicationDocumentDetailRejectionReason;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }


    }
}
