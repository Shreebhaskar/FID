using Galaxy.BaseObjects;
using Galaxy.Common;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    [ITGTable(TableName = "APP_IMMIGRATION_SEARCH_APPLICATION_PERMIT_DETAILS")]
   public class doImmigrationSearchApplicationPermitDetails : doBase 
     { 
        [DataMember] 
        [ITGColumn(ColumnName = "IMMIGRATION_SEARCH_APPLICATION_PERMIT_DETAILS_ID", IsPrimary = true, IsIdentity = true)]
        public long immigration_search_application_permit_details_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "IMMIGRATION_SEARCH_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID")]
        public long immigration_search_application_primary_applicant_detail_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "PERMIT_TYPE_ID")]
        public int permit_type_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "PERMIT_TYPE_VALUE")]
        public string permit_type_value  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "PERMIT_NO")]
        public string permit_no  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "PERMIT_EXPIRY_DATE")]
        public DateTime? permit_expiry_date  {get;set;} 
 
    } 
} 
