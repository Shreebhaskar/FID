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
    [ITGTable(TableName = "APP_INVESTOR_PERMIT_APPLICATION_INVESTMENT_THRESHOLD")]
   public class doInvestorPermitApplicationInvestmentThreshold : doBase 
     { 
        [DataMember] 
        [ITGColumn(ColumnName = "INVESTOR_PERMIT_APPLICATION_INVESTMENT_THRESHOLD_ID", IsPrimary = true, IsIdentity = true)]
        public long investor_permit_application_investment_threshold_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "INVESTOR_PERMIT_APPLICATION_COMPANY_DETAIL_ID")]
        public long investor_permit_application_company_detail_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "INVESTMENT_AMOUNT", Precision = 18, Scale  = 2)]
        public decimal investment_amount  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "PROJECTED_RETURN_OF_INVESTMENT", Precision = 18, Scale  = 2)]
        public decimal projected_return_of_investment  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "BUSINESS_EXPANSION_PLAN")]
        public string business_expansion_plan  {get;set;} 
 
    } 
} 
