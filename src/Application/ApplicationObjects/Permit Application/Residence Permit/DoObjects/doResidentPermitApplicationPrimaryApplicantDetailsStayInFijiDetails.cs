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
    [ITGTable(TableName = "APP_RESIDENT_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAILS_STAY_IN_FIJI_DETAILS")]
   public class doResidentPermitApplicationPrimaryApplicantDetailsStayInFijiDetails : doBase 
     { 
        [DataMember] 
        [ITGColumn(ColumnName = "RESIDENT_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAILS_STAY_IN_FIJI_DETAILS_ID", IsPrimary = true, IsIdentity = true)]
        public long resident_permit_application_primary_applicant_details_stay_in_fiji_details_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "RESIDENT_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAILS_STAY_IN_FIJI_ID")]
        public long resident_permit_application_primary_applicant_details_stay_in_fiji_id  {get;set;} 
 
    } 
} 
