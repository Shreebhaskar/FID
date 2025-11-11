using AdminUtility;
using ApplicationConstants;
using ApplicationObjects;
using ApplicationServiceUtility;
using ExternalServiceLogics;
using Galaxy.BaseObjectLogics;
using Galaxy.Common;
using InternalServiceLogics;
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

    public class blResidentPermitApplicationDocumentDetail : blBase
    {
        public blResidentPermitApplicationDocumentDetail(busResidentPermitApplicationDocumentDetail abusResidentPermitApplicationDocumentDetail) : base(abusResidentPermitApplicationDocumentDetail)
        {
            ibusResidentPermitApplicationDocumentDetail = abusResidentPermitApplicationDocumentDetail;
            iDLBase = new dlBase(abusResidentPermitApplicationDocumentDetail.idoBase);
        }

        [DataMember]
        public busResidentPermitApplicationDocumentDetail ibusResidentPermitApplicationDocumentDetail { get; private set; }
        

        public List<busResidentPermitApplicationDocumentDetail> SaveResidentPermitApplicationDocumentDetail()
        {
            List<busResidentPermitApplicationDocumentDetail> lstbusResidentPermitApplicationDocumentDetail = new List<busResidentPermitApplicationDocumentDetail>();
            try
            {
                if (ibusResidentPermitApplicationDocumentDetail != null && ibusResidentPermitApplicationDocumentDetail.idoBase != null && ibusResidentPermitApplicationDocumentDetail.idoBase.resident_permit_application_document_detail_id > 0)
                {
                    ibusResidentPermitApplicationDocumentDetail.idoBase.changed_by = ibusResidentPermitApplicationDocumentDetail.userInfo.userLoginID;
                    Save();
                    SaveResidentPermitApplicationDocumentsDetailRejectionReason();
                    lstbusResidentPermitApplicationDocumentDetail = LoadAllStudyPermitApplicationDocumentsDetails();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lstbusResidentPermitApplicationDocumentDetail;
        }
        private void SaveResidentPermitApplicationDocumentsDetailRejectionReason()
        {
            try
            {
                if (ibusResidentPermitApplicationDocumentDetail.ilstbusResidentPermitApplicationDocumentDetailRejectionReason != null && ibusResidentPermitApplicationDocumentDetail.ilstbusResidentPermitApplicationDocumentDetailRejectionReason.Count > 0)
                {
                    string reason_as_json = JsonUtility.SerializeObject(ibusResidentPermitApplicationDocumentDetail.ilstbusResidentPermitApplicationDocumentDetailRejectionReason);
                    if (!string.IsNullOrEmpty(reason_as_json) && ibusResidentPermitApplicationDocumentDetail.idoBase.resident_permit_application_document_detail_id > 0 && ibusResidentPermitApplicationDocumentDetail.userInfo != null)
                    {
                        DataSet ldataSet = dlBase.SelectSP(PermitApplicationConstants.SP_Name.APP_SP_SaveresidentPermitApplicationDocumentsDetailRejectionReason,
                            new string[] { "@RESIDENT_PERMIT_APPLICATION_DOCUMENT_DETAIL_ID", "@REASON_AS_JSON", "@USER_LOGIN_ID" },
                            new object[] { ibusResidentPermitApplicationDocumentDetail.idoBase.resident_permit_application_document_detail_id, reason_as_json, ibusResidentPermitApplicationDocumentDetail.userInfo.userLoginID });
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private List<busResidentPermitApplicationDocumentDetail> LoadAllStudyPermitApplicationDocumentsDetails()
        {
            List<busResidentPermitApplicationDocumentDetail> lstbusResidentPermitApplicationDocumentDetail = new List<busResidentPermitApplicationDocumentDetail>();
            try
            {
                DataSet lDataSet = dlBase.SelectSP(PermitApplicationConstants.SP_Name.APP_SP_LoadAllresidentPermitApplicationDocumentsDetails, new string[] { "@RESIDENT_PERMIT_APPLICATION_DOCUMENT_ID" }, new object[] { ibusResidentPermitApplicationDocumentDetail.idoBase.resident_permit_application_document_id });
                if (lDataSet != null && lDataSet.Tables != null && lDataSet.Tables.Count > 0 && lDataSet.Tables[0] != null && lDataSet.Tables[0].Rows != null && lDataSet.Tables[0].Rows.Count > 0)
                {
                    lstbusResidentPermitApplicationDocumentDetail = blBase.GetList<busResidentPermitApplicationDocumentDetail>(lDataSet.Tables[0]);


                    List<busResidentPermitApplicationDocumentDetailRejectionReason> lstbusResidentPermitApplicationDocumentDetailRejectionReason = new List<busResidentPermitApplicationDocumentDetailRejectionReason>();
                    if (lDataSet.Tables.Count > 1 && lDataSet.Tables[1] != null && lDataSet.Tables[1].Rows != null && lDataSet.Tables[1].Rows.Count > 0)
                    {
                        lstbusResidentPermitApplicationDocumentDetailRejectionReason = blBase.GetList<busResidentPermitApplicationDocumentDetailRejectionReason>(lDataSet.Tables[1]);
                    }
                    if (lstbusResidentPermitApplicationDocumentDetailRejectionReason != null && lstbusResidentPermitApplicationDocumentDetailRejectionReason.Count > 0 && lstbusResidentPermitApplicationDocumentDetailRejectionReason != null && lstbusResidentPermitApplicationDocumentDetailRejectionReason.Count > 0)
                    {
                        foreach (var item in lstbusResidentPermitApplicationDocumentDetail)
                        {
                            if (item.idoBase.document_file_id > 0)
                            {
                                item.ientDocumentFile = new srvMasterServiceUtility().OpenDocumentFile(item.idoBase.document_file_id);
                            }
                            item.idoBase.changed_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(item.idoBase.changed_by);
                            item.ilstbusResidentPermitApplicationDocumentDetailRejectionReason = lstbusResidentPermitApplicationDocumentDetailRejectionReason.Where(x => x.idoBase.resident_permit_application_document_detail_id == item.idoBase.resident_permit_application_document_detail_id).OrderBy(x => x.idoBase.resident_permit_application_document_detail_rejection_reason_id).ToList();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lstbusResidentPermitApplicationDocumentDetail;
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
        public void DeleteResidentPermitAppDocumentFile()
        {
            try
            {
                if (ibusResidentPermitApplicationDocumentDetail.errorMsgList == null)
                    ibusResidentPermitApplicationDocumentDetail.errorMsgList = new List<uMessage>();

                if (ibusResidentPermitApplicationDocumentDetail != null && ibusResidentPermitApplicationDocumentDetail.idoBase != null && ibusResidentPermitApplicationDocumentDetail.idoBase.resident_permit_application_document_detail_id > 0)
                {
                    if (ibusResidentPermitApplicationDocumentDetail.ientDocumentFile != null && ibusResidentPermitApplicationDocumentDetail.ientDocumentFile.DocumentFileId > 0)
                    {
                        PortalRegistrationLogic lPortalRegistrationLogic = new PortalRegistrationLogic();
                        ibusResidentPermitApplicationDocumentDetail.ientDocumentFile = lPortalRegistrationLogic.DeleteDocumentFile(ibusResidentPermitApplicationDocumentDetail.ientDocumentFile.DocumentFileId);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public void DeleteResidentPermitAppDocumentDetail()
        {
            try
            {
                if (ibusResidentPermitApplicationDocumentDetail.errorMsgList == null)
                    ibusResidentPermitApplicationDocumentDetail.errorMsgList = new List<uMessage>();

                if (ibusResidentPermitApplicationDocumentDetail != null && ibusResidentPermitApplicationDocumentDetail.idoBase != null && ibusResidentPermitApplicationDocumentDetail.idoBase.resident_permit_application_document_detail_id > 0)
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
        public void OpenResidentPermitApplicationDocumentsDetail()
        {
            try
            {
                if (ibusResidentPermitApplicationDocumentDetail != null && ibusResidentPermitApplicationDocumentDetail.idoBase != null && ibusResidentPermitApplicationDocumentDetail.idoBase.resident_permit_application_document_detail_id > 0)
                {
                    Open();
                    LoadResidentPermitApplicationDocumentFile();
                    LoadResidentPermitApplicationDocumentRejectionReason();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }


        public void LoadResidentPermitApplicationDocumentFile()
        {
            if (ibusResidentPermitApplicationDocumentDetail != null)
            {
                if (ibusResidentPermitApplicationDocumentDetail.ientDocumentFile == null)
                    ibusResidentPermitApplicationDocumentDetail.ientDocumentFile = new entDocumentFile();
                if (!string.IsNullOrWhiteSpace(ibusResidentPermitApplicationDocumentDetail.idoBase.changed_by))
                {
                    ibusResidentPermitApplicationDocumentDetail.idoBase.changed_by_full_name = AdminUtility.AdminWrapper.GetUserFullNameByUserLoginId(ibusResidentPermitApplicationDocumentDetail.idoBase.changed_by);
                }
                iDLBase.UpdateConfigValueDescription();
                InternalServiceLogic lInternalServiceLogic = new InternalServiceLogic();
                ibusResidentPermitApplicationDocumentDetail.ientDocumentFile = lInternalServiceLogic.OpenDocumentFile(ibusResidentPermitApplicationDocumentDetail.idoBase.document_file_id);
            }
        }
        private void LoadResidentPermitApplicationDocumentRejectionReason()
        {
            try
            {
                if (ibusResidentPermitApplicationDocumentDetail != null && ibusResidentPermitApplicationDocumentDetail.idoBase != null && ibusResidentPermitApplicationDocumentDetail.idoBase.resident_permit_application_document_detail_id > 0)
                {
                    List<busResidentPermitApplicationDocumentDetailRejectionReason> lstbusResidentPermitApplicationDocumentDetailRejectionReason = dlBase.Select<busResidentPermitApplicationDocumentDetailRejectionReason>(new string[]
                    { "RESIDENT_PERMIT_APPLICATION_DOCUMENT_DETAIL_ID" }, new string[] { "=" }, new object[] { ibusResidentPermitApplicationDocumentDetail.idoBase.resident_permit_application_document_detail_id });


                    if (lstbusResidentPermitApplicationDocumentDetailRejectionReason != null && lstbusResidentPermitApplicationDocumentDetailRejectionReason.Count > 0)
                    {
                        ibusResidentPermitApplicationDocumentDetail.ilstbusResidentPermitApplicationDocumentDetailRejectionReason = lstbusResidentPermitApplicationDocumentDetailRejectionReason;
                    }
                    else
                    {
                        LoadInitialResidentPermitApplicationRejectionReason();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
        private void LoadInitialResidentPermitApplicationRejectionReason()
        {
            try
            {
                entconfigValueList lentconfigValueList = AdminWrapper.GetAllConfigValuesByConfigId(PermitApplicationConstants.PermitApplication.document_rejection_reason_id);
                if (lentconfigValueList != null && lentconfigValueList.IlistConfigValue != null && lentconfigValueList.IlistConfigValue.Count > 0)
                {
                    if (ibusResidentPermitApplicationDocumentDetail.ilstbusResidentPermitApplicationDocumentDetailRejectionReason == null)
                    {
                        ibusResidentPermitApplicationDocumentDetail.ilstbusResidentPermitApplicationDocumentDetailRejectionReason = new List<busResidentPermitApplicationDocumentDetailRejectionReason>();
                    }
                    foreach (entConfigValue lentConfigValue in lentconfigValueList.IlistConfigValue)
                    {
                        busResidentPermitApplicationDocumentDetailRejectionReason lbusResidentPermitApplicationDocumentDetailRejectionReason = new busResidentPermitApplicationDocumentDetailRejectionReason();
                        lbusResidentPermitApplicationDocumentDetailRejectionReason.idoBase.reason_value = lentConfigValue.ConfigConstant;
                        lbusResidentPermitApplicationDocumentDetailRejectionReason.idoBase.reason_description = lentConfigValue.ConfigConstDescription;
                        lbusResidentPermitApplicationDocumentDetailRejectionReason.idoBase.resident_permit_application_document_detail_id = ibusResidentPermitApplicationDocumentDetail.idoBase.resident_permit_application_document_id;

                        ibusResidentPermitApplicationDocumentDetail.ilstbusResidentPermitApplicationDocumentDetailRejectionReason.Add(lbusResidentPermitApplicationDocumentDetailRejectionReason);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
        public void OpenMailResidentPermitApplicationDocumentsDetail()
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
        public List<busResidentPermitApplicationDocumentDetailRejectionReason> LoadMailResidentPermitApplicationDocumentRejectionReason()
        {
            List<busResidentPermitApplicationDocumentDetailRejectionReason> lstbusResidentPermitApplicationDocumentDetailRejectionReason = new List<busResidentPermitApplicationDocumentDetailRejectionReason>();

            try
            {
                if (ibusResidentPermitApplicationDocumentDetail != null &&
                    ibusResidentPermitApplicationDocumentDetail.idoBase != null &&
                    ibusResidentPermitApplicationDocumentDetail.idoBase.resident_permit_application_document_detail_id > 0)
                {
                    lstbusResidentPermitApplicationDocumentDetailRejectionReason = dlBase.Select<busResidentPermitApplicationDocumentDetailRejectionReason>(
                        new string[] { "RESIDENT_PERMIT_APPLICATION_DOCUMENT_DETAIL_ID" },
                        new string[] { "=" },
                        new object[] { ibusResidentPermitApplicationDocumentDetail.idoBase.resident_permit_application_document_detail_id });

                    if (lstbusResidentPermitApplicationDocumentDetailRejectionReason != null && lstbusResidentPermitApplicationDocumentDetailRejectionReason.Count > 0)
                    {
                        ibusResidentPermitApplicationDocumentDetail.ilstbusResidentPermitApplicationDocumentDetailRejectionReason = lstbusResidentPermitApplicationDocumentDetailRejectionReason;
                    }
                }

                return lstbusResidentPermitApplicationDocumentDetailRejectionReason;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }


    }
}
