using Galaxy.BaseObjects;
using Galaxy.Common;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    [ITGTable(TableName = "APP_PI_UPLIFT_APPLICATION")]
   public class doPiUpliftApplication : doBase 
     { 
        [DataMember] 
        [ITGColumn(ColumnName = "PI_UPLIFT_APPLICATION_ID", IsPrimary = true, IsIdentity = true)]
        public long pi_uplift_application_id  {get;set;} 
 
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
        [ITGColumn(ColumnName = "REASON_FOR_PI_UPLIFT_ID")]
        public int reason_for_pi_uplift_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "REASON_FOR_PI_UPLIFT_VALUE")]
        public string reason_for_pi_uplift_value  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "OLD_VALUE")]
        public string old_value  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "BREACHED_PERMIT_ID")]
        public int breached_permit_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "BREACHED_PERMIT_VALUE")]
        public string breached_permit_value  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "GRANTED_PI_UPLIFT_STATUS_ID")]
        public int granted_pi_uplift_status_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "GRANTED_PI_UPLIFT_STATUS_VALUE")]
        public string granted_pi_uplift_status_value  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "IS_ADDITIONAL_INFO_INCLUDE")]
        public string is_additional_info_include  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "COMMENTS")]
        public string comments  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "REFERENCE_ID")]
        public long reference_id  {get;set;}

        [DataMember]
        [ITGColumn(ColumnName = "APPLICANT_NATIONALITY_ID")]
        public int applicant_nationality_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "APPLICANT_NATIONALITY_VALUE")]
        public string applicant_nationality_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "CURRENT_LOCATION_ID")]
        public int current_location_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "CURRENT_LOCATION_VALUE")]
        public string current_location_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "IS_APPLICANT_FROM_REGIONAL_COUNTRY")]
        public string is_applicant_from_regional_country { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "CONTROVERSIAL_LIST_START_DATE")]
        public DateTime? controversial_list_start_date { get; set; }


        [DataMember]
        [ITGColumn(ColumnName = "CONTROVERSIAL_LIST_END_DATE")]
        public DateTime? controversial_list_end_date { get; set; }


        [DataMember]
        [ITGColumn(ColumnName = "OUTSIDE_FIJI_RESIDENT_PURPOSE_ID")]
        public int outside_fiji_resident_purpose_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "OUTSIDE_FIJI_RESIDENT_PURPOSE_VALUE")]
        public string outside_fiji_resident_purpose_value { get; set; }
    } 
} 
