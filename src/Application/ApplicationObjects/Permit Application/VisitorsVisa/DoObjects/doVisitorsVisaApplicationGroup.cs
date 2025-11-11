using Galaxy.BaseObjects;
using Galaxy.Common;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    [ITGTable(TableName = "APP_VISITORS_VISA_APPLICATION_GROUP")]
   public class doVisitorsVisaApplicationGroup : doBase 
     { 
        [DataMember] 
        [ITGColumn(ColumnName = "VISITORS_VISA_APPLICATION_GROUP_ID", IsPrimary = true, IsIdentity = true)]
        public long visitors_visa_application_group_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "VISITORS_VISA_GROUP_REF_NO")]
        public string visitors_visa_group_ref_no { get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "VISITORS_VISA_GROUP_NAME")]
        public string visitors_visa_group_name  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "STATUS_ID")]
        public int status_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "STATUS_VALUE")]
        public string status_value  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "REFERENCE_ID")]
        public long reference_id  {get;set;}


        [DataMember]
        [ITGColumn(ColumnName = "NATUE_OF_GROUP_ID")]
        public int natue_of_group_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "NATUE_OF_GROUP_VALUE")]
        public string natue_of_group_value { get; set; }

    } 
} 
