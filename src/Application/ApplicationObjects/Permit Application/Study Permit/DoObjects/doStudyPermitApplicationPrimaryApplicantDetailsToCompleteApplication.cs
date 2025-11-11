using Galaxy.BaseObjects;
using Galaxy.Common;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    [ITGTable(TableName = "APP_STUDY_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAILS_TO_COMPLETE_APPLICATION")]
   public class doStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication : doBase 
     { 
        [DataMember] 
        [ITGColumn(ColumnName = "STUDY_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAILS_TO_COMPLETE_APPLICATION_ID", IsPrimary = true, IsIdentity = true)]
        public long study_permit_application_primary_applicant_details_to_complete_application_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "STUDY_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID")]
        public long study_permit_application_primary_applicant_detail_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "NAME")]
        public string name  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "ADDRESS_ID")]
        public long address_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "REFERENCE_ID")]
        public long reference_id  {get;set;} 
 
    } 
} 
