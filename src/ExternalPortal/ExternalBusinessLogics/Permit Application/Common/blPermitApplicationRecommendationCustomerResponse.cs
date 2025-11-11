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
    public class blPermitApplicationRecommendationCustomerResponse : blBase
    {
        public blPermitApplicationRecommendationCustomerResponse(busPermitApplicationRecommendationCustomerResponse abusPermitApplicationRecommendationCustomerResponse) : base(abusPermitApplicationRecommendationCustomerResponse)
        {
            ibusPermitApplicationRecommendationCustomerResponse = abusPermitApplicationRecommendationCustomerResponse;
            iDLBase = new dlBase(abusPermitApplicationRecommendationCustomerResponse.idoBase);
        }

        [DataMember]
        public busPermitApplicationRecommendationCustomerResponse ibusPermitApplicationRecommendationCustomerResponse { get; private set; }


        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }

        internal void SaveCustomerResponse()
        {
            try
            {
                if (ibusPermitApplicationRecommendationCustomerResponse != null && ibusPermitApplicationRecommendationCustomerResponse.idoBase != null)
                {
                    Save();

                    if (ibusPermitApplicationRecommendationCustomerResponse != null && ibusPermitApplicationRecommendationCustomerResponse.idoBase.permit_application_recommendation_customer_response_id > 0)
                    {
                        if (ibusPermitApplicationRecommendationCustomerResponse != null && ibusPermitApplicationRecommendationCustomerResponse.ibusPermitApplicationRecommendationCustomerResponseDocument != null && ibusPermitApplicationRecommendationCustomerResponse.ibusPermitApplicationRecommendationCustomerResponseDocument.idoBase != null)
                        {
                            ibusPermitApplicationRecommendationCustomerResponse.ibusPermitApplicationRecommendationCustomerResponseDocument.idoBase.permit_application_recommendation_customer_response_id = ibusPermitApplicationRecommendationCustomerResponse.idoBase.permit_application_recommendation_customer_response_id;


                            blPermitApplicationRecommendationCustomerResponseDocument lblPermitApplicationRecommendationCustomerResponseDocument = new blPermitApplicationRecommendationCustomerResponseDocument(ibusPermitApplicationRecommendationCustomerResponse.ibusPermitApplicationRecommendationCustomerResponseDocument);

                            lblPermitApplicationRecommendationCustomerResponseDocument.saveCustomerResponseDocument();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
