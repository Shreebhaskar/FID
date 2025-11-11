using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using ApplicationConstants;
using ApplicationObjects;
using ApplicationUtility;
using ExternalServiceLogics;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using InternalServiceLogics;
using Master.Entity;

namespace ExternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blPiUpliftApplicationDocumentDetail : blBase
    {
        public blPiUpliftApplicationDocumentDetail(busPiUpliftApplicationDocumentDetail abusPiUpliftApplicationDocumentDetail) : base(abusPiUpliftApplicationDocumentDetail)
        {
            ibusPiUpliftApplicationDocumentDetail = abusPiUpliftApplicationDocumentDetail;
            iDLBase = new dlBase(abusPiUpliftApplicationDocumentDetail.idoBase);
        }
        [DataMember]
        public busPiUpliftApplicationDocumentDetail ibusPiUpliftApplicationDocumentDetail { get; private set; }

        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }

        internal void SavePIUpliftDocumentDetails()
        {
            try
            {
                if (ibusPiUpliftApplicationDocumentDetail != null && ibusPiUpliftApplicationDocumentDetail.idoBase != null && ibusPiUpliftApplicationDocumentDetail.ientDocumentFile != null)
                {
                    ibusPiUpliftApplicationDocumentDetail.ientDocumentFile.ReferenceTypeId = MasterConstants.DMS.ReferenceType.ReferenceType_id;


                    if (!string.IsNullOrEmpty(ibusPiUpliftApplicationDocumentDetail.ientDocumentFile.FileContent))
                    {
                        PortalRegistrationLogic lPortalRegistrationLogic = new PortalRegistrationLogic();
                        ibusPiUpliftApplicationDocumentDetail.ientDocumentFile = lPortalRegistrationLogic.SaveDocumentFile(ibusPiUpliftApplicationDocumentDetail.ientDocumentFile);
                    }
                    if (ibusPiUpliftApplicationDocumentDetail.ientDocumentFile != null && ibusPiUpliftApplicationDocumentDetail.ientDocumentFile.DocumentFileId > 0)
                    {
                        ibusPiUpliftApplicationDocumentDetail.idoBase.document_file_id = ibusPiUpliftApplicationDocumentDetail.ientDocumentFile.DocumentFileId;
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

        public void OpenPIUpliftAppDocumentDetail()
        {
            try
            {
                if (ibusPiUpliftApplicationDocumentDetail.idoBase != null && ibusPiUpliftApplicationDocumentDetail.idoBase.pi_uplift_application_document_detail_id > 0)
                {
                    Open();
                    LoadDocumentFile(ibusPiUpliftApplicationDocumentDetail.idoBase.document_file_id);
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
                if (ibusPiUpliftApplicationDocumentDetail.ientDocumentFile == null)
                    ibusPiUpliftApplicationDocumentDetail.ientDocumentFile = new entDocumentFile();

                if (document_file_id > 0)
                {
                    ibusPiUpliftApplicationDocumentDetail.ientDocumentFile.DocumentFileId = document_file_id;
                    ibusPiUpliftApplicationDocumentDetail.ientDocumentFile = OpenDocumentFile(ibusPiUpliftApplicationDocumentDetail.ientDocumentFile.DocumentFileId);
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
        public void DeletePIUpliftAppDocumentFile()
        {
            try
            {
                if (ibusPiUpliftApplicationDocumentDetail.errorMsgList == null)
                    ibusPiUpliftApplicationDocumentDetail.errorMsgList = new List<uMessage>();

                if (ibusPiUpliftApplicationDocumentDetail != null && ibusPiUpliftApplicationDocumentDetail.idoBase != null && ibusPiUpliftApplicationDocumentDetail.idoBase.pi_uplift_application_document_detail_id > 0)
                {
                    if (ibusPiUpliftApplicationDocumentDetail.ientDocumentFile != null && ibusPiUpliftApplicationDocumentDetail.ientDocumentFile.DocumentFileId > 0)
                    {
                        PortalRegistrationLogic lPortalRegistrationLogic = new PortalRegistrationLogic();
                        ibusPiUpliftApplicationDocumentDetail.ientDocumentFile = lPortalRegistrationLogic.DeleteDocumentFile(ibusPiUpliftApplicationDocumentDetail.ientDocumentFile.DocumentFileId);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void DeletePIUpliftAppDocumentDetail()
        {
            try
            {
                if (ibusPiUpliftApplicationDocumentDetail.errorMsgList == null)
                    ibusPiUpliftApplicationDocumentDetail.errorMsgList = new List<uMessage>();

                if (ibusPiUpliftApplicationDocumentDetail != null && ibusPiUpliftApplicationDocumentDetail.idoBase != null && ibusPiUpliftApplicationDocumentDetail.idoBase.pi_uplift_application_document_detail_id > 0)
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

        public void OpenPIUpliftApplicationDocumentsDetail()
        {
            try
            {
                if (ibusPiUpliftApplicationDocumentDetail != null && ibusPiUpliftApplicationDocumentDetail.idoBase != null && ibusPiUpliftApplicationDocumentDetail.idoBase.pi_uplift_application_document_detail_id > 0)
                {
                    Open();
                    LoadPIUpliftApplicationDocumentFile();
                    LoadPIUpliftApplicationDocumentRejectionReason();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        private void LoadPIUpliftApplicationDocumentRejectionReason()
        {
            try
            {
                if (ibusPiUpliftApplicationDocumentDetail != null && ibusPiUpliftApplicationDocumentDetail.idoBase != null && ibusPiUpliftApplicationDocumentDetail.idoBase.pi_uplift_application_document_detail_id > 0)
                {
                    List<busPiUpliftApplicationDocumentDetailRejectionReason> lstbusPiUpliftApplicationDocumentDetailRejectionReason = dlBase.Select<busPiUpliftApplicationDocumentDetailRejectionReason>(new string[]
                    { "PI_UPLIFT_APPLICATION_DOCUMENT_DETAIL_ID" }, new string[] { "=" }, new object[] { ibusPiUpliftApplicationDocumentDetail.idoBase.pi_uplift_application_document_detail_id });


                    if (lstbusPiUpliftApplicationDocumentDetailRejectionReason != null && lstbusPiUpliftApplicationDocumentDetailRejectionReason.Count > 0)
                    {
                        ibusPiUpliftApplicationDocumentDetail.ilstbusPiUpliftApplicationDocumentDetailRejectionReason = lstbusPiUpliftApplicationDocumentDetailRejectionReason;
                    }
                    //else
                    //{
                    //    LoadInitialStudyPermitApplicationRejectionReason();
                    //}
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void LoadPIUpliftApplicationDocumentFile()
        {
            if (ibusPiUpliftApplicationDocumentDetail != null)
            {
                if (ibusPiUpliftApplicationDocumentDetail.ientDocumentFile == null)
                    ibusPiUpliftApplicationDocumentDetail.ientDocumentFile = new entDocumentFile();
                if (!string.IsNullOrWhiteSpace(ibusPiUpliftApplicationDocumentDetail.idoBase.changed_by))
                {
                    ibusPiUpliftApplicationDocumentDetail.idoBase.changed_by_full_name = AdminUtility.AdminWrapper.GetUserFullNameByUserLoginId(ibusPiUpliftApplicationDocumentDetail.idoBase.changed_by);
                }
                iDLBase.UpdateConfigValueDescription();
                InternalServiceLogic lInternalServiceLogic = new InternalServiceLogic();
                ibusPiUpliftApplicationDocumentDetail.ientDocumentFile = lInternalServiceLogic.OpenDocumentFile(ibusPiUpliftApplicationDocumentDetail.idoBase.document_file_id);
            }
        }

    }
}
