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
    [ITGTable(TableName = "APP_PERMIT_APPLICATION_RECOMMENDATION_ONHOLD")]
    public class doPermitApplicationRecommendationOnhold : doBase
    {
        [DataMember]
        [ITGColumn(ColumnName = "PERMIT_APPLICATION_RECOMMENDATION_ONHOLD_ID", IsPrimary = true, IsIdentity = true)]
        public long permit_application_recommendation_onhold_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PERMIT_APPLICATION_RECOMMENDATION_ID")]
        public long permit_application_recommendation_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "REASON_FOR_ONHOLD")]
        public string reason_for_onhold { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "IS_RESPONDED")]
        public string is_responded { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "ONHOLD_DATE")]
        public DateTime? onhold_date { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "RESPONSE_DATE")]
        public DateTime? response_date { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "REFERENCE_ID")]
        public long reference_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "ONHOLD_RESPONSE_TILL_DATE")]
        public DateTime? onhold_response_till_date { get; set; }

    }
}
