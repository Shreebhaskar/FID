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
    public partial class busPermitApplicationRecommendationConditionalApproveReason : busBase
    {
        public busPermitApplicationRecommendationConditionalApproveReason()
        {
            idoBase = new cdoPermitApplicationRecommendationConditionalApproveReason();
        }

        [DataMember]
        public cdoPermitApplicationRecommendationConditionalApproveReason idoBase { get; set; }
    }
}
