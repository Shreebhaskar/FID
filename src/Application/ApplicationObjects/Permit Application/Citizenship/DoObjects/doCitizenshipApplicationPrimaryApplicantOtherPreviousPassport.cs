using Galaxy.BaseObjects;
using Galaxy.Common;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    [ITGTable(TableName = "APP_CITIZENSHIP_APPLICATION_PRIMARY_APPLICANT_OTHER_PREVIOUS_PASSPORT")]
   public class doCitizenshipApplicationPrimaryApplicantOtherPreviousPassport : doBase 
     { 
        [DataMember] 
        [ITGColumn(ColumnName = "CITIZENSHIP_APPLICATION_PRIMARY_APPLICANT_OTHER_PREVIOUS_PASSPORT_ID", IsPrimary = true, IsIdentity = true)]
        public long citizenship_application_primary_applicant_other_previous_passport_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "CITIZENSHIP_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID")]
        public long citizenship_application_primary_applicant_detail_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "PASSPORT_NUMBER")]
        public string passport_number  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "COUNTRY_OF_PASSPORT_ID")]
        public int country_of_passport_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "COUNTRY_OF_PASSPORT_VALUE")]
        public string country_of_passport_value  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "OTHER_COUNTRY")]
        public string other_country  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "DATE_OF_ISSUE")]
        public DateTime? date_of_issue  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "DATE_OF_EXPIRY")]
        public DateTime? date_of_expiry  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "PLACE_OF_ISSUE")]
        public string place_of_issue  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "OLD_VALUE")]
        public string old_value  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "CITIZENSHIP_APPLICATION_ID")]
        public long citizenship_application_id  {get;set;} 
 
    } 
} 
