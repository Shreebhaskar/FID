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
    [ITGTable(TableName = "APP_PERMIT_APPLICATION_RECOMMENDATION_INTERVIEW_SCHEDULE")]
    public class doPermitApplicationRecommendationInterviewSchedule : doBase
    {
        [DataMember]
        [ITGColumn(ColumnName = "PERMIT_APPLICATION_RECOMMENDATION_INTERVIEW_SCHEDULE_ID", IsPrimary = true, IsIdentity = true)]
        public long permit_application_recommendation_interview_schedule_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PERMIT_APPLICATION_RECOMMENDATION_ID")]
        public long permit_application_recommendation_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "CUSTOMER_RESPONSE")]
        public string customer_response { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "COMMENTS_FOR_INTERVIEW_SCHEDULE")]
        public string comments_for_interview_schedule { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "IS_RESPONDED")]
        public string is_responded { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "INTERVIEW_SCHEDULE_DATE")]
        public DateTime? interview_schedule_date { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "RESPONSE_DATE")]
        public DateTime? response_date { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "RESPONSE_TILL_DATE")]
        public DateTime? response_till_date { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "INTERVIEW_SLOT_ID")]
        public long interview_slot_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "INTERVIEW_SLOT_VALUE")]
        public string interview_slot_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "IS_RESCHEDULE")]
        public string is_reschedule { get; set; }


    }
}
