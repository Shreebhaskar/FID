using Galaxy.BaseObjects;
using Galaxy.Common;
 using System; 
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks; 

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    [ITGTable(TableName = "APP_INVESTOR_PERMIT_APPLICATION_AUTHORIZED_PERSON_DETAIL")]
   public class doInvestorPermitApplicationAuthorizedPersonDetail : doBase 
     { 
        [DataMember] 
        [ITGColumn(ColumnName = "INVESTOR_PERMIT_APPLICATION_AUTHORIZED_PERSON_DETAIL_ID", IsPrimary = true, IsIdentity = true)]
        public long investor_permit_application_authorized_person_detail_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "INVESTOR_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID")]
        public long investor_permit_application_primary_applicant_detail_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "IS_APPLICANT_AUTHORZED_PERSON")]
        public string is_applicant_authorzed_person  {get;set;} 
 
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
        [ITGColumn(ColumnName = "BUSINESS_OR_RESIDENTIAL_ADDRESS_ID")]
        public long business_or_residential_address_id  {get;set;} 
 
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
 
    } 
} 
