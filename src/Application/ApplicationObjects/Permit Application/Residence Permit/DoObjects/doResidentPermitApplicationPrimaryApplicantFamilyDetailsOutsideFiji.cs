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
    [ITGTable(TableName = "APP_RESIDENT_PERMIT_APPLICATION_PRIMARY_APPLICANT_FAMILY_DETAILS_OUTSIDE_FIJI")]
   public class doResidentPermitApplicationPrimaryApplicantFamilyDetailsOutsideFiji : doBase 
     { 
        [DataMember] 
        [ITGColumn(ColumnName = "RESIDENT_PERMIT_APPLICATION_PRIMARY_APPLICANT_FAMILY_DETAILS_OUTSIDE_FIJI_ID", IsPrimary = true, IsIdentity = true)]
        public long resident_permit_application_primary_applicant_family_details_outside_fiji_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "RESIDENT_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID")]
        public long resident_permit_application_primary_applicant_detail_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "NAME")]
        public string name  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "GENDER_ID")]
        public int gender_id { get;set;}

        [DataMember]
        [ITGColumn(ColumnName = "GENDER_VALUE")]
        public string gender_value { get; set; }

        [DataMember] 
        [ITGColumn(ColumnName = "DATE_OF_BIRTH")]
        public string date_of_birth  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "OCCUPATION")]
        public string occupation  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "COUNTRY_OF_RESIDENCE_ID")]
        public int country_of_residence_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "COUNTRY_OF_RESIDENCE_VALUE")]
        public string country_of_residence_value  {get;set;}

        [DataMember]
        [ITGColumn(ColumnName = "RELATIONSHIP_ID")]
        public int relationship_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "RELATIONSHIP_VALUE")]
        public string relationship_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "OTHER_RELATIONSHIP")]
        public string other_relationship { get; set; }


    }
} 
