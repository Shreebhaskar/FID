using AdminUtility;
using ApplicationConstants;
using ApplicationObjects;
using ExternalServiceLogics;
using Galaxy.BaseObjectLogics;
using Galaxy.Common;
using InternalServiceLogics;
using ITGAdminServiceContract;
using Master.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ExternalBusinessLogics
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
        public void SaveResidentPermitApplicationDocumentDetail()
        {
            try
            {
                if (ibusResidentPermitApplicationDocumentDetail != null && ibusResidentPermitApplicationDocumentDetail.idoBase != null && ibusResidentPermitApplicationDocumentDetail.ientDocumentFile != null)
                {
                    ibusResidentPermitApplicationDocumentDetail.ientDocumentFile.ReferenceTypeId = MasterConstants.DMS.ReferenceType.ReferenceType_id;
                    //ibusWorkPermitApplicationDocumentsDetail.ientDocumentFile.ReferenceTypeValue = MasterConstants.DMS.ReferenceType.Work_Permit_Application;

                    if (!string.IsNullOrEmpty(ibusResidentPermitApplicationDocumentDetail.ientDocumentFile.FileContent))
                    {
                        PortalRegistrationLogic lPortalRegistrationLogic = new PortalRegistrationLogic();
                        ibusResidentPermitApplicationDocumentDetail.ientDocumentFile = lPortalRegistrationLogic.SaveDocumentFile(ibusResidentPermitApplicationDocumentDetail.ientDocumentFile);
                    }
                    if (ibusResidentPermitApplicationDocumentDetail.ientDocumentFile != null && ibusResidentPermitApplicationDocumentDetail.ientDocumentFile.DocumentFileId > 0)
                    {
                        ibusResidentPermitApplicationDocumentDetail.idoBase.document_file_id = ibusResidentPermitApplicationDocumentDetail.ientDocumentFile.DocumentFileId;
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
        public void OpenResidentPermitAppDocumentDetail()
        {
            try
            {
                if (ibusResidentPermitApplicationDocumentDetail.idoBase != null && ibusResidentPermitApplicationDocumentDetail.idoBase.resident_permit_application_document_detail_id > 0)
                {
                    Open();
                    LoadDocumentFile(ibusResidentPermitApplicationDocumentDetail.idoBase.document_file_id);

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
                if (ibusResidentPermitApplicationDocumentDetail.ientDocumentFile == null)
                    ibusResidentPermitApplicationDocumentDetail.ientDocumentFile = new entDocumentFile();

                if (document_file_id > 0)
                {
                    ibusResidentPermitApplicationDocumentDetail.ientDocumentFile.DocumentFileId = document_file_id;
                    ibusResidentPermitApplicationDocumentDetail.ientDocumentFile = OpenDocumentFile(ibusResidentPermitApplicationDocumentDetail.ientDocumentFile.DocumentFileId);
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


    }
}
