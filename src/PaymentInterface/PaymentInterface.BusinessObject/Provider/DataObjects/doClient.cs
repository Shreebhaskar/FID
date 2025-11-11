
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
    [ITGTable(TableName = "app_client")]
    public class doClient : doBase
    {
        [DataMember]
        [ITGColumn(ColumnName = "CLIENT_ID", IsIdentity = true, IsPrimary = true)]
        public long client_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "CLIENT_CODE")]
        public string client_code { get; set; }


        [DataMember]
        [ITGColumn(ColumnName = "CLIENT_NAME")]
        public string client_name { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "START_DATE")]
        public DateTime? start_date { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "STATUS_ID")]
        public int status_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "STATUS_VALUE")]
        public string status_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "CONTACT_NO")]
        public string contact_no { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "SECURITY_KEY")]
        public string security_key { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "EMAIL_ID")]
        public string email_id { get; set; }

    }
}


