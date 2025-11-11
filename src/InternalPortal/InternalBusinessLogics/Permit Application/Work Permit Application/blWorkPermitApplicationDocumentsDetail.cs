using AdminUtility;
using ApplicationConstants;
using ApplicationEntity;
using ApplicationObjects;
using ApplicationServiceUtility;
using DMSRestAPIIntegration;
using ExternalServiceLogics;
using Galaxy.BaseObjectLogics;
using Galaxy.Common;
using InternalServiceLogics;
using ITGAdminServiceContract;
using Master.Entity;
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
    public class blWorkPermitApplicationDocumentsDetail : blBase
    {
        public blWorkPermitApplicationDocumentsDetail(busWorkPermitApplicationDocumentsDetail abusWorkPermitApplicationDocumentsDetail) : base(abusWorkPermitApplicationDocumentsDetail)
        {
            ibusWorkPermitApplicationDocumentsDetail = abusWorkPermitApplicationDocumentsDetail;
            iDLBase = new dlBase(abusWorkPermitApplicationDocumentsDetail.idoBase);
        }

        [DataMember]
        public busWorkPermitApplicationDocumentsDetail ibusWorkPermitApplicationDocumentsDetail { get; private set; }

        internal void LoadWorkPermitApplicationDocumentFile(DateTime? registered_date = null)
        {
            try
            {
                if (ibusWorkPermitApplicationDocumentsDetail != null)
                {
                    if (ibusWorkPermitApplicationDocumentsDetail.ientDocumentFile == null)
                        ibusWorkPermitApplicationDocumentsDetail.ientDocumentFile = new entDocumentFile();
                    if (!string.IsNullOrWhiteSpace(ibusWorkPermitApplicationDocumentsDetail.idoBase.changed_by))
                    {
                        ibusWorkPermitApplicationDocumentsDetail.idoBase.changed_by_full_name = AdminUtility.AdminWrapper.GetUserFullNameByUserLoginId(ibusWorkPermitApplicationDocumentsDetail.idoBase.changed_by);
                    }
                    iDLBase.UpdateConfigValueDescription();
                    InternalServiceLogic lInternalServiceLogic = new InternalServiceLogic();
                    ibusWorkPermitApplicationDocumentsDetail.ientDocumentFile = lInternalServiceLogic.OpenDocumentFile(ibusWorkPermitApplicationDocumentsDetail.idoBase.document_file_id);
                    //Mathavan comment No need to use split function to return the value in base64 split can only used to return the value in bytearray

                    //{
                    //    if (ibusWorkPermitApplicationDocumentsDetail.ientDocumentFile.FileContent.Split(',').Count() >= 2)
                    //    {
                    //        ibusWorkPermitApplicationDocumentsDetail.ientDocumentFile.FileContent = ibusWorkPermitApplicationDocumentsDetail.ientDocumentFile.FileContent.Split(',')[1];
                    //    }
                    //    else
                    //    {
                    //        ibusWorkPermitApplicationDocumentsDetail.ientDocumentFile.FileContent = ibusWorkPermitApplicationDocumentsDetail.ientDocumentFile.FileContent.Split(',')[0];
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

        private void CalculateDaysToExpiry(DateTime? Registered_date)
        {
            try
            {
                if (ibusWorkPermitApplicationDocumentsDetail?.idoBase?.expiry_date != null && Registered_date != null)
                {
                    long obj = ((long)(ibusWorkPermitApplicationDocumentsDetail.idoBase.expiry_date.Value.Date - Registered_date.Value.Date).TotalDays);

                    if (obj > 0)
                    {
                        ibusWorkPermitApplicationDocumentsDetail.idoBase.str_expiry_comment = string.Format("{0} Days Valid From Registered", obj);
                    }
                    else
                    {
                        ibusWorkPermitApplicationDocumentsDetail.idoBase.str_expiry_comment = string.Format("Expired");
                    }

                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public List<busWorkPermitApplicationDocumentsDetail> SaveWorkPermitApplicationDocumentsDetail()
        {
            List<busWorkPermitApplicationDocumentsDetail> lstbusWorkPermitApplicationDocumentsDetail = new List<busWorkPermitApplicationDocumentsDetail>();
            try
            {
                if (ibusWorkPermitApplicationDocumentsDetail != null && ibusWorkPermitApplicationDocumentsDetail.idoBase != null && ibusWorkPermitApplicationDocumentsDetail.idoBase.work_permit_application_document_detail_id > 0)
                {
                    ibusWorkPermitApplicationDocumentsDetail.idoBase.changed_by = ibusWorkPermitApplicationDocumentsDetail.userInfo.userLoginID;
                    Save();
                    SaveWorkPermitApplicationDocumentsDetailRejectionReason();
                    lstbusWorkPermitApplicationDocumentsDetail = LoadAllWorkPermitApplicationDocumentsDetails();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lstbusWorkPermitApplicationDocumentsDetail;
        }

        private List<busWorkPermitApplicationDocumentsDetail> LoadAllWorkPermitApplicationDocumentsDetails()
        {
            List<busWorkPermitApplicationDocumentsDetail> lstbusWorkPermitApplicationDocumentsDetail = new List<busWorkPermitApplicationDocumentsDetail>();
            try
            {
                DataSet lDataSet = dlBase.SelectSP(PermitApplicationConstants.SP_Name.APP_SP_LoadAllWorkPermitApplicationDocumentsDetails, new string[] { "@WORK_PERMIT_APPLICATION_DOCUMENT_ID" }, new object[] { ibusWorkPermitApplicationDocumentsDetail.idoBase.work_permit_application_document_id });
                if (lDataSet != null && lDataSet.Tables != null && lDataSet.Tables.Count > 0 && lDataSet.Tables[0] != null && lDataSet.Tables[0].Rows != null && lDataSet.Tables[0].Rows.Count > 0)
                {
                    lstbusWorkPermitApplicationDocumentsDetail = blBase.GetList<busWorkPermitApplicationDocumentsDetail>(lDataSet.Tables[0]);
                    List<busWorkPermitApplicationDocumentDetailRejectionReason> lstbusWorkPermitApplicationDocumentDetailRejectionReason = new List<busWorkPermitApplicationDocumentDetailRejectionReason>();
                    if (lDataSet.Tables.Count > 1 && lDataSet.Tables[1] != null && lDataSet.Tables[1].Rows != null && lDataSet.Tables[1].Rows.Count > 0)
                    {
                        lstbusWorkPermitApplicationDocumentDetailRejectionReason = blBase.GetList<busWorkPermitApplicationDocumentDetailRejectionReason>(lDataSet.Tables[1]);
                    }
                    if (lstbusWorkPermitApplicationDocumentsDetail != null && lstbusWorkPermitApplicationDocumentsDetail.Count > 0 && lstbusWorkPermitApplicationDocumentDetailRejectionReason != null && lstbusWorkPermitApplicationDocumentDetailRejectionReason.Count > 0)
                    {
                        foreach (var item in lstbusWorkPermitApplicationDocumentsDetail)
                        {
                            if (item.idoBase.document_file_id > 0)
                            {
                                item.ientDocumentFile = new srvMasterServiceUtility().OpenDocumentFile(item.idoBase.document_file_id);
                            }
                            item.idoBase.changed_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(item.idoBase.changed_by);
                            item.ilstbusWorkPermitApplicationDocumentDetailRejectionReason = lstbusWorkPermitApplicationDocumentDetailRejectionReason.Where(x => x.idoBase.work_permit_application_document_detail_id == item.idoBase.work_permit_application_document_detail_id).OrderBy(x => x.idoBase.work_permit_application_document_detail_rejection_reason_id).ToList();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lstbusWorkPermitApplicationDocumentsDetail;
        }

        private void SaveWorkPermitApplicationDocumentsDetailRejectionReason()
        {
            try
            {
                if (ibusWorkPermitApplicationDocumentsDetail.ilstbusWorkPermitApplicationDocumentDetailRejectionReason != null && ibusWorkPermitApplicationDocumentsDetail.ilstbusWorkPermitApplicationDocumentDetailRejectionReason.Count > 0)
                {
                    string reason_as_json = JsonUtility.SerializeObject(ibusWorkPermitApplicationDocumentsDetail.ilstbusWorkPermitApplicationDocumentDetailRejectionReason);
                    if (!string.IsNullOrEmpty(reason_as_json) && ibusWorkPermitApplicationDocumentsDetail.idoBase.work_permit_application_document_detail_id > 0 && ibusWorkPermitApplicationDocumentsDetail.userInfo != null)
                    {
                        DataSet ldataSet = dlBase.SelectSP(PermitApplicationConstants.SP_Name.APP_SP_SaveWorkPermitApplicationDocumentsDetailRejectionReason,
                            new string[] { "@WORK_PERMIT_APPLICATION_DOCUMENT_DETAIL_ID", "@REASON_AS_JSON", "@USER_LOGIN_ID" },
                            new object[] { ibusWorkPermitApplicationDocumentsDetail.idoBase.work_permit_application_document_detail_id, reason_as_json, ibusWorkPermitApplicationDocumentsDetail.userInfo.userLoginID });
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        internal void SaveDocument()
        {
            try
            {
                if (ibusWorkPermitApplicationDocumentsDetail.idoBase.work_permit_application_document_detail_id > 0)
                {
                    busWorkPermitApplicationDocumentsDetail lbusWorkPermitApplicationDocumentsDetail = new busWorkPermitApplicationDocumentsDetail() { idoBase = new cdoWorkPermitApplicationDocumentsDetail() { work_permit_application_document_detail_id = ibusWorkPermitApplicationDocumentsDetail.idoBase.work_permit_application_document_detail_id } };
                    blBase lblBase = new blBase(lbusWorkPermitApplicationDocumentsDetail);
                    lblBase.Open();
                    ibusWorkPermitApplicationDocumentsDetail.idoBase.update_seq = lbusWorkPermitApplicationDocumentsDetail.idoBase.update_seq;
                }

                Save();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        internal void UploadDocument()
        {            
            if (ibusWorkPermitApplicationDocumentsDetail != null && ibusWorkPermitApplicationDocumentsDetail.ientDocumentFile != null)
            {
                ibusWorkPermitApplicationDocumentsDetail.errorMsgList = new List<uMessage>();
                blWorkPermitApplicationDocumentFile lblWorkPermitApplicationDocumentFile
                           = new blWorkPermitApplicationDocumentFile(ibusWorkPermitApplicationDocumentsDetail.ientDocumentFile);
                ibusWorkPermitApplicationDocumentsDetail.ientDocumentFile =
                    lblWorkPermitApplicationDocumentFile.SaveAndWriteDocumentFile(
                    ibusWorkPermitApplicationDocumentsDetail.idoBase.work_permit_application_document_detail_id);
                ibusWorkPermitApplicationDocumentsDetail.idoBase.document_file_id = ibusWorkPermitApplicationDocumentsDetail.ientDocumentFile.DocumentFileId;

                blWorkPermitApplicationDocumentsDetail lblWorkPermitApplicationDocumentsDetail = new blWorkPermitApplicationDocumentsDetail(ibusWorkPermitApplicationDocumentsDetail);
                lblWorkPermitApplicationDocumentsDetail.SaveDocument();
            }
        }

        public void OpenWorkPermitAppDocumentDetail()
        {
            if (ibusWorkPermitApplicationDocumentsDetail.idoBase != null &&
                ibusWorkPermitApplicationDocumentsDetail.idoBase.work_permit_application_document_detail_id > 0)
            {
                Open();
                LoadWorkPermitApplicationDocumentFile();
                //LoadMemberAppDocumentOCRValues();
            }
        }

        private void LoadDocumentFile(long document_file_id)
        {
            try
            {
                if (ibusWorkPermitApplicationDocumentsDetail.ientDocumentFile == null)
                    ibusWorkPermitApplicationDocumentsDetail.ientDocumentFile = new entDocumentFile();
                ibusWorkPermitApplicationDocumentsDetail.ientDocumentFile.DocumentFileId = document_file_id;
                if (document_file_id > 0)
                {
                    blWorkPermitApplicationDocumentFile lblWorkPermitApplicationDocumentFile = new blWorkPermitApplicationDocumentFile(ibusWorkPermitApplicationDocumentsDetail.ientDocumentFile);
                    ibusWorkPermitApplicationDocumentsDetail.ientDocumentFile = lblWorkPermitApplicationDocumentFile.OpenDocumentFile();
                    //if (ibusWorkPermitApplicationDocumentsDetail.ientDocumentFile.DocumentFileId > 0)
                    //{
                    //    ibusWorkPermitApplicationDocumentsDetail.idoBase.uploaded_by_full_name = AdminUtility.AdminWrapper.GetUserFullNameByUserLoginId(ibusWorkPermitApplicationDocumentsDetail.ientDocumentFile.crea);
                    //    ibusWorkPermitApplicationDocumentsDetail.idoBase.uploaded_date = Convert.ToDateTime(ibusWorkPermitApplicationDocumentsDetail.ientDocumentFile.CreatedDate);
                    //}
                }

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void DeleteWorkPermitAppDocumentFile()
        {
            try
            {
                if (ibusWorkPermitApplicationDocumentsDetail.errorMsgList == null)
                    ibusWorkPermitApplicationDocumentsDetail.errorMsgList = new List<uMessage>();

                if (ibusWorkPermitApplicationDocumentsDetail != null && ibusWorkPermitApplicationDocumentsDetail.idoBase != null && ibusWorkPermitApplicationDocumentsDetail.idoBase.work_permit_application_document_detail_id > 0)
                {
                    blWorkPermitApplicationDocumentFile lblWorkPermitApplicationDocumentFile = new blWorkPermitApplicationDocumentFile(ibusWorkPermitApplicationDocumentsDetail.ientDocumentFile);
                    ibusWorkPermitApplicationDocumentsDetail.ientDocumentFile = lblWorkPermitApplicationDocumentFile.DeleteDocumentFile();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void DeleteWorkPermitAppDocumentDetail()
        {
            try
            {
                if (ibusWorkPermitApplicationDocumentsDetail.errorMsgList == null)
                    ibusWorkPermitApplicationDocumentsDetail.errorMsgList = new List<uMessage>();

                if (ibusWorkPermitApplicationDocumentsDetail != null && ibusWorkPermitApplicationDocumentsDetail.idoBase != null && ibusWorkPermitApplicationDocumentsDetail.idoBase.work_permit_application_document_detail_id > 0)
                {
                    Open();
                    HardDelete();                    
                }
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }

        public entWorkPermitApplicationDocumentsDetailList LoadAllPermitApplicationDocumentsDetailById()
        {
            entWorkPermitApplicationDocumentsDetailList lentWorkPermitApplicationDocumentsDetailList = new entWorkPermitApplicationDocumentsDetailList();
            try
            {
                List<busWorkPermitApplicationDocumentsDetail> lstbusWorkPermitApplicationDocumentsDetail = dlBase.Select<busWorkPermitApplicationDocumentsDetail>(new string[] { "WORK_PERMIT_APPLICATION_DOCUMENT_ID" }, new string[] { "="},
                    new object[] { ibusWorkPermitApplicationDocumentsDetail.idoBase.work_permit_application_document_id }).ToList();

                if (lstbusWorkPermitApplicationDocumentsDetail != null && lstbusWorkPermitApplicationDocumentsDetail.Count > 0)
                {
                    foreach (busWorkPermitApplicationDocumentsDetail document in lstbusWorkPermitApplicationDocumentsDetail)
                    {
                        dlBase ldlBase = new dlBase(document.idoBase);
                        ldlBase.UpdateConfigValueDescription();
                        LoadWorkPermitApplicationDocumentFile();
                        document.ientDocumentFile = ibusWorkPermitApplicationDocumentsDetail.ientDocumentFile;
                        lentWorkPermitApplicationDocumentsDetailList.PlstentWorkPermitApplicationDocumentsDetail.Add(document.GetProto());
                        ibusWorkPermitApplicationDocumentsDetail.ientDocumentFile = new entDocumentFile();
                    }
                }

            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
            }
            return lentWorkPermitApplicationDocumentsDetailList;
        }

        public long GetPrimaryApplicantId()
        {
            long primaryApplicantId = 0;
            try
            {
                busWorkPermitApplicationDocuments lbusWorkPermitApplicationDocuments = dlBase.Select<busWorkPermitApplicationDocuments>(
                                new string[] { "PERMIT_APPLICATION_ID" }, new string[] { "=" },
                                new object[] { ibusWorkPermitApplicationDocumentsDetail.idoBase.work_permit_application_document_id }).FirstOrDefault();

                if (lbusWorkPermitApplicationDocuments != null && lbusWorkPermitApplicationDocuments.idoBase.work_permit_application_id > 0)
                {
                    busWorkPermitApplicationPrimaryApplicantDetail lbusWorkPermitApplicationPrimaryApplicantDetail = dlBase.Select<busWorkPermitApplicationPrimaryApplicantDetail>(
                                new string[] { "WORK_PERMIT_APPLICATION_INFORMATION_ID" }, new string[] { "=" },
                                new object[] { lbusWorkPermitApplicationDocuments.idoBase.work_permit_application_id }).FirstOrDefault();
                    if (lbusWorkPermitApplicationPrimaryApplicantDetail != null && lbusWorkPermitApplicationPrimaryApplicantDetail.idoBase.work_permit_application_primary_applicant_detail_id > 0)
                    {
                        primaryApplicantId = lbusWorkPermitApplicationPrimaryApplicantDetail.idoBase.work_permit_application_primary_applicant_detail_id;
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return primaryApplicantId;
        }

        public void OpenWorkPermitApplicationDocumentsDetail()
        {
            try
            {
                if (ibusWorkPermitApplicationDocumentsDetail != null && ibusWorkPermitApplicationDocumentsDetail.idoBase != null && ibusWorkPermitApplicationDocumentsDetail.idoBase.work_permit_application_document_detail_id > 0)
                {
                    Open();
                    LoadWorkPermitApplicationDocumentFile();
                    LoadWorkPermitApplicationDocumentRejectionReason();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void LoadWorkPermitApplicationDocumentRejectionReason()
        {
            try
            {
                if (ibusWorkPermitApplicationDocumentsDetail != null && ibusWorkPermitApplicationDocumentsDetail.idoBase != null && ibusWorkPermitApplicationDocumentsDetail.idoBase.work_permit_application_document_detail_id > 0)
                {
                    List<busWorkPermitApplicationDocumentDetailRejectionReason> llstbusWorkPermitApplicationDocumentDetailRejectionReason = dlBase.Select<busWorkPermitApplicationDocumentDetailRejectionReason>(new string[] { "WORK_PERMIT_APPLICATION_DOCUMENT_DETAIL_ID" }, new string[] { "=" }, new object[] { ibusWorkPermitApplicationDocumentsDetail.idoBase.work_permit_application_document_detail_id });
                    if (llstbusWorkPermitApplicationDocumentDetailRejectionReason != null && llstbusWorkPermitApplicationDocumentDetailRejectionReason.Count > 0)
                    {
                        ibusWorkPermitApplicationDocumentsDetail.ilstbusWorkPermitApplicationDocumentDetailRejectionReason = llstbusWorkPermitApplicationDocumentDetailRejectionReason;
                    }
                    else
                    {
                        LoadInitialWorkPermitApplicationRejectionReason();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void LoadInitialWorkPermitApplicationRejectionReason()
        {
            try
            {
                entconfigValueList lentconfigValueList = AdminWrapper.GetAllConfigValuesByConfigId(PermitApplicationConstants.PermitApplication.document_rejection_reason_id);
                if (lentconfigValueList != null && lentconfigValueList.IlistConfigValue != null && lentconfigValueList.IlistConfigValue.Count > 0)
                {
                    if (ibusWorkPermitApplicationDocumentsDetail.ilstbusWorkPermitApplicationDocumentDetailRejectionReason == null)
                    {
                        ibusWorkPermitApplicationDocumentsDetail.ilstbusWorkPermitApplicationDocumentDetailRejectionReason = new List<busWorkPermitApplicationDocumentDetailRejectionReason>();
                    }
                    foreach (entConfigValue lentConfigValue in lentconfigValueList.IlistConfigValue)
                    {
                        busWorkPermitApplicationDocumentDetailRejectionReason lbusWorkPermitApplicationDocumentDetailRejectionReason = new busWorkPermitApplicationDocumentDetailRejectionReason();
                        lbusWorkPermitApplicationDocumentDetailRejectionReason.idoBase.reason_value = lentConfigValue.ConfigConstant;
                        lbusWorkPermitApplicationDocumentDetailRejectionReason.idoBase.reason_description = lentConfigValue.ConfigConstDescription;
                        lbusWorkPermitApplicationDocumentDetailRejectionReason.idoBase.work_permit_application_document_detail_id = ibusWorkPermitApplicationDocumentsDetail.idoBase.work_permit_application_document_detail_id;
                        ibusWorkPermitApplicationDocumentsDetail.ilstbusWorkPermitApplicationDocumentDetailRejectionReason.Add(lbusWorkPermitApplicationDocumentDetailRejectionReason);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public byte[] ViewWorkPermitApplicationDocument()
        {
            byte[] lbyte = null;
            try
            {
                string Base64String = blDMS.DownloadDocumentFromContentVerse(Convert.ToInt64(ibusWorkPermitApplicationDocumentsDetail.idoBase.dms_ref_no));
                lbyte = Convert.FromBase64String(Base64String);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lbyte;
        }

        public void OpenMailWorkPermitApplicationDocumentsDetail()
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
        public List<busWorkPermitApplicationDocumentDetailRejectionReason> LoadMailWorkPermitApplicationDocumentRejectionReason()
        {
            List<busWorkPermitApplicationDocumentDetailRejectionReason> lstbusWorkPermitApplicationDocumentDetailRejectionReason = new List<busWorkPermitApplicationDocumentDetailRejectionReason>();

            try
            {
                if (ibusWorkPermitApplicationDocumentsDetail != null &&
                    ibusWorkPermitApplicationDocumentsDetail.idoBase != null &&
                    ibusWorkPermitApplicationDocumentsDetail.idoBase.work_permit_application_document_detail_id > 0)
                {
                    lstbusWorkPermitApplicationDocumentDetailRejectionReason = dlBase.Select<busWorkPermitApplicationDocumentDetailRejectionReason>(
                        new string[] { "WORK_PERMIT_APPLICATION_DOCUMENT_DETAIL_ID" },
                        new string[] { "=" },
                        new object[] { ibusWorkPermitApplicationDocumentsDetail.idoBase.work_permit_application_document_detail_id });

                    if (lstbusWorkPermitApplicationDocumentDetailRejectionReason != null && lstbusWorkPermitApplicationDocumentDetailRejectionReason.Count > 0)
                    {
                        ibusWorkPermitApplicationDocumentsDetail.ilstbusWorkPermitApplicationDocumentDetailRejectionReason = lstbusWorkPermitApplicationDocumentDetailRejectionReason;
                    }
                }

                return lstbusWorkPermitApplicationDocumentDetailRejectionReason;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }

    }
}
