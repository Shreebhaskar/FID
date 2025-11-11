using ApplicationConstants;
using ApplicationObjects;
using ExternalServiceLogics;
using Galaxy.BaseObjectLogics;
using Galaxy.Common;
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
    public class blCitizenshipApplicationDocumentDetail : blBase
    {
        public blCitizenshipApplicationDocumentDetail(busCitizenshipApplicationDocumentDetail abusCitizenshipApplicationDocumentDetail) : base(abusCitizenshipApplicationDocumentDetail)
        {
            ibusCitizenshipApplicationDocumentDetail = abusCitizenshipApplicationDocumentDetail;
            iDLBase = new dlBase(abusCitizenshipApplicationDocumentDetail.idoBase);
        }

        [DataMember]
        public busCitizenshipApplicationDocumentDetail ibusCitizenshipApplicationDocumentDetail { get; private set; }


        public void OpenCitizenshipAppDocumentDetail()
        {
            try
            {
                if (ibusCitizenshipApplicationDocumentDetail.idoBase != null && ibusCitizenshipApplicationDocumentDetail.idoBase.citizenship_application_document_detail_id > 0)
                {
                    Open();
                    LoadDocumentFile(ibusCitizenshipApplicationDocumentDetail.idoBase.document_file_id);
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
                if (ibusCitizenshipApplicationDocumentDetail.ientDocumentFile == null)
                    ibusCitizenshipApplicationDocumentDetail.ientDocumentFile = new entDocumentFile();

                if (document_file_id > 0)
                {
                    ibusCitizenshipApplicationDocumentDetail.ientDocumentFile.DocumentFileId = document_file_id;
                    ibusCitizenshipApplicationDocumentDetail.ientDocumentFile = OpenDocumentFile(ibusCitizenshipApplicationDocumentDetail.ientDocumentFile.DocumentFileId);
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

        public void SaveCitizenshipApplicationDocumentDetail()
        {

            try
            {
                if (ibusCitizenshipApplicationDocumentDetail != null && ibusCitizenshipApplicationDocumentDetail.idoBase != null && ibusCitizenshipApplicationDocumentDetail.ientDocumentFile != null)
                {
                    ibusCitizenshipApplicationDocumentDetail.ientDocumentFile.ReferenceTypeId = MasterConstants.DMS.ReferenceType.ReferenceType_id;
                    //ibusWorkPermitApplicationDocumentsDetail.ientDocumentFile.ReferenceTypeValue = MasterConstants.DMS.ReferenceType.Work_Permit_Application;

                    if (!string.IsNullOrEmpty(ibusCitizenshipApplicationDocumentDetail.ientDocumentFile.FileContent))
                    {
                        PortalRegistrationLogic lPortalRegistrationLogic = new PortalRegistrationLogic();
                        ibusCitizenshipApplicationDocumentDetail.ientDocumentFile = lPortalRegistrationLogic.SaveDocumentFile(ibusCitizenshipApplicationDocumentDetail.ientDocumentFile);
                    }
                    if (ibusCitizenshipApplicationDocumentDetail.ientDocumentFile != null && ibusCitizenshipApplicationDocumentDetail.ientDocumentFile.DocumentFileId > 0)
                    {
                        ibusCitizenshipApplicationDocumentDetail.idoBase.document_file_id = ibusCitizenshipApplicationDocumentDetail.ientDocumentFile.DocumentFileId;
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

        internal void SaveCitizenshipDocumentDetails()
        {
            try
            {
                if (ibusCitizenshipApplicationDocumentDetail != null && ibusCitizenshipApplicationDocumentDetail.idoBase != null && ibusCitizenshipApplicationDocumentDetail.ientDocumentFile != null)
                {
                    ibusCitizenshipApplicationDocumentDetail.ientDocumentFile.ReferenceTypeId = MasterConstants.DMS.ReferenceType.ReferenceType_id;
                    //ibusWorkPermitApplicationDocumentsDetail.ientDocumentFile.ReferenceTypeValue = MasterConstants.DMS.ReferenceType.Work_Permit_Application;

                    if (!string.IsNullOrEmpty(ibusCitizenshipApplicationDocumentDetail.ientDocumentFile.FileContent))
                    {
                        PortalRegistrationLogic lPortalRegistrationLogic = new PortalRegistrationLogic();
                        ibusCitizenshipApplicationDocumentDetail.ientDocumentFile = lPortalRegistrationLogic.SaveDocumentFile(ibusCitizenshipApplicationDocumentDetail.ientDocumentFile);
                    }
                    if (ibusCitizenshipApplicationDocumentDetail.ientDocumentFile != null && ibusCitizenshipApplicationDocumentDetail.ientDocumentFile.DocumentFileId > 0)
                    {
                        ibusCitizenshipApplicationDocumentDetail.idoBase.document_file_id = ibusCitizenshipApplicationDocumentDetail.ientDocumentFile.DocumentFileId;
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

        public void DeleteCitizenshipAppDocumentFile()
        {
            try
            {
                if (ibusCitizenshipApplicationDocumentDetail.errorMsgList == null)
                    ibusCitizenshipApplicationDocumentDetail.errorMsgList = new List<uMessage>();

                if (ibusCitizenshipApplicationDocumentDetail != null && ibusCitizenshipApplicationDocumentDetail.idoBase != null && ibusCitizenshipApplicationDocumentDetail.idoBase.citizenship_application_document_detail_id > 0)
                {
                    if (ibusCitizenshipApplicationDocumentDetail.ientDocumentFile != null && ibusCitizenshipApplicationDocumentDetail.ientDocumentFile.DocumentFileId > 0)
                    {
                        PortalRegistrationLogic lPortalRegistrationLogic = new PortalRegistrationLogic();
                        ibusCitizenshipApplicationDocumentDetail.ientDocumentFile = lPortalRegistrationLogic.DeleteDocumentFile(ibusCitizenshipApplicationDocumentDetail.ientDocumentFile.DocumentFileId);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void DeleteCitizenshipAppDocumentDetail()
        {
            try
            {
                if (ibusCitizenshipApplicationDocumentDetail.errorMsgList == null)
                    ibusCitizenshipApplicationDocumentDetail.errorMsgList = new List<uMessage>();

                if (ibusCitizenshipApplicationDocumentDetail != null && ibusCitizenshipApplicationDocumentDetail.idoBase != null && ibusCitizenshipApplicationDocumentDetail.idoBase.citizenship_application_document_detail_id > 0)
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

       
    }
}
