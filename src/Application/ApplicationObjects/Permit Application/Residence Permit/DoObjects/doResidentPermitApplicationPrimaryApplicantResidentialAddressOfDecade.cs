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
    [ITGTable(TableName = "APP_RESIDENT_PERMIT_APPLICATION_PRIMARY_APPLICANT_RESIDENTIAL_ADDRESS_OF_DECADE")]
   public class doResidentPermitApplicationPrimaryApplicantResidentialAddressOfDecade : doBase 
     { 
        [DataMember] 
        [ITGColumn(ColumnName = "RESIDENT_PERMIT_APPLICATION_PRIMARY_APPLICANT_RESIDENTIAL_ADDRESS_OF_DECADE_ID", IsPrimary = true, IsIdentity = true)]
        public long resident_permit_application_primary_applicant_residential_address_of_decade_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "RESIDENT_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID")]
        public long resident_permit_application_primary_applicant_detail_id  {get;set;} 
 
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
        [ITGColumn(ColumnName = "SPOUSE_ADDRESS_ID")]
        public long spouse_address_id { get; set; }



        [DataMember]
        [ITGColumn(ColumnName = "SPOUSE_FROM_DATE")]
        public DateTime? spouse_from_date { get; set; }


        [DataMember]
        [ITGColumn(ColumnName = "SPOUSE_TO_DATE")]
        public DateTime? spouse_to_date { get; set; }


        [DataMember]
        [ITGColumn(ColumnName = "RESIDENTIAL_ADDRESS_ID")]
        public long residential_address_id { get; set; }
    }
} 
