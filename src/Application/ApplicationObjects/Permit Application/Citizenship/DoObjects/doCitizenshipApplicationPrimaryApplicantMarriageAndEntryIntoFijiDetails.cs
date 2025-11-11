using Galaxy.BaseObjects;
using Galaxy.Common;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    [ITGTable(TableName = "APP_CITIZENSHIP_APPLICATION_PRIMARY_APPLICANT_MARRIAGE_AND_ENTRY_INTO_FIJI_DETAILS")]
   public class doCitizenshipApplicationPrimaryApplicantMarriageAndEntryIntoFijiDetails : doBase 
     { 
        [DataMember] 
        [ITGColumn(ColumnName = "CITIZENSHIP_APPLICATION_PRIMARY_APPLICANT_MARRIAGE_AND_ENTRY_INTO_FIJI_DETAILS_ID", IsPrimary = true, IsIdentity = true)]
        public long citizenship_application_primary_applicant_marriage_and_entry_into_fiji_details_id  {get;set;} 
 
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
        [ITGColumn(ColumnName = "DATE_OF_MARRIAGE")]
        public DateTime? date_of_marriage  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "PLACE_OF_MARRIAGE")]
        public string place_of_marriage  {get;set;} 
 
    } 
} 
