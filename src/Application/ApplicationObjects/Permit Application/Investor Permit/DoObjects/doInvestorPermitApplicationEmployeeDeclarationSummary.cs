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
    [ITGTable(TableName = "APP_INVESTOR_PERMIT_APPLICATION_EMPLOYEE_DECLARATION_SUMMARY")]
   public class doInvestorPermitApplicationEmployeeDeclarationSummary : doBase 
     { 
        [DataMember] 
        [ITGColumn(ColumnName = "INVESTOR_PERMIT_APPLICATION_EMPLOYEE_DECLARATION_SUMMARY_ID", IsPrimary = true, IsIdentity = true)]
        public long investor_permit_application_employee_declaration_summary_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "INVESTOR_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID")]
        public long investor_permit_application_primary_applicant_detail_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "SIGNATURE")]
        public string signature  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "DATE")]
        public DateTime? date  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "OLD_VALUE")]
        public string old_value  {get;set;} 
 
    } 
} 
