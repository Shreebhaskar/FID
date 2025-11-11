using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busOnlinePaymentVerificationSearch : busBaseSearch
    {
        private string _source_ref_no;
        private string _payment_transaction_no;

        [DataMember]
        [ITGSearchColumn(ColumnName = "PA.PERMIT_APPLICATION_NO", Operator = "Like")]
        public string source_ref_no
        {
            get => _source_ref_no;
            set 
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    value = value.Replace("%", "");
                    _source_ref_no = "%" + value + "%";
                }
            }
        }
        [DataMember]
        [ITGSearchColumn(ColumnName = "PT.PAYMENT_TRANSACTION_NO", Operator = "Like")]
        public string payment_transaction_no
        {
            get => _payment_transaction_no;
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    value = value.Replace("%", "");
                    _payment_transaction_no = "%" + value + "%";
                }
            }
        }
        [DataMember]
        [ITGSearchColumn(ColumnName = "PT.PROVIDER_TYPE_VALUE", Operator = "=")]
        public string provider_type_value { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "PT.PAYMENT_RESPONSE_CODE_VALUE", Operator = "=")]
        public string payment_response_code_value { get; set; }
        [DataMember]
        [ITGSearchColumn(ColumnName = "PT.PROVIDER_TYPE_VALUE", Operator = "!=")]
        public string not_in_provider_type_value { get; set; }


        [DataMember]
        public bool isortorder { get; set; }

        [DataMember]
        public string isortcolumn { get; set; }
        public override string SearchQueryBase()
        {
            string qry = @"select PT.PAYMENT_IMMIGRATION_TRANSACTION_ID,PA.PERMIT_APPLICATION_NO, 
case when(PA.PERMIT_CATEGORY_VALUE = 'WRKPR') then concat(WPAPA.GIVEN_NAMES, ' ', WPAPA.SURNAME) 
when (PA.PERMIT_CATEGORY_VALUE = 'INVPR') then CONCAT(IPAPA.GIVEN_NAMES, ' ', IPAPA.SURNAME)
end as APPLICANT_NAME,
case when(PA.PERMIT_CATEGORY_VALUE = 'WRKPR') then AE.ORGANIZATION_NAME 
when (PA.PERMIT_CATEGORY_VALUE = 'INVPR') then CONCAT(IU.FIRST_NAME, ' ', IU.LAST_NAME)
end as EMPLOYER_INDIVIDUAL_NAME,PT.PAYMENT_TRANSACTION_NO,
dbo.GetConfigDescriptionValues(PM.PROVIDER_CATEGORY_ID,PM.PROVIDER_CATEGORY_VALUE) as WALLET_BANK,
dbo.GetConfigDescriptionValues(pt.PROVIDER_TYPE_ID, pt.PROVIDER_TYPE_VALUE) as PROVIDER,
PT.TRANSACTION_AMOUNT, PT.TRANSACTION_FEES, PT.TRANSACTION_AMOUNT + PT.TRANSACTION_FEES as TOTAL_TRANSACTION_AMOUNT
,PT.TRANSACTION_INITIATION_TIME,dbo.GetConfigDescriptionValues(PT.PAYMENT_RESPONSE_CODE_ID,PT.PAYMENT_RESPONSE_CODE_VALUE)PAYMENT_RESPONSE_CODE
from APP_IMMIGRATION_PAYMENT_TRANSACTION PT with(nolock)
LEFT JOIN APP_PROVIDER_MASTER PM ON PT.PROVIDER_TYPE_VALUE = PM.PROVIDER_TYPE_VALUE
join APP_PERMIT_APPLICATION PA with(nolock) on PA.PERMIT_APPLICATION_ID = PT.SOURCE_PRIMARY_KEY
left join APP_WORK_PERMIT_APPLICATION WPA with(nolock) on WPA.PERMIT_APPLICATION_ID = PA.PERMIT_APPLICATION_ID
left join APP_WORK_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL WPAPA with(nolock) on WPAPA.WORK_PERMIT_APPLICATION_ID = WPA.WORK_PERMIT_APPLICATION_ID
left join APP_INVESTOR_PERMIT_APPLICATION IPA with(nolock) on IPA.PERMIT_APPLICATION_ID = PA.PERMIT_APPLICATION_ID
left join APP_INVESTOR_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL IPAPA with(nolock) on IPAPA.INVESTOR_PERMIT_APPLICATION_ID = IPA.INVESTOR_PERMIT_APPLICATION_ID
left join APP_EMPLOYER AE with(nolock) on AE.EMPLOYER_ID = PA.APPLIED_FOR_EMPLOYER_ID
left join APP_INDIVIDUAL_USER IU with(nolock) on IU.INDIVIDUAL_USER_ID = PA.APPLIED_BY_SOURCE_ID
";
            return qry;
        }
    }

    public partial class busOnlinePaymentVerificationSearchResultSet : busResultSet
    {

        [ITGResultSetColumn(ColumnName = "PAYMENT_IMMIGRATION_TRANSACTION_ID")]
        public long payment_immigration_transaction_id { get; set; }
        [ITGResultSetColumn(ColumnName = "PERMIT_APPLICATION_NO")]
        public string permit_application_no { get; set; }

        [ITGResultSetColumn(ColumnName = "APPLICANT_NAME")]
        public string applicant_name { get; set; }
        [ITGResultSetColumn(ColumnName = "EMPLOYER_INDIVIDUAL_NAME")]
        public string employer_individual_name { get; set; }
        [ITGResultSetColumn(ColumnName = "PAYMENT_TRANSACTION_NO")]
        public string payment_transaction_no { get; set; }
        [ITGResultSetColumn(ColumnName = "WALLET_BANK")]
        public string wallet_bank { get; set; }
        [ITGResultSetColumn(ColumnName = "PROVIDER")]
        public string provider { get; set; }
        [ITGResultSetColumn(ColumnName = "TRANSACTION_AMOUNT")]
        public decimal transaction_amount { get; set; }
        [ITGResultSetColumn(ColumnName = "TRANSACTION_FEES")]
        public decimal transaction_fees { get; set; }
        [ITGResultSetColumn(ColumnName = "TOTAL_TRANSACTION_AMOUNT")]
        public decimal total_transaction_amount { get; set; }
        [ITGResultSetColumn(ColumnName = "TRANSACTION_INITIATION_TIME")]
        public DateTime? transaction_initiation_time { get; set; }
        [ITGResultSetColumn(ColumnName = "PAYMENT_RESPONSE_CODE")]
        public string payment_response_code { get; set; }

    }
}
