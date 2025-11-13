using Galaxy.BaseObjects;
using Galaxy.Common;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    [ITGTable(TableName = "APP_VISITORS_VISA_APPLICATION")]
   public class doVisitorsVisaApplication : doBase 
     { 
        [DataMember] 
        [ITGColumn(ColumnName = "VISITORS_VISA_APPLICATION_ID", IsPrimary = true, IsIdentity = true)]
        public long visitors_visa_application_id  {get;set;} 
 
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
        [ITGColumn(ColumnName = "ENTRY_TYPE_QUESTIONER")]
        public string entry_type_questioner { get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "APPLICANT_EMPLOYED_WITH_ORGANIAZTION_QUESTIONER")]
        public string applicant_employed_with_organiaztion_questioner  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "ENTRY_TYPE_ID")]
        public int entry_type_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "ENTRY_TYPE_VALUE")]
        public string entry_type_value  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "INDUSTRY_TYPE_QUESTIONER")]
        public string industry_type_questioner  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "APPLICANT_TYPE_QUESTIONER")]
        public string applicant_type_questioner  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "APPLICANT_INDUSTRY_TYPE_ID")]
        public int applicant_industry_type_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "APPLICANT_INDUSTRY_TYPE_VALUE")]
        public string applicant_industry_type_value  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "SKILL_SET_TYPE_ID")]
        public int skill_set_type_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "SKILL_SET_TYPE_VALUE")]
        public string skill_set_type_value  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "PURPOSE_OF_VISIT_ID")]
        public int purpose_of_visit_id { get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "PURPOSE_OF_VISIT_VALUE")]
        public string purpose_of_visit_value { get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "OTHER_PURPOSE")]
        public string other_purpose  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "VISA_APPLICATION_TYPE_ID")]
        public int visa_application_type_id { get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "VISA_APPLICATION_TYPE_VALUE")]
        public string visa_application_type_value { get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "VISITORS_VISA_APPLICATION_GROUP_ID")]
        public long visitors_visa_application_group_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "REFERENCE_ID")]
        public long reference_id  {get;set;}


        [DataMember]
        [ITGColumn(ColumnName = "SPONSORSHIP_ID")]
        public int sponsorship_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "SPONSORSHIP_VALUE")]
        public string sponsorship_value { get; set; }


        [DataMember]
        [ITGColumn(ColumnName = "IS_TRAVEL_AS_GROUP")]
        public string is_travel_as_group { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PERMIT_VALID_PERIOD")]
        public long permit_valid_period { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "OLD_VALUE")]
        public string old_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "ASSIGNED_TO_OFFICER")]
        public string assigned_to_officer { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "COMMENTS")]
        public string comments { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "OTHER_SPONSORSHIP_VALUE")]
        public string other_sponsorship_value { get; set; }


        [DataMember]
        [ITGColumn(ColumnName = "IS_SHIP_CREW_MEMBER")]
        public string is_ship_crew_member { get; set; }



        [DataMember]
        [ITGColumn(ColumnName = "IS_ADDITIONAL_INFO_INCLUDE")]
        public string is_additional_info_include { get; set; }
    } 
} 
