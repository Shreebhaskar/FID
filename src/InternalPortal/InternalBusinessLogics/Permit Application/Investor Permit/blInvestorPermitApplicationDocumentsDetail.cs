using AdminUtility;
using ApplicationConstants;
using ApplicationEntity;
using ApplicationObjects;
using ApplicationServiceUtility;
using ApplicationUtility;
using DMSRestAPIIntegration;
using ExternalServiceLogics;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using InternalBusinessLogics;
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
    public class blInvestorPermitApplicationDocumentsDetail : blBase
    {
        public string FileContent { get; set; }
        public blInvestorPermitApplicationDocumentsDetail(busInvestorPermitApplicationDocumentsDetail abusInvestorPermitApplicationDocumentsDetail) : base(abusInvestorPermitApplicationDocumentsDetail)
        {
            ibusInvestorPermitApplicationDocumentsDetail = abusInvestorPermitApplicationDocumentsDetail;
            iDLBase = new dlBase(abusInvestorPermitApplicationDocumentsDetail.idoBase);
        }

        [DataMember]
        public busInvestorPermitApplicationDocumentsDetail ibusInvestorPermitApplicationDocumentsDetail { get; private set; }


        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }
        public void OpenMailInvestorPermitApplicationDocumentsDetail()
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
        public List<busInvestorPermitApplicationDocumentDetailRejectionReason> LoadMailInvestorPermitApplicationDocumentRejectionReason()
        {
            List<busInvestorPermitApplicationDocumentDetailRejectionReason> lstbusInvestorPermitApplicationDocumentDetailRejectionReason = new List<busInvestorPermitApplicationDocumentDetailRejectionReason>();

            try
            {
                if (ibusInvestorPermitApplicationDocumentsDetail != null &&
                    ibusInvestorPermitApplicationDocumentsDetail.idoBase != null &&
                    ibusInvestorPermitApplicationDocumentsDetail.idoBase.investor_permit_application_document_detail_id > 0)
                {
                    lstbusInvestorPermitApplicationDocumentDetailRejectionReason = dlBase.Select<busInvestorPermitApplicationDocumentDetailRejectionReason>(
                        new string[] { "INVESTOR_PERMIT_APPLICATION_DOCUMENT_DETAIL_ID" },
                        new string[] { "=" },
                        new object[] { ibusInvestorPermitApplicationDocumentsDetail.idoBase.investor_permit_application_document_detail_id });

                    if (lstbusInvestorPermitApplicationDocumentDetailRejectionReason != null && lstbusInvestorPermitApplicationDocumentDetailRejectionReason.Count > 0)
                    {
                        ibusInvestorPermitApplicationDocumentsDetail.ilstbusInvestorPermitApplicationDocumentDetailRejectionReason = lstbusInvestorPermitApplicationDocumentDetailRejectionReason;
                    }
                }

                return lstbusInvestorPermitApplicationDocumentDetailRejectionReason;
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw;
            }
        }


        internal void LoadInvestorPermitApplicationDocumentFile()
        {
            try
            {
                if (ibusInvestorPermitApplicationDocumentsDetail != null)
                {
                    if (ibusInvestorPermitApplicationDocumentsDetail.ientDocumentFile == null)
                        ibusInvestorPermitApplicationDocumentsDetail.ientDocumentFile = new entDocumentFile();

                    PortalRegistrationLogic lExternalServiceLogics = new PortalRegistrationLogic();
                    ibusInvestorPermitApplicationDocumentsDetail.ientDocumentFile = lExternalServiceLogics.OpenDocumentFile(ibusInvestorPermitApplicationDocumentsDetail.idoBase.document_file_id);

                    //ibusEmployerRegistrationDocument.ientDocumentFile.FileContent = blDMS.DownloadDocumentFromContentVerse(Convert.ToInt64(ibusEmployerRegistrationDocument.idoBase.dms_ref_no));
                }


            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public List<busInvestorPermitApplicationDocumentsDetail> SaveInvestorPermitApplicationDocumentsDetail()
        {
            List<busInvestorPermitApplicationDocumentsDetail> lstbusInvestorPermitApplicationDocumentsDetail = new List<busInvestorPermitApplicationDocumentsDetail>();
            try
            {
                if (ibusInvestorPermitApplicationDocumentsDetail != null && ibusInvestorPermitApplicationDocumentsDetail.idoBase != null && ibusInvestorPermitApplicationDocumentsDetail.idoBase.investor_permit_application_document_detail_id > 0)
                {
                    ibusInvestorPermitApplicationDocumentsDetail.idoBase.changed_by = ibusInvestorPermitApplicationDocumentsDetail.userInfo.userLoginID;
                    Save();
                    SaveInvestorPermitApplicationDocumentsDetailRejectionReason();
                    lstbusInvestorPermitApplicationDocumentsDetail = LoadAllInvestorPermitApplicationDocumentsDetails();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lstbusInvestorPermitApplicationDocumentsDetail;
        }

        private List<busInvestorPermitApplicationDocumentsDetail> LoadAllInvestorPermitApplicationDocumentsDetails()
        {
            List<busInvestorPermitApplicationDocumentsDetail> lstbusInvestorPermitApplicationDocumentsDetail = new List<busInvestorPermitApplicationDocumentsDetail>();
            try
            {
                DataSet lDataSet = dlBase.SelectSP(PermitApplicationConstants.SP_Name.APP_SP_LoadAllInvestorPermitApplicationDocumentsDetails, new string[] { "@INVESTOR_PERMIT_APPLICATION_DOCUMENT_ID" }, new object[] { ibusInvestorPermitApplicationDocumentsDetail.idoBase.investor_permit_application_document_id });
                if (lDataSet != null && lDataSet.Tables != null && lDataSet.Tables.Count > 0 && lDataSet.Tables[0] != null && lDataSet.Tables[0].Rows != null && lDataSet.Tables[0].Rows.Count > 0)
                {
                    lstbusInvestorPermitApplicationDocumentsDetail = blBase.GetList<busInvestorPermitApplicationDocumentsDetail>(lDataSet.Tables[0]);
                    List<busInvestorPermitApplicationDocumentDetailRejectionReason> lstbusInvestorPermitApplicationDocumentDetailRejectionReason = new List<busInvestorPermitApplicationDocumentDetailRejectionReason>();
                    if (lDataSet.Tables.Count > 1 && lDataSet.Tables[1] != null && lDataSet.Tables[1].Rows != null && lDataSet.Tables[1].Rows.Count > 0)
                    {
                        lstbusInvestorPermitApplicationDocumentDetailRejectionReason = blBase.GetList<busInvestorPermitApplicationDocumentDetailRejectionReason>(lDataSet.Tables[1]);
                    }
                    if (lstbusInvestorPermitApplicationDocumentsDetail != null && lstbusInvestorPermitApplicationDocumentsDetail.Count > 0 && lstbusInvestorPermitApplicationDocumentDetailRejectionReason != null && lstbusInvestorPermitApplicationDocumentDetailRejectionReason.Count > 0)
                    {
                        foreach (var item in lstbusInvestorPermitApplicationDocumentsDetail)
                        {
                            if (item.idoBase.document_file_id > 0)
                            {
                                item.ientDocumentFile = new srvMasterServiceUtility().OpenDocumentFile(item.idoBase.document_file_id);
                            }
                            item.idoBase.changed_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(item.idoBase.changed_by);
                            item.ilstbusInvestorPermitApplicationDocumentDetailRejectionReason = lstbusInvestorPermitApplicationDocumentDetailRejectionReason.Where(x => x.idoBase.investor_permit_application_document_detail_id == item.idoBase.investor_permit_application_document_detail_id).OrderBy(x => x.idoBase.investor_permit_application_document_detail_rejection_reason_id).ToList();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lstbusInvestorPermitApplicationDocumentsDetail;
        }

        private void SaveInvestorPermitApplicationDocumentsDetailRejectionReason()
        {
            try
            {
                if (ibusInvestorPermitApplicationDocumentsDetail.ilstbusInvestorPermitApplicationDocumentDetailRejectionReason != null && ibusInvestorPermitApplicationDocumentsDetail.ilstbusInvestorPermitApplicationDocumentDetailRejectionReason.Count > 0)
                {
                    string reason_as_json = JsonUtility.SerializeObject(ibusInvestorPermitApplicationDocumentsDetail.ilstbusInvestorPermitApplicationDocumentDetailRejectionReason);
                    if (!string.IsNullOrEmpty(reason_as_json) && ibusInvestorPermitApplicationDocumentsDetail.idoBase.investor_permit_application_document_detail_id > 0 && ibusInvestorPermitApplicationDocumentsDetail.userInfo != null)
                    {
                        DataSet ldataSet = dlBase.SelectSP(PermitApplicationConstants.SP_Name.APP_SP_SaveInvestorPermitApplicationDocumentsDetailRejectionReason,
                            new string[] { "@INVESTOR_PERMIT_APPLICATION_DOCUMENT_DETAIL_ID", "@REASON_AS_JSON", "@USER_LOGIN_ID" },
                            new object[] { ibusInvestorPermitApplicationDocumentsDetail.idoBase.investor_permit_application_document_detail_id, reason_as_json, ibusInvestorPermitApplicationDocumentsDetail.userInfo.userLoginID });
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
                if (ibusInvestorPermitApplicationDocumentsDetail.idoBase.investor_permit_application_document_detail_id > 0)
                {
                    busInvestorPermitApplicationDocumentsDetail lbusInvestorPermitApplicationDocumentsDetail = new busInvestorPermitApplicationDocumentsDetail() { idoBase = new cdoInvestorPermitApplicationDocumentsDetail() { investor_permit_application_document_detail_id = ibusInvestorPermitApplicationDocumentsDetail.idoBase.investor_permit_application_document_detail_id } };
                    blBase lblBase = new blBase(lbusInvestorPermitApplicationDocumentsDetail);
                    lblBase.Open();
                    ibusInvestorPermitApplicationDocumentsDetail.idoBase.update_seq = lbusInvestorPermitApplicationDocumentsDetail.idoBase.update_seq;
                }

                Save();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void DeleteInvestorPermitAppDocumentFile()
        {
            try
            {
                if (ibusInvestorPermitApplicationDocumentsDetail.errorMsgList == null)
                    ibusInvestorPermitApplicationDocumentsDetail.errorMsgList = new List<uMessage>();

                if (ibusInvestorPermitApplicationDocumentsDetail != null && ibusInvestorPermitApplicationDocumentsDetail.idoBase != null && ibusInvestorPermitApplicationDocumentsDetail.idoBase.investor_permit_application_document_detail_id > 0)
                {
                    if (ibusInvestorPermitApplicationDocumentsDetail.ientDocumentFile != null && ibusInvestorPermitApplicationDocumentsDetail.ientDocumentFile.DocumentFileId > 0)
                    {
                        PortalRegistrationLogic lPortalRegistrationLogic = new PortalRegistrationLogic();
                        ibusInvestorPermitApplicationDocumentsDetail.ientDocumentFile = lPortalRegistrationLogic.DeleteDocumentFile(ibusInvestorPermitApplicationDocumentsDetail.ientDocumentFile.DocumentFileId);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void DeleteInvestorPermitAppDocumentDetail()
        {
            try
            {
                if (ibusInvestorPermitApplicationDocumentsDetail.errorMsgList == null)
                    ibusInvestorPermitApplicationDocumentsDetail.errorMsgList = new List<uMessage>();

                if (ibusInvestorPermitApplicationDocumentsDetail != null && ibusInvestorPermitApplicationDocumentsDetail.idoBase != null && ibusInvestorPermitApplicationDocumentsDetail.idoBase.investor_permit_application_document_detail_id > 0)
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


        private void LoadDocumentFile(long document_file_id)
        {
            try
            {
                if (ibusInvestorPermitApplicationDocumentsDetail.ientDocumentFile == null)
                    ibusInvestorPermitApplicationDocumentsDetail.ientDocumentFile = new entDocumentFile();
                ibusInvestorPermitApplicationDocumentsDetail.ientDocumentFile.DocumentFileId = document_file_id;
                if (document_file_id > 0)
                {
                    blWorkPermitApplicationDocumentFile lblWorkPermitApplicationDocumentFile = new blWorkPermitApplicationDocumentFile(ibusInvestorPermitApplicationDocumentsDetail.ientDocumentFile);
                    ibusInvestorPermitApplicationDocumentsDetail.ientDocumentFile = lblWorkPermitApplicationDocumentFile.OpenDocumentFile();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void OpenInvestorPermitAppDocumentDetail()
        {
            if (ibusInvestorPermitApplicationDocumentsDetail.idoBase != null &&
               ibusInvestorPermitApplicationDocumentsDetail.idoBase.investor_permit_application_document_detail_id > 0)
            {
                Open();
                LoadDocumentFile(ibusInvestorPermitApplicationDocumentsDetail.idoBase.document_file_id);
            }
        }

        public void OpenInvestorPermitApplicationDocumentsDetail()
        {
            if (ibusInvestorPermitApplicationDocumentsDetail != null && ibusInvestorPermitApplicationDocumentsDetail.idoBase != null && ibusInvestorPermitApplicationDocumentsDetail.idoBase.investor_permit_application_document_detail_id > 0)
            {
                Open();
                LoadInvestorPermitApplicationDocumentFiles();
                LoadInvestorPermitApplicationDocumentRejectionReason();
            }
        }

        private void LoadInvestorPermitApplicationDocumentRejectionReason()
        {
            try
            {
                if (ibusInvestorPermitApplicationDocumentsDetail != null && ibusInvestorPermitApplicationDocumentsDetail.idoBase != null && ibusInvestorPermitApplicationDocumentsDetail.idoBase.investor_permit_application_document_detail_id > 0)
                {
                    List<busInvestorPermitApplicationDocumentDetailRejectionReason> llstbusInvestorPermitApplicationDocumentDetailRejectionReason = dlBase.Select<busInvestorPermitApplicationDocumentDetailRejectionReason>(new string[] { "INVESTOR_PERMIT_APPLICATION_DOCUMENT_DETAIL_ID" }, new string[] { "=" }, new object[] { ibusInvestorPermitApplicationDocumentsDetail.idoBase.investor_permit_application_document_detail_id });
                    if (llstbusInvestorPermitApplicationDocumentDetailRejectionReason != null && llstbusInvestorPermitApplicationDocumentDetailRejectionReason.Count > 0)
                    {
                        ibusInvestorPermitApplicationDocumentsDetail.ilstbusInvestorPermitApplicationDocumentDetailRejectionReason = llstbusInvestorPermitApplicationDocumentDetailRejectionReason;
                    }
                    else
                    {
                        LoadInitialInvestorPermitApplicationRejectionReason();
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void LoadInitialInvestorPermitApplicationRejectionReason()
        {
            try
            {
                entconfigValueList lentconfigValueList = AdminWrapper.GetAllConfigValuesByConfigId(PermitApplicationConstants.PermitApplication.document_rejection_reason_id);
                if (lentconfigValueList != null && lentconfigValueList.IlistConfigValue != null && lentconfigValueList.IlistConfigValue.Count > 0)
                {
                    if (ibusInvestorPermitApplicationDocumentsDetail.ilstbusInvestorPermitApplicationDocumentDetailRejectionReason == null)
                    {
                        ibusInvestorPermitApplicationDocumentsDetail.ilstbusInvestorPermitApplicationDocumentDetailRejectionReason = new List<busInvestorPermitApplicationDocumentDetailRejectionReason>();
                    }
                    foreach (entConfigValue lentConfigValue in lentconfigValueList.IlistConfigValue)
                    {
                        busInvestorPermitApplicationDocumentDetailRejectionReason lbusInvestorPermitApplicationDocumentDetailRejectionReason = new busInvestorPermitApplicationDocumentDetailRejectionReason();
                        lbusInvestorPermitApplicationDocumentDetailRejectionReason.idoBase.reason_value = lentConfigValue.ConfigConstant;
                        lbusInvestorPermitApplicationDocumentDetailRejectionReason.idoBase.reason_description = lentConfigValue.ConfigConstDescription;
                        lbusInvestorPermitApplicationDocumentDetailRejectionReason.idoBase.investor_permit_application_document_detail_id = ibusInvestorPermitApplicationDocumentsDetail.idoBase.investor_permit_application_document_detail_id;
                        ibusInvestorPermitApplicationDocumentsDetail.ilstbusInvestorPermitApplicationDocumentDetailRejectionReason.Add(lbusInvestorPermitApplicationDocumentDetailRejectionReason);
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void LoadInvestorPermitApplicationDocumentFiles()
        {
            try
            {
                if (ibusInvestorPermitApplicationDocumentsDetail != null)
                {
                    if (ibusInvestorPermitApplicationDocumentsDetail.ientDocumentFile == null)
                        ibusInvestorPermitApplicationDocumentsDetail.ientDocumentFile = new entDocumentFile();
                    if (!string.IsNullOrWhiteSpace(ibusInvestorPermitApplicationDocumentsDetail.idoBase.changed_by))
                    {
                        ibusInvestorPermitApplicationDocumentsDetail.idoBase.changed_by_full_name = AdminUtility.AdminWrapper.GetUserFullNameByUserLoginId(ibusInvestorPermitApplicationDocumentsDetail.idoBase.changed_by);
                    }
                    iDLBase.UpdateConfigValueDescription();
                    InternalServiceLogic lInternalServiceLogic = new InternalServiceLogic();
                    ibusInvestorPermitApplicationDocumentsDetail.ientDocumentFile = lInternalServiceLogic.OpenDocumentFile(ibusInvestorPermitApplicationDocumentsDetail.idoBase.document_file_id);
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

        public byte[] ViewInvestorPermitApplicationDocument()
        {
            byte[] lbyte = null;
            try
            {
                string Base64String = blDMS.DownloadDocumentFromContentVerse(Convert.ToInt64(ibusInvestorPermitApplicationDocumentsDetail.idoBase.dms_ref_no));
                lbyte = Convert.FromBase64String(Base64String);
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lbyte;
        }

        public List<busInvestorPermitApplicationDocumentsDetail> SaveInvestorPermitApplicationDocumentsDetails()
        {
            List<busInvestorPermitApplicationDocumentsDetail> lstbusInvestorPermitApplicationDocumentsDetail = new List<busInvestorPermitApplicationDocumentsDetail>();
            try
            {
                if (ibusInvestorPermitApplicationDocumentsDetail != null && ibusInvestorPermitApplicationDocumentsDetail.idoBase != null)
                {
                    ibusInvestorPermitApplicationDocumentsDetail.idoBase.changed_by = ibusInvestorPermitApplicationDocumentsDetail.userInfo.userLoginID;
                    Save();
                    lstbusInvestorPermitApplicationDocumentsDetail = dlBase.Select<busInvestorPermitApplicationDocumentsDetail>(new string[] { "INVESTOR_PERMIT_APPLICATION_DOCUMENT_DETAIL_ID" }, new string[] { "=" }, new object[] { ibusInvestorPermitApplicationDocumentsDetail.idoBase.investor_permit_application_document_detail_id });
                    if (lstbusInvestorPermitApplicationDocumentsDetail != null && lstbusInvestorPermitApplicationDocumentsDetail.Count > 0)
                    {
                        foreach (busInvestorPermitApplicationDocumentsDetail lbusInvestorPermitApplicationDocumentsDetail in lstbusInvestorPermitApplicationDocumentsDetail)
                        {
                            if (!string.IsNullOrWhiteSpace(lbusInvestorPermitApplicationDocumentsDetail.idoBase.changed_by))
                                lbusInvestorPermitApplicationDocumentsDetail.idoBase.changed_by_full_name = AdminWrapper.GetUserFullNameByUserLoginId(lbusInvestorPermitApplicationDocumentsDetail.idoBase.changed_by);
                            blInvestorPermitApplicationDocumentsDetail lblInvestorPermitApplicationDocumentsDetail = new blInvestorPermitApplicationDocumentsDetail(lbusInvestorPermitApplicationDocumentsDetail);
                            lblInvestorPermitApplicationDocumentsDetail.LoadInvestorPermitApplicationDocumentFiles();

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return lstbusInvestorPermitApplicationDocumentsDetail;
        }
        public void LoadInfoforContentverseUpload(ref string Doc_Type, ref List<string> lstDOC, ref List<object> objs, ref long nodeid, busInvestorPermitApplicationDocuments lbusInvestorPermitApplicationDocuments, busPermitApplication lbusPermitApplication, string fileName)
        {
            try
            {
                string DMS_REF_NO = string.Empty;
                if (!string.IsNullOrWhiteSpace(FileContent))
                {
                    if (FileContent.Split(",").Count() > 1)
                    {
                        FileContent = FileContent.Split(",")[1];
                    }

                    Doc_Type = AdminWrapper.GetMetadataValueBasedOnMetadataName(lbusInvestorPermitApplicationDocuments.idoBase.document_type_id, lbusInvestorPermitApplicationDocuments.idoBase.document_type_value,
                       MasterConstants.DMS.ReferenceType.DMS_DocumentType_Meta_data);

                    lstDOC.Add(FileContent);
                    objs.Add(lbusPermitApplication.idoBase.permit_application_no);
                    objs.Add(lbusPermitApplication.ibusInvestorPermitApplication.ibusInvestorPermitApplicationPrimaryApplicantDetail.idoBase.passport_number);
                    objs.Add(fileName);

                    objs.Add(string.IsNullOrWhiteSpace(ibusInvestorPermitApplicationDocumentsDetail.idoBase.document_ref_no) ? "" : ibusInvestorPermitApplicationDocumentsDetail.idoBase.document_ref_no);
                    objs.Add(ibusInvestorPermitApplicationDocumentsDetail.idoBase.issued_date == null ? "" : ibusInvestorPermitApplicationDocumentsDetail.idoBase.issued_date);
                    objs.Add(ibusInvestorPermitApplicationDocumentsDetail.idoBase.expiry_date == null ? "" : ibusInvestorPermitApplicationDocumentsDetail.idoBase.expiry_date);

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
