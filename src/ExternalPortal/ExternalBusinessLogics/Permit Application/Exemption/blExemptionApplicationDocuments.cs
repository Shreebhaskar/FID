using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ApplicationConstants;
using ApplicationObjects;
using ApplicationServiceUtility;
using Galaxy.BaseObjectLogics;
using Galaxy.Common;
using Master.Entity;

namespace ExternalBusinessLogics
{

    public class blExemptionApplicationDocuments : blBase
    {
        public busExemptionApplicationDocuments ibusExemptionApplicationDocuments { get; set; }
        public blExemptionApplicationDocuments(busExemptionApplicationDocuments abusExemptionApplicationDocuments) : base(abusExemptionApplicationDocuments)
        {
            ibusExemptionApplicationDocuments = abusExemptionApplicationDocuments;
            iDLBase = new dlBase(ibusExemptionApplicationDocuments.idoBase);
        }
        public void SaveExemptionApplicationDocuments()
        {
            try
            {
                if (ibusExemptionApplicationDocuments != null && ibusExemptionApplicationDocuments.idoBase != null)
                {
                    Save();
                    if (ibusExemptionApplicationDocuments.ilstbusExemptionApplicationDocumentDetail != null && ibusExemptionApplicationDocuments.ilstbusExemptionApplicationDocumentDetail.Count > 0)
                    {
                        foreach (var documentdetail in ibusExemptionApplicationDocuments.ilstbusExemptionApplicationDocumentDetail)
                        {
                            documentdetail.idoBase.exemption_application_document_id = ibusExemptionApplicationDocuments.idoBase.exemption_application_document_id;
                            documentdetail.idoBase.document_status_id = PermitApplicationConstants.PermitApplication.document_status_id;

                            blExemptionApplicationDocumentDetail lblExemptionApplicationDocumentsDetail = new blExemptionApplicationDocumentDetail(documentdetail);
                            lblExemptionApplicationDocumentsDetail.SaveExemptionApplicationDocumentDetail();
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
                if (ibusExemptionApplicationDocuments != null && ibusExemptionApplicationDocuments.idoBase != null)
                {
                    Save();
                    if (ibusExemptionApplicationDocuments.ilstbusExemptionApplicationDocumentDetail != null && ibusExemptionApplicationDocuments.ilstbusExemptionApplicationDocumentDetail.Count > 0)
                    {
                        foreach (busExemptionApplicationDocumentDetail obj in ibusExemptionApplicationDocuments.ilstbusExemptionApplicationDocumentDetail)
                        {
                            obj.idoBase.exemption_application_document_id = ibusExemptionApplicationDocuments.idoBase.exemption_application_document_id;
                            obj.idoBase.document_status_id = PermitApplicationConstants.PermitApplication.document_status_id;
                            blExemptionApplicationDocumentDetail lblExemptionApplicationDocumentsDetail = new blExemptionApplicationDocumentDetail(obj);
                            lblExemptionApplicationDocumentsDetail.SaveExemptionApplicationDocumentDetail();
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

        public void OpenExemptionAppDocuments()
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
                ibusExemptionApplicationDocuments.ilstbusExemptionApplicationDocumentDetail = dlBase.Select<busExemptionApplicationDocumentDetail>(
                              new string[] { "EXEMPTION_APPLICATION_DOCUMENT_ID" }, new string[] { "=" },
                              new object[] { ibusExemptionApplicationDocuments.idoBase.exemption_application_document_id }).ToList();
                if (ibusExemptionApplicationDocuments.ilstbusExemptionApplicationDocumentDetail != null && ibusExemptionApplicationDocuments.ilstbusExemptionApplicationDocumentDetail.Count > 0)
                {
                    foreach (var obj in ibusExemptionApplicationDocuments.ilstbusExemptionApplicationDocumentDetail)
                    {
                        if (obj.ientDocumentFile == null)
                            obj.ientDocumentFile = new entDocumentFile();

                        obj.ientDocumentFile = new srvMasterServiceUtility().OpenDocumentFile(obj.idoBase.document_file_id);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    
        public void LoadExemptionApplicationAdditionalDetails()
        {
            try
            {
                ibusExemptionApplicationDocuments.ilstbusExemptionApplicationDocumentDetail = dlBase.Select<busExemptionApplicationDocumentDetail>(
                              new string[] { "EXEMPTION_APPLICATION_DOCUMENT_ID" }, new string[] { "=" },
                              new object[] { ibusExemptionApplicationDocuments.idoBase.exemption_application_document_id }).ToList();

                if (ibusExemptionApplicationDocuments.ilstbusExemptionApplicationDocumentDetail != null && ibusExemptionApplicationDocuments.ilstbusExemptionApplicationDocumentDetail.Count > 0)
                {
                    foreach (var obj in ibusExemptionApplicationDocuments.ilstbusExemptionApplicationDocumentDetail)
                    {
                        if (obj.ientDocumentFile == null)
                            obj.ientDocumentFile = new entDocumentFile();

                        obj.ientDocumentFile = new srvMasterServiceUtility().OpenDocumentFile(obj.idoBase.document_file_id);
                    }
                }
                //else
                //{
                //    Open();
                //    HardDelete();

                //    ibusExemptionApplicationDocuments = new busExemptionApplicationDocuments();
                //}


            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

    }
}
