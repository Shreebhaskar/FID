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
    [ITGTable(TableName = "APP_PERMIT_APPLICATION_RECOMMENDATION_ONHOLD_REASON")]
    public class doPermitApplicationRecommendationOnholdReason : doBase
    {
        [DataMember]
        [ITGColumn(ColumnName = "PERMIT_APPLICATION_RECOMMENDATION_ONHOLD_REASON_ID", IsPrimary = true, IsIdentity = true)]
        public long permit_application_recommendation_onhold_reason_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PERMIT_APPLICATION_RECOMMENDATION_ONHOLD_ID")]
        public long permit_application_recommendation_onhold_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "ONHOLD_REASON_ID")]
        public int onhold_reason_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "ONHOLD_REASON_VALUE")]
        public string onhold_reason_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "IS_CHECKED")]
        public string is_checked { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "OTHER_REASON")]
        public string other_reason { get; set; }

    }
}
