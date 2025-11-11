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
    [ITGTable(TableName = "APP_RESIDENT_PERMIT_APPLICATION_PRIMARY_APPLICANT_CRIMINAL_OFFENCE_DETAILS")]
   public class doResidentPermitApplicationPrimaryApplicantCriminalOffenceDetails : doBase 
     { 
        [DataMember] 
        [ITGColumn(ColumnName = "RESIDENT_PERMIT_APPLICATION_PRIMARY_APPLICANT_CRIMINAL_OFFENCE_DETAILS_ID", IsPrimary = true, IsIdentity = true)]
        public long resident_permit_application_primary_applicant_criminal_offence_details_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "RESIDENT_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID")]
        public long resident_permit_application_primary_applicant_detail_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "DATE")]
        public DateTime? date  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "OFFENCE")]
        public string offence  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "SENTENCE")]
        public string sentence  {get;set;} 
 
    } 
} 
