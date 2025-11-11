using AdminUtility;
using ApplicationConstants;
using ApplicationEntity;
using ApplicationObjects;
using ApplicationServiceUtility;
using ApplicationUtility;
using ExternalServiceLogics;
using Galaxy.BaseObjectLogics;
using Galaxy.Common;
using Galaxy.DBUtility;
using Galaxy.Workflow.Runtime;
using InternalBusinessLogics;
using InternalServiceLogics;
using ITGAdminServiceContract;
using Master.Entity;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.Http.Headers;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using static ApplicationConstants.EmployerConstants;

namespace InternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blPermitApplicationRecommendationCustomerResponseDocumentDetail : blBase
    {
        public blPermitApplicationRecommendationCustomerResponseDocumentDetail(busPermitApplicationRecommendationCustomerResponseDocumentDetail abusPermitApplicationRecommendationCustomerResponseDocumentDetail) : base(abusPermitApplicationRecommendationCustomerResponseDocumentDetail)
        {
            ibusPermitApplicationRecommendationCustomerResponseDocumentDetail = abusPermitApplicationRecommendationCustomerResponseDocumentDetail;
            iDLBase = new dlBase(abusPermitApplicationRecommendationCustomerResponseDocumentDetail.idoBase);
        }

        [DataMember]
        public busPermitApplicationRecommendationCustomerResponseDocumentDetail ibusPermitApplicationRecommendationCustomerResponseDocumentDetail { get; private set; }

        internal void SaveCustomerResponseDocumentsDetail()
        {
            try
            {
                if (ibusPermitApplicationRecommendationCustomerResponseDocumentDetail != null && ibusPermitApplicationRecommendationCustomerResponseDocumentDetail.idoBase != null && ibusPermitApplicationRecommendationCustomerResponseDocumentDetail.ientDocumentFile != null)
                {
                    PortalRegistrationLogic lPortalRegistrationLogic = new PortalRegistrationLogic();
                    ibusPermitApplicationRecommendationCustomerResponseDocumentDetail.ientDocumentFile = lPortalRegistrationLogic.SaveDocumentFile(ibusPermitApplicationRecommendationCustomerResponseDocumentDetail.ientDocumentFile);
                    if (ibusPermitApplicationRecommendationCustomerResponseDocumentDetail.ientDocumentFile != null && ibusPermitApplicationRecommendationCustomerResponseDocumentDetail.ientDocumentFile.DocumentFileId > 0)
                    {
                        ibusPermitApplicationRecommendationCustomerResponseDocumentDetail.idoBase.document_file_id = ibusPermitApplicationRecommendationCustomerResponseDocumentDetail.ientDocumentFile.DocumentFileId;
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

        public void OpenPermitApplicationRecommendationCustomerResponseDocumentDetail()
        {
            try
            {
                if (ibusPermitApplicationRecommendationCustomerResponseDocumentDetail != null && ibusPermitApplicationRecommendationCustomerResponseDocumentDetail.idoBase != null && ibusPermitApplicationRecommendationCustomerResponseDocumentDetail.idoBase.permit_application_recommendation_customer_response_document_detail_id > 0)
                {
                    Open();
                    LoadPermitApplicationRecommendationCustomerResponseDocumentFile();
                    LoadPermitApplicationRecommendationCustomerResponseDocumentRejectionReason();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        internal void LoadPermitApplicationRecommendationCustomerResponseDocumentFile()
        {
            try
            {
                if (ibusPermitApplicationRecommendationCustomerResponseDocumentDetail != null)
                {
                    if (ibusPermitApplicationRecommendationCustomerResponseDocumentDetail.ientDocumentFile == null)
                        ibusPermitApplicationRecommendationCustomerResponseDocumentDetail.ientDocumentFile = new entDocumentFile();
                    if (!string.IsNullOrWhiteSpace(ibusPermitApplicationRecommendationCustomerResponseDocumentDetail.idoBase.changed_by))
                    {
                        ibusPermitApplicationRecommendationCustomerResponseDocumentDetail.idoBase.changed_by_full_name = AdminUtility.AdminWrapper.GetUserFullNameByUserLoginId(ibusPermitApplicationRecommendationCustomerResponseDocumentDetail.idoBase.changed_by);
                    }
                    iDLBase.UpdateConfigValueDescription();
                    InternalServiceLogic lInternalServiceLogic = new InternalServiceLogic();
                    ibusPermitApplicationRecommendationCustomerResponseDocumentDetail.ientDocumentFile = lInternalServiceLogic.OpenDocumentFile(ibusPermitApplicationRecommendationCustomerResponseDocumentDetail.idoBase.document_file_id);
                    //Mathavan comment No need to use split function to return the value in base64 split can only used to return the value in bytearray

                    //{
                    //    if (ibusPermitApplicationRecommendationCustomerResponseDocumentDetail.ientDocumentFile.FileContent.Split(',').Count() >= 2)
                    //    {
                    //        ibusPermitApplicationRecommendationCustomerResponseDocumentDetail.ientDocumentFile.FileContent = ibusPermitApplicationRecommendationCustomerResponseDocumentDetail.ientDocumentFile.FileContent.Split(',')[1];
                    //    }
                    //    else
                    //    {
                    //        ibusPermitApplicationRecommendationCustomerResponseDocumentDetail.ientDocumentFile.FileContent = ibusPermitApplicationRecommendationCustomerResponseDocumentDetail.ientDocumentFile.FileContent.Split(',')[0];
                    //    }
                    //}
                    //else
                }


            }
            catch(Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void LoadPermitApplicationRecommendationCustomerResponseDocumentRejectionReason()
        {
            try
            {
                if (ibusPermitApplicationRecommendationCustomerResponseDocumentDetail != null && ibusPermitApplicationRecommendationCustomerResponseDocumentDetail.idoBase != null && ibusPermitApplicationRecommendationCustomerResponseDocumentDetail.idoBase.permit_application_recommendation_customer_response_document_detail_id > 0)
                {
                    List<busPermitApplicationRecommendationCustomerResponseDocumentDetailRejectionReason> llstbusPermitApplicationRecommendationCustomerResponseDocumentDetailRejectionReason = dlBase.Select<busPermitApplicationRecommendationCustomerResponseDocumentDetailRejectionReason>(new string[] { "PERMIT_APPLICATION_RECOMMENDATION_CUSTOMER_RESPONSE_DOCUMENT_DETAIL_ID" }, new string[] { "=" }, new object[] { ibusPermitApplicationRecommendationCustomerResponseDocumentDetail.idoBase.permit_application_recommendation_customer_response_document_detail_id });
                    if (llstbusPermitApplicationRecommendationCustomerResponseDocumentDetailRejectionReason != null && llstbusPermitApplicationRecommendationCustomerResponseDocumentDetailRejectionReason.Count > 0)
                    {
                        ibusPermitApplicationRecommendationCustomerResponseDocumentDetail.ilstbusPermitApplicationRecommendationCustomerResponseDocumentDetailRejectionReason = llstbusPermitApplicationRecommendationCustomerResponseDocumentDetailRejectionReason;
                    }
                    else
                    {
                        LoadInitialPermitApplicationRecommendationCustomerResponseRejectionReason();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void LoadInitialPermitApplicationRecommendationCustomerResponseRejectionReason()
        {
            try
            {
                entconfigValueList lentconfigValueList = AdminWrapper.GetAllConfigValuesByConfigId(PermitApplicationConstants.PermitApplication.document_rejection_reason_id);
                if (lentconfigValueList != null && lentconfigValueList.IlistConfigValue != null && lentconfigValueList.IlistConfigValue.Count > 0)
                {
                    if (ibusPermitApplicationRecommendationCustomerResponseDocumentDetail.ilstbusPermitApplicationRecommendationCustomerResponseDocumentDetailRejectionReason == null)
                    {
                        ibusPermitApplicationRecommendationCustomerResponseDocumentDetail.ilstbusPermitApplicationRecommendationCustomerResponseDocumentDetailRejectionReason = new List<busPermitApplicationRecommendationCustomerResponseDocumentDetailRejectionReason>();
                    }
                    foreach (entConfigValue lentConfigValue in lentconfigValueList.IlistConfigValue)
                    {
                        busPermitApplicationRecommendationCustomerResponseDocumentDetailRejectionReason lbusPermitApplicationRecommendationCustomerResponseDocumentDetailRejectionReason = new busPermitApplicationRecommendationCustomerResponseDocumentDetailRejectionReason();
                        lbusPermitApplicationRecommendationCustomerResponseDocumentDetailRejectionReason.idoBase.reason_value = lentConfigValue.ConfigConstant;
                        lbusPermitApplicationRecommendationCustomerResponseDocumentDetailRejectionReason.idoBase.reason_description = lentConfigValue.ConfigConstDescription;
                        lbusPermitApplicationRecommendationCustomerResponseDocumentDetailRejectionReason.idoBase.permit_application_recommendation_customer_response_document_detail_id = ibusPermitApplicationRecommendationCustomerResponseDocumentDetail.idoBase.permit_application_recommendation_customer_response_document_detail_id;
                        ibusPermitApplicationRecommendationCustomerResponseDocumentDetail.ilstbusPermitApplicationRecommendationCustomerResponseDocumentDetailRejectionReason.Add(lbusPermitApplicationRecommendationCustomerResponseDocumentDetailRejectionReason);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public List<busPermitApplicationRecommendationCustomerResponseDocumentDetail> SavePermitApplicationRecommendationCustomerResponseDocumentDetail()
        {
            List<busPermitApplicationRecommendationCustomerResponseDocumentDetail> lstbusPermitApplicationRecommendationCustomerResponseDocumentDetail = new List<busPermitApplicationRecommendationCustomerResponseDocumentDetail>();
            try
            {
                if (ibusPermitApplicationRecommendationCustomerResponseDocumentDetail != null && ibusPermitApplicationRecommendationCustomerResponseDocumentDetail.idoBase != null && ibusPermitApplicationRecommendationCustomerResponseDocumentDetail.idoBase.permit_application_recommendation_customer_response_document_detail_id > 0)
                {
                    ibusPermitApplicationRecommendationCustomerResponseDocumentDetail.idoBase.document_status_id = 4025;
                    ibusPermitApplicationRecommendationCustomerResponseDocumentDetail.idoBase.changed_by = ibusPermitApplicationRecommendationCustomerResponseDocumentDetail.userInfo.userLoginID;
                    Save();
                    SavePermitApplicationRecommendationCustomerResponseDocumentDetailRejectionReason();
                    lstbusPermitApplicationRecommendationCustomerResponseDocumentDetail = LoadAllPermitApplicationRecommendationCustomerResponseDocumentDetails();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lstbusPermitApplicationRecommendationCustomerResponseDocumentDetail;
        }

        private List<busPermitApplicationRecommendationCustomerResponseDocumentDetail> LoadAllPermitApplicationRecommendationCustomerResponseDocumentDetails()
        {
            List<busPermitApplicationRecommendationCustomerResponseDocumentDetail> lstbusPermitApplicationRecommendationCustomerResponseDocumentDetail = new List<busPermitApplicationRecommendationCustomerResponseDocumentDetail>();
            try
            {
                DataSet lDataSet = dlBase.SelectSP(PermitApplicationConstants.SP_Name.APP_SP_LoadAllPermitApplicationRecommendationCustomerResponseDocumentDetails, new string[] { "@PERMIT_APPLICATION_RECOMMENDATION_CUSTOMER_RESPONSE_DOCUMENT_ID" }, new object[] { ibusPermitApplicationRecommendationCustomerResponseDocumentDetail.idoBase.permit_application_recommendation_customer_response_document_id });
                if (lDataSet != null && lDataSet.Tables != null && lDataSet.Tables.Count > 0 && lDataSet.Tables[0] != null && lDataSet.Tables[0].Rows != null && lDataSet.Tables[0].Rows.Count > 0)
                {
                    lstbusPermitApplicationRecommendationCustomerResponseDocumentDetail = blBase.GetList<busPermitApplicationRecommendationCustomerResponseDocumentDetail>(lDataSet.Tables[0]);
                    List<busPermitApplicationRecommendationCustomerResponseDocumentDetailRejectionReason> lstbusPermitApplicationRecommendationCustomerResponseDocumentDetailRejectionReason = new List<busPermitApplicationRecommendationCustomerResponseDocumentDetailRejectionReason>();
                    if (lDataSet.Tables.Count > 1 && lDataSet.Tables[1] != null && lDataSet.Tables[1].Rows != null && lDataSet.Tables[1].Rows.Count > 0)
                    {
                        lstbusPermitApplicationRecommendationCustomerResponseDocumentDetailRejectionReason = blBase.GetList<busPermitApplicationRecommendationCustomerResponseDocumentDetailRejectionReason>(lDataSet.Tables[1]);
                    }
                    if (lstbusPermitApplicationRecommendationCustomerResponseDocumentDetail != null && lstbusPermitApplicationRecommendationCustomerResponseDocumentDetail.Count > 0 && lstbusPermitApplicationRecommendationCustomerResponseDocumentDetailRejectionReason != null && lstbusPermitApplicationRecommendationCustomerResponseDocumentDetailRejectionReason.Count > 0)
                    {
                        foreach (var item in lstbusPermitApplicationRecommendationCustomerResponseDocumentDetail)
                        {
                            if (item.idoBase.document_file_id > 0)
                            {
                                item.ientDocumentFile = new srvMasterServiceUtility().OpenDocumentFile(item.idoBase.document_file_id);
                            }
                            item.idoBase.changed_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(item.idoBase.changed_by);
                            item.ilstbusPermitApplicationRecommendationCustomerResponseDocumentDetailRejectionReason = lstbusPermitApplicationRecommendationCustomerResponseDocumentDetailRejectionReason.Where(x => x.idoBase.permit_application_recommendation_customer_response_document_detail_id == item.idoBase.permit_application_recommendation_customer_response_document_detail_id).OrderBy(x => x.idoBase.permit_application_recommendation_customer_response_document_detail_rejection_reason_id).ToList();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lstbusPermitApplicationRecommendationCustomerResponseDocumentDetail;
        }

        private void SavePermitApplicationRecommendationCustomerResponseDocumentDetailRejectionReason()
        {
            try
            {
                if (ibusPermitApplicationRecommendationCustomerResponseDocumentDetail.ilstbusPermitApplicationRecommendationCustomerResponseDocumentDetailRejectionReason != null && ibusPermitApplicationRecommendationCustomerResponseDocumentDetail.ilstbusPermitApplicationRecommendationCustomerResponseDocumentDetailRejectionReason.Count > 0)
                {
                    string reason_as_json = JsonUtility.SerializeObject(ibusPermitApplicationRecommendationCustomerResponseDocumentDetail.ilstbusPermitApplicationRecommendationCustomerResponseDocumentDetailRejectionReason);
                    if (!string.IsNullOrEmpty(reason_as_json) && ibusPermitApplicationRecommendationCustomerResponseDocumentDetail.idoBase.permit_application_recommendation_customer_response_document_detail_id > 0 && ibusPermitApplicationRecommendationCustomerResponseDocumentDetail.userInfo != null)
                    {
                        DataSet ldataSet = dlBase.SelectSP(PermitApplicationConstants.SP_Name.APP_SP_SavePermitApplicationRecommendationCustomerResponseDocumentDetailRejectionReason,
                            new string[] { "@PERMIT_APPLICATION_RECOMMENDATION_CUSTOMER_RESPONSE_DOCUMENT_DETAIL_ID", "@REASON_AS_JSON", "@USER_LOGIN_ID" },
                            new object[] { ibusPermitApplicationRecommendationCustomerResponseDocumentDetail.idoBase.permit_application_recommendation_customer_response_document_detail_id, reason_as_json, ibusPermitApplicationRecommendationCustomerResponseDocumentDetail.userInfo.userLoginID });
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
