using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System;
using System.Threading.Tasks;
using ApplicationConstants;
using Galaxy.BaseObjectLogics;
using ApplicationObjects;
using InternalServiceLogics;
using Master.Entity;
using AdminUtility;
using ITGAdminServiceContract;
using System.Data;
using ApplicationServiceUtility;

namespace InternalBusinessLogics
{
    [DataContract]
    [Serializable]

    public class blStudyPermitApplicationDocumentsDetail : blBase
    {
        public blStudyPermitApplicationDocumentsDetail(busStudyPermitApplicationDocumentsDetail abusStudyPermitApplicationDocumentsDetail) : base(abusStudyPermitApplicationDocumentsDetail)
        {
            ibusStudyPermitApplicationDocumentsDetail = abusStudyPermitApplicationDocumentsDetail;
            iDLBase = new dlBase(abusStudyPermitApplicationDocumentsDetail.idoBase);
        }

        [DataMember]
        public busStudyPermitApplicationDocumentsDetail ibusStudyPermitApplicationDocumentsDetail { get; private set; }

        public void OpenStudyPermitApplicationDocumentsDetail()
        {
            try
            {


                if (ibusStudyPermitApplicationDocumentsDetail != null && ibusStudyPermitApplicationDocumentsDetail.idoBase != null && ibusStudyPermitApplicationDocumentsDetail.idoBase.study_permit_application_document_detail_id > 0)
                {
                    Open();
                    LoadStudyPermitApplicationDocumentFile();
                    LoadStudyPermitApplicationDocumentRejectionReason();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;

            }
        }
        public void OpenMailStudyPermitApplicationDocumentsDetail()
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
        public List<busStudyPermitApplicationDocumentDetailRejectionReason> LoadMailStudyPermitApplicationDocumentRejectionReason()
        {
            List<busStudyPermitApplicationDocumentDetailRejectionReason> lstbusStudyPermitApplicationDocumentDetailRejectionReason = new List<busStudyPermitApplicationDocumentDetailRejectionReason>();

            try
            {
                if (ibusStudyPermitApplicationDocumentsDetail != null &&
                    ibusStudyPermitApplicationDocumentsDetail.idoBase != null &&
                    ibusStudyPermitApplicationDocumentsDetail.idoBase.study_permit_application_document_detail_id > 0)
                {
                    lstbusStudyPermitApplicationDocumentDetailRejectionReason = dlBase.Select<busStudyPermitApplicationDocumentDetailRejectionReason>(
                        new string[] { "STUDY_PERMIT_APPLICATION_DOCUMENT_DETAIL_ID" },
                        new string[] { "=" },
                        new object[] { ibusStudyPermitApplicationDocumentsDetail.idoBase.study_permit_application_document_detail_id });

                    if (lstbusStudyPermitApplicationDocumentDetailRejectionReason != null && lstbusStudyPermitApplicationDocumentDetailRejectionReason.Count > 0)
                    {
                        ibusStudyPermitApplicationDocumentsDetail.ilstbusStudyPermitApplicationDocumentDetailRejectionReason = lstbusStudyPermitApplicationDocumentDetailRejectionReason;
                    }
                }

                return lstbusStudyPermitApplicationDocumentDetailRejectionReason;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }

        internal void LoadStudyPermitApplicationDocumentFile(DateTime? registered_date = null)
        {
            try
            {
                if (ibusStudyPermitApplicationDocumentsDetail != null)
                {
                    if (ibusStudyPermitApplicationDocumentsDetail.ientDocumentFile == null)
                        ibusStudyPermitApplicationDocumentsDetail.ientDocumentFile = new entDocumentFile();

                    if (!string.IsNullOrWhiteSpace(ibusStudyPermitApplicationDocumentsDetail.idoBase.changed_by))
                    {
                        ibusStudyPermitApplicationDocumentsDetail.idoBase.changed_by_full_name = AdminUtility.AdminWrapper.GetUserFullNameByUserLoginId(ibusStudyPermitApplicationDocumentsDetail.idoBase.changed_by);
                    }
                    iDLBase.UpdateConfigValueDescription();
                    InternalServiceLogic lInternalServiceLogic = new InternalServiceLogic();
                    ibusStudyPermitApplicationDocumentsDetail.ientDocumentFile = lInternalServiceLogic.OpenDocumentFile(ibusStudyPermitApplicationDocumentsDetail.idoBase.document_file_id);

                }


            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void LoadStudyPermitApplicationDocumentRejectionReason()
        {
            try
            {
                if (ibusStudyPermitApplicationDocumentsDetail != null && ibusStudyPermitApplicationDocumentsDetail.idoBase != null && ibusStudyPermitApplicationDocumentsDetail.idoBase.study_permit_application_document_detail_id > 0)
                {
                    List<cdoStudyPermitApplicationDocumentDetailRejectionReason> lstcdoStudyPermitApplicationDocumentDetailRejectionReason = dlBase.Select<cdoStudyPermitApplicationDocumentDetailRejectionReason>(new string[] { "STUDY_PERMIT_APPLICATION_DOCUMENT_DETAIL_ID" }, new string[] { "=" }, new object[] { ibusStudyPermitApplicationDocumentsDetail.idoBase.study_permit_application_document_detail_id });
                    if (lstcdoStudyPermitApplicationDocumentDetailRejectionReason != null && lstcdoStudyPermitApplicationDocumentDetailRejectionReason.Count > 0)
                    {
                        entconfigValueList lentconfigValueList = AdminWrapper.GetAllConfigValuesByConfigId(PermitApplicationConstants.PermitApplication.document_rejection_reason_id);
                        foreach (cdoStudyPermitApplicationDocumentDetailRejectionReason lcdoStudyPermitApplicationDocumentDetailRejectionReason in lstcdoStudyPermitApplicationDocumentDetailRejectionReason)
                        {
                            busStudyPermitApplicationDocumentDetailRejectionReason lbusStudyPermitApplicationDocumentDetailRejectionReason = new busStudyPermitApplicationDocumentDetailRejectionReason();
                            lbusStudyPermitApplicationDocumentDetailRejectionReason.idoBase = lcdoStudyPermitApplicationDocumentDetailRejectionReason;
                            entConfigValue lentConfigValue = lentconfigValueList.IlistConfigValue.Where(x => x.ConfigConstant == lcdoStudyPermitApplicationDocumentDetailRejectionReason.reason_value).FirstOrDefault();
                            lbusStudyPermitApplicationDocumentDetailRejectionReason.idoBase.reason_description = lentConfigValue != null ? lentConfigValue.ConfigConstDescription : "";
                            ibusStudyPermitApplicationDocumentsDetail.ilstbusStudyPermitApplicationDocumentDetailRejectionReason.Add(lbusStudyPermitApplicationDocumentDetailRejectionReason);
                        }
                    }
                    else
                    {
                        LoadInitialStudyPermitApplicationRejectionReason();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
        private void LoadInitialStudyPermitApplicationRejectionReason()
        {
            try
            {
                entconfigValueList lentconfigValueList = AdminWrapper.GetAllConfigValuesByConfigId(PermitApplicationConstants.PermitApplication.document_rejection_reason_id);
                if (lentconfigValueList != null && lentconfigValueList.IlistConfigValue != null && lentconfigValueList.IlistConfigValue.Count > 0)
                {
                    if (ibusStudyPermitApplicationDocumentsDetail.ilstbusStudyPermitApplicationDocumentDetailRejectionReason == null)
                    {
                        ibusStudyPermitApplicationDocumentsDetail.ilstbusStudyPermitApplicationDocumentDetailRejectionReason = new List<busStudyPermitApplicationDocumentDetailRejectionReason>();
                    }
                    foreach (entConfigValue lentConfigValue in lentconfigValueList.IlistConfigValue)
                    {
                        busStudyPermitApplicationDocumentDetailRejectionReason lbusStudyPermitApplicationDocumentDetailRejectionReason = new busStudyPermitApplicationDocumentDetailRejectionReason();
                        lbusStudyPermitApplicationDocumentDetailRejectionReason.idoBase.reason_value = lentConfigValue.ConfigConstant;
                        lbusStudyPermitApplicationDocumentDetailRejectionReason.idoBase.reason_description = lentConfigValue.ConfigConstDescription;
                        lbusStudyPermitApplicationDocumentDetailRejectionReason.idoBase.study_permit_application_document_detail_id = ibusStudyPermitApplicationDocumentsDetail.idoBase.study_permit_application_document_detail_id;
                        ibusStudyPermitApplicationDocumentsDetail.ilstbusStudyPermitApplicationDocumentDetailRejectionReason.Add(lbusStudyPermitApplicationDocumentDetailRejectionReason);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
        public List<busStudyPermitApplicationDocumentsDetail> SaveStudyPermitApplicationDocumentsDetail()
        {
            List<busStudyPermitApplicationDocumentsDetail> lstbusStudyPermitApplicationDocumentsDetail = new List<busStudyPermitApplicationDocumentsDetail>();
            try
            {
                if (ibusStudyPermitApplicationDocumentsDetail != null && ibusStudyPermitApplicationDocumentsDetail.idoBase != null && ibusStudyPermitApplicationDocumentsDetail.idoBase.study_permit_application_document_detail_id > 0)
                {
                    ibusStudyPermitApplicationDocumentsDetail.idoBase.changed_by = ibusStudyPermitApplicationDocumentsDetail.userInfo.userLoginID;
                    Save();
                    SaveStudyPermitApplicationDocumentsDetailRejectionReason();
                    lstbusStudyPermitApplicationDocumentsDetail = LoadAllStudyPermitApplicationDocumentsDetails();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lstbusStudyPermitApplicationDocumentsDetail;
        }
        private void SaveStudyPermitApplicationDocumentsDetailRejectionReason()
        {
            try
            {
                if (ibusStudyPermitApplicationDocumentsDetail.ilstbusStudyPermitApplicationDocumentDetailRejectionReason != null && ibusStudyPermitApplicationDocumentsDetail.ilstbusStudyPermitApplicationDocumentDetailRejectionReason.Count > 0)
                {
                    string reason_as_json = JsonUtility.SerializeObject(ibusStudyPermitApplicationDocumentsDetail.ilstbusStudyPermitApplicationDocumentDetailRejectionReason);
                    if (!string.IsNullOrEmpty(reason_as_json) && ibusStudyPermitApplicationDocumentsDetail.idoBase.study_permit_application_document_detail_id > 0 && ibusStudyPermitApplicationDocumentsDetail.userInfo != null)
                    {
                        DataSet ldataSet = dlBase.SelectSP(PermitApplicationConstants.SP_Name.APP_SP_SaveStudyPermitApplicationDocumentsDetailRejectionReason,
                            new string[] { "@STUDY_PERMIT_APPLICATION_DOCUMENT_DETAIL_ID", "@REASON_AS_JSON", "@USER_LOGIN_ID" },
                            new object[] { ibusStudyPermitApplicationDocumentsDetail.idoBase.study_permit_application_document_detail_id, reason_as_json, ibusStudyPermitApplicationDocumentsDetail.userInfo.userLoginID });
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private List<busStudyPermitApplicationDocumentsDetail> LoadAllStudyPermitApplicationDocumentsDetails()
        {
            List<busStudyPermitApplicationDocumentsDetail> lstbusStudyPermitApplicationDocumentsDetail = new List<busStudyPermitApplicationDocumentsDetail>();
            try
            {
                DataSet lDataSet = dlBase.SelectSP(PermitApplicationConstants.SP_Name.APP_SP_LoadAllStudyPermitApplicationDocumentsDetails, new string[] { "@STUDY_PERMIT_APPLICATION_DOCUMENT_ID" }, new object[] { ibusStudyPermitApplicationDocumentsDetail.idoBase.study_permit_application_document_id });
                if (lDataSet != null && lDataSet.Tables != null && lDataSet.Tables.Count > 0 && lDataSet.Tables[0] != null && lDataSet.Tables[0].Rows != null && lDataSet.Tables[0].Rows.Count > 0)
                {
                    lstbusStudyPermitApplicationDocumentsDetail = blBase.GetList<busStudyPermitApplicationDocumentsDetail>(lDataSet.Tables[0]);
                    List<busStudyPermitApplicationDocumentDetailRejectionReason> lstbusStudyPermitApplicationDocumentDetailRejectionReason = new List<busStudyPermitApplicationDocumentDetailRejectionReason>();
                    if (lDataSet.Tables.Count > 1 && lDataSet.Tables[1] != null && lDataSet.Tables[1].Rows != null && lDataSet.Tables[1].Rows.Count > 0)
                    {
                        lstbusStudyPermitApplicationDocumentDetailRejectionReason = blBase.GetList<busStudyPermitApplicationDocumentDetailRejectionReason>(lDataSet.Tables[1]);
                    }
                    if (lstbusStudyPermitApplicationDocumentDetailRejectionReason != null && lstbusStudyPermitApplicationDocumentDetailRejectionReason.Count > 0 && lstbusStudyPermitApplicationDocumentDetailRejectionReason != null && lstbusStudyPermitApplicationDocumentDetailRejectionReason.Count > 0)
                    {
                        foreach (var item in lstbusStudyPermitApplicationDocumentsDetail)
                        {
                            if (item.idoBase.document_file_id > 0)
                            {
                                item.ientDocumentFile = new srvMasterServiceUtility().OpenDocumentFile(item.idoBase.document_file_id);
                            }
                            item.idoBase.changed_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(item.idoBase.changed_by);
                            item.ilstbusStudyPermitApplicationDocumentDetailRejectionReason = lstbusStudyPermitApplicationDocumentDetailRejectionReason.Where(x => x.idoBase.study_permit_application_document_detail_id == item.idoBase.study_permit_application_document_detail_id).OrderBy(x => x.idoBase.study_permit_application_document_detail_rejection_reason_id).ToList();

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
            return lstbusStudyPermitApplicationDocumentsDetail;
        }


        public void CalculateDocumentExpiryDays(busStudyPermitApplicationDocumentsDetail abusStudyPermitApplicationDocumentsDetail)
        {
            try
            {
                if (abusStudyPermitApplicationDocumentsDetail?.idoBase?.issued_date != null)
                {
                    long obj = ((long)(abusStudyPermitApplicationDocumentsDetail.idoBase.issued_date.Value.Date - DateTime.Now).TotalDays);

                    if (obj > 0)
                    {
                        abusStudyPermitApplicationDocumentsDetail.idoBase.str_expiry_comment = string.Format("{0} Days To Expiry", obj);
                    }
                    else
                    {
                        abusStudyPermitApplicationDocumentsDetail.idoBase.str_expiry_comment = string.Format("Expired");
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
