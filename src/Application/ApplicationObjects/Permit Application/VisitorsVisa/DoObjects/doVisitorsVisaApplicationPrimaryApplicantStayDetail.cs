using Galaxy.BaseObjects;
using Galaxy.Common;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    [ITGTable(TableName = "APP_VISITORS_VISA_APPLICATION_PRIMARY_APPLICANT_STAY_DETAIL")]
   public class doVisitorsVisaApplicationPrimaryApplicantStayDetail : doBase 
     { 
        [DataMember] 
        [ITGColumn(ColumnName = "VISITORS_VISA_APPLICATION_PRIMARY_APPLICANT_STAY_DETAIL_ID", IsPrimary = true, IsIdentity = true)]
        public long visitors_visa_application_primary_applicant_stay_detail_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "VISITORS_VISA_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID")]
        public long visitors_visa_application_primary_applicant_detail_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "STAY_ADDRESS_ID")]
        public long stay_address_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "DATE_OF_ARRIVAL_IN_FIJI")]
        public DateTime?  date_of_arrival_in_fiji  { get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "DURATION_OF_STAY")]
        public string duration_of_stay  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "SOURCE_OF_FINANCIAL_SUPPORT_ID")]
        public int source_of_financial_support_id { get;set;}

        [DataMember]
        [ITGColumn(ColumnName = "SOURCE_OF_FINANCIAL_SUPPORT_VALUE")]
        public string source_of_financial_support_value { get; set; }

        [DataMember] 
        [ITGColumn(ColumnName = "ARRIVAL_FROM_ID")]
        public int arrival_from_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "ARRIVAL_FROM_VALUE")]
        public string arrival_from_value  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "NEXT_COUNTRY_TO_VISIT_ID")]
        public int next_country_to_visit_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "NEXT_COUNTRY_TO_VISIT_VALUE")]
        public string next_country_to_visit_value  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "REFERENCE_ID")]
        public long reference_id  {get;set;}

        [DataMember]
        [ITGColumn(ColumnName = "DURATION_OF_STAY_ID")]
        public int duration_of_stay_id { get; set; }


        [DataMember]
        [ITGColumn(ColumnName = "DURATION_OF_STAY_VALUE")]
        public string duration_of_stay_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "IS_VISA_OR_PERMIT_FOR_NEXT_DESTINATION")]
        public string is_visa_or_permit_for_next_destination { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "IS_NEXT_DESTINATION_IS_EXEMPTED")]
        public string is_next_destination_is_exempted { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "DETAILS_OF_ONWARD_AND_RETURN_TICKET")]
        public string details_of_onward_and_return_ticket { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "IS_APPLIED_FOR_PERMIT_BEFORE")]
        public string is_applied_for_permit_before { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "STAY_TYPE_IN_FIJI_ID")]
        public int stay_type_in_fiji_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "STAY_TYPE_IN_FIJI_VALUE")]
        public string stay_type_in_fiji_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "OTHER_STAY_TYPE_IN_FIJI")]
        public string other_stay_type_in_fiji { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "DURATION_OF_STAY_IN_TIME")]
        public DateTime? duration_of_stay_in_time { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "ACCOMMODATION")]
        public string accommodation { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "ARE_PLANNED_TO_STAY_IN_FIJI")]
        public string are_planned_to_stay_in_fiji { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "HOTEL_NAME")]
        public string hotel_name { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "OTHER_SOURCE_OF_FINANCIAL_SUPPORT")]
        public string other_source_of_financial_support { get; set; }




    } 
} 
