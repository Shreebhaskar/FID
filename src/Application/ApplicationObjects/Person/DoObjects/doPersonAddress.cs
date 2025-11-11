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
    [ITGTable(TableName = "APP_PERSON_ADDRESS")]
   public class doPersonAddress : doBase 
     { 
        [DataMember] 
        [ITGColumn(ColumnName = "PERSON_ADDRESS_ID", IsPrimary = true, IsIdentity = true)]
        public long person_address_id { get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "PERSON_ID")]
        public long person_id { get;set;}

        [DataMember]
        [ITGColumn(ColumnName = "RESIDENTIAL_ADDRESS_ID")]
        public long residential_address_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "POSTAL_ADDRESS_ID")]
        public long postal_address_id { get; set; }

        [DataMember] 
        [ITGColumn(ColumnName = "EFFECTIVE_DATE")]
        public DateTime? effective_date { get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "REFERENCE_ID")]
        public long reference_id  {get;set;} 
 
    } 
} 
