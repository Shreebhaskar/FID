using Galaxy.BaseObjects;
using Galaxy.Common;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    [ITGTable(TableName = "APP_CITIZENSHIP_APPLICATION_PRIMARY_APPLICANT_GUARDIAN_DETAILS_IN_FIJI")]
   public class doCitizenshipApplicationPrimaryApplicantGuardianDetailsInFiji : doBase 
     { 
        [DataMember] 
        [ITGColumn(ColumnName = "CITIZENSHIP_APPLICATION_PRIMARY_APPLICANT_GUARDIAN_DETAILS_IN_FIJI_ID", IsPrimary = true, IsIdentity = true)]
        public long citizenship_application_primary_applicant_guardian_details_in_fiji_id { get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "CITIZENSHIP_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID")]
        public long citizenship_application_primary_applicant_detail_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "FULL_NAME")]
        public string full_name  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "DATE_OF_BIRTH")]
        public DateTime? date_of_birth  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "CONTACT_NO")]
        public string contact_no  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "RESIDENTIAL_ADDRESS_ID")]
        public long residential_address_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "EMAIL_ID")]
        public string email_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "RELATIONSHIP_TO_GUARDIAN")]
        public string relationship_to_guardian  {get;set;} 
 
    } 
} 
