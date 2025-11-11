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
    [ITGTable(TableName = "APP_INVESTOR_PERMIT_APPLICATION_COMPANY_DETAIL")]
   public class doInvestorPermitApplicationCompanyDetail : doBase 
     { 
        [DataMember] 
        [ITGColumn(ColumnName = "INVESTOR_PERMIT_APPLICATION_COMPANY_DETAIL_ID", IsPrimary = true, IsIdentity = true)]
        public long investor_permit_application_company_detail_id { get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "INVESTOR_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID")]
        public long investor_permit_application_primary_applicant_detail_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "ORGANIZATION_NAME")]
        public string organization_name  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "ORGANIZATION_ADDRESS_ID")]
        public long organization_address_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "TYPE_OF_BUSINESS_ID")]
        public int type_of_business_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "TYPE_OF_BUSINESS_VALUE")]
        public string type_of_business_value  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "INDUSTRY_TYPE_ID")]
        public int industry_type_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "INDUSTRY_TYPE_VALUE")]
        public string industry_type_value  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "EMAIL_ID")]
        public string email_id  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "MOBILE_NO")]
        public string mobile_no  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "POSITION_IN_COMPANY")]
        public string position_in_company  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "DUTIES_OF_POSITION")]
        public string duties_of_position  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "COMMENCEMENT_DATE")]
        public DateTime? commencement_date  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "YEARS_OF_INVESTMENT_EXPERIENCE")]
        public string years_of_investment_experience  {get;set;} 
 
        [DataMember] 
        [ITGColumn(ColumnName = "OLD_VALUE")]
        public string old_value  {get;set;}

        [DataMember]
        [ITGColumn(ColumnName = "OTHER_TYPE_OF_BUSINESS")]
        public string other_type_of_business { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "OTHER_INDUSTRY_TYPE")]
        public string other_industry_type { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "TYPE_OF_BUSINESS_DETAILS")]
        public string type_of_business_details { get; set; }

    } 
} 
