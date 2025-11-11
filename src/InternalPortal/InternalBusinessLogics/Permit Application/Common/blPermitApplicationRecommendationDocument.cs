using ApplicationObjects;
using ApplicationServiceUtility;
using Galaxy.BaseObjectLogics;
using Galaxy.Common;
using InternalServiceLogics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace InternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blPermitApplicationRecommendationDocument : blBase
    {
        public blPermitApplicationRecommendationDocument(busPermitApplicationRecommendationDocument abusPermitApplicationRecommendationDocument) : base(abusPermitApplicationRecommendationDocument)
        {
            ibusPermitApplicationRecommendationDocument = abusPermitApplicationRecommendationDocument;
            iDLBase = new dlBase(abusPermitApplicationRecommendationDocument.idoBase);
        }

        [DataMember]
        public busPermitApplicationRecommendationDocument ibusPermitApplicationRecommendationDocument { get; private set; }

        public List<busPermitApplicationRecommendationDocument> DeletePermitApplicationRecommendationDocument()
        {
            List<busPermitApplicationRecommendationDocument> llstbusPermitApplicationRecommendationDocument = new List<busPermitApplicationRecommendationDocument>();
            try
            {
                if(ibusPermitApplicationRecommendationDocument != null && ibusPermitApplicationRecommendationDocument.idoBase != null && ibusPermitApplicationRecommendationDocument.idoBase.permit_application_recommendation_document_id > 0)
                {
                    Open();
                    HardDelete();
                    llstbusPermitApplicationRecommendationDocument = dlBase.Select<busPermitApplicationRecommendationDocument>(new string[] { "PERMIT_APPLICATION_RECOMMENDATION_ID" }, new string[] { "=" }, new object[] { ibusPermitApplicationRecommendationDocument.idoBase.permit_application_recommendation_id }).ToList();
                    if (llstbusPermitApplicationRecommendationDocument != null && llstbusPermitApplicationRecommendationDocument.Count > 0)
                    {
                        foreach(busPermitApplicationRecommendationDocument lbusPermitApplicationRecommendationDocument in llstbusPermitApplicationRecommendationDocument)
                        {
                            if (lbusPermitApplicationRecommendationDocument.idoBase.document_file_id > 0)
                            {
                                InternalServiceLogic lInternalServiceLogic = new InternalServiceLogic();
                                lbusPermitApplicationRecommendationDocument.ientDocumentFile = lInternalServiceLogic.OpenDocumentFile(lbusPermitApplicationRecommendationDocument.idoBase.document_file_id);

                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
            return llstbusPermitApplicationRecommendationDocument;
        }

        internal void SavePermitApplicationRecommendationDocument()
        {
            try
            {
                if (ibusPermitApplicationRecommendationDocument != null && ibusPermitApplicationRecommendationDocument.idoBase != null && ibusPermitApplicationRecommendationDocument.ientDocumentFile != null && !string.IsNullOrWhiteSpace(ibusPermitApplicationRecommendationDocument.ientDocumentFile.DocumentFileName))
                {
                    InternalServiceLogic lInternalServiceLogic = new InternalServiceLogic();
                    ibusPermitApplicationRecommendationDocument.ientDocumentFile = lInternalServiceLogic.SaveDocumentFile(ibusPermitApplicationRecommendationDocument.ientDocumentFile);
                    if (ibusPermitApplicationRecommendationDocument.ientDocumentFile != null && ibusPermitApplicationRecommendationDocument.ientDocumentFile.DocumentFileId > 0)
                    {
                        ibusPermitApplicationRecommendationDocument.idoBase.document_file_id = ibusPermitApplicationRecommendationDocument.ientDocumentFile.DocumentFileId;
                        Save();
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
