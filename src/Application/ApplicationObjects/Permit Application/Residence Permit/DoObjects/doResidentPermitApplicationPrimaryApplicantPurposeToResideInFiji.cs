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
    [ITGTable(TableName = "APP_RESIDENT_PERMIT_APPLICATION_PRIMARY_APPLICANT_PURPOSE_TO_RESIDE_IN_FIJI")]
   public class doResidentPermitApplicationPrimaryApplicantPurposeToResideInFiji : doBase 
     { 
        [DataMember] 
        [ITGColumn(ColumnName = "RESIDENT_PERMIT_APPLICATION_PRIMARY_APPLICANT_PURPOSE_TO_RESIDE_IN_FIJI_ID", IsPrimary = true, IsIdentity = true)]
        public long resident_permit_application_primary_applicant_purpose_to_reside_in_fiji_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "RESIDENT_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID")]
        public long resident_permit_application_primary_applicant_detail_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "SURE_NAME")]
        public string sure_name  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "FORE_NAME")]
        public string fore_name  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "RELATIONSHIP_ID")]
        public int relationship_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "RELATIONSHIP_VALUE")]
        public string relationship_value  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "REASON_TO_RESIDE_IN_FIJI")]
        public string reason_to_reside_in_fiji  {get;set;}

        [DataMember]
        [ITGColumn(ColumnName = "PERMIT_OR_CITIZEN_TYPE_ID")]
        public int permit_or_citizen_type_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PERMIT_OR_CITIZEN_TYPE_VALUE")]
        public string permit_or_citizen_type_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PERMIT_OR_VISA_NO")]
        public string permit_or_visa_no { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "OTHER_RELATIONSHIP")]
        public string other_relationship { get; set; }

    } 
} 
