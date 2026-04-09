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
    [ITGTable(TableName = "APP_PERMIT_APPLICATION_RECOMMENDATION")]
    public class doPermitApplicationRecommendation : doBase
    {
        [DataMember]
        [ITGColumn(ColumnName = "PERMIT_APPLICATION_RECOMMENDATION_ID", IsPrimary = true, IsIdentity = true)]
        public long permit_application_recommendation_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PERMIT_APPLICATION_ID")]
        public long permit_application_id { get; set; }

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

        [DataMember]
        [ITGColumn(ColumnName = "RECOMMENDED_FOR_ID")]
        public int recommended_for_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "RECOMMENDED_FOR_VALUE")]
        public string recommended_for_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "START_DATE")]
        public DateTime? start_date { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "END_DATE")]
        public DateTime? end_date { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "TILL_DATE")]
        public DateTime? till_date { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "NUMBER_OF_YEARS")]
        public int number_of_years { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "NUMBER_OF_MONTHS")]
        public int number_of_months { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "NUMBER_OF_DAYS")]
        public int number_of_days { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PARENT_RECOMMENDATION_ID")]
        public int parent_recommendation_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PARENT_RECOMMENDATION_VALUE")]
        public string parent_recommendation_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PERMIT_VALIDITY_TYPE_VALUE")]
        public string permit_validity_type_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PERMIT_VALIDITY_TYPE_ID")]
        public int permit_validity_type_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "IS_RECOMMENDATION_COMPLETED")]
        public string is_recommendation_completed { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "APPROVED_FROM_DATE")]
        public DateTime? approved_from_date { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "APPROVED_TO_DATE")]
        public DateTime? approved_to_date { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "IS_REMARK_TO_BE_IN_LETTER")]
        public string is_remark_to_be_in_letter { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "CANCEL_COMMENTS")]
        public string cancel_comments { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "CONTROVERSIAL_LIST_START_DATE")]
        public DateTime? controversial_list_banned_start_date { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "CONTROVERSIAL_LIST_END_DATE")]
        public DateTime? controversial_list_banned_end_date { get; set; }


        [DataMember]
        [ITGColumn(ColumnName = "VISA_VALID_DURATION")]
        public string visa_valid_duration { get; set; }


        [DataMember]
        [ITGColumn(ColumnName = "LETTER_REMARKS")]
        public string letter_remarks { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "IS_BANNED_PERMANENTLY")]
        public string is_banned_permanently { get; set; }
    }
}
