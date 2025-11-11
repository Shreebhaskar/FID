using ApplicationObjects;
using ApplicationServiceUtility;
using DMSRestAPIIntegration;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using InternalServiceLogics;
using Master.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;

namespace InternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blAgentDocuments : blBase
    {
        public blAgentDocuments(busAgentDocuments abusAgentDocuments) : base(abusAgentDocuments)
        {
            ibusAgentDocuments = abusAgentDocuments;
            iDLBase = new dlBase(abusAgentDocuments.idoBase);
        }

        [DataMember]
        public busAgentDocuments ibusAgentDocuments { get; private set; }

        public void SaveAgentDocument()
        {
            try
            {
                if (ibusAgentDocuments?.idoBase != null)
                {
                    Save();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
                
        public byte[] ViewAgentDocument()
        {
            byte[] lbyte = null;
            try
            {

                if (ibusAgentDocuments != null && ibusAgentDocuments.idoBase.agent_document_id > 0)
                {
                    Open();

                    if (ibusAgentDocuments.ientDocumentFile == null)
                        ibusAgentDocuments.ientDocumentFile = new entDocumentFile();
                    if (ibusAgentDocuments.idoBase.document_file_id > 0)
                    {
                        ibusAgentDocuments.ientDocumentFile = new srvMasterServiceUtility().OpenDocumentFile(ibusAgentDocuments.idoBase.document_file_id);

                        string Base64String = string.Empty;
                        if (ibusAgentDocuments.ientDocumentFile != null && ibusAgentDocuments.ientDocumentFile.FileContent != null)
                        {
                            Base64String = ibusAgentDocuments.ientDocumentFile.FileContent;
                            if (ibusAgentDocuments.ientDocumentFile.FileContent.Split(',').Count() >= 2)
                            {
                                Base64String = ibusAgentDocuments.ientDocumentFile.FileContent.Split(',')[1];
                            }
                            else
                            {
                                Base64String = ibusAgentDocuments.ientDocumentFile.FileContent.Split(',')[0];
                            }
                        }
                        else
                        {
                            Base64String = blDMS.DownloadDocumentFromContentVerse(Convert.ToInt64(ibusAgentDocuments.idoBase.dms_ref_no));
                        }
                        lbyte = Convert.FromBase64String(Base64String);
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return lbyte;
        }

        internal void LoadAgentDocumentFile()
        {
            try
            {
                if (ibusAgentDocuments != null && ibusAgentDocuments.idoBase.document_file_id>0)
                {
                    if (ibusAgentDocuments.ientDocumentFile == null)
                        ibusAgentDocuments.ientDocumentFile = new entDocumentFile();

                    InternalServiceLogic lInternalServiceLogic = new InternalServiceLogic();
                    ibusAgentDocuments.ientDocumentFile = lInternalServiceLogic.OpenDocumentFile(ibusAgentDocuments.idoBase.document_file_id);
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
