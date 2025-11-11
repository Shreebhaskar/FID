using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using ApplicationConstants;
using ApplicationObjects;
using ApplicationServiceUtility;
using ApplicationUtility;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using Master.Entity;

namespace ExternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blPiUpliftApplicationDocuments : blBase
    {
        public blPiUpliftApplicationDocuments(busPiUpliftApplicationDocuments abusPiUpliftApplicationDocuments) : base(abusPiUpliftApplicationDocuments)
        {
            ibusPiUpliftApplicationDocuments = abusPiUpliftApplicationDocuments;
            iDLBase = new dlBase(abusPiUpliftApplicationDocuments.idoBase);
        }
        [DataMember]
        public busPiUpliftApplicationDocuments ibusPiUpliftApplicationDocuments { get; private set; }

        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }

        public void SavePIUpliftApplicationDocuments()
        {
            try
            {
                if (ibusPiUpliftApplicationDocuments != null && ibusPiUpliftApplicationDocuments.idoBase != null)
                {
                    Save();
                    if (ibusPiUpliftApplicationDocuments.lstbusPiUpliftApplicationDocumentDetail != null && ibusPiUpliftApplicationDocuments.lstbusPiUpliftApplicationDocumentDetail.Count > 0)
                    {
                        foreach (var documentdetail in ibusPiUpliftApplicationDocuments.lstbusPiUpliftApplicationDocumentDetail)
                        {
                            documentdetail.idoBase.pi_uplift_application_documents_id = ibusPiUpliftApplicationDocuments.idoBase.pi_uplift_application_documents_id;
                            documentdetail.idoBase.document_status_id = PermitApplicationConstants.PermitApplication.document_status_id;

                            blPiUpliftApplicationDocumentDetail lblPiUpliftApplicationDocumentDetail = new blPiUpliftApplicationDocumentDetail(documentdetail);
                            lblPiUpliftApplicationDocumentDetail.SavePIUpliftDocumentDetails();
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


        public void LoadPIUpliftApplicationAdditionalDetails()
        {
            try
            {
                ibusPiUpliftApplicationDocuments.lstbusPiUpliftApplicationDocumentDetail = dlBase.Select<busPiUpliftApplicationDocumentDetail>(
                              new string[] { "PI_UPLIFT_APPLICATION_DOCUMENTS_ID" }, new string[] { "=" },
                              new object[] { ibusPiUpliftApplicationDocuments.idoBase.pi_uplift_application_documents_id }).ToList();

                if (ibusPiUpliftApplicationDocuments.lstbusPiUpliftApplicationDocumentDetail != null && ibusPiUpliftApplicationDocuments.lstbusPiUpliftApplicationDocumentDetail.Count > 0)
                {
                    foreach (var obj in  ibusPiUpliftApplicationDocuments.lstbusPiUpliftApplicationDocumentDetail)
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

                    ibusPiUpliftApplicationDocuments = new busPiUpliftApplicationDocuments();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
