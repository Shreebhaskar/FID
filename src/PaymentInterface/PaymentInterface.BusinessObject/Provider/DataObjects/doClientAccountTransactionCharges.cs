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
    [ITGTable(TableName = "app_provider_card_type_transaction_charges")]
    public class doProviderCardTypeTransactionCharges : doBase
    {
        [DataMember]
        [ITGColumn(ColumnName = "PROVIDER_CARD_TYPE_TRANSACTION_CHARGES_ID", IsIdentity = true, IsPrimary = true)]
        public long provider_card_type_transaction_charges_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PROVIDER_CARD_TYPE_ID")]
        public long provider_card_type_id { get; set; }


        [DataMember]
        [ITGColumn(ColumnName = "PROVIDER_TRANSACTION_CHARGE", Precision = 5, Scale = 2)]
        public decimal provider_transaction_charge { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "EFFECTIVE_DATE")]
        public DateTime? effective_date { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "FLAT_ONLINE_TRANSACTION_CHARGE", Precision = 5, Scale = 2)]
        public decimal flat_online_transaction_charge { get; set; }

    }
}
