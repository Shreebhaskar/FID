using ApplicationConstants;
using ApplicationObjects;
using ApplicationServiceUtility;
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
    public class blCitizenshipApplicationDocuments : blBase
    {
        public blCitizenshipApplicationDocuments(busCitizenshipApplicationDocuments abusCitizenshipApplicationDocuments) : base(abusCitizenshipApplicationDocuments)
        {
            ibusCitizenshipApplicationDocuments = abusCitizenshipApplicationDocuments;
            iDLBase = new dlBase(abusCitizenshipApplicationDocuments.idoBase);
        }

        [DataMember]
        public busCitizenshipApplicationDocuments ibusCitizenshipApplicationDocuments { get; private set; }


        public void SaveCitizenshipApplicationDocuments()
        {
            try
            {
                if (ibusCitizenshipApplicationDocuments != null && ibusCitizenshipApplicationDocuments.idoBase != null)
                {
                    Save();
                    if (ibusCitizenshipApplicationDocuments.ilstbusCitizenshipApplicationDocumentDetail != null && ibusCitizenshipApplicationDocuments.ilstbusCitizenshipApplicationDocumentDetail.Count > 0)
                    {
                        foreach (var documentdetail in ibusCitizenshipApplicationDocuments.ilstbusCitizenshipApplicationDocumentDetail)
                        {
                            documentdetail.idoBase.citizenship_application_document_id = ibusCitizenshipApplicationDocuments.idoBase.citizenship_application_document_id;
                            documentdetail.idoBase.document_status_id = PermitApplicationConstants.PermitApplication.document_status_id;

                            blCitizenshipApplicationDocumentDetail lblCitizenshipApplicationDocumentDetail = new blCitizenshipApplicationDocumentDetail(documentdetail);
                            lblCitizenshipApplicationDocumentDetail.SaveCitizenshipDocumentDetails();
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
                if (ibusCitizenshipApplicationDocuments != null && ibusCitizenshipApplicationDocuments.idoBase != null)
                {
                    Save();
                    if (ibusCitizenshipApplicationDocuments.ilstbusCitizenshipApplicationDocumentDetail != null && ibusCitizenshipApplicationDocuments.ilstbusCitizenshipApplicationDocumentDetail.Count > 0)
                    {
                        foreach (busCitizenshipApplicationDocumentDetail obj in ibusCitizenshipApplicationDocuments.ilstbusCitizenshipApplicationDocumentDetail)
                        {
                            obj.idoBase.citizenship_application_document_id = ibusCitizenshipApplicationDocuments.idoBase.citizenship_application_document_id;
                            obj.idoBase.document_status_id = PermitApplicationConstants.PermitApplication.document_status_id;
                            blCitizenshipApplicationDocumentDetail lblCitizenshipApplicationDocumentDetail = new blCitizenshipApplicationDocumentDetail(obj);
                            lblCitizenshipApplicationDocumentDetail.SaveCitizenshipApplicationDocumentDetail();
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


        public void LoadCitizenshipApplicationAdditionalDetails()
        {
            try
            {
                ibusCitizenshipApplicationDocuments.ilstbusCitizenshipApplicationDocumentDetail = dlBase.Select<busCitizenshipApplicationDocumentDetail>(
                              new string[] { "CITIZENSHIP_APPLICATION_DOCUMENT_ID" }, new string[] { "=" },
                              new object[] { ibusCitizenshipApplicationDocuments.idoBase.citizenship_application_document_id }).ToList();

                if (ibusCitizenshipApplicationDocuments.ilstbusCitizenshipApplicationDocumentDetail != null && ibusCitizenshipApplicationDocuments.ilstbusCitizenshipApplicationDocumentDetail.Count > 0)
                {
                    foreach (var obj in ibusCitizenshipApplicationDocuments.ilstbusCitizenshipApplicationDocumentDetail)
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

                    ibusCitizenshipApplicationDocuments = new busCitizenshipApplicationDocuments();
                }


            }
            catch (Exception ex)
            {
                throw ex;
            }

        }

        public void CheckWhetherDocumentIsExists()
        {
            List<busCitizenshipApplicationDocumentDetail> lstbusCitizenshipApplicationDocumentDetail = new List<busCitizenshipApplicationDocumentDetail>();
            try
            {
                if(ibusCitizenshipApplicationDocuments.idoBase != null && ibusCitizenshipApplicationDocuments.idoBase.citizenship_application_document_id > 0)
                {
                    Open();

                    if(ibusCitizenshipApplicationDocuments.idoBase.document_for_value == "PRIAP")
                    {
                        lstbusCitizenshipApplicationDocumentDetail = dlBase.Select<busCitizenshipApplicationDocumentDetail>(
                new string[] { "CITIZENSHIP_APPLICATION_DOCUMENT_ID" }, new string[] { "=" },
                new object[] { ibusCitizenshipApplicationDocuments.idoBase.citizenship_application_document_id }).ToList();


                        if (lstbusCitizenshipApplicationDocumentDetail == null || lstbusCitizenshipApplicationDocumentDetail.Count == 0)
                        {
                            HardDelete();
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
    }
}
