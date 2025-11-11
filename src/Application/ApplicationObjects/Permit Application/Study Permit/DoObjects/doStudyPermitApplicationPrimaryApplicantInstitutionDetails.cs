using Galaxy.BaseObjects;
using Galaxy.Common;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    [ITGTable(TableName = "APP_STUDY_PERMIT_APPLICATION_PRIMARY_APPLICANT_INSTITUTION_DETAILS")]
   public class doStudyPermitApplicationPrimaryApplicantInstitutionDetails : doBase 
     { 
        [DataMember] 
        [ITGColumn(ColumnName = "STUDY_PERMIT_APPLICATION_PRIMARY_APPLICANT_INSTITUTION_DETAILS_ID", IsPrimary = true, IsIdentity = true)]
        public long study_permit_application_primary_applicant_institution_details_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "STUDY_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID")]
        public long study_permit_application_primary_applicant_detail_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "NAME_OF_SCHOOL_ID")]
        public int name_of_school_id { get;set;}

        [DataMember]
        [ITGColumn(ColumnName = "NAME_OF_SCHOOL_VALUE")]
        public string name_of_school_value { get; set; }

        [DataMember] 
        [ITGColumn(ColumnName = "CLASS")]
        public string classs  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "DATE_YOU_INTEND_TO_START_SCHOOL")]
        public DateTime? date_you_intend_to_start_school  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "GUARDIAN_NAME_IN_FIJI")]
        public string guardian_in_fiji { get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "REASON_TO_STUDY_IN_FIJI")]
        public string reason_to_study_in_fiji  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "NAME_OF_INSTITUTION_ID")]
        public int name_of_institution_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "NAME_OF_INSTITUTION_VALUE")]
        public string name_of_institution_value  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "IS_OTHER_INSTITUTION")]
        public string is_other_institution  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "NAME_OF_OTHER_INSTITUTION")]
        public string name_of_other_institution  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "NAME_OF_COURSE_OR_STUDY")]
        public string name_of_course_or_study  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "REFERENCE_ID")]
        public long reference_id  {get;set;}

        [DataMember]
        [ITGColumn(ColumnName = "GUARDIAN_ADDRESS_ID_IN_FIJI")]
        public long guardian_address_id_in_fiji { get; set; }


        [DataMember]
        [ITGColumn(ColumnName = "IS_ANY_GUARDIAN_IN_FIJI")]
        public string is_any_guardian_in_fiji { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "IS_SPONSOR_BY_INDIVIDUAL_AND_ORGANIZATION")]
        public string is_sponsor_by_individual_and_organization { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "SPONSOR_DURATION")]
        public string sponsor_duration { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "SPONSORED_DETAILS")]
        public string sponsored_details { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "NAME_OF_SPONSOR_ID")]
        public int name_of_sponsor_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "NAME_OF_SPONSOR_VALUE")]
        public string name_of_sponsor_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "IS_FULLY_SPONSERED")]
        public string is_fully_sponsered { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "SPONSOR_DURATION_ID")]
        public int sponsor_duration_id { get; set; }


        [DataMember]
        [ITGColumn(ColumnName = "SPONSOR_DURATION_VALUE")]
        public string sponsor_duration_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "INSTITUTION_OR_SCHOOL_EMAIL_ID")]
        public string institution_or_school_email_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "OTHER_SPONSOR")]
        public string other_sponsor { get; set; }


        [DataMember]
        [ITGColumn(ColumnName = "SPONSOR_EMAIL_ID")]
        public string sponsor_email_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "OTHER_SCHOOL")]
        public string other_school { get; set; }


    } 
} 
