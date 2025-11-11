using Galaxy.BaseObjects;
using Galaxy.Common;
 using System; 
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;

using System.Threading.Tasks; 

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    [ITGTable(TableName = "APP_RESIDENT_PERMIT_APPLICATION_PRIMARY_APPLICANT_PREVIOUS_VISIT_TO_FIJI")]
   public class doResidentPermitApplicationPrimaryApplicantPreviousVisitToFiji : doBase 
     { 
        [DataMember] 
        [ITGColumn(ColumnName = "RESIDENT_PERMIT_APPLICATION_PRIMARY_APPLICANT_PREVIOUS_VISIT_TO_FIJI_ID", IsPrimary = true, IsIdentity = true)]
        public long resident_permit_application_primary_applicant_previous_visit_to_fiji_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "RESIDENT_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID")]
        public long resident_permit_application_primary_applicant_detail_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "FROM_DATE")]
        public DateTime? from_date  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "TO_DATE")]
        public DateTime? to_date  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "PERMIT_TYPE_ID")]
        public int permit_type_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "PERMIT_TYPE_VALUE")]
        public string permit_type_value  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "PERMIT_NO")]
        public string permit_no  {get;set;} 
 
    } 
} 
