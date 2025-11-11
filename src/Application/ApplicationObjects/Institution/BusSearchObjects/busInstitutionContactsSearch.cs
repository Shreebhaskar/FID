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
    [ITGSearchBase(AliasName = "INS")]
    public partial class busInstitutionContactsSearch : busBaseSearch
    {
        [DataMember]
        [ITGSearchColumn(ColumnName = "INS.INSTITUTION_ID", Operator = "=")]
        public long institution_id { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "AEC.CONTACT_FIRST_NAME", Operator = "LIKE")]
        public string contact_first_name { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "INS.CONTACT_SUR_NAME", Operator = "LIKE")]
        public string contact_sur_name { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "INS.CONTACT_MAIL_ID", Operator = "LIKE")]
        public string contact_mail_id { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "INS.CONTACT_PHONE_NUMBER", Operator = "LIKE")]
        public string contact_phone_number { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "INS.EFFECTIVE_DATE", Operator = ">=")]
        public DateTime? effective_date_from { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "INS.EFFECTIVE_DATE", Operator = "<=")]
        public DateTime? effective_date_to { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "INS.END_DATE", Operator = ">=")]
        public DateTime? end_date_from { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "INS.END_DATE", Operator = "<=")]
        public DateTime? end_date_to { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "INS.CONTACT_TYPE_VALUE", Operator = "=")]
        public string contact_type_value { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "INS.STATUS_VALUE", Operator = "=")]
        public string status_value { get; set; }

        [DataMember]
        public string isortcolumn { get; set; }

        [DataMember]
        public bool isortorder { get; set; }

        public override string SearchQueryBase()
        {

            return @"select INS.*, dbo.GetConfigDescriptionValues(INS.CONTACT_TYPE_ID, INS.CONTACT_TYPE_VALUE) as CONTACT_TYPE_DESCRIPTION,
dbo.GetConfigDescriptionValues(INS.STATUS_ID, INS.STATUS_VALUE) as STATUS_DESCRIPTION from APP_INSTITUTION_CONTACTS INS with(nolock)";

        }
    }

    [Serializable]
    [DataContract]
    [ITGResultSetBase]
    public partial class busInstitutionContactsSearchSet : busResultSet
    {
        [DataMember]
        [ITGResultSetColumn(ColumnName = "INSTITUTION_CONTACT_ID")]
        public long institution_contact_id { get; set; }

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
