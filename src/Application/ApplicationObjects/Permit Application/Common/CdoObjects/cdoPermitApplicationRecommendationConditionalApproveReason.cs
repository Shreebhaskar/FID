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
    public class cdoPermitApplicationRecommendationConditionalApproveReason : doPermitApplicationRecommendationConditionalApproveReason
    {
        public cdoPermitApplicationRecommendationConditionalApproveReason()
        {
            conditional_approve_reason_id = PermitApplicationConstants.PermitApplication.onhold_reason_id;
            is_checked = MasterConstants.NoConst;
        }

        [DataMember]
        [ITGConfigValueDescription]
        public string conditional_approve_reason_description { get; set; }
    }
}
