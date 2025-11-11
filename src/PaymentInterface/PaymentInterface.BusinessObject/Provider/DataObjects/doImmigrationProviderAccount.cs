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
    [ITGTable(TableName = "app_immigration_provider_account")]
    public class doImmigrationProviderAccount : doBase
    {
        [DataMember]
        [ITGColumn(ColumnName = "IMMIGRATION_PROVIDER_ACCOUNT_ID", IsIdentity = true, IsPrimary = true)]
        public long immigration_provider_account_id { get; set; }
        [DataMember]
        [ITGColumn(ColumnName = "PROVIDER_MASTER_ID")]
        public long provider_master_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PROVIDER_TYPE_ID")]
        public int provider_type_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PROVIDER_TYPE_VALUE")]
        public string provider_type_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "MERCHANT_ID")]
        public string merchant_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "MERCHANT_SECRET_KEY")]
        public string merchant_secret_key { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "MERSECURE_KEY")]
        public string mersecure_key { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "TRANSACTION_ID")]
        public string transaction_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "API_KEY")]
        public string api_key { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "USERNAME")]
        public string username { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PASSWORD")]
        public string password { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PRODUCT_ID")]
        public string product_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "MYCASH_MOBILE_NO")]
        public string mycash_mobile_no { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "STATUS_ID")]
        public int status_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "STATUS_VALUE")]
        public string status_value { get; set; }

    }
}
