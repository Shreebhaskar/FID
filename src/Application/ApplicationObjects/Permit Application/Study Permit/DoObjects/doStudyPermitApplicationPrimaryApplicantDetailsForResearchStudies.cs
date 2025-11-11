using Galaxy.BaseObjects;
using Galaxy.Common;
using Microsoft.AspNetCore.Http.Connections;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    [ITGTable(TableName = "APP_STUDY_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAILS_FOR_RESEARCH_STUDIES")]
   public class doStudyPermitApplicationPrimaryApplicantDetailsForResearchStudies : doBase 
     { 
        [DataMember] 
        [ITGColumn(ColumnName = "STUDY_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAILS_FOR_RESEARCH_STUDIES_ID", IsPrimary = true, IsIdentity = true)]
        public long study_permit_application_primary_applicant_details_for_research_studies_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "STUDY_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID")]
        public long study_permit_application_primary_applicant_detail_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "TITLE_OF_RESEARCH")]
        public string title_of_research  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "DETAILS_OF_RESEARCH_PROJECT")]
        public string details_of_research_project  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "SPONSOR_NAME")]
        public string sponsor_name  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "RESEARCH_PROJECT_ASSIT_DETAILS")]
        public string research_project_assit_details  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "RESEARCH_CONDUCTED_PLACE_ADDRESS_ID")]
        public long research_conducted_place_address_id { get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "RESEARCH_CONDUCTED_PLACE")]
        public string research_conducted_place { get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "THESIS_DETAILS_TO_IMMIGRATION_DEPARTMENT")]
        public string thesis_details_to_immigration_department  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "REFERENCE_ID")]
        public long reference_id  {get;set;}


        [DataMember]
        [ITGColumn(ColumnName = "ASSIST_DETAILS")]
        public string assist_details { get; set; }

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
