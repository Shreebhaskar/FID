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
    [ITGTable(TableName = "APP_RESIDENT_PERMIT_APPLICATION")]
   public class doResidentPermitApplication : doBase 
     { 
        [DataMember] 
        [ITGColumn(ColumnName = "RESIDENT_PERMIT_APPLICATION_ID", IsPrimary = true, IsIdentity = true)]
        public long resident_permit_application_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "PERMIT_APPLICATION_ID")]
        public string permit_application_id  {get;set;} 
 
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
        [ITGColumn(ColumnName = "APPLYING_PERIOD")]
        public string applying_period  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "INDUSTRY_TYPE_QUESTIONER")]
        public string industry_type_questioner  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "SKILL_SET_TYPE_VALUE")]
        public string skill_set_type_value  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "SPECIAL_PURPOSE_ID")]
        public int special_purpose_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "SPECIAL_PURPOSE_VALUE")]
        public string special_purpose_value { get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "OLD_VALUE")]
        public string old_value  {get;set;}

        [DataMember]
        [ITGColumn(ColumnName = "IS_REGIONAL_COUNTRY")]
        public string is_regional_country { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "COMMENTS")]
        public string comments { get; set; }


        [DataMember]
        [ITGColumn(ColumnName = "PRIMARY_PERMIT_NUMBER")]
        public string primary_permit_number { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PRIMARY_PERMIT_APPLICATION_NUMBER")]
        public string primary_permit_application_number { get; set; }


        [DataMember]
        [ITGColumn(ColumnName = "PRIMARY_PERMIT_TYPE_ID")]
        public int primary_permit_type_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PRIMARY_PERMIT_TYPE_VALUE")]
        public string primary_permit_type_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "IS_MAJOR_APPLICANT")]
        public string is_major_applicant { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "IS_APPLICANT_INCLUDED_IN_PRINCIPLE_APPLICATION")]
        public string is_applicant_included_in_principle_application { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "IS_STUDY_PERMIT")]
        public string is_study_permit { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "IS_CURRENT_CITIZEN_OF_FIJI")]
        public string is_current_citizen_of_fiji { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PRINCIPAL_APPLICANT_IDENTITY_PROOF_NO")]
        public string principal_applicant_identity_proof_no { get; set; }



        [DataMember]
        [ITGColumn(ColumnName = "IS_ADDITIONAL_INFO_INCLUDE")]
        public string is_additional_info_include { get; set; }


    }
} 
