using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdminUtility;
using ApplicationConstants;
using ApplicationObjects;
using ExternalServiceLogics;
using Galaxy.BaseObjectLogics;
using Galaxy.Common;
using InternalServiceLogics;
using ITGAdminServiceContract;
using Master.Entity;

namespace ExternalBusinessLogics
{

    public class blExemptionApplicationDocumentDetail : blBase
    {
        public busExemptionApplicationDocumentDetail ibusExemptionApplicationDocumentDetail { get; set; }
        public blExemptionApplicationDocumentDetail(busExemptionApplicationDocumentDetail abusExemptionApplicationDocumentDetail) : base(abusExemptionApplicationDocumentDetail)
        {
            ibusExemptionApplicationDocumentDetail = abusExemptionApplicationDocumentDetail;
            iDLBase = new dlBase(ibusExemptionApplicationDocumentDetail.idoBase);
        }
        public void SaveExemptionApplicationDocumentDetail()
        {
            try
            {
                if (ibusExemptionApplicationDocumentDetail != null && ibusExemptionApplicationDocumentDetail.idoBase != null && ibusExemptionApplicationDocumentDetail.ientDocumentFile != null)
                {
                    ibusExemptionApplicationDocumentDetail.ientDocumentFile.ReferenceTypeId = MasterConstants.DMS.ReferenceType.ReferenceType_id;
                    //ibusWorkPermitApplicationDocumentsDetail.ientDocumentFile.ReferenceTypeValue = MasterConstants.DMS.ReferenceType.Work_Permit_Application;

                    if (!string.IsNullOrEmpty(ibusExemptionApplicationDocumentDetail.ientDocumentFile.FileContent))
                    {
                        PortalRegistrationLogic lPortalRegistrationLogic = new PortalRegistrationLogic();
                        ibusExemptionApplicationDocumentDetail.ientDocumentFile = lPortalRegistrationLogic.SaveDocumentFile(ibusExemptionApplicationDocumentDetail.ientDocumentFile);
                    }
                    if (ibusExemptionApplicationDocumentDetail.ientDocumentFile != null && ibusExemptionApplicationDocumentDetail.ientDocumentFile.DocumentFileId > 0)
                    {
                        ibusExemptionApplicationDocumentDetail.idoBase.document_file_id = ibusExemptionApplicationDocumentDetail.ientDocumentFile.DocumentFileId;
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
        public void OpenExemptionAppDocumentDetail()
        {
            if (ibusExemptionApplicationDocumentDetail.idoBase != null &&
               ibusExemptionApplicationDocumentDetail.idoBase.exemption_application_document_detail_id > 0)
            {
                Open();
                LoadDocumentFile(ibusExemptionApplicationDocumentDetail.idoBase.document_file_id);
            }
        }

        private void LoadDocumentFile(long document_file_id)
        {
            try
            {
                if (ibusExemptionApplicationDocumentDetail.ientDocumentFile == null)
                    ibusExemptionApplicationDocumentDetail.ientDocumentFile = new entDocumentFile();
                ibusExemptionApplicationDocumentDetail.ientDocumentFile.DocumentFileId = document_file_id;
                if (document_file_id > 0)
                {
                    blWorkPermitApplicationDocumentFile lblWorkPermitApplicationDocumentFile = new blWorkPermitApplicationDocumentFile(ibusExemptionApplicationDocumentDetail.ientDocumentFile);
                    ibusExemptionApplicationDocumentDetail.ientDocumentFile = lblWorkPermitApplicationDocumentFile.OpenDocumentFile();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void DeleteExemptionAppDocumentFile()
        {
            try
            {
                if (ibusExemptionApplicationDocumentDetail.errorMsgList == null)
                    ibusExemptionApplicationDocumentDetail.errorMsgList = new List<uMessage>();

                if (ibusExemptionApplicationDocumentDetail != null && ibusExemptionApplicationDocumentDetail.idoBase != null && ibusExemptionApplicationDocumentDetail.idoBase.exemption_application_document_detail_id > 0)
                {
                    if (ibusExemptionApplicationDocumentDetail.ientDocumentFile != null && ibusExemptionApplicationDocumentDetail.ientDocumentFile.DocumentFileId > 0)
                    {
                        PortalRegistrationLogic lPortalRegistrationLogic = new PortalRegistrationLogic();
                        ibusExemptionApplicationDocumentDetail.ientDocumentFile = lPortalRegistrationLogic.DeleteDocumentFile(ibusExemptionApplicationDocumentDetail.ientDocumentFile.DocumentFileId);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void DeleteExemptionAppDocumentDetail()
        {
            try
            {
                if (ibusExemptionApplicationDocumentDetail.errorMsgList == null)
                    ibusExemptionApplicationDocumentDetail.errorMsgList = new List<uMessage>();

                if (ibusExemptionApplicationDocumentDetail != null && ibusExemptionApplicationDocumentDetail.idoBase != null && ibusExemptionApplicationDocumentDetail.idoBase.exemption_application_document_detail_id > 0)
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
                        lbusExemptionApplicationDocumentDetailRejectionReason.idoBase.exemption_application_document_detail_id = ibusExemptionApplicationDocumentDetail.idoBase.exemption_application_document_id;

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


    }
}
