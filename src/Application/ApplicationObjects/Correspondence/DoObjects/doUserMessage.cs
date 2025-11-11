using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    [ITGTable(TableName = "APP_USER_MESSAGE")]
    public class doUserMessage : doBase
    {
        [DataMember]
        [ITGColumn(ColumnName = "USER_MEASSAGE_ID", IsPrimary = true, IsIdentity = true)]
        public long user_meassage_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "USER_ID")]
        public string user_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PERMIT_APPLICATION_NO")]
        public string permit_application_no { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "USER_FULL_NAME")]
        public string user_full_name { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "MESSAGE_TYPE_ID")]
        public int message_type_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "MESSAGE_TYPE_VALUE")]
        public string message_type_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "SEND_OR_RECIEVE_DATE")]
        public DateTime? send_or_recieve_date { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "CATEGORY_ID")]
        public int category_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "CATEGORY_VALUE")]
        public string category_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "MESSAGE_STATUS_ID")]
        public int message_status_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "MESSAGE_STATUS_VALUE")]
        public string message_status_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "MESSAGE_CONTENT")]
        public string message_content { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "DELIVERY_STATUS_ID")]
        public int delivery_status_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "DELIVERY_STATUS_VALUE")]
        public string delivery_status_value { get; set; }

    }
}
