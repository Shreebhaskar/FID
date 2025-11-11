using AdminUtility;
using ApplicationConstants;
using ApplicationEntity;
using ApplicationObjects;
using ApplicationServiceUtility;
using ApplicationUtility;
using ExternalBusinessLogics.Permit_Application.Work_Permit_Application;
using ExternalServiceLogics;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using Galaxy.DBUtility;
using Galaxy.Workflow.Runtime;
using Galaxy.Workflow.Template;
using ITGAdminServiceContract;
using Master.Entity;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.Http.Headers;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using static ApplicationConstants.EmployerConstants;

namespace ExternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blPermitApplicationRecommendationCustomerResponseDocument : blBase
    {
        public blPermitApplicationRecommendationCustomerResponseDocument(busPermitApplicationRecommendationCustomerResponseDocument abusPermitApplicationRecommendationCustomerResponseDocument) : base(abusPermitApplicationRecommendationCustomerResponseDocument)
        {
            ibusPermitApplicationRecommendationCustomerResponseDocument = abusPermitApplicationRecommendationCustomerResponseDocument;
            iDLBase = new dlBase(abusPermitApplicationRecommendationCustomerResponseDocument.idoBase);
        }

        [DataMember]
        public busPermitApplicationRecommendationCustomerResponseDocument ibusPermitApplicationRecommendationCustomerResponseDocument { get; private set; }



        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }
        public void saveCustomerResponseDocument()
        {
            try
            {
                if (ibusPermitApplicationRecommendationCustomerResponseDocument != null && ibusPermitApplicationRecommendationCustomerResponseDocument.idoBase != null)
                {
                    ibusPermitApplicationRecommendationCustomerResponseDocument.idoBase.document_type_value = "SUPRT";
                    Save();
                    if (ibusPermitApplicationRecommendationCustomerResponseDocument.lstbusPermitApplicationRecommendationCustomerResponseDocumentDetail != null && ibusPermitApplicationRecommendationCustomerResponseDocument.lstbusPermitApplicationRecommendationCustomerResponseDocumentDetail.Count > 0)
                    {
                        foreach (busPermitApplicationRecommendationCustomerResponseDocumentDetail obj in ibusPermitApplicationRecommendationCustomerResponseDocument.lstbusPermitApplicationRecommendationCustomerResponseDocumentDetail)
                        {
                            obj.idoBase.permit_application_recommendation_customer_response_document_id = ibusPermitApplicationRecommendationCustomerResponseDocument.idoBase.permit_application_recommendation_customer_response_document_id;
                            blPermitApplicationRecommendationCustomerResponseDocumentDetail lblPermitApplicationRecommendationCustomerResponseDocumentDetail = new blPermitApplicationRecommendationCustomerResponseDocumentDetail(obj);
                            lblPermitApplicationRecommendationCustomerResponseDocumentDetail.SaveCustomerResponseDocumentsDetail();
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
