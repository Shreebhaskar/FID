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
    public partial class busPermitApplicationRecommendationConditionalApprove : busBase
    {
        public busPermitApplicationRecommendationConditionalApprove()
        {
            idoBase = new cdoPermitApplicationRecommendationConditionalApprove();
            ibusPermitApplicationRecommendationCustomerResponse = new busPermitApplicationRecommendationCustomerResponse();
        }

        [DataMember]
        public cdoPermitApplicationRecommendationConditionalApprove idoBase { get; set; }

        [DataMember]
        public busPermitApplicationRecommendationCustomerResponse ibusPermitApplicationRecommendationCustomerResponse { get; set; }

    }
}
