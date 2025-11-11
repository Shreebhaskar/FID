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
    [ITGTable(TableName = "APP_USER_ADMIN_MESSAGE")]
    public class doUserAdminMessage : doBase
    {
        [DataMember]
        [ITGColumn(ColumnName = "USER_ADMIN_MESSAGE_ID", IsPrimary = true, IsIdentity = true)]
        public long user_admin_message_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "ADMIN_MESSAGE_ID")]
        public long admin_message_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "USER_MEASSAGE_ID")]
        public long user_meassage_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "USER_FULL_NAME")]
        public string user_full_name { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PERMIT_APPLICATION_NO")]
        public string permit_application_no { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "USER_ID")]
        public string user_id { get; set; }

    }
}
