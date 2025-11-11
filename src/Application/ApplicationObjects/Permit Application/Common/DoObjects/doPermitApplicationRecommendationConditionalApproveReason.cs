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
    [ITGTable(TableName = "APP_PERMIT_APPLICATION_RECOMMENDATION_CONDITIONAL_APPROVE_REASON")]
    public class doPermitApplicationRecommendationConditionalApproveReason : doBase
    {
        [DataMember]
        [ITGColumn(ColumnName = "PERMIT_APPLICATION_RECOMMENDATION_CONDITIONAL_APPROVE_REASON_ID", IsPrimary = true, IsIdentity = true)]
        public long permit_application_recommendation_conditional_approve_reason_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PERMIT_APPLICATION_RECOMMENDATION_CONDITIONAL_APPROVE_ID")]
        public long permit_application_recommendation_conditional_approve_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "CONDITIONAL_APPROVE_REASON_ID")]
        public int conditional_approve_reason_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "CONDITIONAL_APPROVE_REASON_VALUE")]
        public string conditional_approve_reason_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "IS_CHECKED")]
        public string is_checked { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "OTHER_REASON")]
        public string other_reason { get; set; }

    }
}
