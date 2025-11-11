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
    public partial class busPermitApplicationRecommendationOnhold : busBase
    {
        public busPermitApplicationRecommendationOnhold()
        {
            idoBase = new cdoPermitApplicationRecommendationOnhold();
            ibusPermitApplicationRecommendationCustomerResponse = new busPermitApplicationRecommendationCustomerResponse();
            ilstbusPermitApplicationRecommendationOnholdReason = new List<busPermitApplicationRecommendationOnholdReason>();
        }

        [DataMember]
        public cdoPermitApplicationRecommendationOnhold idoBase { get; set; }

        [DataMember]
        public busPermitApplicationRecommendationCustomerResponse ibusPermitApplicationRecommendationCustomerResponse { get; set; }

        [DataMember]
        public List<busPermitApplicationRecommendationOnholdReason> ilstbusPermitApplicationRecommendationOnholdReason { get; set; }
    }
}
