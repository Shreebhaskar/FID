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
    [ITGTable(TableName = "APP_PERSON")]
   public class doPerson : doBase 
     { 
        [DataMember] 
        [ITGColumn(ColumnName = "PERSON_ID", IsPrimary = true, IsIdentity = true)]
        public long person_id { get;set;}


        [DataMember]
        [ITGColumn(ColumnName = "GIVENNAME")]
        public string givenname { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "SURNAME")]
        public string surname { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "DATE_OF_BIRTH")]
        public DateTime? date_of_birth { get; set; }

        [DataMember] 
        [ITGColumn(ColumnName = "GENDER_ID")]
        public int gender_id { get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "GENDER_VALUE")]
        public string gender_value { get;set;}

        [DataMember]
        [ITGColumn(ColumnName = "MARITAL_STATUS_ID")]
        public int marital_status_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "MARITAL_STATUS_VALUE")]
        public string marital_status_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "FATHER_NAME")]
        public string father_name { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "MOTHER_NAME")]
        public string mother_name { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "GAURDIAN_NAME")]
        public string gaurdian_name { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "SPOUSE_NAME")]
        public string spouse_name { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "APPLICANT_TYPE_ID")]
        public int applicant_type_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "APPLICANT_TYPE_VALUE")]
        public string applicant_type_value { get; set; }

        [DataMember] 
        [ITGColumn(ColumnName = "REFERENCE_ID")]
        public long reference_id  {get;set;} 
 
    } 
} 
