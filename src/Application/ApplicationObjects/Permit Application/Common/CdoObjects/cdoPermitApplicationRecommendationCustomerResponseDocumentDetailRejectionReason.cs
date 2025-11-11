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
    public class cdoPermitApplicationRecommendationCustomerResponseDocumentDetailRejectionReason : doPermitApplicationRecommendationCustomerResponseDocumentDetailRejectionReason
    {
        public cdoPermitApplicationRecommendationCustomerResponseDocumentDetailRejectionReason()
        {
            reason_id = PermitApplicationConstants.PermitApplication.document_rejection_reason_id;
            is_checked = MasterConstants.NoConst;
        }

        [DataMember]
        [ITGConfigValueDescription]
        public string reason_description { get; set; }
    }
}
