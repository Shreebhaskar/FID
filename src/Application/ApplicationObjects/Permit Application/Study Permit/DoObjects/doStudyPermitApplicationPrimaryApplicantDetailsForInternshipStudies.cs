using Galaxy.BaseObjects;
using Galaxy.Common;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    [ITGTable(TableName = "APP_STUDY_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAILS_FOR_INTERNSHIP_STUDIES")]
   public class doStudyPermitApplicationPrimaryApplicantDetailsForInternshipStudies : doBase 
     { 
        [DataMember] 
        [ITGColumn(ColumnName = "STUDY_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAILS_FOR_INTERNSHIP_STUDIES_ID", IsPrimary = true, IsIdentity = true)]
        public long study_permit_application_primary_applicant_details_for_internship_studies_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "STUDY_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID")]
        public long study_permit_application_primary_applicant_detail_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "NAME_OF_INTERNSHIP_PROGRAM")]
        public string name_of_internship_program  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "START_DATE")]
        public DateTime? start_date  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "END_DATE")]
        public DateTime? end_date  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "NAME_OF_CONDUCTED_ORGANIZATION_OR_INSTITUTION")]
        public string name_of_conducted_organization_or_institution  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "DETAILS_OF_INTERNSHIP_PROGRAM")]
        public string details_of_internship_program  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "IS_SUPPORT_BY_SOMEONE")]
        public string is_support_by_someone  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "FINANCIAL_SUPPORT_TYPE_ID")]
        public int financial_support_type_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "FINANCIAL_SUPPORT_TYPE_VALUE")]
        public string financial_support_type_value  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "REFERENCE_ID")]
        public long reference_id  {get;set;}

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
        [ITGColumn(ColumnName = "NAME_OF_SPONSOR")]
        public string name_of_sponsor { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "IS_FULLY_SPONSERED")]
        public string is_fully_sponsered { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "SPONSOR_DURATION_ID")]
        public int sponsor_duration_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "SPONSOR_DURATION_VALUE")]
        public string sponsor_duration_value { get; set; }

    } 
} 
