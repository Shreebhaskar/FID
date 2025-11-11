using Galaxy.BaseObjects;
using Galaxy.Common;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    [ITGTable(TableName = "APP_STUDY_PERMIT_APPLICATION_PRIMARY_APPLICANT_INSTITUTION_COURSE_DETAILS")]
   public class doStudyPermitApplicationPrimaryApplicantInstitutionCourseDetails : doBase 
     { 
        [DataMember] 
        [ITGColumn(ColumnName = "STUDY_PERMIT_APPLICATION_PRIMARY_APPLICANT_INSTITUTION_COURSE_DETAILS_ID", IsPrimary = true, IsIdentity = true)]
        public long study_permit_application_primary_applicant_institution_course_details_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "STUDY_PERMIT_APPLICATION_PRIMARY_APPLICANT_INSTITUTION_DETAILS_ID")]
        public long study_permit_application_primary_applicant_institution_details_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "COURSE_START_DATE")]
        public DateTime? course_start_date  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "COURSE_END_DATE")]
        public DateTime? course_end_date  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "DURATION_OF_COURSE")]
        public string duration_of_course  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "DURATION_OF_COURSE_ID")]
        public int duration_of_course_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "DURATION_OF_COURSE_VALUE")]
        public string duration_of_course_value  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "REFERENCE_ID")]
        public long reference_id  {get;set;} 
 
    } 
} 
