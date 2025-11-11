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
using ITGAdminServiceContract;
using Master.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ExternalBusinessLogics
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

        public void SaveInvestorPermitApplicationDocumentsDetail()
        {
            try
            {
                if (ibusInvestorPermitApplicationDocumentsDetail != null && ibusInvestorPermitApplicationDocumentsDetail.idoBase != null && ibusInvestorPermitApplicationDocumentsDetail.ientDocumentFile != null)
                {
                    ibusInvestorPermitApplicationDocumentsDetail.ientDocumentFile.ReferenceTypeId = MasterConstants.DMS.ReferenceType.ReferenceType_id;
                    //ibusInvestorPermitApplicationDocumentsDetail.ientDocumentFile.ReferenceTypeValue = MasterConstants.DMS.ReferenceType.Investor_Permit_Application;

                    if (!string.IsNullOrEmpty(ibusInvestorPermitApplicationDocumentsDetail.ientDocumentFile.FileContent))
                    {
                        PortalRegistrationLogic lPortalRegistrationLogic = new PortalRegistrationLogic();
                        ibusInvestorPermitApplicationDocumentsDetail.ientDocumentFile = lPortalRegistrationLogic.SaveDocumentFile(ibusInvestorPermitApplicationDocumentsDetail.ientDocumentFile);
                    }
                    if (ibusInvestorPermitApplicationDocumentsDetail.ientDocumentFile != null && ibusInvestorPermitApplicationDocumentsDetail.ientDocumentFile.DocumentFileId > 0)
                    {
                        ibusInvestorPermitApplicationDocumentsDetail.idoBase.document_file_id = ibusInvestorPermitApplicationDocumentsDetail.ientDocumentFile.DocumentFileId;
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
            }
                }

        private void LoadInvestorPermitApplicationDocumentFiles(DateTime? registered_date = null)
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
                    PortalRegistrationLogic lInternalServiceLogic = new PortalRegistrationLogic();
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
