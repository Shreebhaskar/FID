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
    [ITGSearchBase(AliasName = "APM")]
    public partial class busAdminMessageSearch : busBaseSearch
    {
        private string _user_id;
        private string _from_user_id;

        [DataMember]
        [ITGSearchColumn(ColumnName = "APM.SEND_OR_RECIEVE_DATE", Operator = ">=")]
        public string sent_from_date { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "APM.SEND_OR_RECIEVE_DATE", Operator = "<=")]
        public string sent_to_date { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "APM.SEND_OR_RECIEVE_DATE", Operator = ">=")]
        public string received_from_date { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "APM.SEND_OR_RECIEVE_DATE", Operator = "<=")]
        public string received_to_date { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "APM.DELIVERY_STATUS_VALUE", Operator = "=")]
        public string delivery_status_value { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "APM.MESSAGE_TYPE_VALUE", Operator = "=")]
        public string message_type_value { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "APM.CATEGORY_VALUE", Operator = "=")]
        public string category_value { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "APM.MESSAGE_STATUS_VALUE", Operator = "=")]
        public string message_status_value { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "AUAM.USER_ID", Operator = "LIKE")]
        public string user_id
        {
            get
            {
                return this._user_id;
            }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    value = value.Replace("%", "");
                    this._user_id = "%" + value + "%";
                }
            }
        }

        [DataMember]
        [ITGSearchColumn(ColumnName = "APM.CREATED_BY", Operator = "LIKE")]
        public string from_user_id
        {
            get
            {
                return this._from_user_id;
            }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    value = value.Replace("%", "");
                    this._from_user_id = "%" + value + "%";
                }
            }
        }

        [DataMember]
        public string istrSortColumn { get; set; }

        [DataMember]
        public bool iblSortOrder { get; set; }


        public override string SearchQueryBase()
        {
            return @"SELECT APM.ADMIN_MESSAGE_ID, APM.SEND_OR_RECIEVE_DATE, APM.CATEGORY_VALUE, APM.MESSAGE_STATUS_VALUE,
dbo.GetConfigDescriptionValues(APM.MESSAGE_STATUS_ID , APM.MESSAGE_STATUS_VALUE)MESSAGE_STATUS,
dbo.GetConfigDescriptionValues(APM.DELIVERY_STATUS_ID, APM.DELIVERY_STATUS_VALUE)DELIVERY_STATUS ,
dbo.GetConfigDescriptionValues(APM.CATEGORY_ID, APM.CATEGORY_VALUE)CATEGORY_DESCRIPTION ,
AUAM.USER_ID, AUAM.USER_FULL_NAME, APM.CREATED_BY 
FROM APP_ADMIN_MESSAGE APM WITH(NOLOCK) 
JOIN APP_USER_ADMIN_MESSAGE AUAM WITH(NOLOCK) ON AUAM.ADMIN_MESSAGE_ID = APM.ADMIN_MESSAGE_ID";
        }

    }
    [Serializable]
    [ITGResultSetBase]
    public partial class busAdminMessageSearchSet : busResultSet
    {
        [ITGResultSetColumn(ColumnName = "ADMIN_MESSAGE_ID")]
        public long admin_message_id { get; set; }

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
