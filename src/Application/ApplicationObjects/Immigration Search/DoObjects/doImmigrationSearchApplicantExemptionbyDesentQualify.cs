using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using Galaxy.BaseObjects;
using Galaxy.Common;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    [ITGTable(TableName = "APP_IMMIGRATION_SEARCH_APPLICANT_EXEMPTION_BY_DESENT_QUALIFY")]
    public class doImmigrationSearchApplicantExemptionbyDesentQualify : doBase
    {
        [DataMember]
        [ITGColumn(ColumnName = "IMMIGRATION_SEARCH_APPLICANT_EXEMPTION_BY_DESENT_QUALIFY_ID")]
        public long immigration_search_applicant_exemption_by_desent_qualify_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "IMMIGRATION_SEARCH_APPLICATION_ID")]
        public long immigration_search_application_id { get; set; }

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


        [DataMember]
        [ITGColumn(ColumnName = "PERMIT_APPLICATION_RECOMMENDATION_ID")]
        public long permit_application_recommendation_id { get; set; }
    }
}
