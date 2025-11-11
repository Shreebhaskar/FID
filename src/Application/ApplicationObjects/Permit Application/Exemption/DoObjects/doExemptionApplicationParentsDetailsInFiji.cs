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
    [ITGTable(TableName = "APP_EXEMPTION_APPLICATION_PARENTS_DETAILS_IN_FIJI")]
   public class doExemptionApplicationParentsDetailsInFiji : doBase 
     { 
        [DataMember] 
        [ITGColumn(ColumnName = "EXEMPTION_APPLICATION_PARENTS_DETAILS_IN_FIJI_ID", IsPrimary = true, IsIdentity = true)]
        public long exemption_application_parents_details_in_fiji_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "EXEMPTION_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID")]
        public long exemption_application_primary_applicant_detail_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "GIVEN_NAME")]
        public string given_name  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "SURE_NAME")]
        public string sure_name  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "DATE_OF_BIRTH")]
        public DateTime? date_of_birth  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "COUNTRY_OF_BIRTH_ID")]
        public int country_of_birth_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "COUNTRY_OF_BIRTH_VALUE")]
        public string country_of_birth_value  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "GENDER_ID")]
        public int gender_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "GENDER_VALUE")]
        public string gender_value  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "RELATIONSHIP_ID")]
        public int relationship_id { get;set;}

        [DataMember]
        [ITGColumn(ColumnName = "RELATIONSHIP_VALUE")]
        public string relationship_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "COUNTRY_OF_CITIZENSHIP_ID")]
        public int country_of_citizenship_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "COUNTRY_OF_CITIZENSHIP_VALUE")]
        public string country_of_citizenship_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "RESIDENTIAL_ID")]
        public long residential_id { get; set; }
    } 
} 
