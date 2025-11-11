using Galaxy.BaseObjects;
using Galaxy.Common;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    [ITGTable(TableName = "APP_IMMIGRATION_SEARCH_APPLICANT_PERMIT_DETAILS")]
   public class doImmigrationSearchApplicantPermitDetails : doBase 
     { 
        [DataMember] 
        [ITGColumn(ColumnName = "IMMIGRATION_SEARCH_APPLICANT_PERMIT_DETAILS_ID", IsPrimary = true, IsIdentity = true)]
        public long immigration_search_applicant_permit_details_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "IMMIGRATION_SEARCH_APPLICATION_ID")]
        public long immigration_search_application_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "PERMIT_TYPE_ID")]
        public int permit_type_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "PERMIT_TYPE_VALUE")]
        public string permit_type_value  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "PERMIT_STATUS_ID")]
        public int permit_status_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "PERMIT_STATUS_VALUE")]
        public string permit_status_value  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "PERMIT_NO")]
        public string permit_no  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "START_DATE")]
        public DateTime? start_date  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "END_DATE")]
        public DateTime? end_date  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "REFERENCE_ID")]
        public long reference_id  {get;set;} 
 
    } 
} 
