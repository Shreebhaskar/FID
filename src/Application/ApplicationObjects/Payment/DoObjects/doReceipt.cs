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
    [ITGTable(TableName = "APP_RECEIPT")]
    public class doReceipt : doBase
    {
        [DataMember]
        [ITGColumn(ColumnName = "RECEIPT_ID", IsPrimary = true, IsIdentity = true)]
        public long receipt_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PERMIT_APPLICATION_ID")]
        public long permit_application_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "RECEIPT_NO")]
        public string receipt_no { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "RECEIPT_DATE")]
        public DateTime? receipt_date { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PAYMENT_MODE_ID")]
        public int payment_mode_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PAYMENT_MODE_VALUE")]
        public string payment_mode_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "TRANSACTION_NO")]
        public string transaction_no { get; set; }

        //[DataMember]
        //[ITGColumn(ColumnName = "BANK_ID")]
        //public int bank_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "BANK_NAME")]
        public string bank_name { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PERMIT_TYPE_ID")]
        public int permit_type_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PERMIT_TYPE_VALUE")]
        public string permit_type_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PERMIT_PROCESSING_FEE", Precision = 18, Scale = 2)]
        public decimal permit_processing_fee { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PERMIT_ISSUING_FEE", Precision = 18, Scale = 2)]
        public decimal permit_issuing_fee { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PERMIT_PROCESSING_TAX_FEE", Precision = 18, Scale = 2)]
        public decimal permit_processing_tax_fee { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PERMIT_ISSUING_TAX_FEE", Precision = 18, Scale = 2)]
        public decimal permit_issuing_tax_fee { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "TOTAL_PAID_AMOUNT", Precision = 18, Scale = 2)]
        public decimal total_paid_amount { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "CASHIER_NAME")]
        public string cashier_name { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "TIN_NO")]
        public string tin_no { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "REFERENCE_ID")]
        public long reference_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "CHEQUE_NO")]
        public string cheque_no { get; set; }

    }
}

