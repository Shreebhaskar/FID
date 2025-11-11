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
using ExternalServiceLogics;
using Master.Entity;
using InternalServiceLogics;
using AdminUtility;
using ITGAdminServiceContract;

namespace ExternalBusinessLogics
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

        public void OpenStudyPermitAppDocumentDetail()
        {
            try
            {
                if (ibusStudyPermitApplicationDocumentsDetail.idoBase != null && ibusStudyPermitApplicationDocumentsDetail.idoBase.study_permit_application_document_detail_id > 0)
                {
                    Open();
                    LoadDocumentFile(ibusStudyPermitApplicationDocumentsDetail.idoBase.document_file_id);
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
                if (ibusStudyPermitApplicationDocumentsDetail.ientDocumentFile == null)
                    ibusStudyPermitApplicationDocumentsDetail.ientDocumentFile = new entDocumentFile();

                if (document_file_id > 0)
                {
                    ibusStudyPermitApplicationDocumentsDetail.ientDocumentFile.DocumentFileId = document_file_id;
                    ibusStudyPermitApplicationDocumentsDetail.ientDocumentFile = OpenDocumentFile(ibusStudyPermitApplicationDocumentsDetail.ientDocumentFile.DocumentFileId);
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


        public void SaveStudyPermitApplicationDocumentDetail()
        {
            try
            {
                if (ibusStudyPermitApplicationDocumentsDetail != null && ibusStudyPermitApplicationDocumentsDetail.idoBase != null && ibusStudyPermitApplicationDocumentsDetail.ientDocumentFile != null)
                {
                    ibusStudyPermitApplicationDocumentsDetail.ientDocumentFile.ReferenceTypeId = MasterConstants.DMS.ReferenceType.ReferenceType_id;
                    //ibusWorkPermitApplicationDocumentsDetail.ientDocumentFile.ReferenceTypeValue = MasterConstants.DMS.ReferenceType.Work_Permit_Application;

                    if (!string.IsNullOrEmpty(ibusStudyPermitApplicationDocumentsDetail.ientDocumentFile.FileContent))
                    {
                        PortalRegistrationLogic lPortalRegistrationLogic = new PortalRegistrationLogic();
                        ibusStudyPermitApplicationDocumentsDetail.ientDocumentFile = lPortalRegistrationLogic.SaveDocumentFile(ibusStudyPermitApplicationDocumentsDetail.ientDocumentFile);
                    }
                    if (ibusStudyPermitApplicationDocumentsDetail.ientDocumentFile != null && ibusStudyPermitApplicationDocumentsDetail.ientDocumentFile.DocumentFileId > 0)
                    {
                        ibusStudyPermitApplicationDocumentsDetail.idoBase.document_file_id = ibusStudyPermitApplicationDocumentsDetail.ientDocumentFile.DocumentFileId;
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

        public void DeleteStudyPermitAppDocumentFile()
        {
            try
            {
                if (ibusStudyPermitApplicationDocumentsDetail.errorMsgList == null)
                    ibusStudyPermitApplicationDocumentsDetail.errorMsgList = new List<uMessage>();

                if (ibusStudyPermitApplicationDocumentsDetail != null && ibusStudyPermitApplicationDocumentsDetail.idoBase != null && ibusStudyPermitApplicationDocumentsDetail.idoBase.study_permit_application_document_detail_id > 0)
                {
                    if (ibusStudyPermitApplicationDocumentsDetail.ientDocumentFile != null && ibusStudyPermitApplicationDocumentsDetail.ientDocumentFile.DocumentFileId > 0)
                    {
                        PortalRegistrationLogic lPortalRegistrationLogic = new PortalRegistrationLogic();
                        ibusStudyPermitApplicationDocumentsDetail.ientDocumentFile = lPortalRegistrationLogic.DeleteDocumentFile(ibusStudyPermitApplicationDocumentsDetail.ientDocumentFile.DocumentFileId);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void DeleteStudyPermitAppDocumentDetail()
        {
            try
            {
                if (ibusStudyPermitApplicationDocumentsDetail.errorMsgList == null)
                    ibusStudyPermitApplicationDocumentsDetail.errorMsgList = new List<uMessage>();

                if (ibusStudyPermitApplicationDocumentsDetail != null && ibusStudyPermitApplicationDocumentsDetail.idoBase != null && ibusStudyPermitApplicationDocumentsDetail.idoBase.study_permit_application_document_detail_id > 0)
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

        private void LoadStudyPermitApplicationDocumentRejectionReason()
        {
            try
            {
                if (ibusStudyPermitApplicationDocumentsDetail != null && ibusStudyPermitApplicationDocumentsDetail.idoBase != null && ibusStudyPermitApplicationDocumentsDetail.idoBase.study_permit_application_document_detail_id > 0)
                {
                    List<busStudyPermitApplicationDocumentDetailRejectionReason> lstbusStudyPermitApplicationDocumentDetailRejectionReason = dlBase.Select<busStudyPermitApplicationDocumentDetailRejectionReason>(new string[]
                    { "STUDY_PERMIT_APPLICATION_DOCUMENT_DETAIL_ID" }, new string[] { "=" }, new object[] { ibusStudyPermitApplicationDocumentsDetail.idoBase.study_permit_application_document_detail_id });


                    if (lstbusStudyPermitApplicationDocumentDetailRejectionReason != null && lstbusStudyPermitApplicationDocumentDetailRejectionReason.Count > 0)
                    {
                        ibusStudyPermitApplicationDocumentsDetail.ilstbusStudyPermitApplicationDocumentDetailRejectionReason = lstbusStudyPermitApplicationDocumentDetailRejectionReason;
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
                        lbusStudyPermitApplicationDocumentDetailRejectionReason.idoBase.study_permit_application_document_detail_id = ibusStudyPermitApplicationDocumentsDetail.idoBase.study_permit_application_document_id;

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

        public void LoadStudyPermitApplicationDocumentFile()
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
    }

}
