using Galaxy.BaseObjects;
using Galaxy.Common;
using System.Runtime.Serialization;


namespace PaymentInterface.BusinessObjects
{
    [DataContract]
    [Serializable]
    [ITGTable(TableName = "app_provider_logo")]
    public class doProviderMasterLogo : doBase
    {
        [DataMember]
        [ITGColumn(ColumnName = "PROVIDER_MASTER_LOGO_ID", IsPrimary = true, IsIdentity = true)]
        public long provider_master_logo_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PROVIDER_MASTER_ID")]
        public long provider_master_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PROVIDER_PAYMENT_LOGO")]
        public string provider_payment_logo { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "FILE_NAME")]
        public string file_name { get; set; }

    }
}
