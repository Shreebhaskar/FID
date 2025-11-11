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

namespace InternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blImmigrationSearchApplicationDocuments : blBase
    {
        public blImmigrationSearchApplicationDocuments(busImmigrationSearchApplicationDocuments abusImmigrationSearchApplicationDocuments) : base(abusImmigrationSearchApplicationDocuments)
        {
            ibusImmigrationSearchApplicationDocuments = abusImmigrationSearchApplicationDocuments;
            iDLBase = new dlBase(abusImmigrationSearchApplicationDocuments.idoBase);
        }
        [DataMember]
        public busImmigrationSearchApplicationDocuments ibusImmigrationSearchApplicationDocuments { get; private set; }

        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }

        public void LoadImmigrationSearchApplicationAdditionalDetails()
        {
            try
            {
                ibusImmigrationSearchApplicationDocuments.ilstbusImmigrationSearchApplicationDocumentDetail = dlBase.Select<busImmigrationSearchApplicationDocumentDetail>(
                              new string[] { "IMMIGRATION_SEARCH_APPLICATION_DOCUMENTS_ID" }, new string[] { "=" },
                              new object[] { ibusImmigrationSearchApplicationDocuments.idoBase.immigration_search_application_documents_id }).ToList();

                if (ibusImmigrationSearchApplicationDocuments.ilstbusImmigrationSearchApplicationDocumentDetail != null && ibusImmigrationSearchApplicationDocuments.ilstbusImmigrationSearchApplicationDocumentDetail.Count > 0)
                {
                    foreach (var obj in ibusImmigrationSearchApplicationDocuments.ilstbusImmigrationSearchApplicationDocumentDetail)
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
                    ibusImmigrationSearchApplicationDocuments = new busImmigrationSearchApplicationDocuments();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public void OpenImmigrationSearchApplicationDocuments()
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

        public void SaveImmigrationSearchApplicationDocuments()
        {
            try
            {
                if (ibusImmigrationSearchApplicationDocuments != null && ibusImmigrationSearchApplicationDocuments.idoBase != null)
                {
                    Save();
                    if (ibusImmigrationSearchApplicationDocuments.ilstbusImmigrationSearchApplicationDocumentDetail != null && ibusImmigrationSearchApplicationDocuments.ilstbusImmigrationSearchApplicationDocumentDetail.Count > 0)
                    {
                        foreach (var documentdetail in ibusImmigrationSearchApplicationDocuments.ilstbusImmigrationSearchApplicationDocumentDetail)
                        {
                            documentdetail.idoBase.immigration_search_application_documents_id = ibusImmigrationSearchApplicationDocuments.idoBase.immigration_search_application_documents_id;
                            documentdetail.idoBase.document_status_id = PermitApplicationConstants.PermitApplication.document_status_id;

                            blImmigrationSearchApplicationDocumentDetail lblImmigrationSearchApplicationDocumentDetail = new blImmigrationSearchApplicationDocumentDetail(documentdetail);
                            lblImmigrationSearchApplicationDocumentDetail.SaveImmigrationSearchApplicationDocumentDetails();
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
