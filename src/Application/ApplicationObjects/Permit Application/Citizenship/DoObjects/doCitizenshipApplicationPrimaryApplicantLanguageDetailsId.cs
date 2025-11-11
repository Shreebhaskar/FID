using Galaxy.BaseObjects;
using Galaxy.Common;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    [ITGTable(TableName = "CITIZENSHIP_APPLICATION_PRIMARY_APPLICANT_LANGUAGE_DETAILS_ID")]
   public class doCitizenshipApplicationPrimaryApplicantLanguageDetailsId : doBase 
     { 
        [DataMember] 
        [ITGColumn(ColumnName = "CITIZENSHIP_APPLICATION_PRIMARY_APPLICANT_LANGUAGE_DETAILS_ID", IsPrimary = true, IsIdentity = true)]
        public long citizenship_application_primary_applicant_language_details_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "CITIZENSHIP_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID")]
        public long citizenship_application_primary_applicant_detail_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "LANGUAGE_NAME")]
        public string language_name  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "LANGUAGE_TYPE_ID")]
        public int language_type_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "LANGUAGE_TYPE_VALUE")]
        public string language_type_value  {get;set;} 
 
    } 
} 
