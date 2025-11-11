using Galaxy.BaseObjects;
using Galaxy.Common;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    [ITGTable(TableName = "APP_IMMIGRATION_SEARCH_APPLICATION_PRIMARY_APPLICANT_DETAIL")]
   public class doImmigrationSearchApplicationPrimaryApplicantDetail : doBase 
     { 
        [DataMember] 
        [ITGColumn(ColumnName = "IMMIGRATION_SEARCH_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID", IsPrimary = true, IsIdentity = true)]
        public long immigration_search_application_primary_applicant_detail_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "IMMIGRATION_SEARCH_APPLICATION_ID")]
        public long immigration_search_application_id  {get;set;} 
 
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
        [ITGColumn(ColumnName = "IS_PREVIOUS_VISIT_TO_FIJI")]
        public string is_previous_visit_to_fiji  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "IS_ANY_CRIMINAL_OFFENCE")]
        public string is_any_criminal_offence  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "INTENDED_FIJI_RESIDENTIAL_ADDRESS_ID")]
        public long intended_fiji_residential_address_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "INTENDED_FIJI_POSTAL_ADDRESS_ID")]
        public long intended_fiji_postal_address_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "IS_FAMILY_MEMBER_INCLUDED_IN_APPLICATION")]
        public string is_family_member_included_in_application  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "IS_OTHER_CURRENT_PASSPORT_DETAILS_INCLUDED")]
        public string is_other_current_passport_details_included  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "IS_OTHER_PREVIOUS_PASSPORT_DETAILS_INCLUDED")]
        public string is_other_previous_passport_details_included  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "IS_ANY_CONTANT_PERSON_IN_FIJI")]
        public string is_any_contant_person_in_fiji  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "IS_COMMITTED_IN_ANY_CRIMINAL_OFFENCE")]
        public string is_committed_in_any_criminal_offence  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "IS_SOMEONE_HELPED_TO_COMPLETE_APPLICATION")]
        public string is_someone_helped_to_complete_application  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "OLD_VALUE")]
        public string old_value  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "IS_SAME_AS_RESIDENTIAL_ADDRESS")]
        public string is_same_as_residential_address  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "IS_SAME_AS_INTENDED_ADDRESS")]
        public string is_same_as_intended_address  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "COUNTRY_OF_CITIZENSHIP_ID")]
        public int country_of_citizenship_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "COUNTRY_OF_CITIZENSHIP_VALUE")]
        public string country_of_citizenship_value  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "OCCUPATION")]
        public string occupation  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "IS_YOUR_PARENTS_HOLDING_FIJI_CITIZENSHIP")]
        public string is_your_parents_holding_fiji_citizenship  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "ARE_YOU_STAYING_IN_FIJI_WITH_PARENTS")]
        public string are_you_staying_in_fiji_with_parents  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "IS_ANYONE_ASSIST_YOU_TO_COMPLETE_THIS_APPLICATION")]
        public string is_anyone_assist_you_to_complete_this_application  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "IS_PARENT_HOLDS_FIJI_CITIZEN_DURING_CHILD_BIRTH")]
        public string is_parent_holds_fiji_citizen_during_child_birth  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "IS_PARENT_HOLDS_OTHER_COUNTRY_CITIZEN_DURING_CHILD_BIRTH")]
        public string is_parent_holds_other_country_citizen_during_child_birth  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "IS_FOREIGN_APPLICANT_IS_ADOPTED_BY_FIJI_CTIZEN")]
        public string is_foreign_applicant_is_adopted_by_fiji_ctizen  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "IS_FOREIGN_APPLICANT_IS_LEGALLY_ADOPTED_BY_FIJI_CTIZEN")]
        public string is_foreign_applicant_is_legally_adopted_by_fiji_ctizen  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "ARE_YOU_IN_FIJI_NOW")]
        public string are_you_in_fiji_now  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "ARE_U_HOILD_VALID_PERMIT")]
        public string are_u_hoild_valid_permit  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "COUNTRY_OF_BIRTH_ID")]
        public int country_of_birth_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "COUNTRY_OF_BIRTH_VALUE")]
        public string country_of_birth_value  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "PLACE_OF_BIRTH")]
        public string place_of_birth  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "TELEPHONE_NO")]
        public string telephone_no  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "HAVE_PREVIOUS_ENTRY_FIJI")]
        public string have_previous_entry_fiji  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "NAME_OF_COUNTRY_ID")]
        public int name_of_country_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "NAME_OF_COUNTRY_VALUE")]
        public string name_of_country_value  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "ARE_YOU_A_COMMONWEALTH_CITIZEN")]
        public string are_you_a_commonwealth_citizen  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "IS_ABOVE_21")]
        public string is_above_21  {get;set;} 
 
    } 
} 
