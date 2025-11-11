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
    public class cdoPermitApplicationRecommendationCustomerResponseDocumentDetail : doPermitApplicationRecommendationCustomerResponseDocumentDetail
    {
        public cdoPermitApplicationRecommendationCustomerResponseDocumentDetail()
        {
            document_status_id = PermitApplicationConstants.PermitApplication.document_status_id;
        }

        [DataMember]
        public string changed_by_full_name { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string document_status_description { get; set; }
    }
}
