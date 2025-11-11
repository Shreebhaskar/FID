using ApplicationConstants;
using ApplicationObjects;
using ApplicationServiceUtility;
using ApplicationUtility;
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
    public class blResidentPermitApplicationDocuments : blBase
    {
        public blResidentPermitApplicationDocuments(busResidentPermitApplicationDocuments abusResidentPermitApplicationDocuments) : base(abusResidentPermitApplicationDocuments)
        {
            ibusResidentPermitApplicationDocuments = abusResidentPermitApplicationDocuments;
            iDLBase = new dlBase(abusResidentPermitApplicationDocuments.idoBase);
        }

        [DataMember]
        public busResidentPermitApplicationDocuments ibusResidentPermitApplicationDocuments { get; private set; }
        public void SaveResidentPermitApplicationDocuments()
        {
            try
            {
                if (ibusResidentPermitApplicationDocuments != null && ibusResidentPermitApplicationDocuments.idoBase != null)
                {
                    Save();
                    if (ibusResidentPermitApplicationDocuments.ilstbusResidentPermitApplicationDocumentDetail != null && ibusResidentPermitApplicationDocuments.ilstbusResidentPermitApplicationDocumentDetail.Count > 0)
                    {
                        foreach (var documentdetail in ibusResidentPermitApplicationDocuments.ilstbusResidentPermitApplicationDocumentDetail)
                        {
                            documentdetail.idoBase.resident_permit_application_document_id = ibusResidentPermitApplicationDocuments.idoBase.resident_permit_application_document_id;
                            documentdetail.idoBase.document_status_id = PermitApplicationConstants.PermitApplication.document_status_id;

                            blResidentPermitApplicationDocumentDetail lblResidentPermitApplicationDocumentsDetail = new blResidentPermitApplicationDocumentDetail(documentdetail);
                            lblResidentPermitApplicationDocumentsDetail.SaveResidentPermitApplicationDocumentDetail();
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
        public void UploadDocumentusingReferenceType()
        {
            try
            {
                if (ibusResidentPermitApplicationDocuments != null && ibusResidentPermitApplicationDocuments.idoBase != null)
                {
                    Save();
                    if (ibusResidentPermitApplicationDocuments.ilstbusResidentPermitApplicationDocumentDetail != null && ibusResidentPermitApplicationDocuments.ilstbusResidentPermitApplicationDocumentDetail.Count > 0)
                    {
                        foreach (busResidentPermitApplicationDocumentDetail obj in ibusResidentPermitApplicationDocuments.ilstbusResidentPermitApplicationDocumentDetail)
                        {
                            obj.idoBase.resident_permit_application_document_id = ibusResidentPermitApplicationDocuments.idoBase.resident_permit_application_document_id;
                            obj.idoBase.document_status_id = PermitApplicationConstants.PermitApplication.document_status_id;
                            blResidentPermitApplicationDocumentDetail lblResidentPermitApplicationDocumentsDetail = new blResidentPermitApplicationDocumentDetail(obj);
                            lblResidentPermitApplicationDocumentsDetail.SaveResidentPermitApplicationDocumentDetail();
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
        public void LoadResidentPermitApplicationAdditionalDetails()
        {
            try
            {
                ibusResidentPermitApplicationDocuments.ilstbusResidentPermitApplicationDocumentDetail = dlBase.Select<busResidentPermitApplicationDocumentDetail>(
                              new string[] { "RESIDENT_PERMIT_APPLICATION_DOCUMENT_ID" }, new string[] { "=" },
                              new object[] { ibusResidentPermitApplicationDocuments.idoBase.resident_permit_application_document_id }).ToList();

                if (ibusResidentPermitApplicationDocuments.ilstbusResidentPermitApplicationDocumentDetail != null && ibusResidentPermitApplicationDocuments.ilstbusResidentPermitApplicationDocumentDetail.Count > 0)
                {
                    foreach (var obj in ibusResidentPermitApplicationDocuments.ilstbusResidentPermitApplicationDocumentDetail)
                    {
                        if (obj.ientDocumentFile == null)
                            obj.ientDocumentFile = new entDocumentFile();

                        obj.ientDocumentFile = new srvMasterServiceUtility().OpenDocumentFile(obj.idoBase.document_file_id);
                    }
                }
                else
                {
                    Open();
                    HardDelete();

                    ibusResidentPermitApplicationDocuments = new busResidentPermitApplicationDocuments();
                }


            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void DeleteResidentPermitApplicationDocuments()
        {
            try
            {
                if (ibusResidentPermitApplicationDocuments != null && ibusResidentPermitApplicationDocuments.idoBase.resident_permit_application_document_id >0)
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
