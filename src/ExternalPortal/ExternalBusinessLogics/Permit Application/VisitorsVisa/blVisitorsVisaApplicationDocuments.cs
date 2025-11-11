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
    public class blVisitorsVisaApplicationDocuments : blBase
    {
        public blVisitorsVisaApplicationDocuments(busVisitorsVisaApplicationDocuments abusVisitorsVisaApplicationDocuments) : base(abusVisitorsVisaApplicationDocuments)
        {
            ibusVisitorsVisaApplicationDocuments = abusVisitorsVisaApplicationDocuments;
            iDLBase = new dlBase(abusVisitorsVisaApplicationDocuments.idoBase);
        }
        public busVisitorsVisaApplicationDocuments ibusVisitorsVisaApplicationDocuments { get; private set; }

        public void UploadDocumentusingReferenceType()
        {
            try
            {
                if (ibusVisitorsVisaApplicationDocuments != null && ibusVisitorsVisaApplicationDocuments.idoBase != null)
                {
                    if (!string.IsNullOrEmpty(ibusVisitorsVisaApplicationDocuments.idoBase.document_type_value))
                    {
                        Save();
                    }
                   
                    if (ibusVisitorsVisaApplicationDocuments.ilstbusVisitorsVisaApplicationDocumentDetails != null && ibusVisitorsVisaApplicationDocuments.ilstbusVisitorsVisaApplicationDocumentDetails.Count > 0)
                    {
                        foreach (busVisitorsVisaApplicationDocumentDetail obj in ibusVisitorsVisaApplicationDocuments.ilstbusVisitorsVisaApplicationDocumentDetails)
                        {
                            obj.idoBase.visitors_visa_application_documents_id = ibusVisitorsVisaApplicationDocuments.idoBase.visitors_visa_application_documents_id;
                            obj.idoBase.document_status_id = PermitApplicationConstants.PermitApplication.document_status_id;

                            blVisitorsVisaApplicationDocumentDetail lblVisitorsVisaApplicationDocumentDetail = new blVisitorsVisaApplicationDocumentDetail(obj);
                            lblVisitorsVisaApplicationDocumentDetail.SaveVisitorsVisaApplicationDocumentDetail();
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

        public void SaveVisitorsVisaApplicationDocuments()
        {
            try
            {
                if (ibusVisitorsVisaApplicationDocuments != null && ibusVisitorsVisaApplicationDocuments.idoBase != null)
                {
                    Save();
                    if (ibusVisitorsVisaApplicationDocuments.ilstbusVisitorsVisaApplicationDocumentDetails != null && ibusVisitorsVisaApplicationDocuments.ilstbusVisitorsVisaApplicationDocumentDetails.Count > 0)
                    {
                        foreach (var documentdetail in ibusVisitorsVisaApplicationDocuments.ilstbusVisitorsVisaApplicationDocumentDetails)
                        {
                            documentdetail.idoBase.visitors_visa_application_documents_id = ibusVisitorsVisaApplicationDocuments.idoBase.visitors_visa_application_documents_id;
                            documentdetail.idoBase.document_status_id = PermitApplicationConstants.PermitApplication.document_status_id;

                            blVisitorsVisaApplicationDocumentDetail lblVisitorsVisaApplicationDocumentDetail = new blVisitorsVisaApplicationDocumentDetail(documentdetail);
                            lblVisitorsVisaApplicationDocumentDetail.SaveVisitorsVisaApplicationDocumentDetail();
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

        public void OpenVisitorsVisaApplicationDocuments()
        {
            try
            {
                Open();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void LoadDocumentDetailBasedobDocumentId()
        {
            try
            {
                ibusVisitorsVisaApplicationDocuments.ilstbusVisitorsVisaApplicationDocumentDetails = dlBase.Select<busVisitorsVisaApplicationDocumentDetail>(
                              new string[] { "VISITORS_VISA_APPLICATION_DOCUMENTS_ID" }, new string[] { "=" },
                              new object[] { ibusVisitorsVisaApplicationDocuments.idoBase.visitors_visa_application_documents_id }).ToList();

                if (ibusVisitorsVisaApplicationDocuments.ilstbusVisitorsVisaApplicationDocumentDetails != null && ibusVisitorsVisaApplicationDocuments.ilstbusVisitorsVisaApplicationDocumentDetails.Count > 0)
                {
                    foreach (var obj in ibusVisitorsVisaApplicationDocuments.ilstbusVisitorsVisaApplicationDocumentDetails)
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

                    ibusVisitorsVisaApplicationDocuments = new busVisitorsVisaApplicationDocuments();
                }


            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void DeleteVisitorsVisaApplicationDocuments()
        {
            try
            {
                if (ibusVisitorsVisaApplicationDocuments != null && ibusVisitorsVisaApplicationDocuments.idoBase.visitors_visa_application_documents_id > 0)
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
