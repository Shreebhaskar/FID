using Galaxy.BaseObjects;
using Galaxy.Common;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    [ITGTable(TableName = "APP_CITIZENSHIP_APPLICATION_PRIMARY_APPLICANT_PERMIT_DETAILS_OF_FIVE_YEARS")]
   public class doCitizenshipApplicationPrimaryApplicantPermitDetailsOfFiveYears : doBase 
     { 
        [DataMember] 
        [ITGColumn(ColumnName = "CITIZENSHIP_APPLICATION_PRIMARY_APPLICANT_PERMIT_DETAILS_OF_FIVE_YEARS_ID", IsPrimary = true, IsIdentity = true)]
        public long citizenship_application_primary_applicant_permit_details_of_five_years_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "CITIZENSHIP_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID")]
        public long citizenship_application_primary_applicant_detail_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "FROM_DATE")]
        public DateTime? from_date  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "TO_DATE")]
        public DateTime? to_date  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "PERMIT_TYPE_ID")]
        public int permit_type_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "PERMIT_TYPE_VALUE")]
        public string permit_type_value  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "PERMIT_NO")]
        public string permit_no  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "ADDRESS_ID")]
        public long address_id  {get;set;} 
 
    } 
} 
