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
    [ITGSearchBase(AliasName = "AAC")]
    public partial class busAgentContactSearch : busBaseSearch
    {
        [DataMember]
        [ITGSearchColumn(ColumnName = "AAC.AGENT_ID", Operator = "=")]
        public long agent_id { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "AAC.CONTACT_FIRST_NAME", Operator = "LIKE")]
        public string contact_first_name { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "AAC.CONTACT_SUR_NAME", Operator = "LIKE")]
        public string contact_sur_name { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "AAC.CONTACT_MAIL_ID", Operator = "LIKE")]
        public string contact_mail_id { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "AAC.CONTACT_PHONE_NUMBER", Operator = "LIKE")]
        public string contact_phone_number { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "AAC.EFFECTIVE_DATE", Operator = ">=")]
        public DateTime? effective_date_from { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "AAC.EFFECTIVE_DATE", Operator = "<=")]
        public DateTime? effective_date_to { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "AAC.END_DATE", Operator = ">=")]
        public DateTime? end_date_from { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "AAC.END_DATE", Operator = "<=")]
        public DateTime? end_date_to { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "AAC.CONTACT_TYPE_VALUE", Operator = "=")]
        public string contact_type_value { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "AAC.STATUS_VALUE", Operator = "=")]
        public string status_value { get; set; }

        [DataMember]
        public string isortcolumn { get; set; }

        [DataMember]
        public bool isortorder { get; set; }

        public override string SearchQueryBase()
        {

            return @"select AAC.*, dbo.GetConfigDescriptionValues(AAC.CONTACT_TYPE_ID, AAC.CONTACT_TYPE_VALUE) as CONTACT_TYPE_DESCRIPTION,
dbo.GetConfigDescriptionValues(AAC.STATUS_ID, AAC.STATUS_VALUE) as STATUS_DESCRIPTION from APP_AGENT_CONTACT AAC with(nolock)";

        }
    }

    [Serializable]
    [DataContract]
    [ITGResultSetBase]
    public partial class busAgentContactSearchSet : busResultSet
    {
        [DataMember]
        [ITGResultSetColumn(ColumnName = "AGENT_CONTACT_ID")]
        public long agent_contact_id { get; set; }

        [DataMember]
        [ITGResultSetColumn(ColumnName = "CONTACT_FIRST_NAME")]
        public string contact_first_name { get; set; }

        [DataMember]
        [ITGResultSetColumn(ColumnName = "CONTACT_SUR_NAME")]
        public string contact_sur_name { get; set; }

        [DataMember]
        [ITGResultSetColumn(ColumnName = "CONTACT_MAIL_ID")]
        public string contact_mail_id { get; set; }

        [DataMember]
        [ITGResultSetColumn(ColumnName = "CONTACT_PHONE_NUMBER")]
        public string contact_phone_number { get; set; }

        [DataMember]
        [ITGResultSetColumn(ColumnName = "EFFECTIVE_DATE")]
        public DateTime? effective_date { get; set; }

        [DataMember]
        [ITGResultSetColumn(ColumnName = "END_DATE")]
        public DateTime? end_date { get; set; }

        [DataMember]
        [ITGResultSetColumn(ColumnName = "CONTACT_TYPE_DESCRIPTION")]
        public string contact_type_description { get; set; }

        [DataMember]
        [ITGResultSetColumn(ColumnName = "STATUS_DESCRIPTION")]
        public string status_description { get; set; }

    }
}
