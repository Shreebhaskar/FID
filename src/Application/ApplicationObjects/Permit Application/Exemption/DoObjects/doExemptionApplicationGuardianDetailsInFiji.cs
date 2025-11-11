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
    [ITGTable(TableName = "APP_EXEMPTION_APPLICATION_GUARDIAN_DETAILS_IN_FIJI")]
   public class doExemptionApplicationGuardianDetailsInFiji : doBase 
     { 
        [DataMember] 
        [ITGColumn(ColumnName = "EXEMPTION_APPLICATION_GUARDIAN_DETAILS_IN_FIJI_ID", IsPrimary = true, IsIdentity = true)]
        public long exemption_application_guardian_details_in_fiji_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "EXEMPTION_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID")]
        public long exemption_application_primary_applicant_detail_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "GIVEN_NAME")]
        public string given_name  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "SURE_NAME")]
        public string sure_name  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "DATE_OF_BIRTH")]
        public DateTime? date_of_birth  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "EMAIL_ID")]
        public string email_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "CONTACT_NO")]
        public string contact_no  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "CHILD_RELATIONSHIP_TO_GUARDIAN")]
        public string child_relationship_to_guardian { get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "RESIDENTIAL_ID")]
        public long residential_id  {get;set;}

        [DataMember]
        [ITGColumn(ColumnName = "GUARDIAN_RELATIONSHIP_TO_CHILD")]
        public string guardian_relationship_to_child { get; set; }

    } 
} 
