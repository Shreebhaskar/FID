using Galaxy.BaseObjects;
using Galaxy.Common;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    [ITGTable(TableName = "APP_CITIZENSHIP_APPLICATION_PRIMARY_APPLICANT_PARENTS_BECOMING_FIJI_CITIZEN_DETAILS")]
   public class doCitizenshipApplicationPrimaryApplicantParentsBecomingFijiCitizenDetails : doBase 
     { 
        [DataMember] 
        [ITGColumn(ColumnName = "CITIZENSHIP_APPLICATION_PRIMARY_APPLICANT_PARENTS_BECOMING_FIJI_CITIZEN_DETAIL_ID", IsPrimary = true, IsIdentity = true)]
        public long citizenship_application_primary_applicant_parents_becoming_fiji_citizen_detail_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "CITIZENSHIP_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID")]
        public long citizenship_application_primary_applicant_detail_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "CITIZEN_NO")]
        public string citizen_no  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "DATE_OF_CITIZEN")]
        public DateTime? date_of_citizen  {get;set;} 
 
    } 
} 
