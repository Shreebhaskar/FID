using Galaxy.BaseObjects;
using Galaxy.Common;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    [ITGTable(TableName = "APP_CITIZENSHIP_APPLICATION")]
   public class doCitizenshipApplication : doBase 
     { 
        [DataMember] 
        [ITGColumn(ColumnName = "CITIZENSHIP_APPLICATION_ID", IsPrimary = true, IsIdentity = true)]
        public long citizenship_application_id  {get;set;} 
 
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
        [ITGColumn(ColumnName = "APPLYING_PERIOD")]
        public string applying_period  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "INDUSTRY_TYPE_QUESTIONER")]
        public string industry_type_questioner  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "SKILL_SET_TYPE_VALUE")]
        public string skill_set_type_value  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "OLD_VALUE")]
        public string old_value  {get;set;}

        [DataMember]
        [ITGColumn(ColumnName = "CITIZENSHIP_AGE_TYPE_ID")]
        public int citizenship_age_type_id { get; set; }

        [DataMember] 
        [ITGColumn(ColumnName = "CITIZENSHIP_AGE_TYPE_VALUE")]
        public string citizenship_age_type_value { get;set;}



        [DataMember]
        [ITGColumn(ColumnName = "PERMIT_SUBTYPE_ID")]
        public int permit_subtype_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PERMIT_SUBTYPE_VALUE")]
        public string permit_subtype_value { get; set; }


        [DataMember]
        [ITGColumn(ColumnName = "COMMENTS")]
        public string comments { get; set; }


        [DataMember]
        [ITGColumn(ColumnName = "IS_ADDITIONAL_INFO_INCLUDE")]
        public string is_additional_info_include { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "UPLOADED_BY")]
        public string uploaded_by { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "UPLOADED_DATE")]
        public DateTime? uploaded_date { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "CERTIFICATE_DOCUMENT_ID")]
        public long certificate_document_id { get; set; }
    }
}
