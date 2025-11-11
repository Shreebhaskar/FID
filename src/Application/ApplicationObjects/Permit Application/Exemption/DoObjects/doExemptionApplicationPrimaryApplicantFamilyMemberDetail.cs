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
    [ITGTable(TableName = "APP_EXEMPTION_APPLICATION_PRIMARY_APPLICANT_FAMILY_MEMBER_DETAIL")]
   public class doExemptionApplicationPrimaryApplicantFamilyMemberDetail : doBase 
     { 
        [DataMember] 
        [ITGColumn(ColumnName = "EXEMPTION_APPLICATION_PRIMARY_APPLICANT_FAMILY_MEMBER_DETAIL_ID", IsPrimary = true, IsIdentity = true)]
        public long exemption_application_primary_applicant_family_member_detail_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "EXEMPTION_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID")]
        public long exemption_application_primary_applicant_detail_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "PREFERRED_TITLE_ID")]
        public int preferred_title_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "PREFERRED_TITLE_VALUE")]
        public string preferred_title_value  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "OTHER_PREFERRED_TITLE")]
        public string other_preferred_title  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "OTHER_TITLE")]
        public string other_title  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "SURNAME")]
        public string surname  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "GIVEN_NAMES")]
        public string given_names  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "EMAIL_ID")]
        public string email_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "MOBILE_NO")]
        public string mobile_no  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "IS_ANY_OTHER_NAME")]
        public string is_any_other_name  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "OTHER_GIVEN_NAMES")]
        public string other_given_names  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "OTHER_SURNAME")]
        public string other_surname  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "GENDER_ID")]
        public int gender_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "GENDER_VALUE")]
        public string gender_value  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "DATE_OF_BIRTH")]
        public DateTime? date_of_birth  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "COUNTRY_OF_BIRTH_ID")]
        public int country_of_birth_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "COUNTRY_OF_BIRTH_VALUE")]
        public string country_of_birth_value  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "OTHER_COUNTRY_OF_BIRTH")]
        public string other_country_of_birth  {get;set;} 
      
 
        [DataMember] 
        [ITGColumn(ColumnName = "PLACE_OF_BIRTH")]
        public string place_of_birth  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "OTHER_PLACE_OF_BIRTH")]
        public string other_place_of_birth  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "COUNTRY_OF_CITIZENSHIP_ID")]
        public int country_of_citizenship_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "COUNTRY_OF_CITIZENSHIP_IVALUE")]
        public string country_of_citizenship_value  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "OTHER_COUNTRY_OF_CITIZENSHIP")]
        public string other_country_of_citizenship  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "OCCUPATION")]
        public string occupation  {get;set;} 
 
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
        [ITGColumn(ColumnName = "PROOF_OF_CITIZENSHIP_STATUS_ID")]
        public int proof_of_citizenship_status_id { get; set; }
        [DataMember]
        [ITGColumn(ColumnName = "PROOF_OF_CITIZENSHIP_STATUS_VALUE")]
        public string proof_of_citizenship_status_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "MARITAL_STATUS_ID")]
        public int marital_status_id { get; set; }
        [DataMember]
        [ITGColumn(ColumnName = "MARITAL_STATUS_VALUE")]
        public string marital_status_value { get; set; }
        [DataMember]
        [ITGColumn(ColumnName = "BIRTH_REGISRATION_NUMBER")]
        public string birth_registration_number { get; set; }
        [DataMember]
        [ITGColumn(ColumnName = "CITIZEN_CERTIFICATE_NUMBER")]
        public string citizen_certificate_number { get; set; }
        [DataMember]
        [ITGColumn(ColumnName = "RELATIONSHIP_TO_APPLICANT_ID")]
        public int relationship_to_applicant_id { get; set; }
        [DataMember]
        [ITGColumn(ColumnName = "RELATIONSHIP_TO_APPLICANT_VALUE")]
        public string relationship_to_applicant_value { get; set; }
    } 
} 
