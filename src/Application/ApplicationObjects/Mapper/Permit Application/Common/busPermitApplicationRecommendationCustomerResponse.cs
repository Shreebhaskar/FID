using ApplicationEntity;
using Galaxy.BaseObjects;
using Galaxy.Common;
 using System; 
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks; 

namespace ApplicationObjects
{
    public partial class busPermitApplicationRecommendationCustomerResponse
    {
        public void GetBus(entPermitApplicationRecommendationCustomerResponse aentPermitApplicationRecommendationCustomerResponse)
        {
            Mapper.GetBus(aentPermitApplicationRecommendationCustomerResponse, this.idoBase);


            this.ibusPermitApplicationRecommendationCustomerResponseDocument = new busPermitApplicationRecommendationCustomerResponseDocument();
            if (aentPermitApplicationRecommendationCustomerResponse.PentPermitApplicationRecommendationCustomerResponseDocument != null)
            {
                this.ibusPermitApplicationRecommendationCustomerResponseDocument.GetBus(aentPermitApplicationRecommendationCustomerResponse.PentPermitApplicationRecommendationCustomerResponseDocument);
            }

        }

        public entPermitApplicationRecommendationCustomerResponse GetProto()
        {
            entPermitApplicationRecommendationCustomerResponse lentPermitApplicationRecommendationCustomerResponse = new entPermitApplicationRecommendationCustomerResponse();
            Mapper.GetProto(this.idoBase, lentPermitApplicationRecommendationCustomerResponse);


            lentPermitApplicationRecommendationCustomerResponse.PentPermitApplicationRecommendationCustomerResponseDocument = new entPermitApplicationRecommendationCustomerResponseDocument();
            if (this.ibusPermitApplicationRecommendationCustomerResponseDocument != null)
            {
                lentPermitApplicationRecommendationCustomerResponse.PentPermitApplicationRecommendationCustomerResponseDocument = this.ibusPermitApplicationRecommendationCustomerResponseDocument.GetProto();
            }

            CommonMapper.SetMessages(this, lentPermitApplicationRecommendationCustomerResponse);
            return lentPermitApplicationRecommendationCustomerResponse;
        }
    }
} 
