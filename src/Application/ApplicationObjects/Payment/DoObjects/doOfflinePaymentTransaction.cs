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
    [DataContract]
    [Serializable]
    [ITGTable(TableName = "app_offline_payment_transaction")]
    public class doOfflinePaymentTransaction : doBase
    {

        [DataMember]
        [ITGColumn(ColumnName = "OFFLINE_PAYMENT_TRANSACTION_ID", IsIdentity = true, IsPrimary = true)]
        public long offline_payment_transaction_id { get; set; }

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
        [ITGColumn(ColumnName = "TRANSACTION_AMOUNT", Precision = 18, Scale = 2)]
        public decimal transaction_amount { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "ACCOUNT_NUMBER")]
        public string account_number { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "ACCOUNT_NAME")]
        public string account_name { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "BANK_NAME")]
        public string bank_name { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "NARRATION")]
        public string narration { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "DOCUMENT_ID")]
        public long document_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "IS_PAYMENT_VERIFIED")]
        public string is_payment_verified { get; set; }
    }
}
