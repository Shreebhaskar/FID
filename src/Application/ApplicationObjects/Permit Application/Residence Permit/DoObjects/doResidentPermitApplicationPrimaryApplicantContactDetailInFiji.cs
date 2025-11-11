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
    [ITGTable(TableName = "APP_RESIDENT_PERMIT_APPLICATION_PRIMARY_APPLICANT_CONTACT_DETAIL_IN_FIJI")]
   public class doResidentPermitApplicationPrimaryApplicantContactDetailInFiji : doBase 
     { 
        [DataMember] 
        [ITGColumn(ColumnName = "RESIDENT_PERMIT_APPLICATION_PRIMARY_APPLICANT_CONTACT_DETAIL_IN_FIJI_ID", IsPrimary = true, IsIdentity = true)]
        public long resident_permit_application_primary_applicant_contact_detail_in_fiji_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "RESIDENT_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID")]
        public long resident_permit_application_primary_applicant_detail_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "NAME")]
        public string name  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "RELATIONSHIP_TYPE_ID")]
        public int relationship_type_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "RELATIONSHIP_TYPE_VALUE")]
        public string relationship_type_value  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "CONTACT_PERSON_RESIDENTIAL_ADDRESS_ID")]
        public int contact_person_residential_address_id  {get;set;} 
 
    } 
} 
