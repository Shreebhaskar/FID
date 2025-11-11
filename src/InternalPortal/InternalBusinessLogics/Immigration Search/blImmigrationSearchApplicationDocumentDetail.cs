using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using AdminUtility;
using ApplicationConstants;
using ApplicationObjects;
using ApplicationServiceUtility;
using ApplicationUtility;
using ExternalServiceLogics;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using InternalServiceLogics;
using ITGAdminServiceContract;
using Master.Entity;

namespace InternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blImmigrationSearchApplicationDocumentDetail : blBase
    {
        public blImmigrationSearchApplicationDocumentDetail(busImmigrationSearchApplicationDocumentDetail abusImmigrationSearchApplicationDocumentDetail) : base(abusImmigrationSearchApplicationDocumentDetail)
        {
            ibusImmigrationSearchApplicationDocumentDetail = abusImmigrationSearchApplicationDocumentDetail;
            iDLBase = new dlBase(abusImmigrationSearchApplicationDocumentDetail.idoBase);
        }
        [DataMember]
        public busImmigrationSearchApplicationDocumentDetail ibusImmigrationSearchApplicationDocumentDetail { get; private set; }


        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }

        public void OpenImmigrationSearchAppDocumentDetail()
        {
            try
            {
                if (ibusImmigrationSearchApplicationDocumentDetail.idoBase != null && ibusImmigrationSearchApplicationDocumentDetail.idoBase.immigration_search_application_document_detail_id > 0)
                {
                    Open();
                    LoadDocumentFile(ibusImmigrationSearchApplicationDocumentDetail.idoBase.document_file_id);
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
                if (ibusImmigrationSearchApplicationDocumentDetail.ientDocumentFile == null)
                    ibusImmigrationSearchApplicationDocumentDetail.ientDocumentFile = new entDocumentFile();

                if (document_file_id > 0)
                {
                    ibusImmigrationSearchApplicationDocumentDetail.ientDocumentFile.DocumentFileId = document_file_id;
                    ibusImmigrationSearchApplicationDocumentDetail.ientDocumentFile = OpenDocumentFile(ibusImmigrationSearchApplicationDocumentDetail.ientDocumentFile.DocumentFileId);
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
        public void DeleteImmigrationSearchAppDocumentFile()
        {
            try
            {
                if (ibusImmigrationSearchApplicationDocumentDetail.errorMsgList == null)
                    ibusImmigrationSearchApplicationDocumentDetail.errorMsgList = new List<uMessage>();

                if (ibusImmigrationSearchApplicationDocumentDetail != null && ibusImmigrationSearchApplicationDocumentDetail.idoBase != null && ibusImmigrationSearchApplicationDocumentDetail.idoBase.immigration_search_application_document_detail_id > 0)
                {
                    if (ibusImmigrationSearchApplicationDocumentDetail.ientDocumentFile != null && ibusImmigrationSearchApplicationDocumentDetail.ientDocumentFile.DocumentFileId > 0)
                    {
                        PortalRegistrationLogic lPortalRegistrationLogic = new PortalRegistrationLogic();
                        ibusImmigrationSearchApplicationDocumentDetail.ientDocumentFile = lPortalRegistrationLogic.DeleteDocumentFile(ibusImmigrationSearchApplicationDocumentDetail.ientDocumentFile.DocumentFileId);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void DeleteImmigrationSearchAppDocumentDetail()
        {
            try
            {
                if (ibusImmigrationSearchApplicationDocumentDetail.errorMsgList == null)
                    ibusImmigrationSearchApplicationDocumentDetail.errorMsgList = new List<uMessage>();

                if (ibusImmigrationSearchApplicationDocumentDetail != null && ibusImmigrationSearchApplicationDocumentDetail.idoBase != null && ibusImmigrationSearchApplicationDocumentDetail.idoBase.immigration_search_application_document_detail_id > 0)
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

        public void SaveImmigrationSearchApplicationDocumentDetails()
        {
            try
            {
                if (ibusImmigrationSearchApplicationDocumentDetail != null && ibusImmigrationSearchApplicationDocumentDetail.idoBase != null && ibusImmigrationSearchApplicationDocumentDetail.ientDocumentFile != null)
                {
                    ibusImmigrationSearchApplicationDocumentDetail.ientDocumentFile.ReferenceTypeId = MasterConstants.DMS.ReferenceType.ReferenceType_id;


                    if (!string.IsNullOrEmpty(ibusImmigrationSearchApplicationDocumentDetail.ientDocumentFile.FileContent))
                    {
                        PortalRegistrationLogic lPortalRegistrationLogic = new PortalRegistrationLogic();
                        ibusImmigrationSearchApplicationDocumentDetail.ientDocumentFile = lPortalRegistrationLogic.SaveDocumentFile(ibusImmigrationSearchApplicationDocumentDetail.ientDocumentFile);
                    }
                    if (ibusImmigrationSearchApplicationDocumentDetail.ientDocumentFile != null && ibusImmigrationSearchApplicationDocumentDetail.ientDocumentFile.DocumentFileId > 0)
                    {
                        ibusImmigrationSearchApplicationDocumentDetail.idoBase.document_file_id = ibusImmigrationSearchApplicationDocumentDetail.ientDocumentFile.DocumentFileId;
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


        public void OpenImmigrationSearchApplicationDocumentsDetail()
        {
            try
            {
                if (ibusImmigrationSearchApplicationDocumentDetail != null && ibusImmigrationSearchApplicationDocumentDetail.idoBase != null && ibusImmigrationSearchApplicationDocumentDetail.idoBase.immigration_search_application_document_detail_id > 0)
                {
                    Open();
                    LoadImmigrationSearchApplicationDocumentFile();
                    LoadImmigrationSearchApplicationDocumentRejectionReason();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void LoadImmigrationSearchApplicationDocumentRejectionReason()
        {
            try
            {
                if (ibusImmigrationSearchApplicationDocumentDetail != null && ibusImmigrationSearchApplicationDocumentDetail.idoBase != null && ibusImmigrationSearchApplicationDocumentDetail.idoBase.immigration_search_application_document_detail_id > 0)
                {
                    List<cdoImmigrationSearchApplicationDocumentDetailRejectionReason> lstcdoImmigrationSearchApplicationDocumentDetailRejectionReason = dlBase.Select<cdoImmigrationSearchApplicationDocumentDetailRejectionReason>(new string[] { "IMMIGRATION_SEARCH_APPLICATION_DOCUMENT_DETAIL_ID" }, new string[] { "=" }, new object[] { ibusImmigrationSearchApplicationDocumentDetail.idoBase.immigration_search_application_document_detail_id });
                    if (lstcdoImmigrationSearchApplicationDocumentDetailRejectionReason != null && lstcdoImmigrationSearchApplicationDocumentDetailRejectionReason.Count > 0)
                    {
                        entconfigValueList lentconfigValueList = AdminWrapper.GetAllConfigValuesByConfigId(PermitApplicationConstants.PermitApplication.document_rejection_reason_id);
                        foreach (cdoImmigrationSearchApplicationDocumentDetailRejectionReason lcdoImmigrationSearchApplicationDocumentDetailRejectionReason in lstcdoImmigrationSearchApplicationDocumentDetailRejectionReason)
                        {
                            busImmigrationSearchApplicationDocumentDetailRejectionReason lbusImmigrationSearchApplicationDocumentDetailRejectionReason = new busImmigrationSearchApplicationDocumentDetailRejectionReason();
                            lbusImmigrationSearchApplicationDocumentDetailRejectionReason.idoBase = lcdoImmigrationSearchApplicationDocumentDetailRejectionReason;
                            entConfigValue lentConfigValue = lentconfigValueList.IlistConfigValue.Where(x => x.ConfigConstant == lcdoImmigrationSearchApplicationDocumentDetailRejectionReason.reason_value).FirstOrDefault();
                            lbusImmigrationSearchApplicationDocumentDetailRejectionReason.idoBase.reason_description = lentConfigValue != null ? lentConfigValue.ConfigConstDescription : "";
                            ibusImmigrationSearchApplicationDocumentDetail.ilstbusImmigrationSearchApplicationDocumentDetailRejectionReason.Add(lbusImmigrationSearchApplicationDocumentDetailRejectionReason);
                        }
                    }
                    else
                    {
                        LoadInitialImmigrationSearchApplicationRejectionReason();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void LoadInitialImmigrationSearchApplicationRejectionReason()
        {
            try
            {
                entconfigValueList lentconfigValueList = AdminWrapper.GetAllConfigValuesByConfigId(PermitApplicationConstants.PermitApplication.document_rejection_reason_id);
                if (lentconfigValueList != null && lentconfigValueList.IlistConfigValue != null && lentconfigValueList.IlistConfigValue.Count > 0)
                {
                    if (ibusImmigrationSearchApplicationDocumentDetail.ilstbusImmigrationSearchApplicationDocumentDetailRejectionReason == null)
                    {
                        ibusImmigrationSearchApplicationDocumentDetail.ilstbusImmigrationSearchApplicationDocumentDetailRejectionReason = new List<busImmigrationSearchApplicationDocumentDetailRejectionReason>();
                    }
                    foreach (entConfigValue lentConfigValue in lentconfigValueList.IlistConfigValue)
                    {
                        busImmigrationSearchApplicationDocumentDetailRejectionReason lbusImmigrationSearchApplicationDocumentDetailRejectionReason = new busImmigrationSearchApplicationDocumentDetailRejectionReason();
                        lbusImmigrationSearchApplicationDocumentDetailRejectionReason.idoBase.reason_value = lentConfigValue.ConfigConstant;
                        lbusImmigrationSearchApplicationDocumentDetailRejectionReason.idoBase.reason_description = lentConfigValue.ConfigConstDescription;
                        lbusImmigrationSearchApplicationDocumentDetailRejectionReason.idoBase.immigration_search_application_document_detail_id = ibusImmigrationSearchApplicationDocumentDetail.idoBase.immigration_search_application_document_detail_id;
                        ibusImmigrationSearchApplicationDocumentDetail.ilstbusImmigrationSearchApplicationDocumentDetailRejectionReason.Add(lbusImmigrationSearchApplicationDocumentDetailRejectionReason);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }


        public void LoadImmigrationSearchApplicationDocumentFile()
        {
            if (ibusImmigrationSearchApplicationDocumentDetail != null)
            {
                if (ibusImmigrationSearchApplicationDocumentDetail.ientDocumentFile == null)
                    ibusImmigrationSearchApplicationDocumentDetail.ientDocumentFile = new entDocumentFile();
                if (!string.IsNullOrWhiteSpace(ibusImmigrationSearchApplicationDocumentDetail.idoBase.changed_by))
                {
                    ibusImmigrationSearchApplicationDocumentDetail.idoBase.changed_by_full_name = AdminUtility.AdminWrapper.GetUserFullNameByUserLoginId(ibusImmigrationSearchApplicationDocumentDetail.idoBase.changed_by);
                }
                iDLBase.UpdateConfigValueDescription();
                InternalServiceLogic lInternalServiceLogic = new InternalServiceLogic();
                ibusImmigrationSearchApplicationDocumentDetail.ientDocumentFile = lInternalServiceLogic.OpenDocumentFile(ibusImmigrationSearchApplicationDocumentDetail.idoBase.document_file_id);
            }
        }

        public List<busImmigrationSearchApplicationDocumentDetail> SaveImmigrationSearchDocumentDetails()
        {
            List<busImmigrationSearchApplicationDocumentDetail> lstbusImmigrationSearchApplicationDocumentDetail = new List<busImmigrationSearchApplicationDocumentDetail>();
            try
            {
                if (ibusImmigrationSearchApplicationDocumentDetail != null && ibusImmigrationSearchApplicationDocumentDetail.idoBase != null && ibusImmigrationSearchApplicationDocumentDetail.idoBase.immigration_search_application_document_detail_id > 0)
                {
                    ibusImmigrationSearchApplicationDocumentDetail.idoBase.changed_by = ibusImmigrationSearchApplicationDocumentDetail.userInfo.userLoginID;
                    Save();
                    SaveImmigrationSearchApplicationDocumentsDetailRejectionReason();
                    lstbusImmigrationSearchApplicationDocumentDetail = LoadAllImmigrationSearchApplicationDocumentsDetails();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lstbusImmigrationSearchApplicationDocumentDetail;
        }

        public void SaveImmigrationSearchApplicationDocumentsDetailRejectionReason()
        {
            try
            {
                if (ibusImmigrationSearchApplicationDocumentDetail.ilstbusImmigrationSearchApplicationDocumentDetailRejectionReason != null && ibusImmigrationSearchApplicationDocumentDetail.ilstbusImmigrationSearchApplicationDocumentDetailRejectionReason.Count > 0)
                {
                    string reason_as_json = JsonUtility.SerializeObject(ibusImmigrationSearchApplicationDocumentDetail.ilstbusImmigrationSearchApplicationDocumentDetailRejectionReason);
                    if (!string.IsNullOrEmpty(reason_as_json) && ibusImmigrationSearchApplicationDocumentDetail.idoBase.immigration_search_application_document_detail_id > 0 && ibusImmigrationSearchApplicationDocumentDetail.userInfo != null)
                    {
                        DataSet ldataSet = dlBase.SelectSP(PermitApplicationConstants.SP_Name.APP_SP_SaveImmigrationSearchApplicationDocumentsDetailRejectionReason,
                            new string[] { "@IMMIGRATION_SEARCH_APPLICATION_DOCUMENT_DETAIL_ID", "@REASON_AS_JSON", "@USER_LOGIN_ID" },
                            new object[] { ibusImmigrationSearchApplicationDocumentDetail.idoBase.immigration_search_application_document_detail_id, reason_as_json, ibusImmigrationSearchApplicationDocumentDetail.userInfo.userLoginID });
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public List<busImmigrationSearchApplicationDocumentDetail> LoadAllImmigrationSearchApplicationDocumentsDetails()
        {
            List<busImmigrationSearchApplicationDocumentDetail> lstbusImmigrationSearchApplicationDocumentDetail = new List<busImmigrationSearchApplicationDocumentDetail>();
            try
            {
                DataSet lDataSet = dlBase.SelectSP("APP_SP_LoadAllImmigrationSearchApplicationDocumentsDetails", new string[] { "@IMMIGRATION_SEARCH_APPLICATION_DOCUMENTS_ID" }, new object[] { ibusImmigrationSearchApplicationDocumentDetail.idoBase.immigration_search_application_documents_id });
                if (lDataSet != null && lDataSet.Tables != null && lDataSet.Tables.Count > 0 && lDataSet.Tables[0] != null && lDataSet.Tables[0].Rows != null && lDataSet.Tables[0].Rows.Count > 0)
                {
                    lstbusImmigrationSearchApplicationDocumentDetail = blBase.GetList<busImmigrationSearchApplicationDocumentDetail>(lDataSet.Tables[0]);
                    List<busImmigrationSearchApplicationDocumentDetailRejectionReason> lstbusImmigrationSearchApplicationDocumentDetailRejectionReason = new List<busImmigrationSearchApplicationDocumentDetailRejectionReason>();
                    if (lDataSet.Tables.Count > 1 && lDataSet.Tables[1] != null && lDataSet.Tables[1].Rows != null && lDataSet.Tables[1].Rows.Count > 0)
                    {
                        lstbusImmigrationSearchApplicationDocumentDetailRejectionReason = blBase.GetList<busImmigrationSearchApplicationDocumentDetailRejectionReason>(lDataSet.Tables[1]);
                    }
                    if (lstbusImmigrationSearchApplicationDocumentDetailRejectionReason != null && lstbusImmigrationSearchApplicationDocumentDetailRejectionReason.Count > 0 && lstbusImmigrationSearchApplicationDocumentDetailRejectionReason != null && lstbusImmigrationSearchApplicationDocumentDetailRejectionReason.Count > 0)
                    {
                        foreach (var item in lstbusImmigrationSearchApplicationDocumentDetail)
                        {
                            if (item.idoBase.document_file_id > 0)
                            {
                                item.ientDocumentFile = new srvMasterServiceUtility().OpenDocumentFile(item.idoBase.document_file_id);
                            }
                            item.idoBase.changed_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(item.idoBase.changed_by);
                            item.ilstbusImmigrationSearchApplicationDocumentDetailRejectionReason = lstbusImmigrationSearchApplicationDocumentDetailRejectionReason.Where(x => x.idoBase.immigration_search_application_document_detail_id == item.idoBase.immigration_search_application_document_detail_id).OrderBy(x => x.idoBase.immigration_search_application_document_detail_rejection_reason_id).ToList();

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
            return lstbusImmigrationSearchApplicationDocumentDetail;
        }

        public void CalculateDocumentExpiryDays(busImmigrationSearchApplicationDocumentDetail abusImmigrationSearchApplicationDocumentDetail)
        {
            try
            {
                if (abusImmigrationSearchApplicationDocumentDetail?.idoBase?.issued_date != null)
                {
                    long obj = ((long)(abusImmigrationSearchApplicationDocumentDetail.idoBase.issued_date.Value.Date - DateTime.Now).TotalDays);

                    if (obj > 0)
                    {
                        abusImmigrationSearchApplicationDocumentDetail.idoBase.str_expiry_comment = string.Format("{0} Days To Expiry", obj);
                    }
                    else
                    {
                        abusImmigrationSearchApplicationDocumentDetail.idoBase.str_expiry_comment = string.Format("Expired");
                    }

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
