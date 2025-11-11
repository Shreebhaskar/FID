using Galaxy.BaseObjects;
using Galaxy.Common;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    [ITGTable(TableName = "APP_STUDY_PERMIT_APPLICATION_PRIMARY_APPLICANT_CRIMINAL_OFFENCE_DETAILS")]
   public class doStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails : doBase 
     { 
        [DataMember] 
        [ITGColumn(ColumnName = "STUDY_PERMIT_APPLICATION_PRIMARY_APPLICANT_CRIMINAL_OFFENCE_DETAILS_ID", IsPrimary = true, IsIdentity = true)]
        public long study_permit_application_primary_applicant_criminal_offence_details_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "STUDY_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID")]
        public long study_permit_application_primary_applicant_detail_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "DATE")]
        public DateTime? date  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "OFFENCE")]
        public string offence  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "SENTENCE")]
        public string sentence  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "REFERENCE_ID")]
        public long reference_id  {get;set;} 
 
    } 
} 
