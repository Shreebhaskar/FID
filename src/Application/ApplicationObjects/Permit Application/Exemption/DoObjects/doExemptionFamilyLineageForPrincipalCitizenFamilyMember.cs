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
    [ITGTable(TableName = "APP_EXEMPTION_FAMILY_LINEAGE_FOR_PRINCIPAL_CITIZEN_FAMILY_MEMBER")]
   public class doExemptionFamilyLineageForPrincipalCitizenFamilyMember : doBase 
     { 
        [DataMember] 
        [ITGColumn(ColumnName = "EXEMPTION_FAMILY_LINEAGE_FOR_PRINCIPAL_CITIZEN_FAMILY_MEMBER_ID", IsPrimary = true, IsIdentity = true)]
        public long exemption_family_lineage_for_principal_citizen_family_member_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "EXEMPTION_APPLICATION_PRIMARY_APPLICANT_FAMILY_MEMBER_DETAIL_ID")]
        public long exemption_application_primary_applicant_family_member_detail_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "FULL_NAME")]
        public string full_name  {get;set;} 
 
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
        public int relationship_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "RELATIONSHIP_VALUE")]
        public string relationship_value  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "DATE_OF_BIRTH")]
        public DateTime? date_of_birth  {get;set;} 
 
    } 
} 
