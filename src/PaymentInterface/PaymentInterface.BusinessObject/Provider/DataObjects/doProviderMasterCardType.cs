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
    [ITGTable(TableName = "app_provider_card_type")]
    public class doProviderMasterCardType : doBase
    {
        [DataMember]
        [ITGColumn(ColumnName = "PROVIDER_CARD_TYPE_ID", IsPrimary = true, IsIdentity = true)]
        public long provider_card_type_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PROVIDER_MASTER_ID")]
        public long provider_master_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "CARD_TYPE_NAME_ID")]
        public int card_type_name_id { get; set; }
        [DataMember]
        [ITGColumn(ColumnName = "CARD_TYPE_NAME_VALUE")]
        public string card_type_name_value { get; set; }
        [DataMember]
        [ITGColumn(ColumnName = "CARD_TYPE_CODE")]
        public string card_type_code { get; set; }
        [DataMember]
        [ITGColumn(ColumnName = "CARD_TYPE_LOGO")]
        public string card_type_logo { get; set; }
        [DataMember]
        [ITGColumn(ColumnName = "CARD_TYPE_ID")]
        public int card_type_id { get;set; }

        [DataMember]
        [ITGColumn(ColumnName = "CARD_TYPE_VALUE")]
        public string card_type_value { get; set; }
    }
}
