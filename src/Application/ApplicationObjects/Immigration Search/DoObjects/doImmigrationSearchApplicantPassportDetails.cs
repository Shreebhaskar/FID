using Galaxy.BaseObjects;
using Galaxy.Common;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    [ITGTable(TableName = "APP_IMMIGRATION_SEARCH_APPLICANT_PASSPORT_DETAILS")]
   public class doImmigrationSearchApplicantPassportDetails : doBase 
     { 
        [DataMember] 
        [ITGColumn(ColumnName = "IMMIGRATION_SEARCH_APPLICANT_PASSPORT_DETAILS_ID", IsPrimary = true, IsIdentity = true)]
        public long immigration_search_applicant_passport_details_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "IMMIGRATION_SEARCH_APPLICATION_ID")]
        public long immigration_search_application_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "PASSPORT_NO")]
        public string passport_no  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "DATE_OF_ISSUE")]
        public DateTime? date_of_issue  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "PLACE_OF_ISSUE")]
        public string place_of_issue  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "NATIONALITY_ID")]
        public int nationality_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "NATIONALITY_VALUE")]
        public string nationality_value  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "VALID_FROM_DATE")]
        public DateTime? valid_from_date  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "VALID_TO_DATE")]
        public DateTime? valid_to_date  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "REFERENCE_ID")]
        public long reference_id  {get;set;} 
 
    } 
} 
