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
    [ITGTable(TableName = "APP_EXEMPTION_EXISTING_PERMIT_APPLICATION")]
   public class doExemptionExistingPermitApplication : doBase 
     { 
        [DataMember] 
        [ITGColumn(ColumnName = "EXEMPTION_EXISTING_PERMIT_APPLICATION_ID", IsPrimary = true, IsIdentity = true)]
        public long exemption_existing_permit_application_id  {get;set;} 

 
        [DataMember] 
        [ITGColumn(ColumnName = "PERMIT_TYPE_ID")]
        public int permit_type_id {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "START_DATE")]
        public string start_date  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "END_DATE")]
        public string end_date  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "PERMIT_STATUS_ID")]
        public int permit_status_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "PASSPORT_NUMBER")]
        public string passport_number  {get;set;} 
 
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
        [ITGColumn(ColumnName = "STATUS_ID")]
        public int status_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "STATUS_VALE")]
        public string status_value { get;set;}

        [DataMember]
        [ITGColumn(ColumnName = "PERMIT_NUMBER")]
        public string permit_number { get; set; }
        [DataMember]
        [ITGColumn(ColumnName = "PERMIT_APPLICATION_ID")]
        public long permit_application_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PERMIT_TYPE_VALUE")]
        public string permit_type_value { get; set; }
        [DataMember]
        [ITGColumn(ColumnName = "PERMIT_STATUS_VALUE")]
        public string permit_status_value { get; set; }

    } 
} 
