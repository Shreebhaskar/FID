using Galaxy.BaseObjects;
using Galaxy.Common;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    [ITGTable(TableName = "APP_EXEMPTION_CHANGE_REQUEST")]
    public class doExemptionChangeRequest : doBase
    {
        [DataMember]
        [ITGColumn(ColumnName = "EXEMPTION_CHANGE_REQUEST_ID", IsPrimary = true, IsIdentity = true)]
        public long exemption_change_request_id { get; set; }
        [DataMember]
        [ITGColumn(ColumnName = "EXEMPTION_CHANGE_REQUEST_NO")]
        public string exemption_change_request_no { get; set; }
        [DataMember]
        [ITGColumn(ColumnName = "REQUEST_BY")]
        public string request_by { get; set; }
        [DataMember]
        [ITGColumn(ColumnName = "REQUEST_DATE")]
        public DateTime? request_date { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "REQUEST_STATUS_ID")]
        public int request_status_id { get; set; }
        [DataMember]
        [ITGColumn(ColumnName = "REQUEST_STATUS_VALUE")]
        public string request_status_value { get; set; }
        [DataMember]
        [ITGColumn(ColumnName = "EXEMPTION_ID")]
        public long exemption_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PERMIT_APPLICATION_ID")]
        public long permit_application_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PASSPORT_NO")]
        public string passport_no { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "NATIOANLITY_ID")]
        public int natioanlity_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "NATIONALITY_VALUE")]
        public string nationality_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "ISSUED_DATE")]
        public DateTime? issued_date { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "VALID_FROM_DATE")]
        public DateTime? valid_from_date { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "VALID_TO_DATE")]
        public DateTime? valid_to_date { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "EXEMPTION_CATEGORY_ID")]
        public int exemption_category_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "EXEMPTION_CATEGORY_VALUE")]
        public string exemption_category_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "EXEMPTION_TYPE_ID")]
        public int exemption_type_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "EXEMPTION_TYPE_VALUE")]
        public string exemption_type_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "EXEMPTION_STATUS_ID")]
        public int exemption_status_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "EXEMPTION_STATUS_VALUE")]
        public string exemption_status_value { get; set; }
        [DataMember]
        [ITGColumn(ColumnName = "IBMS_EXEMPTION_REF_NO")]
        public string ibms_exemption_ref_no { get; set; }
        [DataMember]
        [ITGColumn(ColumnName = "IS_STATUS_UPDATED")]
        public string is_status_updated { get; set; }

        //Extra fields add based on IBMS requirement


        [DataMember]
        [ITGColumn(ColumnName = "PASSPORT_EXPIRY_DATE")]
        public DateTime? passport_expiry_date { get; set; }


        [DataMember]
        [ITGColumn(ColumnName = "FIRST_NAME")]
        public string first_name { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "LAST_NAME")]
        public string last_name { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "DATE_OF_BIRTH")]
        public DateTime? date_of_birth { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "GENDER_ID")]
        public int gender_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "GENDER_VALUE")]
        public string gender_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "APPLICATION_TYPE_ID")]
        public int application_type_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "APPLICATION_TYPE_VALUE")]
        public string application_type_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "EXEMPTION_CATEGORY")]
        public string exemption_category { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "LOCATION_CODE")]
        public string location_code { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "APPLICANT_TYPE_ID")]
        public int applicant_type_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "APPLICANT_TYPE_VALUE")]
        public string applicant_type_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "EXEMPTION_NUMBER")]
        public string exemption_number { get; set; }
        [DataMember]
        [ITGColumn(ColumnName = "SOURCE_PRIMARY_ID")]
        public long source_primary_id { get; set; }
        [DataMember]
        [ITGColumn(ColumnName = "PREVIOUS_EXEMPTION")]
        public string previous_exemption { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "COMMENTS")]
        public string comments { get; set; }
        [DataMember]
        [ITGColumn(ColumnName = "ORGANIZATION")]
        public string organization { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "EMPLOYED_AS")]
        public string employed_as { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "NO_OF_DAYS_VALID")]
        public long no_of_days_valid { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "IS_REMARK_TO_BE_IN_LETTER")]
        public string is_remark_to_be_in_letter { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "LETTER_REMARKS")]
        public string letter_remarks { get; set; }

    }
}
