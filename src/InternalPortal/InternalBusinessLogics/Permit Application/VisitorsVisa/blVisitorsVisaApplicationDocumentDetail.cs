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
    public class blVisitorsVisaApplicationDocumentDetail : blBase
    {
        public blVisitorsVisaApplicationDocumentDetail(busVisitorsVisaApplicationDocumentDetail abusVisitorsVisaApplicationDocumentDetail) : base(abusVisitorsVisaApplicationDocumentDetail)
        {
            ibusVisitorsVisaApplicationDocumentDetail = abusVisitorsVisaApplicationDocumentDetail;
            iDLBase = new dlBase(abusVisitorsVisaApplicationDocumentDetail.idoBase);
        }

        public busVisitorsVisaApplicationDocumentDetail ibusVisitorsVisaApplicationDocumentDetail { get; private set; }

        public void DeleteVisitorsVisaAppDocumentDetail()
        {
            try
            {
                if (ibusVisitorsVisaApplicationDocumentDetail.errorMsgList == null)
                    ibusVisitorsVisaApplicationDocumentDetail.errorMsgList = new List<uMessage>();

                if (ibusVisitorsVisaApplicationDocumentDetail != null && ibusVisitorsVisaApplicationDocumentDetail.idoBase != null && ibusVisitorsVisaApplicationDocumentDetail.idoBase.visitors_visa_application_document_detail_id > 0)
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

        public void DeleteVisitorsVisaAppDocumentFile()
        {
            try
            {
                if (ibusVisitorsVisaApplicationDocumentDetail.errorMsgList == null)
                    ibusVisitorsVisaApplicationDocumentDetail.errorMsgList = new List<uMessage>();

                if (ibusVisitorsVisaApplicationDocumentDetail != null && ibusVisitorsVisaApplicationDocumentDetail.idoBase != null && ibusVisitorsVisaApplicationDocumentDetail.idoBase.visitors_visa_application_document_detail_id > 0)
                {
                    if (ibusVisitorsVisaApplicationDocumentDetail.ientDocumentFile != null && ibusVisitorsVisaApplicationDocumentDetail.ientDocumentFile.DocumentFileId > 0)
                    {
                        PortalRegistrationLogic lPortalRegistrationLogic = new PortalRegistrationLogic();
                        ibusVisitorsVisaApplicationDocumentDetail.ientDocumentFile = lPortalRegistrationLogic.DeleteDocumentFile(ibusVisitorsVisaApplicationDocumentDetail.ientDocumentFile.DocumentFileId);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void OpenVisitorsVisaAppDocumentDetail()
        {
            try
            {
                if (ibusVisitorsVisaApplicationDocumentDetail.idoBase != null &&
              ibusVisitorsVisaApplicationDocumentDetail.idoBase.visitors_visa_application_document_detail_id > 0)
                {
                    Open();
                    LoadDocumentFile(ibusVisitorsVisaApplicationDocumentDetail.idoBase.document_file_id);
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        internal void SaveVisitorsVisaApplicationDocumentDetail()
        {
            try
            {
                if (ibusVisitorsVisaApplicationDocumentDetail != null && ibusVisitorsVisaApplicationDocumentDetail.idoBase != null && ibusVisitorsVisaApplicationDocumentDetail.ientDocumentFile != null)
                {
                    ibusVisitorsVisaApplicationDocumentDetail.ientDocumentFile.ReferenceTypeId = MasterConstants.DMS.ReferenceType.ReferenceType_id;
                    //ibusWorkPermitApplicationDocumentsDetail.ientDocumentFile.ReferenceTypeValue = MasterConstants.DMS.ReferenceType.Work_Permit_Application;

                    if (!string.IsNullOrEmpty(ibusVisitorsVisaApplicationDocumentDetail.ientDocumentFile.FileContent))
                    {
                        PortalRegistrationLogic lPortalRegistrationLogic = new PortalRegistrationLogic();
                        ibusVisitorsVisaApplicationDocumentDetail.ientDocumentFile = lPortalRegistrationLogic.SaveDocumentFile(ibusVisitorsVisaApplicationDocumentDetail.ientDocumentFile);
                    }
                    if (ibusVisitorsVisaApplicationDocumentDetail.ientDocumentFile != null && ibusVisitorsVisaApplicationDocumentDetail.ientDocumentFile.DocumentFileId > 0)
                    {
                        ibusVisitorsVisaApplicationDocumentDetail.idoBase.document_file_id = ibusVisitorsVisaApplicationDocumentDetail.ientDocumentFile.DocumentFileId;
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

        private void LoadDocumentFile(long document_file_id)
        {
            entDocumentFile lentDocumentFile = new entDocumentFile();
            try
            {
                if (ibusVisitorsVisaApplicationDocumentDetail.ientDocumentFile == null)
                    ibusVisitorsVisaApplicationDocumentDetail.ientDocumentFile = new entDocumentFile();
                
                if (document_file_id > 0)
                {
                    ibusVisitorsVisaApplicationDocumentDetail.ientDocumentFile.DocumentFileId = document_file_id;

                    ibusVisitorsVisaApplicationDocumentDetail.ientDocumentFile = OpenDocumentFile(ibusVisitorsVisaApplicationDocumentDetail.ientDocumentFile.DocumentFileId);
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
        public void OpenVisitorsVisaApplicationDocumentsDetail()
        {
            try
            {
                if (ibusVisitorsVisaApplicationDocumentDetail != null && ibusVisitorsVisaApplicationDocumentDetail.idoBase != null && ibusVisitorsVisaApplicationDocumentDetail.idoBase.visitors_visa_application_document_detail_id > 0)
                {
                    Open();
                    LoadVisitorsVisaApplicationDocumentFile();
                    LoadVisitorsVisaApplicationDocumentRejectionReason();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
        internal void LoadVisitorsVisaApplicationDocumentFile(DateTime? registered_date = null)
        {
            try
            {
                if (ibusVisitorsVisaApplicationDocumentDetail != null)
                {
                    if (ibusVisitorsVisaApplicationDocumentDetail.ientDocumentFile == null)
                        ibusVisitorsVisaApplicationDocumentDetail.ientDocumentFile = new entDocumentFile();
                    if (!string.IsNullOrWhiteSpace(ibusVisitorsVisaApplicationDocumentDetail.idoBase.changed_by))
                    {
                        ibusVisitorsVisaApplicationDocumentDetail.idoBase.changed_by_full_name = AdminUtility.AdminWrapper.GetUserFullNameByUserLoginId(ibusVisitorsVisaApplicationDocumentDetail.idoBase.changed_by);
                    }
                    iDLBase.UpdateConfigValueDescription();
                    InternalServiceLogic lInternalServiceLogic = new InternalServiceLogic();
                    ibusVisitorsVisaApplicationDocumentDetail.ientDocumentFile = lInternalServiceLogic.OpenDocumentFile(ibusVisitorsVisaApplicationDocumentDetail.idoBase.document_file_id);
                    //Mathavan comment No need to use split function to return the value in base64 split can only used to return the value in bytearray

                    //{
                    //    if (ibusVisitorsVisaApplicationDocumentDetail.ientDocumentFile.FileContent.Split(',').Count() >= 2)
                    //    {
                    //        ibusVisitorsVisaApplicationDocumentDetail.ientDocumentFile.FileContent = ibusVisitorsVisaApplicationDocumentDetail.ientDocumentFile.FileContent.Split(',')[1];
                    //    }
                    //    else
                    //    {
                    //        ibusVisitorsVisaApplicationDocumentDetail.ientDocumentFile.FileContent = ibusVisitorsVisaApplicationDocumentDetail.ientDocumentFile.FileContent.Split(',')[0];
                    //    }
                    //}
                    //else
                }


            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
        private void LoadVisitorsVisaApplicationDocumentRejectionReason()
        {
            try
            {
                if (ibusVisitorsVisaApplicationDocumentDetail != null && ibusVisitorsVisaApplicationDocumentDetail.idoBase != null && ibusVisitorsVisaApplicationDocumentDetail.idoBase.visitors_visa_application_document_detail_id > 0)
                {
                    List<cdoVisitorsVisaApplicationDocumentDetailRejectionReason> lstbusVisitorsVisaApplicationDocumentDetailRejectionReason = dlBase.Select<cdoVisitorsVisaApplicationDocumentDetailRejectionReason>(new string[] { "VISITORS_VISA_APPLICATION_DOCUMENT_DETAIL_ID" }, new string[] { "=" }, new object[] { ibusVisitorsVisaApplicationDocumentDetail.idoBase.visitors_visa_application_document_detail_id });                   
                    if (lstbusVisitorsVisaApplicationDocumentDetailRejectionReason != null && lstbusVisitorsVisaApplicationDocumentDetailRejectionReason.Count > 0)
                    {
                        entconfigValueList lentconfigValueList = AdminWrapper.GetAllConfigValuesByConfigId(PermitApplicationConstants.PermitApplication.document_rejection_reason_id);
                        foreach (cdoVisitorsVisaApplicationDocumentDetailRejectionReason lcdoVisitorsVisaApplicationDocumentDetailRejectionReason in lstbusVisitorsVisaApplicationDocumentDetailRejectionReason)
                        {
                            busVisitorsVisaApplicationDocumentDetailRejectionReason lbusVisitorsVisaApplicationDocumentDetailRejectionReason = new busVisitorsVisaApplicationDocumentDetailRejectionReason();
                            lbusVisitorsVisaApplicationDocumentDetailRejectionReason.idoBase = lcdoVisitorsVisaApplicationDocumentDetailRejectionReason;
                            entConfigValue lentConfigValue = lentconfigValueList.IlistConfigValue.Where(x => x.ConfigConstant == lcdoVisitorsVisaApplicationDocumentDetailRejectionReason.reason_value).FirstOrDefault();
                            lbusVisitorsVisaApplicationDocumentDetailRejectionReason.idoBase.reason_description = lentConfigValue != null ? lentConfigValue.ConfigConstDescription : "";
                            ibusVisitorsVisaApplicationDocumentDetail.ilstbusVisitorsVisaApplicationDocumentDetailRejectionReasons.Add(lbusVisitorsVisaApplicationDocumentDetailRejectionReason);
                        }                      
                    }
                    else
                    {
                        LoadInitialVisitorsVisaApplicationRejectionReason();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
        private void LoadInitialVisitorsVisaApplicationRejectionReason()
        {
            try
            {
                entconfigValueList lentconfigValueList = AdminWrapper.GetAllConfigValuesByConfigId(PermitApplicationConstants.PermitApplication.document_rejection_reason_id);
                if (lentconfigValueList != null && lentconfigValueList.IlistConfigValue != null && lentconfigValueList.IlistConfigValue.Count > 0)
                {
                    if (ibusVisitorsVisaApplicationDocumentDetail.ilstbusVisitorsVisaApplicationDocumentDetailRejectionReasons == null)
                    {
                        ibusVisitorsVisaApplicationDocumentDetail.ilstbusVisitorsVisaApplicationDocumentDetailRejectionReasons = new List<busVisitorsVisaApplicationDocumentDetailRejectionReason>();
                    }
                    foreach (entConfigValue lentConfigValue in lentconfigValueList.IlistConfigValue)
                    {
                        busVisitorsVisaApplicationDocumentDetailRejectionReason lbusVisitorsVisaApplicationDocumentDetailRejectionReason = new busVisitorsVisaApplicationDocumentDetailRejectionReason();
                        lbusVisitorsVisaApplicationDocumentDetailRejectionReason.idoBase.reason_value = lentConfigValue.ConfigConstant;
                        lbusVisitorsVisaApplicationDocumentDetailRejectionReason.idoBase.reason_description = lentConfigValue.ConfigConstDescription;
                        lbusVisitorsVisaApplicationDocumentDetailRejectionReason.idoBase.visitors_visa_application_document_detail_id = ibusVisitorsVisaApplicationDocumentDetail.idoBase.visitors_visa_application_document_detail_id;
                        ibusVisitorsVisaApplicationDocumentDetail.ilstbusVisitorsVisaApplicationDocumentDetailRejectionReasons.Add(lbusVisitorsVisaApplicationDocumentDetailRejectionReason);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
        public List<busVisitorsVisaApplicationDocumentDetail> SaveVisitorsVisaApplicationDocumentsDetail()
        {
            List<busVisitorsVisaApplicationDocumentDetail> lstbusVisitorsVisaApplicationDocumentDetail = new List<busVisitorsVisaApplicationDocumentDetail>();
            try
            {
                if (ibusVisitorsVisaApplicationDocumentDetail != null && ibusVisitorsVisaApplicationDocumentDetail.idoBase != null && ibusVisitorsVisaApplicationDocumentDetail.idoBase.visitors_visa_application_document_detail_id > 0)
                {
                    ibusVisitorsVisaApplicationDocumentDetail.idoBase.changed_by = ibusVisitorsVisaApplicationDocumentDetail.userInfo.userLoginID;
                    Save();
                    SaveVisitorsVisaApplicationDocumentsDetailRejectionReason();
                    lstbusVisitorsVisaApplicationDocumentDetail = LoadAllVisitorsVisaApplicationDocumentsDetails();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lstbusVisitorsVisaApplicationDocumentDetail;
        }
        private void SaveVisitorsVisaApplicationDocumentsDetailRejectionReason()
        {
            try
            {
                if (ibusVisitorsVisaApplicationDocumentDetail.ilstbusVisitorsVisaApplicationDocumentDetailRejectionReasons != null && ibusVisitorsVisaApplicationDocumentDetail.ilstbusVisitorsVisaApplicationDocumentDetailRejectionReasons.Count > 0)
                {
                    string reason_as_json = JsonUtility.SerializeObject(ibusVisitorsVisaApplicationDocumentDetail.ilstbusVisitorsVisaApplicationDocumentDetailRejectionReasons);
                    if (!string.IsNullOrEmpty(reason_as_json) && ibusVisitorsVisaApplicationDocumentDetail.idoBase.visitors_visa_application_document_detail_id > 0 && ibusVisitorsVisaApplicationDocumentDetail.userInfo != null)
                    {
                        DataSet ldataSet = dlBase.SelectSP(PermitApplicationConstants.SP_Name.APP_SP_SaveVisitorsVisaApplicationDocumentsDetailRejectionReason,
                            new string[] { "@VISITORS_VISA_APPLICATION_DOCUMENT_DETAIL_ID", "@REASON_AS_JSON", "@USER_LOGIN_ID" },
                            new object[] { ibusVisitorsVisaApplicationDocumentDetail.idoBase.visitors_visa_application_document_detail_id, reason_as_json, ibusVisitorsVisaApplicationDocumentDetail.userInfo.userLoginID });
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
        private List<busVisitorsVisaApplicationDocumentDetail> LoadAllVisitorsVisaApplicationDocumentsDetails()
        {
            List<busVisitorsVisaApplicationDocumentDetail> lstbusVisitorsVisaApplicationDocumentDetail = new List<busVisitorsVisaApplicationDocumentDetail>();
            try
            {
                DataSet lDataSet = dlBase.SelectSP(PermitApplicationConstants.SP_Name.APP_SP_LoadAllVisitorsVisaApplicationDocumentsDetails, new string[] { "@VISITORS_VISA_APPLICATION_DOCUMENT_ID" }, new object[] { ibusVisitorsVisaApplicationDocumentDetail.idoBase.visitors_visa_application_documents_id });
                if (lDataSet != null && lDataSet.Tables != null && lDataSet.Tables.Count > 0 && lDataSet.Tables[0] != null && lDataSet.Tables[0].Rows != null && lDataSet.Tables[0].Rows.Count > 0)
                {
                    lstbusVisitorsVisaApplicationDocumentDetail = blBase.GetList<busVisitorsVisaApplicationDocumentDetail>(lDataSet.Tables[0]);
                    List<busVisitorsVisaApplicationDocumentDetailRejectionReason> lstbusVisitorsVisaApplicationDocumentDetailRejectionReason = new List<busVisitorsVisaApplicationDocumentDetailRejectionReason>();
                    if (lDataSet.Tables.Count > 1 && lDataSet.Tables[1] != null && lDataSet.Tables[1].Rows != null && lDataSet.Tables[1].Rows.Count > 0)
                    {
                        lstbusVisitorsVisaApplicationDocumentDetailRejectionReason = blBase.GetList<busVisitorsVisaApplicationDocumentDetailRejectionReason>(lDataSet.Tables[1]);
                    }
                    if (lstbusVisitorsVisaApplicationDocumentDetailRejectionReason != null && lstbusVisitorsVisaApplicationDocumentDetailRejectionReason.Count > 0 && lstbusVisitorsVisaApplicationDocumentDetailRejectionReason != null && lstbusVisitorsVisaApplicationDocumentDetailRejectionReason.Count > 0)
                    {
                        foreach (var item in lstbusVisitorsVisaApplicationDocumentDetail)
                        {
                            if (item.idoBase.document_file_id > 0)
                            {
                                item.ientDocumentFile = new srvMasterServiceUtility().OpenDocumentFile(item.idoBase.document_file_id);
                            }
                            item.idoBase.changed_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(item.idoBase.changed_by);
                            item.ilstbusVisitorsVisaApplicationDocumentDetailRejectionReasons = lstbusVisitorsVisaApplicationDocumentDetailRejectionReason.Where(x => x.idoBase.visitors_visa_application_document_detail_id == item.idoBase.visitors_visa_application_document_detail_id).OrderBy(x => x.idoBase.visitors_visa_application_document_detail_rejection_reason_id).ToList();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lstbusVisitorsVisaApplicationDocumentDetail;
        }

        public void OpenMailVisitorsVisaApplicationDocumentsDetail()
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
        public List<busVisitorsVisaApplicationDocumentDetailRejectionReason> LoadMailVisitorsVisaApplicationDocumentRejectionReason()
        {
            List<busVisitorsVisaApplicationDocumentDetailRejectionReason> lstbusVisitorsVisaApplicationDocumentDetailRejectionReason = new List<busVisitorsVisaApplicationDocumentDetailRejectionReason>();

            try
            {
                if (ibusVisitorsVisaApplicationDocumentDetail != null &&
                    ibusVisitorsVisaApplicationDocumentDetail.idoBase != null &&
                    ibusVisitorsVisaApplicationDocumentDetail.idoBase.visitors_visa_application_document_detail_id > 0)
                {
                    lstbusVisitorsVisaApplicationDocumentDetailRejectionReason = dlBase.Select<busVisitorsVisaApplicationDocumentDetailRejectionReason>(
                        new string[] { "VISITORS_VISA_APPLICATION_DOCUMENT_DETAIL_ID" },
                        new string[] { "=" },
                        new object[] { ibusVisitorsVisaApplicationDocumentDetail.idoBase.visitors_visa_application_document_detail_id });

                    if (lstbusVisitorsVisaApplicationDocumentDetailRejectionReason != null && lstbusVisitorsVisaApplicationDocumentDetailRejectionReason.Count > 0)
                    {
                        ibusVisitorsVisaApplicationDocumentDetail.ilstbusVisitorsVisaApplicationDocumentDetailRejectionReasons = lstbusVisitorsVisaApplicationDocumentDetailRejectionReason;
                    }
                }

                return lstbusVisitorsVisaApplicationDocumentDetailRejectionReason;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }



    }
}
