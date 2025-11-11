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
    public class blPiUpliftApplicationDocumentDetail : blBase
    {
        public blPiUpliftApplicationDocumentDetail(busPiUpliftApplicationDocumentDetail abusPiUpliftApplicationDocumentDetail) : base(abusPiUpliftApplicationDocumentDetail)
        {
            ibusPiUpliftApplicationDocumentDetail = abusPiUpliftApplicationDocumentDetail;
            iDLBase = new dlBase(abusPiUpliftApplicationDocumentDetail.idoBase);
        }
        [DataMember]
        public busPiUpliftApplicationDocumentDetail ibusPiUpliftApplicationDocumentDetail { get; private set; }

        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }

        internal void SavePIUpliftDocumentDetails()
        {
            try
            {
                if (ibusPiUpliftApplicationDocumentDetail != null && ibusPiUpliftApplicationDocumentDetail.idoBase != null && ibusPiUpliftApplicationDocumentDetail.ientDocumentFile != null)
                {
                    ibusPiUpliftApplicationDocumentDetail.ientDocumentFile.ReferenceTypeId = MasterConstants.DMS.ReferenceType.ReferenceType_id;


                    if (!string.IsNullOrEmpty(ibusPiUpliftApplicationDocumentDetail.ientDocumentFile.FileContent))
                    {
                        PortalRegistrationLogic lPortalRegistrationLogic = new PortalRegistrationLogic();
                        ibusPiUpliftApplicationDocumentDetail.ientDocumentFile = lPortalRegistrationLogic.SaveDocumentFile(ibusPiUpliftApplicationDocumentDetail.ientDocumentFile);
                    }
                    if (ibusPiUpliftApplicationDocumentDetail.ientDocumentFile != null && ibusPiUpliftApplicationDocumentDetail.ientDocumentFile.DocumentFileId > 0)
                    {
                        ibusPiUpliftApplicationDocumentDetail.idoBase.document_file_id = ibusPiUpliftApplicationDocumentDetail.ientDocumentFile.DocumentFileId;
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

        public void OpenPIUpliftAppDocumentDetail()
        {
            try
            {
                if (ibusPiUpliftApplicationDocumentDetail.idoBase != null && ibusPiUpliftApplicationDocumentDetail.idoBase.pi_uplift_application_document_detail_id > 0)
                {
                    Open();
                    LoadDocumentFile(ibusPiUpliftApplicationDocumentDetail.idoBase.document_file_id);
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
                if (ibusPiUpliftApplicationDocumentDetail.ientDocumentFile == null)
                    ibusPiUpliftApplicationDocumentDetail.ientDocumentFile = new entDocumentFile();

                if (document_file_id > 0)
                {
                    ibusPiUpliftApplicationDocumentDetail.ientDocumentFile.DocumentFileId = document_file_id;
                    ibusPiUpliftApplicationDocumentDetail.ientDocumentFile = OpenDocumentFile(ibusPiUpliftApplicationDocumentDetail.ientDocumentFile.DocumentFileId);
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
        public void DeletePIUpliftAppDocumentFile()
        {
            try
            {
                if (ibusPiUpliftApplicationDocumentDetail.errorMsgList == null)
                    ibusPiUpliftApplicationDocumentDetail.errorMsgList = new List<uMessage>();

                if (ibusPiUpliftApplicationDocumentDetail != null && ibusPiUpliftApplicationDocumentDetail.idoBase != null && ibusPiUpliftApplicationDocumentDetail.idoBase.pi_uplift_application_document_detail_id > 0)
                {
                    if (ibusPiUpliftApplicationDocumentDetail.ientDocumentFile != null && ibusPiUpliftApplicationDocumentDetail.ientDocumentFile.DocumentFileId > 0)
                    {
                        PortalRegistrationLogic lPortalRegistrationLogic = new PortalRegistrationLogic();
                        ibusPiUpliftApplicationDocumentDetail.ientDocumentFile = lPortalRegistrationLogic.DeleteDocumentFile(ibusPiUpliftApplicationDocumentDetail.ientDocumentFile.DocumentFileId);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void DeletePIUpliftAppDocumentDetail()
        {
            try
            {
                if (ibusPiUpliftApplicationDocumentDetail.errorMsgList == null)
                    ibusPiUpliftApplicationDocumentDetail.errorMsgList = new List<uMessage>();

                if (ibusPiUpliftApplicationDocumentDetail != null && ibusPiUpliftApplicationDocumentDetail.idoBase != null && ibusPiUpliftApplicationDocumentDetail.idoBase.pi_uplift_application_document_detail_id > 0)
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

        public void OpenPIUpliftApplicationDocumentsDetail()
        {
            try
            {
                if (ibusPiUpliftApplicationDocumentDetail != null && ibusPiUpliftApplicationDocumentDetail.idoBase != null && ibusPiUpliftApplicationDocumentDetail.idoBase.pi_uplift_application_document_detail_id > 0)
                {
                    Open();
                    LoadPIUpliftApplicationDocumentFile();
                    LoadPIUpliftApplicationDocumentRejectionReason();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void LoadPIUpliftApplicationDocumentRejectionReason()
        {
            try
            {
                if (ibusPiUpliftApplicationDocumentDetail != null && ibusPiUpliftApplicationDocumentDetail.idoBase != null && ibusPiUpliftApplicationDocumentDetail.idoBase.pi_uplift_application_document_detail_id > 0)
                {
                    List<cdoPiUpliftApplicationDocumentDetailRejectionReason> lstcdoPiUpliftApplicationDocumentDetailRejectionReason = dlBase.Select<cdoPiUpliftApplicationDocumentDetailRejectionReason>(new string[] { "PI_UPLIFT_APPLICATION_DOCUMENT_DETAIL_ID" }, new string[] { "=" }, new object[] { ibusPiUpliftApplicationDocumentDetail.idoBase.pi_uplift_application_document_detail_id });
                    if (lstcdoPiUpliftApplicationDocumentDetailRejectionReason != null && lstcdoPiUpliftApplicationDocumentDetailRejectionReason.Count > 0)
                    {
                        entconfigValueList lentconfigValueList = AdminWrapper.GetAllConfigValuesByConfigId(PermitApplicationConstants.PermitApplication.document_rejection_reason_id);
                        foreach (cdoPiUpliftApplicationDocumentDetailRejectionReason lcdoPiUpliftApplicationDocumentDetailRejectionReason in lstcdoPiUpliftApplicationDocumentDetailRejectionReason)
                        {
                            busPiUpliftApplicationDocumentDetailRejectionReason lbusPiUpliftApplicationDocumentDetailRejectionReason = new busPiUpliftApplicationDocumentDetailRejectionReason();
                            lbusPiUpliftApplicationDocumentDetailRejectionReason.idoBase = lcdoPiUpliftApplicationDocumentDetailRejectionReason;
                            entConfigValue lentConfigValue = lentconfigValueList.IlistConfigValue.Where(x => x.ConfigConstant == lcdoPiUpliftApplicationDocumentDetailRejectionReason.reason_value).FirstOrDefault();
                            lbusPiUpliftApplicationDocumentDetailRejectionReason.idoBase.reason_description = lentConfigValue != null ? lentConfigValue.ConfigConstDescription : "";
                            ibusPiUpliftApplicationDocumentDetail.ilstbusPiUpliftApplicationDocumentDetailRejectionReason.Add(lbusPiUpliftApplicationDocumentDetailRejectionReason);
                        }
                    }
                    else
                    {
                        LoadInitialPIUpliftApplicationRejectionReason();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void LoadInitialPIUpliftApplicationRejectionReason()
        {
            try
            {
                entconfigValueList lentconfigValueList = AdminWrapper.GetAllConfigValuesByConfigId(PermitApplicationConstants.PermitApplication.document_rejection_reason_id);
                if (lentconfigValueList != null && lentconfigValueList.IlistConfigValue != null && lentconfigValueList.IlistConfigValue.Count > 0)
                {
                    if (ibusPiUpliftApplicationDocumentDetail.ilstbusPiUpliftApplicationDocumentDetailRejectionReason == null)
                    {
                        ibusPiUpliftApplicationDocumentDetail.ilstbusPiUpliftApplicationDocumentDetailRejectionReason = new List<busPiUpliftApplicationDocumentDetailRejectionReason>();
                    }
                    foreach (entConfigValue lentConfigValue in lentconfigValueList.IlistConfigValue)
                    {
                        busPiUpliftApplicationDocumentDetailRejectionReason lbusPiUpliftApplicationDocumentDetailRejectionReason = new busPiUpliftApplicationDocumentDetailRejectionReason();
                        lbusPiUpliftApplicationDocumentDetailRejectionReason.idoBase.reason_value = lentConfigValue.ConfigConstant;
                        lbusPiUpliftApplicationDocumentDetailRejectionReason.idoBase.reason_description = lentConfigValue.ConfigConstDescription;
                        lbusPiUpliftApplicationDocumentDetailRejectionReason.idoBase.pi_uplift_application_document_detail_id = ibusPiUpliftApplicationDocumentDetail.idoBase.pi_uplift_application_document_detail_id;
                        ibusPiUpliftApplicationDocumentDetail.ilstbusPiUpliftApplicationDocumentDetailRejectionReason.Add(lbusPiUpliftApplicationDocumentDetailRejectionReason);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }


        public void LoadPIUpliftApplicationDocumentFile()
        {
            if (ibusPiUpliftApplicationDocumentDetail != null)
            {
                if (ibusPiUpliftApplicationDocumentDetail.ientDocumentFile == null)
                    ibusPiUpliftApplicationDocumentDetail.ientDocumentFile = new entDocumentFile();
                if (!string.IsNullOrWhiteSpace(ibusPiUpliftApplicationDocumentDetail.idoBase.changed_by))
                {
                    ibusPiUpliftApplicationDocumentDetail.idoBase.changed_by_full_name = AdminUtility.AdminWrapper.GetUserFullNameByUserLoginId(ibusPiUpliftApplicationDocumentDetail.idoBase.changed_by);
                }
                iDLBase.UpdateConfigValueDescription();
                InternalServiceLogic lInternalServiceLogic = new InternalServiceLogic();
                ibusPiUpliftApplicationDocumentDetail.ientDocumentFile = lInternalServiceLogic.OpenDocumentFile(ibusPiUpliftApplicationDocumentDetail.idoBase.document_file_id);
            }
        }


        public List<busPiUpliftApplicationDocumentDetail> SavePiUpliftApplicationDocumentDetail()
        {
            List<busPiUpliftApplicationDocumentDetail> lstbusPiUpliftApplicationDocumentDetail = new List<busPiUpliftApplicationDocumentDetail>();
            try
            {
                if (ibusPiUpliftApplicationDocumentDetail != null && ibusPiUpliftApplicationDocumentDetail.idoBase != null && ibusPiUpliftApplicationDocumentDetail.idoBase.pi_uplift_application_document_detail_id > 0)
                {
                    ibusPiUpliftApplicationDocumentDetail.idoBase.changed_by = ibusPiUpliftApplicationDocumentDetail.userInfo.userLoginID;
                    Save();
                    SavPIUpliftApplicationDocumentsDetailRejectionReason();
                    lstbusPiUpliftApplicationDocumentDetail = LoadAllPIUpliftApplicationDocumentsDetails();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lstbusPiUpliftApplicationDocumentDetail;
        }

        private void SavPIUpliftApplicationDocumentsDetailRejectionReason()
        {
            try
            {
                if (ibusPiUpliftApplicationDocumentDetail.ilstbusPiUpliftApplicationDocumentDetailRejectionReason != null && ibusPiUpliftApplicationDocumentDetail.ilstbusPiUpliftApplicationDocumentDetailRejectionReason.Count > 0)
                {
                    string reason_as_json = JsonUtility.SerializeObject(ibusPiUpliftApplicationDocumentDetail.ilstbusPiUpliftApplicationDocumentDetailRejectionReason);
                    if (!string.IsNullOrEmpty(reason_as_json) && ibusPiUpliftApplicationDocumentDetail.idoBase.pi_uplift_application_document_detail_id > 0 && ibusPiUpliftApplicationDocumentDetail.userInfo != null)
                    {
                        DataSet ldataSet = dlBase.SelectSP(PermitApplicationConstants.SP_Name.APP_SP_SavePIUpliftApplicationDocumentsDetailRejectionReason,
                            new string[] { "@PIUplift_APPLICATION_DOCUMENT_DETAIL_ID", "@REASON_AS_JSON", "@USER_LOGIN_ID" },
                            new object[] { ibusPiUpliftApplicationDocumentDetail.idoBase.pi_uplift_application_document_detail_id, reason_as_json, ibusPiUpliftApplicationDocumentDetail.userInfo.userLoginID });
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }


        private List<busPiUpliftApplicationDocumentDetail> LoadAllPIUpliftApplicationDocumentsDetails()
        {
            List<busPiUpliftApplicationDocumentDetail> lstbusPiUpliftApplicationDocumentDetail = new List<busPiUpliftApplicationDocumentDetail>();
            try
            {
                DataSet lDataSet = dlBase.SelectSP(PermitApplicationConstants.SP_Name.APP_SP_LoadAllPIUpliftApplicationDocumentsDetails, new string[] { "@PI_UPLIFT_APPLICATION_DOCUMENTS_ID" }, new object[] { ibusPiUpliftApplicationDocumentDetail.idoBase.pi_uplift_application_documents_id });
                if (lDataSet != null && lDataSet.Tables != null && lDataSet.Tables.Count > 0 && lDataSet.Tables[0] != null && lDataSet.Tables[0].Rows != null && lDataSet.Tables[0].Rows.Count > 0)
                {
                    lstbusPiUpliftApplicationDocumentDetail = blBase.GetList<busPiUpliftApplicationDocumentDetail>(lDataSet.Tables[0]);
                    List<busPiUpliftApplicationDocumentDetailRejectionReason> lstbusPiUpliftApplicationDocumentDetailRejectionReason = new List<busPiUpliftApplicationDocumentDetailRejectionReason>();
                    if (lDataSet.Tables.Count > 1 && lDataSet.Tables[1] != null && lDataSet.Tables[1].Rows != null && lDataSet.Tables[1].Rows.Count > 0)
                    {
                        lstbusPiUpliftApplicationDocumentDetailRejectionReason = blBase.GetList<busPiUpliftApplicationDocumentDetailRejectionReason>(lDataSet.Tables[1]);
                    }
                    if (lstbusPiUpliftApplicationDocumentDetailRejectionReason != null && lstbusPiUpliftApplicationDocumentDetailRejectionReason.Count > 0 && lstbusPiUpliftApplicationDocumentDetailRejectionReason != null && lstbusPiUpliftApplicationDocumentDetailRejectionReason.Count > 0)
                    {
                        foreach (var item in lstbusPiUpliftApplicationDocumentDetail)
                        {
                            if (item.idoBase.document_file_id > 0)
                            {
                                item.ientDocumentFile = new srvMasterServiceUtility().OpenDocumentFile(item.idoBase.document_file_id);
                            }
                            item.idoBase.changed_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(item.idoBase.changed_by);
                            item.ilstbusPiUpliftApplicationDocumentDetailRejectionReason = lstbusPiUpliftApplicationDocumentDetailRejectionReason.Where(x => x.idoBase.pi_uplift_application_document_detail_id == item.idoBase.pi_uplift_application_document_detail_id).OrderBy(x => x.idoBase.pi_uplift_application_document_detail_rejection_reason_id).ToList();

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
            return lstbusPiUpliftApplicationDocumentDetail;
        }


        public void CalculateDocumentExpiryDays(busPiUpliftApplicationDocumentDetail abusPiUpliftApplicationDocumentDetail)
        {
            try
            {
                if (abusPiUpliftApplicationDocumentDetail?.idoBase?.issued_date != null)
                {
                    long obj = ((long)(abusPiUpliftApplicationDocumentDetail.idoBase.issued_date.Value.Date - DateTime.Now).TotalDays);

                    if (obj > 0)
                    {
                        abusPiUpliftApplicationDocumentDetail.idoBase.str_expiry_comment = string.Format("{0} Days To Expiry", obj);
                    }
                    else
                    {
                        abusPiUpliftApplicationDocumentDetail.idoBase.str_expiry_comment = string.Format("Expired");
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
