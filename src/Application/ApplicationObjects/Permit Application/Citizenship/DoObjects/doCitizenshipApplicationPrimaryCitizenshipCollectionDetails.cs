using Galaxy.BaseObjects;
using Galaxy.Common;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    [ITGTable(TableName = "APP_CITIZENSHIP_APPLICATION_PRIMARY_CITIZENSHIP_COLLECTION_DETAILS")]
   public class doCitizenshipApplicationPrimaryCitizenshipCollectionDetails : doBase 
     { 
        [DataMember] 
        [ITGColumn(ColumnName = "CITIZENSHIP_APPLICATION_PRIMARY_CITIZENSHIP_COLLECTION_DETAILS_ID", IsPrimary = true, IsIdentity = true)]
        public long citizenship_application_primary_citizenship_collection_details_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "CITIZENSHIP_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID")]
        public long citizenship_application_primary_applicant_detail_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "CITIZENSHIP_COLLECTION_DETAILS_ID")]
        public int citizenship_collection_details_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "CITIZENSHIP_COLLECTION_DETAILS_VALUE")]
        public string citizenship_collection_details_value  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "FULL_NAME")]
        public string full_name  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "CONTACT_NO")]
        public string contact_no  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "EMAIL_ID")]
        public string email_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "NAME_OF_ANY_FORMS_OF_IDENTIFICATION")]
        public string name_of_any_forms_of_identification  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "IDENTIFICATION_NO")]
        public string identification_no  {get;set;} 
 
    } 
} 
