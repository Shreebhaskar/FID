using Galaxy.BaseObjects;
using Galaxy.Common;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    [ITGTable(TableName = "APP_VISITORS_VISA_APPLICATION_PRIMARY_APPLICANT_PREVIOUS_TRAVEL_DETAIL")]
    public class doVisitorsVisaApplicationPrimaryApplicantPreviousTravelDetail : doBase
    {
        [DataMember]
        [ITGColumn(ColumnName = "VISITORS_VISA_APPLICATION_PRIMARY_APPLICANT_PREVIOUS_TRAVEL_DETAIL_ID", IsPrimary = true, IsIdentity = true)]
        public long visitors_visa_application_primary_applicant_previous_travel_detail_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "VISITORS_VISA_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID")]
        public long visitors_visa_application_primary_applicant_detail_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "FULL_NAME")]
        public string full_name { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "DEPENDENT_NAME")]
        public string dependent_name { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "DATE_OF_APPLICATION")]
        public DateTime? date_of_application { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PLACE_OF_APPLICATION")]
        public string place_of_application { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "RESULT_OF_APPLICATION_ID")]
        public int result_of_application_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "RESULT_OF_APPLICATION_VALUE")]
        public string result_of_application_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "VISA_NO_OR_PERMIT_NO")]
        public string visa_no_or_permit_no { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "REFERENCE_ID")]
        public long reference_id { get; set; }

    }
}
