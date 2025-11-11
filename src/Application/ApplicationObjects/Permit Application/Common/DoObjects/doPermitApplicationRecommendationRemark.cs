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
    [ITGTable(TableName = "APP_PERMIT_APPLICATION_RECOMMENDATION_REMARK")]
    public class doPermitApplicationRecommendationRemark : doBase
    {
        [DataMember]
        [ITGColumn(ColumnName = "PERMIT_APPLICATION_RECOMMENDATION_REMARK_ID", IsPrimary = true, IsIdentity = true)]
        public long permit_application_recommendation_remark_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PERMIT_APPLICATION_RECOMMENDATION_ID")]
        public long permit_application_recommendation_id  { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "REMARK_ID")]
        public int remark_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "REMARK_VALUE")]
        public string remark_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "IS_CHECKED")]
        public string is_checked { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "REFERENCE_ID")]
        public long reference_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "OTHER_REMARKS")]
        public string other_remarks { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "IS_REMARKS_ON_CHANGE_IN_DETAILS")]
        public string is_remarks_on_change_in_details { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PERMIT_CHANGE_REQUEST_ID")]
        public long permit_change_request_id { get; set; }
    }
}
