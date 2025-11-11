using Galaxy.BaseObjects;
using Galaxy.Common;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    [ITGTable(TableName = "APP_VISITORS_VISA_APPLICATION_PRIMARY_APPLICANT_TRAVEL_DETAIL")]
   public class doVisitorsVisaApplicationPrimaryApplicantTravelDetail : doBase 
     { 
        [DataMember] 
        [ITGColumn(ColumnName = "VISITORS_VISA_APPLICATION_PRIMARY_APPLICANT_TRAVEL_DETAIL_ID", IsPrimary = true, IsIdentity = true)]
        public long visitors_visa_application_primary_applicant_travel_detail_id { get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "VISITORS_VISA_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID")]
        public long visitors_visa_application_primary_applicant_detail_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "DETAILS_OF_ONWARD_AND_RETURN_TICKET")]
        public string details_of_onward_and_return_ticket { get;set;} 
  
        [DataMember] 
        [ITGColumn(ColumnName = "IS_APPLIED_FOR_PERMIT_BEFORE")]
        public string is_applied_for_permit_before  {get;set;}

        [DataMember] 
        [ITGColumn(ColumnName = "REFERENCE_ID")]
        public long reference_id  {get;set;}

    }
} 
