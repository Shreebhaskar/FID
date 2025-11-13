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
using ApplicationServiceUtility;
using Master.Entity;
using ApplicationUtility;

namespace ExternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blStudyPermitApplicationDocuments : blBase
    {
        public blStudyPermitApplicationDocuments(busStudyPermitApplicationDocuments abusStudyPermitApplicationDocuments) : base(abusStudyPermitApplicationDocuments)
        {
            ibusStudyPermitApplicationDocuments = abusStudyPermitApplicationDocuments;
            iDLBase = new dlBase(abusStudyPermitApplicationDocuments.idoBase);
        }

        [DataMember]
        public busStudyPermitApplicationDocuments ibusStudyPermitApplicationDocuments { get; private set; }

        public void UploadDocumentusingReferenceType()
        {
            try
            {
                if (ibusStudyPermitApplicationDocuments != null && ibusStudyPermitApplicationDocuments.idoBase != null)
                {
                    Save();
                    if (ibusStudyPermitApplicationDocuments.ilstbusStudyPermitApplicationDocumentsDetail != null && ibusStudyPermitApplicationDocuments.ilstbusStudyPermitApplicationDocumentsDetail.Count > 0)
                    {
                        foreach (busStudyPermitApplicationDocumentsDetail obj in ibusStudyPermitApplicationDocuments.ilstbusStudyPermitApplicationDocumentsDetail)
                        {
                            obj.idoBase.study_permit_application_document_id = ibusStudyPermitApplicationDocuments.idoBase.study_permit_application_document_id;
                            obj.idoBase.document_status_id = PermitApplicationConstants.PermitApplication.document_status_id;
                            blStudyPermitApplicationDocumentsDetail lblStudyPermitApplicationDocumentsDetail = new blStudyPermitApplicationDocumentsDetail(obj);
                            lblStudyPermitApplicationDocumentsDetail.SaveStudyPermitApplicationDocumentDetail();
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

        public void SaveStudyPermitApplicationDocuments()
        {
            try
            {
                if (ibusStudyPermitApplicationDocuments != null && ibusStudyPermitApplicationDocuments.idoBase != null)
                {
                    Save();
                    if (ibusStudyPermitApplicationDocuments.ilstbusStudyPermitApplicationDocumentsDetail != null && ibusStudyPermitApplicationDocuments.ilstbusStudyPermitApplicationDocumentsDetail.Count > 0)
                    {
                        foreach (var documentdetail in ibusStudyPermitApplicationDocuments.ilstbusStudyPermitApplicationDocumentsDetail)
                        {
                            documentdetail.idoBase.study_permit_application_document_id = ibusStudyPermitApplicationDocuments.idoBase.study_permit_application_document_id;
                            documentdetail.idoBase.document_status_id = PermitApplicationConstants.PermitApplication.document_status_id;

                            blStudyPermitApplicationDocumentsDetail lblStudyPermitApplicationDocumentsDetail = new blStudyPermitApplicationDocumentsDetail(documentdetail);
                            lblStudyPermitApplicationDocumentsDetail.SaveStudyPermitApplicationDocumentDetail();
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

        public void LoadStudyPermitApplicationAdditionalDetails()
        {
            try
            {
                ibusStudyPermitApplicationDocuments.ilstbusStudyPermitApplicationDocumentsDetail = dlBase.Select<busStudyPermitApplicationDocumentsDetail>(
                              new string[] { "STUDY_PERMIT_APPLICATION_DOCUMENT_ID" }, new string[] { "=" },
                              new object[] { ibusStudyPermitApplicationDocuments.idoBase.study_permit_application_document_id }).ToList();

                if (ibusStudyPermitApplicationDocuments.ilstbusStudyPermitApplicationDocumentsDetail != null && ibusStudyPermitApplicationDocuments.ilstbusStudyPermitApplicationDocumentsDetail.Count > 0)
                {
                    foreach (var obj in ibusStudyPermitApplicationDocuments.ilstbusStudyPermitApplicationDocumentsDetail)
                    {
                        if (obj.ientDocumentFile == null)
                            obj.ientDocumentFile = new entDocumentFile();

                        obj.ientDocumentFile = new srvMasterServiceUtility().OpenDocumentFile(obj.idoBase.document_file_id);
                    }
                }
                else
                {
                    if(ibusStudyPermitApplicationDocuments.idoBase.study_permit_application_document_id > 0)
                    {
                        Open();
                        HardDelete();
                    }
                    ibusStudyPermitApplicationDocuments = new busStudyPermitApplicationDocuments();
                }


            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void DeletestudyPermitApplicationDocuments()
        {
            try
            {
                if (ibusStudyPermitApplicationDocuments != null && ibusStudyPermitApplicationDocuments.idoBase.study_permit_application_document_id > 0)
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
