using Galaxy.BaseObjects;
using Galaxy.Common;
 using System; 
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System;
using System.Threading.Tasks; 

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    [ITGTable(TableName = "APP_EXEMPTION_APPLICATION_ASSISTING_PERSON_DETAIL")]
   public class doExemptionApplicationAssistingPersonDetail : doBase 
     { 
        [DataMember] 
        [ITGColumn(ColumnName = "EXEMPTION_APPLICATION_ASSISTING_PERSON_DETAIL_ID", IsPrimary = true, IsIdentity = true)]
        public long exemption_application_assisting_person_detail_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "EXEMPTION_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID")]
        public long exemption_application_primary_applicant_detail_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "FULL_NAME")]
        public string full_name  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "EMAIL_ID")]
        public string email_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "CONTACT_NUMBER")]
        public string contact_number  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "PHOTO_FILE_ID")]
        public long photo_file_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "SIGNATURE")]
        public string signature  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "DATE")]
        public DateTime? date  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "PERSON_DECLARATION_DOCUMENT_FILE_ID")]
        public long person_declaration_document_file_id  {get;set;}
        [DataMember]

        [ITGColumn(ColumnName = "ASSISTANCE_THIRD_PARTY_ID")]
        public int assistance_third_party_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "ASSISTANCE_THIRD_PARTY_VALUE")]
        public string assistance_third_party_value { get; set; }


        [DataMember]
        [ITGColumn(ColumnName = "REGISTERED_BUSINESS_NUMBER")]
        public string registered_business_name { get; set; }


        [DataMember]
        [ITGColumn(ColumnName = "BUSINESS_LOCATION_ADDRESS_ID")]
        public long business_location_address_id { get; set; }

    } 
} 
