using Galaxy.BaseObjects;
using Galaxy.Common;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    [ITGTable(TableName = "APP_CITIZENSHIP_APPLICATION_PRIMARY_APPLICANT_PREVIOUS_CITIZENSHIP_DETAILS")]
   public class doCitizenshipApplicationPrimaryApplicantPreviousCitizenshipDetails : doBase 
     { 
        [DataMember] 
        [ITGColumn(ColumnName = "CITIZENSHIP_PRIMARY_APPLICANT_LEGAL_ADOPTED_DETAIL", IsPrimary = true, IsIdentity = true)]
        public long citizenship_primary_applicant_legal_adopted_detail  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "CITIZENSHIP_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID")]
        public long citizenship_application_primary_applicant_detail_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "NAME_OF_CURRENT_COUNTRY_OF_CITIZESHIP_ID")]
        public int name_of_current_country_of_citizeship_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "NAME_OF_CURRENT_COUNTRY_OF_CITIZESHIP_VALUE")]
        public string name_of_current_country_of_citizeship_value  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "DATE_OF_CITIZENSHIP_STATUS_OBTAINED")]
        public DateTime? date_of_citizenship_status_obtained  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "FORMER_CITIZENSHIP_TYPE_ID")]
        public int former_citizenship_type_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "FORMER_CITIZENSHIP_TYPE_VALUE")]
        public string former_citizenship_type_value  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "DATE_OF_CITIZENSHIP_OBTAINED")]
        public DateTime? date_of_citizenship_obtained  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "PROOF_OF_FORMER_CITIZENSHIP_ID")]
        public int proof_of_former_citizenship_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "PROOF_OF_FORMER_CITIZENSHIP_VALUE")]
        public string proof_of_former_citizenship_value  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "IS_ANY_CRIMINAL_OFFENCE")]
        public string is_any_criminal_offence  {get;set;} 
 
    } 
} 
