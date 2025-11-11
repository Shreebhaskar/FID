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
    [ITGTable(TableName = "APP_PERMIT_APPLICATION_RECOMMENDATION_CHECK_LIST")]
    public class doPermitApplicationRecommendationCheckList : doBase
    {
        [DataMember]
        [ITGColumn(ColumnName = "PERMIT_APPLICATION_RECOMMENDATION_CHECK_LIST_ID", IsPrimary = true, IsIdentity = true)]
        public long permit_application_recommendation_check_list_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PERMIT_APPLICATION_RECOMMENDATION_ID")]
        public long permit_application_recommendation_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "CHECK_LIST_ID")]
        public int check_list_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "CHECK_LIST_VALUE")]
        public string check_list_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "IS_CHECKED")]
        public string is_checked { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "REFERENCE_ID")]
        public long reference_id { get; set; }

    }
}
