using Galaxy.BaseObjects;
using Galaxy.Common;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    [ITGTable(TableName = "APP_CITIZENSHIP_APPLICANT_LOOSE_POSSESSION_OF_CERTIFICATE_DETAILS")]
   public class doCitizenshipApplicantLoosePossessionOfCertificateDetails : doBase 
     { 
        [DataMember] 
        [ITGColumn(ColumnName = "CITIZENSHIP_APPLICANT_LOOSE_POSSESSION_OF_CERTIFICATE_DETAILS_ID", IsPrimary = true, IsIdentity = true)]
        public long citizenship_applicant_loose_possession_of_certificate_details_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "CITIZENSHIP_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID")]
        public long citizenship_application_primary_applicant_detail_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "CITIZENSHIP_CERTIFICATE_NO")]
        public string citizenship_certificate_no  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "TYPE_OF_CERTIFICATE_LOOSE_ID")]
        public int type_of_certificate_loose_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "TYPE_OF_CERTIFICATE_LOOSE_VALUE")]
        public string type_of_certificate_loose_value  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "OTHER_TYPE_OF_CERTIFICATE_LOOSE")]
        public string other_type_of_certificate_loose  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "COMMENTS")]
        public string comments  {get;set;} 
 
    } 
} 
