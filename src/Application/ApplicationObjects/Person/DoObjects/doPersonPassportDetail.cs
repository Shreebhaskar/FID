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
    [ITGTable(TableName = "APP_PERSON_PASSPORT_DETIAL")]
   public class doPersonPassportDetail : doBase 
     { 
        [DataMember] 
        [ITGColumn(ColumnName = "PERSON_PASSPORT_DETAIL_ID", IsPrimary = true, IsIdentity = true)]
        public long person_passport_detail_id { get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "PERSON_ID")]
        public long person_id { get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "PASSPORT_NO")]
        public string passport_no { get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "NATIONALITY_ID")]
        public int nationality_id { get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "NATIONALITY_VALUE")]
        public string nationality_value { get;set;}
 
        [DataMember] 
        [ITGColumn(ColumnName = "DATE_OF_ISSUE")]
        public DateTime? date_of_issue { get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "DATE_OF_EXPIRY")]
        public DateTime? date_of_expiry { get;set;}

        [DataMember]
        [ITGColumn(ColumnName = "PLACE_OF_ISSUE")]
        public string place_of_issue { get; set; }

        [DataMember] 
        [ITGColumn(ColumnName = "REFERENCE_ID")]
        public long reference_id  {get;set;} 
 
    } 
} 
