using Galaxy.BaseObjects;
using Galaxy.Common;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    [ITGTable(TableName = "APP_IMMIGRATION_SEARCH")]
   public class doImmigrationSearch : doBase 
     { 
        [DataMember] 
        [ITGColumn(ColumnName = "IMMIGRATION_SEARCH_ID", IsPrimary = true, IsIdentity = true)]
        public long immigration_search_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "PERMIT_APPLICATION_ID")]
        public long permit_application_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "PASSPORT_NO")]
        public string passport_no  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "NATIOANLITY_ID")]
        public int natioanlity_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "NATIONALITY_VALUE")]
        public string nationality_value  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "ISSUED_DATE")]
        public DateTime? issued_date  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "VALID_FROM_DATE")]
        public DateTime? valid_from_date  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "VALID_TO_DATE")]
        public DateTime? valid_to_date  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "PERMIT_CATEGORY_ID")]
        public int permit_category_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "PERMIT_CATEGORY_VALUE")]
        public string permit_category_value  {get;set;} 
 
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
        [ITGColumn(ColumnName = "IBMS_PERMIT_REF_NO")]
        public string ibms_permit_ref_no  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "IS_STATUS_UPDATED")]
        public string is_status_updated  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "PASSPORT_EXPIRY_DATE")]
        public DateTime? passport_expiry_date  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "FIRST_NAME")]
        public string first_name  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "LAST_NAME")]
        public string last_name  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "DATE_OF_BIRTH")]
        public DateTime? date_of_birth  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "GENDER_ID")]
        public int gender_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "GENDER_VALUE")]
        public string gender_value  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "APPLICATION_TYPE_ID")]
        public int application_type_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "APPLICATION_TYPE_VALUE")]
        public string application_type_value  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "PERMIT_CATEGORY")]
        public string permit_category  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "LOCATION_CODE")]
        public string location_code  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "APPLICANT_TYPE_ID")]
        public int applicant_type_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "APPLICANT_TYPE_VALUE")]
        public string applicant_type_value  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "PERMIT_NUMBER")]
        public string permit_number  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "SOURCE_PRIMARY_ID")]
        public long source_primary_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "ORGANIZATION")]
        public string organization  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "EMPLOYED_AS")]
        public string employed_as  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "IS_REMARK_TO_BE_IN_LETTER")]
        public string is_remark_to_be_in_letter  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "LETTER_REMARKS")]
        public string letter_remarks  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "APPROVED_FROM_DATE")]
        public DateTime? approved_from_date  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "APPROVED_TO_DATE")]
        public DateTime? approved_to_date  {get;set;}

        [DataMember]
        [ITGColumn(ColumnName = "OLD_VALUE")]
        public string old_value { get; set; }


        [DataMember]
        [ITGColumn(ColumnName = "IMMIGRATION_SEARCH_TYPE_ID")]
        public int immigration_search_type_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "IMMIGRATION_SEARCH_TYPE_VALUE")]
        public string immigration_search_type_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "IMMIGRATION_SEARCH_OTHER_TYPE_ID")]
        public int immigration_search_other_type_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "IMMIGRATION_SEARCH_OTHER_TYPE_VALUE")]
        public string immigration_search_other_type_value { get; set; }

    } 
} 
