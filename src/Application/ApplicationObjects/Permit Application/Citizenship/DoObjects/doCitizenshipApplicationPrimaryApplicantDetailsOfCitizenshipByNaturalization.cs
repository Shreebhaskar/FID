using Galaxy.BaseObjects;
using Galaxy.Common;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    [ITGTable(TableName = "APP_CITIZENSHIP_APPLICATION_PRIMARY_APPLICANT_DETAILS_OF_CITIZENSHIP_BY_NATURALIZATION")]
   public class doCitizenshipApplicationPrimaryApplicantDetailsOfCitizenshipByNaturalization : doBase 
     { 
        [DataMember] 
        [ITGColumn(ColumnName = "CITIZENSHIP_APPLICATION_PRIMARY_APPLICANT_DETAILS_OF_CITIZENSHIP_BY_NATURALIZATION_ID", IsPrimary = true, IsIdentity = true)]
        public long citizenship_application_primary_applicant_details_of_citizenship_by_naturalization_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "CITIZENSHIP_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID")]
        public long citizenship_application_primary_applicant_detail_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "DATE_OF_ENTRY_INTO_FIJI")]
        public DateTime? date_of_entry_into_fiji  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "TYPE_OF_PERMIT_ID")]
        public int type_of_permit_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "TYPE_OF_PERMIT_VALUE")]
        public string type_of_permit_value  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "PERMIT_ISSUED_DATE")]
        public DateTime? permit_issued_date  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "EMPOYER_OR_ORGANIZATION_NAME")]
        public string empoyer_or_organization_name  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "IS_ANY_CHANGE_IN_PERMIT_OR_EMPLOYER")]
        public string is_any_change_in_permit_or_employer  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "CHANGED_DETAILS")]
        public string changed_details  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "ARE_YOU_INTEND_TO_CONTINUE_TO_LIVE_IN_FIJI")]
        public string are_you_intend_to_continue_to_live_in_fiji  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "SUMMARY_OF_RESPONSIBILITY_OF_FIJIAN")]
        public string summary_of_responsibility_of_fijian  {get;set;} 
 
    } 
} 
