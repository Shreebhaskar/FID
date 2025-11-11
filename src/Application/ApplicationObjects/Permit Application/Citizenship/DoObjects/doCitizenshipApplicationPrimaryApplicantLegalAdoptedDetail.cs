using Galaxy.BaseObjects;
using Galaxy.Common;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    [ITGTable(TableName = "APP_CITIZENSHIP_APPLICATION_PRIMARY_APPLICANT_LEGAL_ADOPTED_DETAIL")]
   public class doCitizenshipApplicationPrimaryApplicantLegalAdoptedDetail : doBase 
     { 
        [DataMember] 
        [ITGColumn(ColumnName = "CITIZENSHIP_APPLICATION_PRIMARY_APPLICANT_LEGAL_ADOPTED_DETAIL_ID", IsPrimary = true, IsIdentity = true)]
        public long citizenship_application_primary_applicant_legal_adopted_detail_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "CITIZENSHIP_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID")]
        public long citizenship_application_primary_applicant_detail_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "DATE_OF_LEGAL_ADOPTION")]
        public DateTime? date_of_legal_adoption  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "COURT_ORDER_NO")]
        public string court_order_no { get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "NAME_OF_COURT")]
        public string name_of_court  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "NAME_OF_PERSON_IS_FAVOUS")]
        public string name_of_person_is_favous  {get;set;} 
 
    } 
} 
