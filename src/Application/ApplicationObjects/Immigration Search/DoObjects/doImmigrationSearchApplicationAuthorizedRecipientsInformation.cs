using Galaxy.BaseObjects;
using Galaxy.Common;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    [ITGTable(TableName = "APP_IMMIGRATION_SEARCH_APPLICATION_AUTHORIZED_RECIPIENTS_INFORMATION")]
   public class doImmigrationSearchApplicationAuthorizedRecipientsInformation : doBase 
     { 
        [DataMember] 
        [ITGColumn(ColumnName = "IMMIGRATION_SEARCH_APPLICATION_AUTHORIZED_RECIPIENTS_INFORMATION_ID", IsPrimary = true, IsIdentity = true)]
        public long immigration_search_application_authorized_recipients_information_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "IMMIGRATION_SEARCH_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID")]
        public long immigration_search_application_primary_applicant_detail_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "IS_APPLICATION_AUTHORZED_BY_MYSELF")]
        public string is_application_authorzed_by_myself  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "SURNAME")]
        public string surname  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "GIVEN_NAMES")]
        public string given_names  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "ORGANISATION_NAME")]
        public string organisation_name  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "ADDRESS_OF_CORRESPONDENCE_ID")]
        public long address_of_correspondence_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "EMAIL_ID")]
        public string email_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "CONTACT_NUMBER")]
        public string contact_number  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "CONSENT_FROM_AUTHORIZED_PERSON")]
        public string consent_from_authorized_person  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "BUSINESS_OR_RESIDENTIAL_ADDRESS_ID")]
        public long business_or_residential_address_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "IS_SAME_AS_BUSINESS_RESIDENTIAL_ADDRESS_FIJI")]
        public string is_same_as_business_residential_address_fiji  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "TELEPHONE_NO")]
        public string telephone_no  {get;set;} 
 
    } 
} 
