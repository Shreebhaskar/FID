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
    [ITGTable(TableName = "APP_APPEAL_APPLICATION_RECOMMENDATION")]
    public class doAppealApplicationRecommendation : doBase
    {
        [DataMember]
        [ITGColumn(ColumnName = "APPEAL_APPLICATION_RECOMMENDATION_ID", IsPrimary = true, IsIdentity = true)]
        public long appeal_application_recommendation_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "APPEAL_APPLICATION_ID")]
        public long appeal_application_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "COMMENTS")]
        public string comments { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "STAGE_ID")]
        public int stage_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "STAGE_VALUE")]
        public string stage_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "STATUS_ID")]
        public int status_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "STATUS_VALUE")]
        public string status_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "CURRENT_ACTION_ID")]
        public int current_action_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "CURRENT_ACTION_VALUE")]
        public string current_action_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "CURRENT_OFFICER")]
        public string current_officer { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "RECOMMENDATION_ID")]
        public int recommendation_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "RECOMMENDATION_VALUE")]
        public string recommendation_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "NEXT_ACTION_ID")]
        public int next_action_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "NEXT_ACTION_VALUE")]
        public string next_action_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "NEXT_OFFICER")]
        public string next_officer { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "ENTERED_BY")]
        public string entered_by { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "ENTERED_DATE")]
        public DateTime? entered_date { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "REFERENCE_ID")]
        public long reference_id { get; set; }

    }
} 
