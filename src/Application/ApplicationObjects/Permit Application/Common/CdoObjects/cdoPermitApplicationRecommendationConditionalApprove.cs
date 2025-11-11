using ApplicationConstants;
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
    public class cdoPermitApplicationRecommendationConditionalApprove : doPermitApplicationRecommendationConditionalApprove
    {
        public cdoPermitApplicationRecommendationConditionalApprove()
        {
            is_responded = MasterConstants.NoConst;
        }
    }
}
