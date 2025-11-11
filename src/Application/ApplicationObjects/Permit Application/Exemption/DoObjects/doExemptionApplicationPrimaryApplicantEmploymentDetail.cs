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
    [ITGTable(TableName = "APP_EXEMPTION_APPLICATION_PRIMARY_APPLICANT_EMPLOYMENT_DETAIL")]
   public class doExemptionApplicationPrimaryApplicantEmploymentDetail : doBase 
     { 
        [DataMember] 
        [ITGColumn(ColumnName = "EXEMPTION_APPLICATION_PRIMARY_APPLICANT_EMPLOYMENT_DETAIL_ID", IsPrimary = true, IsIdentity = true)]
        public long exemption_application_primary_applicant_employment_detail_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "EXEMPTION_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID")]
        public long exemption_application_primary_applicant_detail_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "FOREIGN_ORGANIZATION_NAME")]
        public string foreign_organization_name  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "FOREIGN_POSITION")]
        public string foreign_position  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "FOREGIN_COUNTRY_ID")]
        public int foregin_country_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "FOREGIN_COUNTRY_VALUE")]
        public string foregin_country_value  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "LOCAL_ORGANIZATION_NAME")]
        public string local_organization_name  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "LOCAL_POSITION")]
        public string local_position  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "DURATION_OF_CONTRACT")]
        public string duration_of_contract  {get;set;}
        [DataMember]
        [ITGColumn(ColumnName = "NAME_FOR_YOUR_WORK_IN_DIPLOMATIC")]
        public string name_for_your_work_in_diplomatic { get; set; }


    }
} 
