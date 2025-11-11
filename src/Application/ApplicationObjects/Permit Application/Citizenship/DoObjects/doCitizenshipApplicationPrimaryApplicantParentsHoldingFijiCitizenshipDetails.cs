using Galaxy.BaseObjects;
using Galaxy.Common;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    [ITGTable(TableName = "APP_CITIZENSHIP_APPLICATION_PRIMARY_APPLICANT_PARENTS_HOLDING_FIJI_CITIZENSHIP_DETAILS")]
   public class doCitizenshipApplicationPrimaryApplicantParentsHoldingFijiCitizenshipDetails : doBase 
     { 
        [DataMember] 
        [ITGColumn(ColumnName = "CITIZENSHIP_APPLICATION_PRIMARY_APPLICANT_PARENTS_HOLDING_FIJI_CITIZENSHIP_DETAILS_ID", IsPrimary = true, IsIdentity = true)]
        public long citizenship_application_primary_applicant_parents_holding_fiji_citizenship_details_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "CITIZENSHIP_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID")]
        public long citizenship_application_primary_applicant_detail_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "RELATIONSHIP_OF_FIJI_CITIZENSHIP_ID")]
        public int relationship_of_fiji_citizenship_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "RELATIONSHIP_OF_FIJI_CITIZENSHIP_VALUE")]
        public string relationship_of_fiji_citizenship_value  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "RELATIONSHIP_OF_FIJI_CITIZENSHIP_PROOF_TYPE_ID")]
        public int relationship_of_fiji_citizenship_proof_type_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "RELATIONSHIP_OF_FIJI_CITIZENSHIP_PROOF_TYPE_VALUE")]
        public string relationship_of_fiji_citizenship_proof_type_value  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "RELATIONSHIP_OF_FIJI_CITIZENSHIP_PROOF_NO")]
        public string relationship_of_fiji_citizenship_proof_no  {get;set;} 
 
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
        [ITGColumn(ColumnName = "NATIONALITY_ID")]
        public int nationality_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "NATIONALITY_VALUE")]
        public string nationality_value  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "OTHER_NATIONALITY")]
        public string other_nationality  {get;set;} 
 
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
        [ITGColumn(ColumnName = "IS_ANY_OTHER_PASSPORT")]
        public string is_any_other_passport  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "IS_ANY_PREVIOUS_PASSPORTS")]
        public string is_any_previous_passports  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "CURRENT_RESIDENTIAL_ADDRESS_ID")]
        public long current_residential_address_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "CURRENT_POSTAL_ADDRESS_ID")]
        public long current_postal_address_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "MARITAL_STATUS_ID")]
        public int marital_status_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "MARITAL_STATUS_VALUE")]
        public string marital_status_value  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "EXISTING_DATE_OF_ENTRY")]
        public DateTime? existing_date_of_entry  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "EXISTING_PORT_OF_ENTRY")]
        public string existing_port_of_entry  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "TYPE_OF_EXISTING_PERMIT_ID")]
        public int type_of_existing_permit_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "TYPE_OF_EXISTING_PERMIT_VALUE")]
        public string type_of_existing_permit_value  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "EXISTING_PERMIT_EXPIRY_DATE")]
        public DateTime? existing_permit_expiry_date  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "COUNTRY_OF_BIRTH_ID")]
        public int country_of_birth_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "COUNTRY_OF_BIRTH_VALUE")]
        public string country_of_birth_value  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "IS_PARENT_CITIZEN_OF_OTHER_COUNTRY_APART_FROM_FIJI")]
        public string is_parent_citizen_of_other_country_apart_from_fiji  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "OTHER_COUNTRY_OF_CITIZENSHIP_ID")]
        public int other_country_of_citizenship_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "OTHER_COUNTRY_OF_CITIZENSHIP_VALUE")]
        public string other_country_of_citizenship_value  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "COUNTRY_OF_CITIZENSHIP_ID")]
        public int country_of_citizenship_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "COUNTRY_OF_CITIZENSHIP_VALUE")]
        public string country_of_citizenship_value  {get;set;}

        [DataMember]
        [ITGColumn(ColumnName = "HAVE_ENTERED_FIJI_PREVIOUS")]
        public string have_entered_fiji_previous { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "DATE_OF_ENTRY")]
        public DateTime? date_of_entry { get; set; }


        [DataMember]
        [ITGColumn(ColumnName = "TYPE_OF_ENTERED_INTO_FIJI_PERMIT_ID")]
        public int type_of_entered_into_fiji_permit_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "TYPE_OF_ENTERED_INTO_FIJI_PERMIT_VALUE")]
        public string type_of_entered_into_fiji_permit_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "DATE_OF_PERMIT_ISSUED")]
        public DateTime? date_of_permit_issued { get; set; }


        [DataMember]
        [ITGColumn(ColumnName = "PLACE_OF_BIRTH")]
        public string place_of_birth { get; set; }


        [DataMember]
        [ITGColumn(ColumnName = "BIRTH_REGISRATION_NUMBER")]
        public string birth_regisration_number { get; set; }


        [DataMember]
        [ITGColumn(ColumnName = "CITIZEN_CERTIFICATE_NUMBER")]
        public string citizen_certificate_number { get; set; }
    } 
} 
