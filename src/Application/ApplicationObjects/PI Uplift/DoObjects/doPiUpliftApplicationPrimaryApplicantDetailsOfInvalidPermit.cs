using Galaxy.BaseObjects;
using Galaxy.Common;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    [ITGTable(TableName = "APP_PI_UPLIFT_APPLICATION_PRIMARY_APPLICANT_DETAILS_OF_INVALID_PERMIT")]
   public class doPiUpliftApplicationPrimaryApplicantDetailsOfInvalidPermit : doBase 
     { 
        [DataMember] 
        [ITGColumn(ColumnName = "PI_UPLIFT_APPLICATION_PRIMARY_APPLICANT_DETAILS_OF_INVALID_PERMIT_ID", IsPrimary = true, IsIdentity = true)]
        public long pi_uplift_application_primary_applicant_details_of_invalid_permit_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "PI_UPLIFT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID")]
        public long pi_uplift_application_primary_applicant_detail_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "PERMIT_NO")]
        public string permit_no  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "PERMIT_ISSUE_OR_GRANTED_DATE")]
        public DateTime? permit_issue_or_granted_date  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "PERMIT_EXPIRY_DATE")]
        public DateTime? permit_expiry_date  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "REASON_FOR_BREACH_PERMIT")]
        public string reason_for_breach_permit  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "EXPLANATION_FOR_PI_UPLIFT")]
        public string explanation_for_pi_uplift  {get;set;} 
 
    } 
} 
