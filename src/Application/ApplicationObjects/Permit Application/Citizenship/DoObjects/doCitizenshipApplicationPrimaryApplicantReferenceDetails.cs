using Galaxy.BaseObjects;
using Galaxy.Common;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    [ITGTable(TableName = "APP_CITIZENSHIP_APPLICATION_PRIMARY_APPLICANT_REFERENCE_DETAILS")]
   public class doCitizenshipApplicationPrimaryApplicantReferenceDetails : doBase 
     { 
        [DataMember] 
        [ITGColumn(ColumnName = "CITIZENSHIP_APPLICATION_PRIMARY_APPLICANT_REFERENCE_DETAILS_ID", IsPrimary = true, IsIdentity = true)]
        public long citizenship_application_primary_applicant_reference_details_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "CITIZENSHIP_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID")]
        public long citizenship_application_primary_applicant_detail_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "PREFERRED_TITLE_ID")]
        public int preferred_title_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "PREFERRED_TITLE_VALUE")]
        public string preferred_title_value  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "OTHER_PREFERRED_TITLE")]
        public string other_preferred_title  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "OTHER_TITLE")]
        public string other_title  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "SURNAME")]
        public string surname  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "GIVEN_NAME")]
        public string given_name  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "CONTACT_NO")]
        public string contact_no  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "EMAIL_ID")]
        public string email_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "NO_OF_YEARS")]
        public string no_of_years  {get;set;}

        [DataMember]
        [ITGColumn(ColumnName = "ARE_YOU_A_COMMONWEALTH_CITIZEN")]
        public string are_you_a_commonwealth_citizen { get; set; }
    } 
} 
