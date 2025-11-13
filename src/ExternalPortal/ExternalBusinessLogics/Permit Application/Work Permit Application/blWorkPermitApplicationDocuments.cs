using ApplicationConstants;
using ApplicationObjects;
using ApplicationServiceUtility;
using ApplicationUtility;
using ExternalServiceLogics;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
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
    public class blWorkPermitApplicationDocuments : blBase
    {
        public blWorkPermitApplicationDocuments(busWorkPermitApplicationDocuments abusWorkPermitApplicationDocuments) : base(abusWorkPermitApplicationDocuments)
        {
            ibusWorkPermitApplicationDocuments = abusWorkPermitApplicationDocuments;
            iDLBase = new dlBase(abusWorkPermitApplicationDocuments.idoBase);
        }

        [DataMember]
        public busWorkPermitApplicationDocuments ibusWorkPermitApplicationDocuments { get; private set; }


        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }

        public void DeleteWorkPermitAppDocumentDetail()
        {
            throw new NotImplementedException();
        }

        public void DeleteWorkPermitAppDocumentFile()
        {
            throw new NotImplementedException();
        }

        public void LoadDocumentDetailBasedobDocumentId()
        {
            try
            {
                ibusWorkPermitApplicationDocuments.ilstbusWorkPermitApplicationDocumentsDetail = dlBase.Select<busWorkPermitApplicationDocumentsDetail>(
                              new string[] { "WORK_PERMIT_APPLICATION_DOCUMENT_ID" }, new string[] { "=" },
                              new object[] { ibusWorkPermitApplicationDocuments.idoBase.work_permit_application_document_id }).ToList();

                if (ibusWorkPermitApplicationDocuments.ilstbusWorkPermitApplicationDocumentsDetail != null && ibusWorkPermitApplicationDocuments.ilstbusWorkPermitApplicationDocumentsDetail.Count > 0)
                {
                    foreach (var obj in ibusWorkPermitApplicationDocuments.ilstbusWorkPermitApplicationDocumentsDetail)
                    {
                        if (obj.ientDocumentFile == null)
                            obj.ientDocumentFile = new entDocumentFile();

                        obj.ientDocumentFile = new srvMasterServiceUtility().OpenDocumentFile(obj.idoBase.document_file_id);
                    }
                }
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }

        public void OpenWorkPermitAppDocuments()
        {
            try
            {
                Open();
            }
            catch(Exception ex)
            {
                throw ex;
            }
        }

        public void UploadDocumentusingReferenceType()
        {
            try
            {
                if (ibusWorkPermitApplicationDocuments != null && ibusWorkPermitApplicationDocuments.idoBase != null)
                {                    
                    Save();
                    if (ibusWorkPermitApplicationDocuments.ilstbusWorkPermitApplicationDocumentsDetail != null && ibusWorkPermitApplicationDocuments.ilstbusWorkPermitApplicationDocumentsDetail.Count > 0)
                    {
                        foreach (busWorkPermitApplicationDocumentsDetail obj in ibusWorkPermitApplicationDocuments.ilstbusWorkPermitApplicationDocumentsDetail)
                        {
                            obj.idoBase.work_permit_application_document_id = ibusWorkPermitApplicationDocuments.idoBase.work_permit_application_document_id;
                            obj.idoBase.document_status_id = PermitApplicationConstants.PermitApplication.document_status_id;
                            blWorkPermitApplicationDocumentsDetail lblWorkPermitApplicationDocumentsDetail = new blWorkPermitApplicationDocumentsDetail(obj);
                            lblWorkPermitApplicationDocumentsDetail.SaveWorkPermitApplicationDocumentsDetail();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }


        internal void SaveWorkPermitApplicationDocuments()
        {
            try
            {
                if (ibusWorkPermitApplicationDocuments != null && ibusWorkPermitApplicationDocuments.idoBase != null )
                {
                    Save();
                    if (ibusWorkPermitApplicationDocuments.ilstbusWorkPermitApplicationDocumentsDetail != null && ibusWorkPermitApplicationDocuments.ilstbusWorkPermitApplicationDocumentsDetail.Count > 0)
                    {
                        foreach (var documentdetail in ibusWorkPermitApplicationDocuments.ilstbusWorkPermitApplicationDocumentsDetail)
                        {
                            documentdetail.idoBase.work_permit_application_document_id = ibusWorkPermitApplicationDocuments.idoBase.work_permit_application_document_id;
                            documentdetail.idoBase.document_status_id = PermitApplicationConstants.PermitApplication.document_status_id;
                            blWorkPermitApplicationDocumentsDetail lblWorkPermitApplicationDocumentsDetail = new blWorkPermitApplicationDocumentsDetail(documentdetail);
                            lblWorkPermitApplicationDocumentsDetail.SaveWorkPermitApplicationDocumentsDetail();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

        public void DeleteWorkPermitApplicationDocuments()
        {
            try
            {
                if (ibusWorkPermitApplicationDocuments != null && ibusWorkPermitApplicationDocuments.idoBase.work_permit_application_document_id > 0)
                {
                    ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();

                    Open();
                    HardDelete();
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
