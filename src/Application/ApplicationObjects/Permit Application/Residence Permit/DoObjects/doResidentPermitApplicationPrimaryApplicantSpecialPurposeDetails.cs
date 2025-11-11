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
    [ITGTable(TableName = "APP_RESIDENT_PERMIT_APPLICATION_PRIMARY_APPLICANT_SPECIAL_PURPOSE_DETAILS")]
   public class doResidentPermitApplicationPrimaryApplicantSpecialPurposeDetails : doBase 
     { 
        [DataMember] 
        [ITGColumn(ColumnName = "RESIDENT_PERMIT_APPLICATION_PRIMARY_APPLICANT_SPECIAL_PURPOSE_DETAILS_ID", IsPrimary = true, IsIdentity = true)]
        public long resident_permit_application_primary_applicant_special_purpose_details_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "RESIDENT_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID")]
        public long resident_permit_application_primary_applicant_detail_id { get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "DURATION_OF_STAY_IN_FIJI")]
        public int duration_of_stay_in_fiji  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "DURATION_OF_STAY_ID")]
        public int duration_of_stay_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "DURATION_OF_STAY_VALUE")]
        public string duration_of_stay_value  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "NAME_OF_MEDICAL_INSTITUTION")]
        public string name_of_medical_institution  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "FINANCIAL_SUPPORT_IN_FIJI")]
        public string financial_support_in_fiji  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "OTHER_REASONS")]
        public string other_reasons  {get;set;} 
 
    } 
} 
