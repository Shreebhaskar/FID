using Galaxy.BaseObjects;
using Galaxy.Common;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    [ITGTable(TableName = "APP_VISITORS_VISA_APPLICATION_PRIMARY_APPLICANT_CONTACT_DETAIL_IN_FIJI")]
   public class doVisitorsVisaApplicationPrimaryApplicantContactDetailInFiji : doBase 
     { 
        [DataMember] 
        [ITGColumn(ColumnName = "VISITORS_VISA_APPLICATION_PRIMARY_APPLICANT_CONTACT_DETAIL_IN_FIJI_ID", IsPrimary = true, IsIdentity = true)]
        public long visitors_visa_application_primary_applicant_contact_detail_in_fiji_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "VISITORS_VISA_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID")]
        public long visitors_visa_application_primary_applicant_detail_id  {get;set;} 
 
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
        public long contact_person_residential_address_id { get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "REFERENCE_ID")]
        public long reference_id  {get;set;}

        [DataMember]
        [ITGColumn(ColumnName = "CONTACT_NO")]
        public string contact_no { get; set; }

    } 
} 
