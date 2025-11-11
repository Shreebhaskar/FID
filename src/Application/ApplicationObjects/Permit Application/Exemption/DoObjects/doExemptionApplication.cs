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
    [ITGTable(TableName = "APP_EXEMPTION_APPLICATION")]
   public class doExemptionApplication : doBase 
     { 
        [DataMember] 
        [ITGColumn(ColumnName = "EXEMPTION_APPLICATION_ID", IsPrimary = true, IsIdentity = true)]
        public long exemption_application_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "PERMIT_APPLICATION_ID")]
        public long permit_application_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "CURRENTLY_OUTSIDE_OF_FIJI")]
        public string currently_outside_of_fiji  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "INDENTED_ARRAIVAL_DATE")]
        public DateTime? indented_arraival_date  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "IS_INCLUDING_DEPENDENT")]
        public string is_including_dependent  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "OLD_VALUE")]
        public string old_value  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "APPLICATION_TYPE_QUESTIONER")]
        public string application_type_questioner  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "APPLICANT_EMPLOYED_WITH_ORGANIAZTION_QUESTIONER")]
        public string applicant_employed_with_organiaztion_questioner  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "APPLYING_PERIOD")]
        public string applying_period  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "INDUSTRY_TYPE_QUESTIONER")]
        public string industry_type_questioner  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "APPLICANT_TYPE_QUESTIONER")]
        public string applicant_type_questioner  {get;set;}

        [DataMember]
        [ITGColumn(ColumnName = "IS_UNDER_18")]
        public string is_under_18 { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "IS_CHILD_OR_STEPCHILD_OF_FIJI_CITIZEN")]
        public string is_child_or_stepchild_of_fiji_citizen { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "MARITAL_STATUS_ID")]
        public int marital_status_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "MARITAL_STATUS_VALUE")]
        public string marital_status_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "IS_ITAUKEI_PERSON")]
        public string is_itaukei_person { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "IS_REGISTERED_IN_VKB")]
        public string is_registered_in_vkb { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "IS_DIRECT_DESCENDANT")]
        public string is_direct_descendant { get; set; }
        [DataMember]
        [ITGColumn(ColumnName = "IS_DUAL_CITIZENSHIP")]
        public string is_dual_citizenship { get; set; }
        [DataMember]
        [ITGColumn(ColumnName = "ALREADY_IN_FIJI")]
        public string already_in_fiji { get; set; }
        [DataMember]
        [ITGColumn(ColumnName = "COMMENTS")]
        public string comments { get; set; }
        [DataMember]
        [ITGColumn(ColumnName = "IS_ADDITIONAL_INFORMATION")]
        public string is_Additional_info { get; set; }
        [DataMember]
        [ITGColumn(ColumnName = "IS_WANT_EXEMPTION_APPLICATION")]
        public string is_want_exemption_application { get; set; }
        [DataMember]
        [ITGColumn(ColumnName = "IS_NOT_NEEDED_CURRENT_PERMIT")]
        public string is_not_needed_current_permit { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PERMIT_NO")]
        public string permit_no { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PERMIT_ISSUED_DATE")]
        public DateTime? permit_issued_date { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PERMIT_EXPIRY_DATE")]
        public DateTime? permit_expiry_date { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "CURRENT_VALID_PERMIT_TYPE_ID")]
        public int current_valid_permit_type_id { get; set; }
        [DataMember]
        [ITGColumn(ColumnName = "CURRENT_VALID_PERMIT_TYPE_VALUE")]
        public string current_valid_permit_type_value { get; set; }
    } 

} 
