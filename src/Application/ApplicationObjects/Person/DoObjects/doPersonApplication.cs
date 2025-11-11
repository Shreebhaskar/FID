using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    [ITGTable(TableName = "APP_PERSON_APPLICATION")]
   public class doPersonApplication : doBase 
     { 
        [DataMember] 
        [ITGColumn(ColumnName = "PERSON_APPLICATION_ID", IsPrimary = true, IsIdentity = true)]
        public long person_application_id { get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "PERSON_ID")]
        public long person_id { get;set;}

        [DataMember]
        [ITGColumn(ColumnName = "APPLICATION_ID")]
        public long application_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PERSON_PASSPORT_DETAIL_ID")]
        public long person_passport_detail_id { get; set; } 
        
        [DataMember] 
        [ITGColumn(ColumnName = "APPLICATION_TYPE_ID")]
        public int application_type_id { get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "APPLICATION_TYPE_VALUE")]
        public string application_type_value { get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "REFERENCE_ID")]
        public long reference_id  {get;set;} 
 
    } 
} 
