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
    [ITGSearchBase(AliasName = "EBC")]
    public partial class busEmbassyContactsSearch : busBaseSearch
    {
        [DataMember]
        [ITGSearchColumn(ColumnName = "EBC.EMBASSY_ID", Operator = "=")]
        public long embassy_id { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "EBC.CONTACT_FIRST_NAME", Operator = "LIKE")]
        public string contact_first_name { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "EBC.CONTACT_SUR_NAME", Operator = "LIKE")]
        public string contact_sur_name { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "EBC.CONTACT_MAIL_ID", Operator = "LIKE")]
        public string contact_mail_id { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "EBC.CONTACT_PHONE_NUMBER", Operator = "LIKE")]
        public string contact_phone_number { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "EBC.EFFECTIVE_DATE", Operator = ">=")]
        public DateTime? effective_date_from { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "EBC.EFFECTIVE_DATE", Operator = "<=")]
        public DateTime? effective_date_to { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "EBC.END_DATE", Operator = ">=")]
        public DateTime? end_date_from { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "EBC.END_DATE", Operator = "<=")]
        public DateTime? end_date_to { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "EBC.CONTACT_TYPE_VALUE", Operator = "=")]
        public string contact_type_value { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "EBC.STATUS_VALUE", Operator = "=")]
        public string status_value { get; set; }

        [DataMember]
        public string isortcolumn { get; set; }

        [DataMember]
        public bool isortorder { get; set; }

        public override string SearchQueryBase()
        {

            return @"select EBC.*, dbo.GetConfigDescriptionValues(EBC.CONTACT_TYPE_ID, EBC.CONTACT_TYPE_VALUE) as CONTACT_TYPE_DESCRIPTION,
dbo.GetConfigDescriptionValues(EBC.STATUS_ID, EBC.STATUS_VALUE) as STATUS_DESCRIPTION from APP_EMBASSY_CONTACTS EBC with(nolock)";

        }
    }

    [Serializable]
    [DataContract]
    [ITGResultSetBase]
    public partial class busEmbassyContactsSearchSet : busResultSet
    {
        [DataMember]
        [ITGResultSetColumn(ColumnName = "EMBASSY_CONTACT_ID")]
        public long embassy_contact_id { get; set; }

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
