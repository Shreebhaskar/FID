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

    public partial class busPermitApplicationRecommendationCustomerResponseDocumentDetailRejectionReason : busBase
    {
        public busPermitApplicationRecommendationCustomerResponseDocumentDetailRejectionReason()
        {
            idoBase = new cdoPermitApplicationRecommendationCustomerResponseDocumentDetailRejectionReason();
        }

        [DataMember]
        public cdoPermitApplicationRecommendationCustomerResponseDocumentDetailRejectionReason idoBase { get; set; }
    }
}
