using Galaxy.BaseObjects;
using Galaxy.Common;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    [ITGTable(TableName = "APP_STUDY_PERMIT_APPLICATION")]
   public class doStudyPermitApplication : doBase 
     { 
        [DataMember] 
        [ITGColumn(ColumnName = "STUDY_PERMIT_APPLICATION_ID", IsPrimary = true, IsIdentity = true)]
        public long study_permit_application_id  {get;set;} 
 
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
        public string entry_type_questioner  {get;set;} 
 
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
        public int purpose_of_visit_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "PURPOSE_OF_VISIT_VALUE")]
        public string purpose_of_visit_value  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "OTHER_PURPOSE")]
        public string other_purpose  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "REFERENCE_ID")]
        public long reference_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "PERMIT_VALID_PERIOD")]
        public long permit_valid_period  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "OLD_VALUE")]
        public string old_value  {get;set;}

        [DataMember]
        [ITGColumn(ColumnName = "STUDY_INSTITUTE_TYPE_ID")]
        public int study_institute_type_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "STUDY_INSTITUTE_TYPE_VALUE")]
        public string study_institute_type_value { get; set; }


        [DataMember]
        [ITGColumn(ColumnName = "IS_EXEMPTED_FOR_PAYMENT")]
        public string is_exempted_for_payment { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "COMMENTS")]
        public string comments { get; set; }



        [DataMember]
        [ITGColumn(ColumnName = "IS_ADDITIONAL_INFO_INCLUDE")]
        public string is_additional_info_include { get; set; }


    }
} 
