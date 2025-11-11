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
    [ITGTable(TableName = "APP_PERMIT_APPLICATION_RECOMMENDATION_CONDITIONAL_APPROVE")]
    public class doPermitApplicationRecommendationConditionalApprove : doBase
    {
        [DataMember]
        [ITGColumn(ColumnName = "PERMIT_APPLICATION_RECOMMENDATION_CONDITIONAL_APPROVE_ID", IsPrimary = true, IsIdentity = true)]
        public long permit_application_recommendation_conditional_approve_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PERMIT_APPLICATION_RECOMMENDATION_ID")]
        public long permit_application_recommendation_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "REASON_FOR_CONDITIONAL_APPROVE")]
        public string reason_for_conditional_approve { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "IS_RESPONDED")]
        public string is_responded { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "CONDITIONAL_APPROVE_DATE")]
        public DateTime? conditional_approve_date { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "RESPONSE_DATE")]
        public DateTime? response_date { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "REFERENCE_ID")]
        public long reference_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "CONDITIONAL_APPROVED_TILL_DATE")]
        public DateTime? conditional_approved_till_date { get; set; }

    }
}
