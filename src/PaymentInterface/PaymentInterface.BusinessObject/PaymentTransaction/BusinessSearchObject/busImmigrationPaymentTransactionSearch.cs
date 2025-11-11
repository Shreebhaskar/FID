using Galaxy.BaseObjects;
using Galaxy.Common;
using PayGalax.BusinessObjects;
using System.Runtime.Serialization;

namespace PaymentInterface.BusinessObjects
{
    [DataContract]
    [Serializable]
    [ITGSearchBase(AliasName = "TRA")]
    public class busImmigrationPaymentTransactionSearch : busBaseSearch
    {
        private string _payment_transaction_no;
        private string _source_ref_no;


        [DataMember]
        [ITGSearchColumn(ColumnName = "TRA.PAYMENT_TRANSACTION_NO",Operator ="LIKE")]
        public string payment_transaction_no
        {
            get { return _payment_transaction_no; }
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
        [ITGSearchColumn(ColumnName = "TRA.SOURCE_REF_NO",Operator ="LIKE")]
        public string source_ref_no
        {
            get { return _source_ref_no; }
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
        [ITGSearchColumn(ColumnName = "TRA.PROVIDER_TYPE_VALUE", Operator = "=")]
        public string provider_type_value { get; set; }
        [DataMember]
        [ITGSearchColumn(ColumnName = "TRA.TRANSACTION_START_TIME", Operator = ">=")]
        public string transaction_start_time_from { get; set; }
        [DataMember]
        [ITGSearchColumn(ColumnName = "TRA.TRANSACTION_START_TIME", Operator = "<=")]
        public string transaction_start_time_to { get; set; }

        [DataMember]
        public string sort_column { get; set; }

        [DataMember]
        public bool sort_order { get; set; }

        public override string SearchQueryBase()
        {
            string qry = @"
SELECT TRA.PAYMENT_IMMIGRATION_TRANSACTION_ID,DBO.GETCONFIGDESCRIPTIONVALUES(TRA.SOURCE_REF_ID,TRA.SOURCE_REF_VALUE) SOURCE,
TRA.SOURCE_REF_NO,
SOURCE_PRIMARY_KEY,DBO.GETCONFIGDESCRIPTIONVALUES(TRA.PROVIDER_TYPE_ID,TRA.PROVIDER_TYPE_VALUE) PROVIDER,TRA.PROVIDER_TYPE_VALUE,TRA.PAYMENT_TRANSACTION_NO,
TRA.TRANSACTION_START_TIME,TRA.TRANSACTION_INITIATION_TIME,TRA.TRANSACTION_AMOUNT,TRA.TRANSACTION_FEES,ROUND(TRA.TRANSACTION_AMOUNT,TRA.TRANSACTION_FEES,2) TOTAL_AMOUNT,
TRA.PROVIDER_REQUEST_DATA,DBO.GETCONFIGDESCRIPTIONVALUES(TRA.PAYMENT_RESPONSE_CODE_ID,TRA.PAYMENT_RESPONSE_CODE_VALUE) PAYMENT_RESPONSE_STATUS,
TRA.PAYMENT_RESPONSE_CODE_VALUE ,
DBO.GETCONFIGDESCRIPTIONVALUES(TRA.TRANSACTION_STATUS_ID,TRA.TRANSACTION_STATUS_VALUE) TRANSACTION_STATUS
FROM APP_IMMIGRATION_PAYMENT_TRANSACTION TRA WITH(NOLOCK)
WHERE TRA.PROVIDER_TYPE_VALUE NOT IN('MPISA') and TRA.PAYMENT_RESPONSE_CODE_VALUE = 'INPRO'";
            return qry;
        }
    }
    public class busImmigrationPaymentTransactionSearchResultSet : busResultSet
    {
        [DataMember]
        [ITGResultSetColumn(ColumnName = "PAYMENT_IMMIGRATION_TRANSACTION_ID")]
        public long payment_immigration_transaction_id { get; set; }

        [DataMember]
        [ITGResultSetColumn(ColumnName = "SOURCE")]
        public string source { get; set; }
        [DataMember]
        [ITGResultSetColumn(ColumnName = "SOURCE_REF_NO")]
        public string source_ref_no { get; set; }
        [DataMember]
        [ITGResultSetColumn(ColumnName = "SOURCE_PRIMARY_KEY")]
        public long source_primary_key { get; set; }
        [DataMember]
        [ITGResultSetColumn(ColumnName = "PROVIDER")]
        public string provider { get; set; }
        [DataMember]
        [ITGResultSetColumn(ColumnName = "PROVIDER_TYPE_VALUE")]
        public string provider_type_value { get; set; }
        [DataMember]
        [ITGResultSetColumn(ColumnName = "PAYMENT_TRANSACTION_NO")]
        public string payment_transaction_no { get; set; }
        [DataMember]
        [ITGResultSetColumn(ColumnName = "TRANSACTION_START_TIME")]
        public DateTime? transaction_start_time { get; set; }
        [DataMember]
        [ITGResultSetColumn(ColumnName = "TRANSACTION_INITIATION_TIME")]
        public DateTime? transaction_initiation_time { get; set; }
        [DataMember]
        [ITGResultSetColumn(ColumnName = "TRANSACTION_AMOUNT")]
        public decimal transaction_amount { get; set; }
        [DataMember]
        [ITGResultSetColumn(ColumnName = "TRANSACTION_FEES")]
        public decimal transaction_fees { get; set; }
        [DataMember]
        [ITGResultSetColumn(ColumnName = "TOTAL_AMOUNT")]
        public decimal total_amount { get; set; }
        [DataMember]
        [ITGResultSetColumn(ColumnName = "PROVIDER_REQUEST_DATA")]
        public string provider_request_data { get; set; }
        [DataMember]
        [ITGResultSetColumn(ColumnName = "PAYMENT_RESPONSE_STATUS")]
        public string payment_response_status { get; set; }
        [DataMember]
        [ITGResultSetColumn(ColumnName = "PAYMENT_RESPONSE_CODE_VALUE")]
        public string payment_response_code_value { get; set; }
        [DataMember]
        [ITGResultSetColumn(ColumnName = "TRANSACTION_STATUS")]
        public string transaction_status { get; set; }

        public busBSPRequestMessage ibusBSPRequestMessage = new busBSPRequestMessage();
        [DataMember]
        public string PaymentGatewayUrl { get; set; }
    }
}
