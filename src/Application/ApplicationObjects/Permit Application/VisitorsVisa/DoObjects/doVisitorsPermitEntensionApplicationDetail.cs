using Galaxy.BaseObjects;
using Galaxy.Common;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    [ITGTable(TableName = "APP_VISITORS_PERMIT_ENTENSION_APPLICATION_DETAIL")]
    public class doVisitorsPermitEntensionApplicationDetail : doBase
    {
        [DataMember]
        [ITGColumn(ColumnName = "VISITORS_PERMIT_ENTENSION_APPLICATION_DETAIL_ID", IsPrimary = true, IsIdentity = true)]
        public long visitors_permit_entension_application_detail_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "VISITORS_VISA_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID")]
        public long visitors_visa_application_primary_applicant_detail_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "DATE_OF_ARRIVED_IN_FIJI")]
        public DateTime? date_of_arrived_in_fiji { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "EXISTING_VISITORS_VISA_APPLICATION_NO")]
        public long existing_visitors_visa_application_no { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "EXPIRY_DATE_OF_EXISITING_VISITORS_VISA")]
        public DateTime? expiry_date_of_exisiting_visitors_visa { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "DATE_OF_DEPARTURE")]
        public DateTime? date_of_departure { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "REASON_OF_EXTENSION_ID")]
        public int reason_of_extension_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "REASON_OF_EXTENSION_VALUE")]
        public string reason_of_extension_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "DESTINATION_COUNTRY_AFTER_LEAVING_FIJI_ID")]
        public int destination_country_after_leaving_fiji_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "DESTINATION_COUNTRY_AFTER_LEAVING_FIJI_VALUE")]
        public string destination_country_after_leaving_fiji_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "EXPIRATION_DATE_OF_FLIGHT_TICKET")]
        public DateTime? expiration_date_of_flight_ticket { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "REFERENCE_ID")]
        public long reference_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "IS_NEXT_DESTINATION_COUNTRY_IS_EXEMPTED")]
        public string is_next_destination_country_is_exempted { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "DETAILS_OF_ONWORD_OR_RETURN_TICKET_NO")]
        public string details_of_onword_or_return_ticket_no { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "IS_VISA_OR_PERMIT_FOR_NEXT_DESTINATION")]
        public string is_visa_or_permit_for_next_destination { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "EXISTING_PERMIT_NO")]
        public string existing_permit_no { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "OTHER_REASON_OF_EXTENSION")]
        public string other_reason_of_extension { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "DURATION_OF_STAY")]
        public long duration_of_stay { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "DURATION_OF_STAY_ID")]
        public int duration_of_stay_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "DURATION_OF_STAY_VALUE")]
        public string duration_of_stay_value { get; set; }


    }
}
