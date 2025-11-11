using Galaxy.BaseObjects;
using Galaxy.Common;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    [ITGTable(TableName = "APP_IMMIGRATION_SEARCH_APPLICATION_PARENTS_DETAILS")]
   public class doImmigrationSearchApplicationParentsDetails : doBase 
     { 
        [DataMember] 
        [ITGColumn(ColumnName = "IMMIGRATION_SEARCH_APPLICATION_PARENTS_DETAILS_ID", IsPrimary = true, IsIdentity = true)]
        public long immigration_search_application_parents_details_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "IMMIGRATION_SEARCH_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID")]
        public long immigration_search_application_primary_applicant_detail_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "GIVEN_NAME")]
        public string given_name  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "SURNAME")]
        public string surname  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "COUNTRY_OF_CITIZENSHIP_ID")]
        public int country_of_citizenship_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "COUNTRY_OF_CITIZENSHIP_VALUE")]
        public string country_of_citizenship_value  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "PASSPORT_NUMBER")]
        public string passport_number  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "FIJI_BIRTH_REGISTRATION_NO")]
        public string fiji_birth_registration_no  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "FIJI_CITIZENSHIP_NO")]
        public string fiji_citizenship_no  {get;set;} 
 
    } 
} 
