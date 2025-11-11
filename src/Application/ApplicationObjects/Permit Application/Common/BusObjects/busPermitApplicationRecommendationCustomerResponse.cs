using Galaxy.BaseObjects;
using Galaxy.Common;
 using System; 
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks; 

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public partial class busPermitApplicationRecommendationCustomerResponse : busBase
    {
        public busPermitApplicationRecommendationCustomerResponse()
        {
            idoBase = new cdoPermitApplicationRecommendationCustomerResponse();
            ibusPermitApplicationRecommendationCustomerResponseDocument = new busPermitApplicationRecommendationCustomerResponseDocument();
        }

        [DataMember]
        public cdoPermitApplicationRecommendationCustomerResponse idoBase { get; set; }


        [DataMember]
        public busPermitApplicationRecommendationCustomerResponseDocument ibusPermitApplicationRecommendationCustomerResponseDocument { get; set; }
    }
} 
