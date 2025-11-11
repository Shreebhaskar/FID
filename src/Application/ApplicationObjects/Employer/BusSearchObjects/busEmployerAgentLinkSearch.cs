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
    [ITGSearchBase(AliasName = "EAL")]
    public partial class busEmployerAgentLinkSearch : busBaseSearch
    {
        [DataMember]
        [ITGSearchColumn(ColumnName = "EAL.EMPLOYER_ID", Operator = "=")]
        public long employer_id { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "AGT.AGENT_NO", Operator = "LIKE")]
        public string agent_no { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "AGT.ORGANIZATION_NAME", Operator = "LIKE")]
        public string organization_name { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "AGT.EMAIL_ID", Operator = "LIKE")]
        public string email_id { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "AGT.CONTACT_NUMBER", Operator = "LIKE")]
        public string contact_number { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "EAL.LINKED_DATE", Operator = ">=")]
        public DateTime? linked_date_from { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "EAL.LINKED_DATE", Operator = "<=")]
        public DateTime? linked_date_to { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "EPC.CONTACT_SUR_NAME", Operator = "LIKE")]
        public string contact_sur_name { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "EPC.CONTACT_FIRST_NAME", Operator = "LIKE")]
        public string contact_first_name { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "EAL.START_DATE", Operator = ">=")]
        public DateTime? start_date_from { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "EAL.START_DATE", Operator = "<=")]
        public DateTime? start_date_to { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "EAL.END_DATE", Operator = ">=")]
        public DateTime? end_date_from { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "EAL.END_DATE", Operator = "<=")]
        public DateTime? end_date_to { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "EAL.STATUS_VALUE", Operator = "=")]
        public string status_value { get; set; }

        [DataMember]
        public string isortcolumn { get; set; }

        [DataMember]
        public bool isortorder { get; set; }

        public override string SearchQueryBase()
        {

            return @"select EAL.EMPLOYER_AGENT_LINK_ID,AGT.AGENT_ID, AGT.AGENT_NO,AGT.ORGANIZATION_NAME, AGT.EMAIL_ID, AGT.CONTACT_NUMBER, EAL.LINKED_DATE,
CONCAT(EPC.CONTACT_FIRST_NAME, EPC.CONTACT_SUR_NAME) as LINKED_BY_FULL_NAME, EAL.START_DATE, EAL.END_DATE,
dbo.GetConfigDescriptionValues(EAL.STATUS_ID, EAL.STATUS_VALUE) as STATUS_DESCRIPTION
from APP_EMPLOYER_AGENT_LINK EAL with(nolock)
left join APP_AGENT AGT with(nolock) on AGT.AGENT_ID = EAL.AGENT_ID
left join APP_EMPLOYER_CONTACTS EPC with(nolock) on EPC.EMPLOYER_CONTACT_ID = EAL.LINKED_BY";

        }
    }

    [Serializable]
    [DataContract]
    [ITGResultSetBase]
    public partial class busEmployerAgentLinkSearchSet : busResultSet
    {
        [DataMember]
        [ITGResultSetColumn(ColumnName = "EMPLOYER_AGENT_LINK_ID")]
        public long employer_agent_link_id { get; set; }

        [DataMember]
        [ITGResultSetColumn(ColumnName = "AGENT_NO")]
        public string agent_no { get; set; }
        [DataMember]
        [ITGResultSetColumn(ColumnName = "AGENT_ID")]
        public long agent_id { get; set; }

        [DataMember]
        [ITGResultSetColumn(ColumnName = "ORGANIZATION_NAME")]
        public string organization_name { get; set; }

        [DataMember]
        [ITGResultSetColumn(ColumnName = "EMAIL_ID")]
        public string email_id { get; set; }

        [DataMember]
        [ITGResultSetColumn(ColumnName = "CONTACT_NUMBER")]
        public string contact_number { get; set; }

        [DataMember]
        [ITGResultSetColumn(ColumnName = "LINKED_DATE")]
        public DateTime? linked_date { get; set; }

        [DataMember]
        [ITGResultSetColumn(ColumnName = "LINKED_BY_FULL_NAME")]
        public string linked_by_full_name { get; set; }

        [DataMember]
        [ITGResultSetColumn(ColumnName = "START_DATE")]
        public DateTime? start_date { get; set; }

        [DataMember]
        [ITGResultSetColumn(ColumnName = "END_DATE")]
        public DateTime? end_date { get; set; }

        [DataMember]
        [ITGResultSetColumn(ColumnName = "STATUS_DESCRIPTION")]
        public string status_description { get; set; }

    }
}
