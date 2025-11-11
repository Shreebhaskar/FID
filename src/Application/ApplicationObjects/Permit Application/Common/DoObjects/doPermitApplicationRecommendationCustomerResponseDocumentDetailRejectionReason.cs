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
    [ITGTable(TableName = "APP_PERMIT_APPLICATION_RECOMMENDATION_CUSTOMER_RESPONSE_DOCUMENT_DETAIL_REJECTION_REASON")]
    public class doPermitApplicationRecommendationCustomerResponseDocumentDetailRejectionReason : doBase
    {
        [DataMember]
        [ITGColumn(ColumnName = "PERMIT_APPLICATION_RECOMMENDATION_CUSTOMER_RESPONSE_DOCUMENT_DETAIL_REJECTION_REASON_ID", IsPrimary = true, IsIdentity = true)]
        public long permit_application_recommendation_customer_response_document_detail_rejection_reason_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PERMIT_APPLICATION_RECOMMENDATION_CUSTOMER_RESPONSE_DOCUMENT_DETAIL_ID")]
        public long permit_application_recommendation_customer_response_document_detail_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "REASON_ID")]
        public int reason_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "REASON_VALUE")]
        public string reason_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "IS_CHECKED")]
        public string is_checked { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "OTHER_REASON")]
        public string other_reason { get; set; }

    }
}
