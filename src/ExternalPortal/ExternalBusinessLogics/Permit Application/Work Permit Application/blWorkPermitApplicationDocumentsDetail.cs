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
using ITGCommonServiceContract;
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
    public class blWorkPermitApplicationDocumentsDetail : blBase
    {

        public string FileContent { get; set; }
        public long FolderId { get; set; }
        public blWorkPermitApplicationDocumentsDetail(busWorkPermitApplicationDocumentsDetail abusWorkPermitApplicationDocumentsDetail) : base(abusWorkPermitApplicationDocumentsDetail)
        {
            ibusWorkPermitApplicationDocumentsDetail = abusWorkPermitApplicationDocumentsDetail;
            iDLBase = new dlBase(abusWorkPermitApplicationDocumentsDetail.idoBase);
        }

        [DataMember]
        public busWorkPermitApplicationDocumentsDetail ibusWorkPermitApplicationDocumentsDetail { get; private set; }


        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }

        internal void LoadWorkPermitApplicationDocumentFile()
        {
            try
            {
                if (ibusWorkPermitApplicationDocumentsDetail != null)
                {
                    if (ibusWorkPermitApplicationDocumentsDetail.ientDocumentFile == null)
                        ibusWorkPermitApplicationDocumentsDetail.ientDocumentFile = new entDocumentFile();

                    PortalRegistrationLogic lExternalServiceLogics = new PortalRegistrationLogic();
                    ibusWorkPermitApplicationDocumentsDetail.ientDocumentFile = lExternalServiceLogics.OpenDocumentFile(ibusWorkPermitApplicationDocumentsDetail.idoBase.document_file_id);

                    //ibusEmployerRegistrationDocument.ientDocumentFile.FileContent = blDMS.DownloadDocumentFromContentVerse(Convert.ToInt64(ibusEmployerRegistrationDocument.idoBase.dms_ref_no));
                }


            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void SaveWorkPermitApplicationDocumentsDetail()
        {
            try
            {
                if (ibusWorkPermitApplicationDocumentsDetail != null && ibusWorkPermitApplicationDocumentsDetail.idoBase != null && ibusWorkPermitApplicationDocumentsDetail.ientDocumentFile != null)
                {
                    ibusWorkPermitApplicationDocumentsDetail.ientDocumentFile.ReferenceTypeId = MasterConstants.DMS.ReferenceType.ReferenceType_id;
                    //ibusWorkPermitApplicationDocumentsDetail.ientDocumentFile.ReferenceTypeValue = MasterConstants.DMS.ReferenceType.Work_Permit_Application;

                    if (!string.IsNullOrEmpty(ibusWorkPermitApplicationDocumentsDetail.ientDocumentFile.FileContent))
                    {
                        PortalRegistrationLogic lPortalRegistrationLogic = new PortalRegistrationLogic();
                        ibusWorkPermitApplicationDocumentsDetail.ientDocumentFile = lPortalRegistrationLogic.SaveDocumentFile(ibusWorkPermitApplicationDocumentsDetail.ientDocumentFile);
                    }
                    if (ibusWorkPermitApplicationDocumentsDetail.ientDocumentFile != null && ibusWorkPermitApplicationDocumentsDetail.ientDocumentFile.DocumentFileId > 0)
                    {
                        ibusWorkPermitApplicationDocumentsDetail.idoBase.document_file_id = ibusWorkPermitApplicationDocumentsDetail.ientDocumentFile.DocumentFileId;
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
                LoadDocumentFile(ibusWorkPermitApplicationDocumentsDetail.idoBase.document_file_id);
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
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public entWorkPermitApplicationDocumentsDetailList LoadAllPermitApplicationDocumentsDetailById()
        {
            entWorkPermitApplicationDocumentsDetailList lentWorkPermitApplicationDocumentsDetailList = new entWorkPermitApplicationDocumentsDetailList();
            try
            {
                List<busWorkPermitApplicationDocumentsDetail> lstbusWorkPermitApplicationDocumentsDetail = dlBase.Select<busWorkPermitApplicationDocumentsDetail>(new string[] { "WORK_PERMIT_APPLICATION_DOCUMENT_ID" }, new string[] { "=" },
                    new object[] { ibusWorkPermitApplicationDocumentsDetail.idoBase.work_permit_application_document_id }).ToList();

                if (lstbusWorkPermitApplicationDocumentsDetail != null && lstbusWorkPermitApplicationDocumentsDetail.Count > 0)
                {
                    foreach (busWorkPermitApplicationDocumentsDetail document in lstbusWorkPermitApplicationDocumentsDetail)
                    {
                        dlBase ldlBase = new dlBase(document.idoBase);
                        ldlBase.UpdateConfigValueDescription();
                        LoadDocumentFile(document.idoBase.document_file_id);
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
                                new string[] { "WORK_PERMIT_APPLICATION_DOCUMENT_ID" }, new string[] { "=" },
                                new object[] { ibusWorkPermitApplicationDocumentsDetail.idoBase.work_permit_application_document_id }).FirstOrDefault();

                if (lbusWorkPermitApplicationDocuments != null && lbusWorkPermitApplicationDocuments.idoBase.work_permit_application_id > 0)
                {
                    busWorkPermitApplicationPrimaryApplicantDetail lbusWorkPermitApplicationPrimaryApplicantDetail = dlBase.Select<busWorkPermitApplicationPrimaryApplicantDetail>(
                                new string[] { "WORK_PERMIT_application_id" }, new string[] { "=" },
                                new object[] { lbusWorkPermitApplicationDocuments.idoBase.work_permit_application_id }).FirstOrDefault();
                    if (lbusWorkPermitApplicationPrimaryApplicantDetail != null && lbusWorkPermitApplicationPrimaryApplicantDetail.idoBase.work_permit_application_primary_applicant_detail_id > 0)
                    {
                        primaryApplicantId = lbusWorkPermitApplicationPrimaryApplicantDetail.idoBase.work_permit_application_primary_applicant_detail_id;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return primaryApplicantId;
        }

        public void LoadInfoforContentverseUpload(ref string Doc_Type, ref List<string> lstDOC, ref List<object> objs, ref long nodeid, busWorkPermitApplicationDocuments lbusWorkPermitApplicationDocuments, busPermitApplication lbusPermitApplication, string fileName)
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

                    Doc_Type = AdminWrapper.GetMetadataValueBasedOnMetadataName(lbusWorkPermitApplicationDocuments.idoBase.document_type_id, lbusWorkPermitApplicationDocuments.idoBase.document_type_value,
                       MasterConstants.DMS.ReferenceType.DMS_DocumentType_Meta_data);

                    lstDOC.Add(FileContent);
                    objs.Add(lbusPermitApplication.idoBase.permit_application_no);
                    objs.Add(lbusPermitApplication.ibusWorkPermitApplication.ibusWorkPermitApplicationPrimaryApplicantDetail.idoBase.passport_number);
                    objs.Add(fileName);

                    objs.Add(string.IsNullOrWhiteSpace(ibusWorkPermitApplicationDocumentsDetail.idoBase.document_ref_no) ? "" : ibusWorkPermitApplicationDocumentsDetail.idoBase.document_ref_no);
                    objs.Add(ibusWorkPermitApplicationDocumentsDetail.idoBase.issued_date == null ? "" : ibusWorkPermitApplicationDocumentsDetail.idoBase.issued_date);
                    objs.Add(ibusWorkPermitApplicationDocumentsDetail.idoBase.expiry_date == null ? "" : ibusWorkPermitApplicationDocumentsDetail.idoBase.expiry_date);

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
