using Galaxy.BaseObjects;
using Galaxy.Common;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    [ITGTable(TableName = "APP_IMMIGRATION_SEARCH_APPLICATION")]
   public class doImmigrationSearchApplication : doBase 
     { 
        [DataMember] 
        [ITGColumn(ColumnName = "IMMIGRATION_SEARCH_APPLICATION_ID", IsPrimary = true, IsIdentity = true)]
        public long immigration_search_application_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "PERMIT_APPLICATION_ID")]
        public long permit_application_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "CURRENTLY_OUTSIDE_OF_FIJI")]
        public string currently_outside_of_fiji  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "INDENTED_ARRAIVAL_DATE")]
        public DateTime? indented_arraival_date  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "IS_INCLUDING_DEPENDENT")]
        public string is_including_dependent  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "APPLYING_PERIOD")]
        public string applying_period  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "INDUSTRY_TYPE_QUESTIONER")]
        public string industry_type_questioner  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "SKILL_SET_TYPE_VALUE")]
        public string skill_set_type_value  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "OLD_VALUE")]
        public string old_value  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "COMMENTS")]
        public string comments  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "IS_ADDITIONAL_INFO_INCLUDE")]
        public string is_additional_info_include  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "IMMIGRATION_SEARCH_TYPE_ID")]
        public int immigration_search_type_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "IMMIGRATION_SEARCH_TYPE_VALUE")]
        public string immigration_search_type_value  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "IMMIGRATION_SEARCH_OTHER_TYPE_ID")]
        public int immigration_search_other_type_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "IMMIGRATION_SEARCH_OTHER_TYPE_VALUE")]
        public string immigration_search_other_type_value  {get;set;}

        [DataMember]
        [ITGColumn(ColumnName = "TRAVEL_BAN_FROM_DATE")]
        public DateTime? travel_ban_from_date { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "TRAVEL_BAN_TO_DATE")]
        public DateTime? travel_ban_to_date { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "IS_TRAVEL_BAN_FOR_APPLICANT")]
        public string is_travel_ban_for_applicant { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "EXEMPTION_BY_DESENT_QUALIFY_ID")]
        public int exemption_by_desent_qualify_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "EXEMPTION_BY_DESENT_QUALIFY_VALUE")]
        public string exemption_by_desent_qualify_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "TRAVEL_BAN_NOTES")]
        public string travel_ban_notes { get; set; }


        [DataMember]
        [ITGColumn(ColumnName = "TOTAL_NO_OF_DAYS_STAYED_IN_FIJI")]
        public int total_no_of_days_stayed_in_fiji { get; set; }


        [DataMember]
        [ITGColumn(ColumnName = "TOTAL_NO_OF_YEARS")]
        public int total_no_of_years { get; set; }


        [DataMember]
        [ITGColumn(ColumnName = "TOTAL_NO_OF_MONTHS")]
        public int total_no_of_months { get; set; }


        [DataMember]
        [ITGColumn(ColumnName = "TOTAL_NO_OF_WEEKS")]
        public int total_no_of_weeks { get; set; }


        [DataMember]
        [ITGColumn(ColumnName = "TOTAL_NO_OF_DAYS")]
        public int total_no_of_days { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "HAS_ACQUIRED_FIJI_CITIZENSHIP")]
        public string has_acquired_fiji_citizenship { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PERMIT_FROM_DATE")]
        public DateTime? Permit_from_date { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PERMIT_TO_DATE")]
        public DateTime? Permit_to_date { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "FIJI_CITIZENSHIP_ISSUED_DATE")]
        public DateTime? fiji_citizenship_issued_date { get; set; }


        [DataMember]
        [ITGColumn(ColumnName = "FIJI_CITIZENSHIP_NO")]
        public string fiji_citizenship_no { get; set; }



        [DataMember]
        [ITGColumn(ColumnName = "CALCULATED_DATE")]
        public DateTime? calculated_date { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "DUAL_CITIZENSHIP_TYPE_ID")]
        public int dual_citizenship_type_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "DUAL_CITIZENSHIP_TYPE_VALUE")]
        public string dual_citizenship_type_value { get; set; }


        [DataMember]
        [ITGColumn(ColumnName = "CONFIRMATION_OF_CITIZENSHIP_BRN_NO")]
        public string confirmation_of_citizenship_brn_no { get; set; }


        [DataMember]
        [ITGColumn(ColumnName = "PERMIT_OR_EXEMPTION_NO")]
        public string permit_or_exemption_no { get; set; }


        [DataMember]
        [ITGColumn(ColumnName = "PERMIT_OR_EXEMPTION_EXPIRY_DATE")]
        public DateTime? permit_or_exemption_expiry_date { get; set; }


        [DataMember]
        [ITGColumn(ColumnName = "INDIAN_PASSPORT_NO")]
        public string indian_passport_no { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "SOURCE_OF_FIJI_CITIZENSHIP_ID")]
        public int source_of_fiji_citizenship_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "SOURCE_OF_FIJI_CITIZENSHIP_VALUE")]
        public string source_of_fiji_citizenship_value { get; set; }
    }
} 
