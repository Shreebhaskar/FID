using Galaxy.BaseObjects;
using Galaxy.Common;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    [ITGTable(TableName = "APP_STUDY_PERMIT_APPLICATION_PRIMARY_APPLICANT_RESIDENTIAL_ADDRESS_OF_DECADE")]
   public class doStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade : doBase 
     { 
        [DataMember] 
        [ITGColumn(ColumnName = "STUDY_PERMIT_APPLICATION_PRIMARY_APPLICANT_RESIDENTIAL_ADDRESS_OF_DECADE_ID", IsPrimary = true, IsIdentity = true)]
        public long study_permit_application_primary_applicant_residential_address_of_decade_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "STUDY_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID")]
        public long study_permit_application_primary_applicant_detail_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "FROM_DATE")]
        public DateTime? from_date  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "TO_DATE")]
        public DateTime? to_date  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "APPLICANT_TYPE_ID")]
        public int applicant_type_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "APPLICANT_TYPE_VALUE")]
        public string applicant_type_value  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "RESIDENTIAL_ADDRESS_ID")]
        public long residential_address_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "REFERENCE_ID")]
        public long reference_id  {get;set;}

        [DataMember]
        [ITGColumn(ColumnName = "SPOUSE_ADDRESS_ID")]
        public long spouse_address_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "SPOUSE_FROM_DATE")]
        public DateTime? spouse_from_date { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "SPOUSE_TO_DATE")]
        public DateTime? spouse_to_date { get; set; }

    } 
} 
