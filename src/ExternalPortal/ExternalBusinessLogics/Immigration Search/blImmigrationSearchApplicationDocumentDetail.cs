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
using Master.Entity;

namespace ExternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blImmigrationSearchApplicationDocumentDetail : blBase
    {
        public blImmigrationSearchApplicationDocumentDetail(busImmigrationSearchApplicationDocumentDetail abusImmigrationSearchApplicationDocumentDetail) : base(abusImmigrationSearchApplicationDocumentDetail)
        {
            ibusImmigrationSearchApplicationDocumentDetail = abusImmigrationSearchApplicationDocumentDetail;
            iDLBase = new dlBase(abusImmigrationSearchApplicationDocumentDetail.idoBase);
        }
        [DataMember]
        public busImmigrationSearchApplicationDocumentDetail ibusImmigrationSearchApplicationDocumentDetail { get; private set; }


        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }

        public void OpenImmigrationSearchAppDocumentDetail()
        {
            try
            {
                if (ibusImmigrationSearchApplicationDocumentDetail.idoBase != null && ibusImmigrationSearchApplicationDocumentDetail.idoBase.immigration_search_application_document_detail_id > 0)
                {
                    Open();
                    LoadDocumentFile(ibusImmigrationSearchApplicationDocumentDetail.idoBase.document_file_id);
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
                if (ibusImmigrationSearchApplicationDocumentDetail.ientDocumentFile == null)
                    ibusImmigrationSearchApplicationDocumentDetail.ientDocumentFile = new entDocumentFile();

                if (document_file_id > 0)
                {
                    ibusImmigrationSearchApplicationDocumentDetail.ientDocumentFile.DocumentFileId = document_file_id;
                    ibusImmigrationSearchApplicationDocumentDetail.ientDocumentFile = OpenDocumentFile(ibusImmigrationSearchApplicationDocumentDetail.ientDocumentFile.DocumentFileId);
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
        public void DeleteImmigrationSearchAppDocumentFile()
        {
            try
            {
                if (ibusImmigrationSearchApplicationDocumentDetail.errorMsgList == null)
                    ibusImmigrationSearchApplicationDocumentDetail.errorMsgList = new List<uMessage>();

                if (ibusImmigrationSearchApplicationDocumentDetail != null && ibusImmigrationSearchApplicationDocumentDetail.idoBase != null && ibusImmigrationSearchApplicationDocumentDetail.idoBase.immigration_search_application_document_detail_id > 0)
                {
                    if (ibusImmigrationSearchApplicationDocumentDetail.ientDocumentFile != null && ibusImmigrationSearchApplicationDocumentDetail.ientDocumentFile.DocumentFileId > 0)
                    {
                        PortalRegistrationLogic lPortalRegistrationLogic = new PortalRegistrationLogic();
                        ibusImmigrationSearchApplicationDocumentDetail.ientDocumentFile = lPortalRegistrationLogic.DeleteDocumentFile(ibusImmigrationSearchApplicationDocumentDetail.ientDocumentFile.DocumentFileId);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void DeleteImmigrationSearchAppDocumentDetail()
        {
            try
            {
                if (ibusImmigrationSearchApplicationDocumentDetail.errorMsgList == null)
                    ibusImmigrationSearchApplicationDocumentDetail.errorMsgList = new List<uMessage>();

                if (ibusImmigrationSearchApplicationDocumentDetail != null && ibusImmigrationSearchApplicationDocumentDetail.idoBase != null && ibusImmigrationSearchApplicationDocumentDetail.idoBase.immigration_search_application_document_detail_id > 0)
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

        public void SaveImmigrationSearchApplicationDocumentDetails()
        {
            try
            {
                if (ibusImmigrationSearchApplicationDocumentDetail != null && ibusImmigrationSearchApplicationDocumentDetail.idoBase != null && ibusImmigrationSearchApplicationDocumentDetail.ientDocumentFile != null)
                {
                    ibusImmigrationSearchApplicationDocumentDetail.ientDocumentFile.ReferenceTypeId = MasterConstants.DMS.ReferenceType.ReferenceType_id;


                    if (!string.IsNullOrEmpty(ibusImmigrationSearchApplicationDocumentDetail.ientDocumentFile.FileContent))
                    {
                        PortalRegistrationLogic lPortalRegistrationLogic = new PortalRegistrationLogic();
                        ibusImmigrationSearchApplicationDocumentDetail.ientDocumentFile = lPortalRegistrationLogic.SaveDocumentFile(ibusImmigrationSearchApplicationDocumentDetail.ientDocumentFile);
                    }
                    if (ibusImmigrationSearchApplicationDocumentDetail.ientDocumentFile != null && ibusImmigrationSearchApplicationDocumentDetail.ientDocumentFile.DocumentFileId > 0)
                    {
                        ibusImmigrationSearchApplicationDocumentDetail.idoBase.document_file_id = ibusImmigrationSearchApplicationDocumentDetail.ientDocumentFile.DocumentFileId;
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
    }
}
