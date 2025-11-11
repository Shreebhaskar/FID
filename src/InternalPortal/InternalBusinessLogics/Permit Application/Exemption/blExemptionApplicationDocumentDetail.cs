using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdminUtility;
using ApplicationConstants;
using ApplicationObjects;
using ApplicationServiceUtility;
using ApplicationUtility;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using InternalServiceLogics;
using ITGAdminServiceContract;
using Master.Entity;

namespace InternalBusinessLogics
{

    public class blExemptionApplicationDocumentDetail : blBase
    {
        public busExemptionApplicationDocumentDetail ibusExemptionApplicationDocumentDetail { get; set; }
        public blExemptionApplicationDocumentDetail(busExemptionApplicationDocumentDetail abusExemptionApplicationDocumentDetail) : base(abusExemptionApplicationDocumentDetail)
        {
            ibusExemptionApplicationDocumentDetail = abusExemptionApplicationDocumentDetail;
            iDLBase = new dlBase(ibusExemptionApplicationDocumentDetail.idoBase);
        }
        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }
        public void OpenExemptionApplicationDocumentsDetail()
        {
            try
            {
                if (ibusExemptionApplicationDocumentDetail != null && ibusExemptionApplicationDocumentDetail.idoBase != null && ibusExemptionApplicationDocumentDetail.idoBase.exemption_application_document_detail_id > 0)
                {
                    Open();
                    LoadExemptionApplicationDocumentFile();
                    LoadExemptionApplicationDocumentRejectionReason();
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
        public void LoadExemptionApplicationDocumentFile()
        {
            if (ibusExemptionApplicationDocumentDetail != null)
            {
                if (ibusExemptionApplicationDocumentDetail.ientDocumentFile == null)
                    ibusExemptionApplicationDocumentDetail.ientDocumentFile = new entDocumentFile();
                if (!string.IsNullOrWhiteSpace(ibusExemptionApplicationDocumentDetail.idoBase.changed_by))
                {
                    ibusExemptionApplicationDocumentDetail.idoBase.changed_by_full_name = AdminUtility.AdminWrapper.GetUserFullNameByUserLoginId(ibusExemptionApplicationDocumentDetail.idoBase.changed_by);
                }
                iDLBase.UpdateConfigValueDescription();
                InternalServiceLogic lInternalServiceLogic = new InternalServiceLogic();
                ibusExemptionApplicationDocumentDetail.ientDocumentFile = lInternalServiceLogic.OpenDocumentFile(ibusExemptionApplicationDocumentDetail.idoBase.document_file_id);
            }
        }
        private void LoadExemptionApplicationDocumentRejectionReason()
        {
            try
            {
                if (ibusExemptionApplicationDocumentDetail != null && ibusExemptionApplicationDocumentDetail.idoBase != null && ibusExemptionApplicationDocumentDetail.idoBase.exemption_application_document_detail_id > 0)
                {
                    List<busExemptionApplicationDocumentDetailRejectionReason> lstbusExemptionApplicationDocumentDetailRejectionReason = dlBase.Select<busExemptionApplicationDocumentDetailRejectionReason>(new string[]
                    { "EXEMPTION_APPLICATION_DOCUMENT_DETAIL_ID" }, new string[] { "=" }, new object[] { ibusExemptionApplicationDocumentDetail.idoBase.exemption_application_document_detail_id });


                    if (lstbusExemptionApplicationDocumentDetailRejectionReason != null && lstbusExemptionApplicationDocumentDetailRejectionReason.Count > 0)
                    {
                        ibusExemptionApplicationDocumentDetail.ilstbusExemptionApplicationDocumentDetailRejectionReason = lstbusExemptionApplicationDocumentDetailRejectionReason;
                    }
                    else
                    {
                        LoadInitialExemptionApplicationRejectionReason();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
        public List<busExemptionApplicationDocumentDetailRejectionReason> LoadMailExemptionApplicationDocumentRejectionReason()
        {
            List<busExemptionApplicationDocumentDetailRejectionReason> lstbusExemptionApplicationDocumentDetailRejectionReason = new List<busExemptionApplicationDocumentDetailRejectionReason>();

            try
            {
                if (ibusExemptionApplicationDocumentDetail != null &&
                    ibusExemptionApplicationDocumentDetail.idoBase != null &&
                    ibusExemptionApplicationDocumentDetail.idoBase.exemption_application_document_detail_id > 0)
                {
                    lstbusExemptionApplicationDocumentDetailRejectionReason = dlBase.Select<busExemptionApplicationDocumentDetailRejectionReason>(
                        new string[] { "EXEMPTION_APPLICATION_DOCUMENT_DETAIL_ID" },
                        new string[] { "=" },
                        new object[] { ibusExemptionApplicationDocumentDetail.idoBase.exemption_application_document_detail_id });

                    if (lstbusExemptionApplicationDocumentDetailRejectionReason != null && lstbusExemptionApplicationDocumentDetailRejectionReason.Count > 0)
                    {
                        ibusExemptionApplicationDocumentDetail.ilstbusExemptionApplicationDocumentDetailRejectionReason = lstbusExemptionApplicationDocumentDetailRejectionReason;
                    }
                }

                return lstbusExemptionApplicationDocumentDetailRejectionReason;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }

        private void LoadInitialExemptionApplicationRejectionReason()
        {
            try
            {
                entconfigValueList lentconfigValueList = AdminWrapper.GetAllConfigValuesByConfigId(PermitApplicationConstants.PermitApplication.document_rejection_reason_id);
                if (lentconfigValueList != null && lentconfigValueList.IlistConfigValue != null && lentconfigValueList.IlistConfigValue.Count > 0)
                {
                    if (ibusExemptionApplicationDocumentDetail.ilstbusExemptionApplicationDocumentDetailRejectionReason == null)
                    {
                        ibusExemptionApplicationDocumentDetail.ilstbusExemptionApplicationDocumentDetailRejectionReason = new List<busExemptionApplicationDocumentDetailRejectionReason>();
                    }
                    foreach (entConfigValue lentConfigValue in lentconfigValueList.IlistConfigValue)
                    {
                        busExemptionApplicationDocumentDetailRejectionReason lbusExemptionApplicationDocumentDetailRejectionReason = new busExemptionApplicationDocumentDetailRejectionReason();
                        lbusExemptionApplicationDocumentDetailRejectionReason.idoBase.reason_value = lentConfigValue.ConfigConstant;
                        lbusExemptionApplicationDocumentDetailRejectionReason.idoBase.reason_description = lentConfigValue.ConfigConstDescription;
                        lbusExemptionApplicationDocumentDetailRejectionReason.idoBase.exemption_application_document_detail_id = ibusExemptionApplicationDocumentDetail.idoBase.exemption_application_document_detail_id;

                        ibusExemptionApplicationDocumentDetail.ilstbusExemptionApplicationDocumentDetailRejectionReason.Add(lbusExemptionApplicationDocumentDetailRejectionReason);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
        public List<busExemptionApplicationDocumentDetail> SaveExemptionApplicationDocumentDetail()
        {
            List<busExemptionApplicationDocumentDetail> lstbusExemptionApplicationDocumentDetail = new List<busExemptionApplicationDocumentDetail>();
            try
            {
                if (ibusExemptionApplicationDocumentDetail != null && ibusExemptionApplicationDocumentDetail.idoBase != null && ibusExemptionApplicationDocumentDetail.idoBase.exemption_application_document_detail_id > 0)
                {
                    ibusExemptionApplicationDocumentDetail.idoBase.changed_by = ibusExemptionApplicationDocumentDetail.userInfo.userLoginID;
                    Save();
                    SaveExemptionApplicationDocumentsDetailRejectionReason();
                    lstbusExemptionApplicationDocumentDetail = LoadAllStudyPermitApplicationDocumentsDetails();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lstbusExemptionApplicationDocumentDetail;
        }
        private void SaveExemptionApplicationDocumentsDetailRejectionReason()
        {
            try
            {
                if (ibusExemptionApplicationDocumentDetail.ilstbusExemptionApplicationDocumentDetailRejectionReason != null && ibusExemptionApplicationDocumentDetail.ilstbusExemptionApplicationDocumentDetailRejectionReason.Count > 0)
                {
                    string reason_as_json = JsonUtility.SerializeObject(ibusExemptionApplicationDocumentDetail.ilstbusExemptionApplicationDocumentDetailRejectionReason);
                    if (!string.IsNullOrEmpty(reason_as_json) && ibusExemptionApplicationDocumentDetail.idoBase.exemption_application_document_detail_id > 0 && ibusExemptionApplicationDocumentDetail.userInfo != null)
                    {
                        DataSet ldataSet = dlBase.SelectSP(PermitApplicationConstants.SP_Name.APP_SP_SaveExemptionApplicationDocumentsDetailRejectionReason,
                            new string[] { "@EXEMPTION_APPLICATION_DOCUMENT_DETAIL_ID", "@REASON_AS_JSON", "@USER_LOGIN_ID" },
                            new object[] { ibusExemptionApplicationDocumentDetail.idoBase.exemption_application_document_detail_id, reason_as_json, ibusExemptionApplicationDocumentDetail.userInfo.userLoginID });
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private List<busExemptionApplicationDocumentDetail> LoadAllStudyPermitApplicationDocumentsDetails()
        {
            List<busExemptionApplicationDocumentDetail> lstbusExemptionApplicationDocumentDetail = new List<busExemptionApplicationDocumentDetail>();
            try
            {
                DataSet lDataSet = dlBase.SelectSP(PermitApplicationConstants.SP_Name.APP_SP_LoadAllExemptionApplicationDocumentsDetails, new string[] { "@EXEMPTION_APPLICATION_DOCUMENT_ID" }, new object[] { ibusExemptionApplicationDocumentDetail.idoBase.exemption_application_document_id });
                if (lDataSet != null && lDataSet.Tables != null && lDataSet.Tables.Count > 0 && lDataSet.Tables[0] != null && lDataSet.Tables[0].Rows != null && lDataSet.Tables[0].Rows.Count > 0)
                {
                    lstbusExemptionApplicationDocumentDetail = blBase.GetList<busExemptionApplicationDocumentDetail>(lDataSet.Tables[0]);


                    List<busExemptionApplicationDocumentDetailRejectionReason> lstbusExemptionApplicationDocumentDetailRejectionReason = new List<busExemptionApplicationDocumentDetailRejectionReason>();
                    if (lDataSet.Tables.Count > 1 && lDataSet.Tables[1] != null && lDataSet.Tables[1].Rows != null && lDataSet.Tables[1].Rows.Count > 0)
                    {
                        lstbusExemptionApplicationDocumentDetailRejectionReason = blBase.GetList<busExemptionApplicationDocumentDetailRejectionReason>(lDataSet.Tables[1]);
                    }
                    if (lstbusExemptionApplicationDocumentDetailRejectionReason != null && lstbusExemptionApplicationDocumentDetailRejectionReason.Count > 0 && lstbusExemptionApplicationDocumentDetailRejectionReason != null && lstbusExemptionApplicationDocumentDetailRejectionReason.Count > 0)
                    {
                        foreach (var item in lstbusExemptionApplicationDocumentDetail)
                        {
                            if (item.idoBase.document_file_id > 0)
                            {
                                item.ientDocumentFile = new srvMasterServiceUtility().OpenDocumentFile(item.idoBase.document_file_id);
                            }
                            item.idoBase.changed_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(item.idoBase.changed_by);
                            item.ilstbusExemptionApplicationDocumentDetailRejectionReason = lstbusExemptionApplicationDocumentDetailRejectionReason.Where(x => x.idoBase.exemption_application_document_detail_id == item.idoBase.exemption_application_document_detail_id).OrderBy(x => x.idoBase.exemption_application_document_detail_rejection_reason_id).ToList();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lstbusExemptionApplicationDocumentDetail;
        }


    }
}
