using Galaxy.BaseObjects;
using Galaxy.Common;
using System.Runtime.Serialization;


namespace PaymentInterface.BusinessObjects
{
    [DataContract]
    [Serializable]
    [ITGTable(TableName = "app_provider_master")]
    public class doProviderMaster : doBase
    {
        [DataMember]
        [ITGColumn(ColumnName = "PROVIDER_MASTER_ID", IsPrimary = true, IsIdentity = true)]
        public long provider_master_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PROVIDER_CODE")]
        public string provider_code { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PROVIDER_CATEGORY_ID")]
        public int provider_category_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PROVIDER_CATEGORY_VALUE")]
        public string provider_category_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PROVIDER_TYPE_ID")]
        public int provider_type_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PROVIDER_TYPE_VALUE")]
        public string provider_type_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PROVIDER_NAME")]
        public string provider_name { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PROVIDER_DISPLAY_NAME")]
        public string provider_display_name { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "BEGIN_DATE")]
        public DateTime? begin_date { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "URL")]
        public string url { get; set; }



        [DataMember]
        [ITGColumn(ColumnName = "STATUS_ID")]
        public int status_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "STATUS_VALUE")]
        public string status_value { get; set; }

    }
}
