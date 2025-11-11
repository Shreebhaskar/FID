using Galaxy.BaseObjects;
using Galaxy.Common;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    [ITGTable(TableName = "APP_CITIZENSHIP_APPLICATION_PRIMARY_APPLICANT_RENUNCIATION_DETAILS")]
    public class doCitizenshipApplicationPrimaryApplicantRenunciationDetails : doBase
    {
        [DataMember]
        [ITGColumn(ColumnName = "CITIZENSHIP_APPLICATION_PRIMARY_APPLICANT_RENUNCIATION_DETAILS_ID", IsPrimary = true, IsIdentity = true)]
        public long citizenship_application_primary_applicant_renunciation_details_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "CITIZENSHIP_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID")]
        public long citizenship_application_primary_applicant_detail_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "REASON_OF_RENUNCIATION_OF_FIJI_CITIZENSHIP_STATUS")]
        public string reason_of_renunciation_of_fiji_citizenship_status { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "NEW_COUNTRY_OF_CITIZENSHIP_ID")]
        public int new_country_of_citizenship_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "NEW_COUNTRY_OF_CITIZENSHIP_VALUE")]
        public string new_country_of_citizenship_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "DETAILS_OF_NEW_COUNTRY_PASSPORT_DETAILS")]
        public string details_of_new_country_passport_details { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PASSPORT_NO")]
        public string passport_no { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "ISSUED_DATE")]
        public DateTime? issued_date { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "EXPIRY_DATE")]
        public DateTime? expiry_date { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PLACE_OF_ISSUE")]
        public string place_of_issue { get; set; }

    }
}
