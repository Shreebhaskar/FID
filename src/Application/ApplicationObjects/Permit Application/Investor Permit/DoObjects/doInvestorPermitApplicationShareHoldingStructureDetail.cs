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
    [ITGTable(TableName = "APP_INVESTOR_PERMIT_APPLICATION_SHARE_HOLDING_STRUCTURE_DETAIL")]
   public class doInvestorPermitApplicationShareHoldingStructureDetail : doBase 
     { 
        [DataMember] 
        [ITGColumn(ColumnName = "INVESTOR_PERMIT_APPLICATION_SHARE_HOLDING_STRUCTURE_DETAIL_ID", IsPrimary = true, IsIdentity = true)]
        public long investor_permit_application_share_holding_structure_detail_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "INVESTOR_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID")]
        public long investor_permit_application_primary_applicant_detail_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "NAME")]
        public string name  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "SHARE_HOLDING_PERCENTAGE", Precision = 5, Scale  = 2)]
        public decimal share_holding_percentage  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "MONETARY_VALUE", Precision = 18, Scale  = 2)]
        public decimal monetary_value  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "VOUTING_RIGHTS", Precision = 5, Scale  = 2)]
        public decimal vouting_rights  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "OLD_VALUE")]
        public string old_value  {get;set;} 
 
    } 
} 
