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
    [ITGSearchBase(AliasName = "MM")]
    public partial class busUserMessageSearch : busBaseSearch
    {

        [DataMember]
        [ITGSearchColumn(ColumnName = "MM.USER_ID", Operator = "=")]
        public string user_id { get; set; }

        //[DataMember]
        //[ITGSearchColumn(ColumnName = "MM.SEND_OR_RECIEVE_DATE", Operator = ">=")]
        //public DateTime? frm_send_or_received_date { get; set; }


        //[DataMember]
        //[ITGSearchColumn(ColumnName = "MM.DELIVERY_STATUS_VALUE", Operator = "<=")]
        //public DateTime? to_send_or_received_date { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "MM.MESSAGE_TYPE_VALUE", Operator = "=")]
        public string message_type_value { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "MM.DELIVERY_STATUS_VALUE", Operator = "=")]
        public string delivery_status_value { get; set; }

        [DataMember]
        public string istrSortColumn { get; set; }

        [DataMember]
        public bool iblSortOrder { get; set; }

        public override string SearchQueryBase()
        {
            return @"SELECT MM.* FROM APP_USER_MESSAGE MM WITH(NOLOCK)";
        }

    }

    [Serializable]
    [ITGResultSetBase]
    public partial class busUserMessageSearchSet : busResultSet
    {
        [ITGResultSetColumn(ColumnName = "USER_MESSAGE_ID")]
        public long user_message_id { get; set; }

        [ITGResultSetColumn(ColumnName = "SEND_OR_RECIEVE_DATE")]
        public DateTime? date { get; set; }

        [ITGResultSetColumn(ColumnName = "CATEGORY_VALUE")]
        public string category_value { get; set; }

        [ITGResultSetColumn(ColumnName = "USER_ID")]
        public string user_id { get; set; }

        [ITGResultSetColumn(ColumnName = "MESSAGE_STATUS_VALUE")]
        public string message_status_value { get; set; }

        [ITGResultSetColumn(ColumnName = "MESSAGE_STATUS")]
        public string message_status { get; set; }

        [ITGResultSetColumn(ColumnName = "DELIVERY_STATUS")]
        public string delivered_status { get; set; }

        [ITGResultSetColumn(ColumnName = "CATEGORY_DESCRIPTION")]
        public string category { get; set; }

        [ITGResultSetColumn(ColumnName = "CREATED_BY")]
        public string sent_user_id { get; set; }

        [ITGResultSetColumn(ColumnName = "USER_FULL_NAME")]
        public string member_name { get; set; }
    }
}
