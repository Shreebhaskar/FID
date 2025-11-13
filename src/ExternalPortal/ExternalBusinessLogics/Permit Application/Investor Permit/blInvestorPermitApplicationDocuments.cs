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
using System.Text;
using System.Threading.Tasks;

namespace ExternalBusinessLogics
{
    public class blInvestorPermitApplicationDocuments : blBase
    {
        public busInvestorPermitApplicationDocuments ibusInvestorPermitApplicationDocuments { get; set; }
        public blInvestorPermitApplicationDocuments(busInvestorPermitApplicationDocuments abusInvestorPermitApplicationDocuments) : base(abusInvestorPermitApplicationDocuments)
        {
            ibusInvestorPermitApplicationDocuments = abusInvestorPermitApplicationDocuments;
            iDLBase = new dlBase(ibusInvestorPermitApplicationDocuments.idoBase);
        }
        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }

        public void SaveInvestorPermitApplicationDocuments()
        {
            try
            {
                if (ibusInvestorPermitApplicationDocuments != null && ibusInvestorPermitApplicationDocuments.idoBase != null)
                {
                    Save();
                    if (ibusInvestorPermitApplicationDocuments.ilstbusInvestorPermitApplicationDocumentsDetail != null && ibusInvestorPermitApplicationDocuments.ilstbusInvestorPermitApplicationDocumentsDetail.Count > 0)
                    {
                        foreach (busInvestorPermitApplicationDocumentsDetail obj in ibusInvestorPermitApplicationDocuments.ilstbusInvestorPermitApplicationDocumentsDetail)
                        {
                            obj.idoBase.investor_permit_application_document_id = ibusInvestorPermitApplicationDocuments.idoBase.investor_permit_application_document_id;
                            obj.idoBase.document_status_id = PermitApplicationConstants.PermitApplication.document_status_id;
                            blInvestorPermitApplicationDocumentsDetail lblInvestorPermitApplicationDocumentsDetail = new blInvestorPermitApplicationDocumentsDetail(obj);
                            lblInvestorPermitApplicationDocumentsDetail.SaveInvestorPermitApplicationDocumentsDetail();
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

        public void OpenInvestorPermitAppDocuments()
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
                ibusInvestorPermitApplicationDocuments.ilstbusInvestorPermitApplicationDocumentsDetail = dlBase.Select<busInvestorPermitApplicationDocumentsDetail>(
                              new string[] { "INVESTOR_PERMIT_APPLICATION_DOCUMENT_ID" }, new string[] { "=" },
                              new object[] { ibusInvestorPermitApplicationDocuments.idoBase.investor_permit_application_document_id }).ToList();
                if(ibusInvestorPermitApplicationDocuments.ilstbusInvestorPermitApplicationDocumentsDetail!=null&& ibusInvestorPermitApplicationDocuments.ilstbusInvestorPermitApplicationDocumentsDetail.Count>0)
                {
                    foreach( var obj in ibusInvestorPermitApplicationDocuments.ilstbusInvestorPermitApplicationDocumentsDetail)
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

        public void DeleteInvestorPermitApplicationDocuments()
        {
            try
            {
                if (ibusInvestorPermitApplicationDocuments != null && ibusInvestorPermitApplicationDocuments.idoBase.investor_permit_application_document_id > 0)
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
