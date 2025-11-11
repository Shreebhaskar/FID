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
    [ITGTable(TableName = "APP_EXEMPTION_APPLICATION_PRIMARY_APPLICANT_SPOUSE_RESIDENTIAL_DETAIL")]
   public class doExemptionApplicationPrimaryApplicantSpouseResidentialDetail : doBase 
     { 
        [DataMember] 
        [ITGColumn(ColumnName = "EXEMPTION_APPLICATION_PRIMARY_APPLICANT_SPOUSE_RESIDENTIAL_DETAIL_ID", IsPrimary = true, IsIdentity = true)]
        public long exemption_application_primary_applicant_spouse_residential_detail_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "EXEMPTION_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID")]
        public long exemption_application_primary_applicant_detail_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "PRIMARY_APPLICANT_FROM_DATE")]
        public DateTime? primary_applicant_from_date  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "PRIMARY_APPLICANT_TO_DATE")]
        public DateTime? primary_applicant_to_date  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "PRIMARY_APPLICANT_ADDRESS_ID")]
        public long primary_applicant_address_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "SPOUSE_FROM_DATE")]
        public DateTime? spouse_from_date  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "SPOUSE_TO_DATE")]
        public DateTime? spouse_to_date  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "SPOUSE_ADDRESS_ID")]
        public long spouse_address_id  {get;set;} 
 
    } 
} 
