using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;

namespace PaymentInterface.BusinessObjects
{
    [DataContract]
    [Serializable]
    [ITGTable(TableName = "app_immigration_payment_transaction")]
    public class doImmigrationPaymentTransaction : doBase
    {
        [DataMember]
        [ITGColumn(ColumnName = "PAYMENT_IMMIGRATION_TRANSACTION_ID", IsIdentity = true, IsPrimary = true)]
        public long payment_immigration_transaction_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "SOURCE_REF_ID")]
        public int source_ref_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "SOURCE_REF_VALUE")]
        public string source_ref_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "SOURCE_PRIMARY_KEY")]
        public long source_primary_key { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PROVIDER_TYPE_ID")]
        public int provider_type_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PROVIDER_TYPE_VALUE")]
        public string provider_type_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PAYMENT_TRANSACTION_NO")]
        public string payment_transaction_no { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "ORDER_ID")]
        public long order_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "REQUEST_ID")]
        public long request_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "TRANSACTION_REF_NO")]
        public string transaction_ref_no { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PAYMENT_ID")]
        public string payment_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "TRANSACTION_ID")]
        public string transaction_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "CARD_TYPE")]
        public string card_type { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "TRANSACTION_INITIATION_TIME")]
        public DateTime? transaction_initiation_time { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PAYER_MOBILE_NO")]
        public string payer_mobile_no { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "TRANSACTION_AMOUNT", Precision = 18, Scale = 2)]
        public decimal transaction_amount { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "TRANSACTION_FEES", Precision = 18, Scale = 2)]
        public decimal transaction_fees { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PROVIDER_RETURN_URL")]
        public string provider_return_url { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "RESPONSE_CODE")]
        public string response_code { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "RESPONSE_CODE_DESCRIPTION")]
        public string response_code_description { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PROVIDER_REQUEST_DATA")]
        public string provider_request_data { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PROVIDER_RESPONSE_DATA")]
        public string provider_response_data { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "TRANSACTION_START_TIME")]
        public DateTime? transaction_start_time { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "TRANSACTION_END_TIME")]
        public DateTime? transaction_end_time { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PAYMENT_RESPONSE_CODE_ID")]
        public int payment_response_code_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PAYMENT_RESPONSE_CODE_VALUE")]
        public string payment_response_code_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "TRANSACTION_STATUS_ID")]
        public int transaction_status_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "TRANSACTION_STATUS_VALUE")]
        public string transaction_status_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "TRANSACTION_CONSENT")]
        public string transaction_consent { get; set; }
        [DataMember]
        [ITGColumn(ColumnName = "IMMI_RETURN_URL")]
        public string immi_return_url { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "NARRATION")]
        public string narration { get; set; }
        [DataMember]
        [ITGColumn(ColumnName = "SOURCE_REF_NO")]
        public string source_ref_no { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "CLIENT_CODE")]
        public string client_code { get; set; }

    }
}
