using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Runtime.ConstrainedExecution;
using System.Runtime.Serialization;
using System.Text;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    [ITGSearchBase(AliasName = "AGT")]
    public partial class busAgentSearch : busBaseSearch
    {
        [DataMember]
        [ITGSearchColumn(ColumnName = "AGT.Agent_NO", Operator = "LIKE")]
        public string Agent_no { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "AGT.ORGANIZATION_NAME", Operator = "LIKE")]
        public string organization_name { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "AGT.ORGANIZATION_TYPE_VALUE", Operator = "=")]
        public string organization_type_value { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "AGT.INDUSTRY_TYPE_VALUE", Operator = "=")]
        public string industry_type_value { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "AGT.EMAIL_ID", Operator = "LIKE")]
        public string email_id { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "AGT.CONTACT_NUMBER", Operator = "LIKE")]
        public string contact_number { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "AGT.STATUS_VALUE", Operator = "=")]
        public string status_value { get; set; }

        [DataMember]
        public string isortcolumn { get; set; }

        [DataMember]
        public bool isortorder { get; set; }

        public override string SearchQueryBase()
        {

            return @"select AGT.Agent_ID,AGT.Agent_NO,AGT.ORGANIZATION_NAME,dbo.GetConfigDescriptionValues
(AGT.ORGANIZATION_TYPE_ID,AGT.ORGANIZATION_TYPE_VALUE) ORGANIZATION_TYPE_DESCRIPTION,dbo.GetConfigDescriptionValues(AGT.INDUSTRY_TYPE_ID, AGT.INDUSTRY_TYPE_VALUE) INDUSTRY_TYPE_DESCRIPTION,
dbo.GetConfigDescriptionValues(AGT.STATUS_ID, AGT.STATUS_VALUE) STATUS_DESCRIPTION,
AGT.EMAIL_ID,AGT.CONTACT_NUMBER,AGT.STATUS_VALUE,
ISNULL(pa.TOTAL_APPLIED,0) as APPLIED_APPLICATION_COUNT from APP_Agent AGT with(nolock)
LEFT OUTER JOIN 
    (SELECT COUNT(*) AS TOTAL_APPLIED,
        SUM(CASE WHEN PA.STATUS_VALUE not in  ('REJEC','APPRV') THEN 1 ELSE 0 END) AS TOTAL_PENDING,
        SUM(CASE WHEN PA.STATUS_VALUE = 'REJEC' THEN 1 ELSE 0 END) AS TOTAL_REJECTED,
        SUM(CASE WHEN PA.STATUS_VALUE = 'APPRV' THEN 1 ELSE 0 END) AS TOTAL_APPROVED,
		AGENT_ID
    FROM  APP_PERMIT_APPLICATION PA  with(nolock)
	LEFT JOIN APP_AGENT_CONTACT AC WITH(NOLOCK) ON PA.APPLIED_BY_SOURCE_ID=AC.AGENT_CONTACT_ID and applied_by_value='AGENT'
    GROUP BY AGENT_ID) pa on pa.AGENT_ID=AGT.AGENT_ID";

        }
    }

    [Serializable]
    [DataContract]
    [ITGResultSetBase]
    public partial class busAgentSearchSet : busResultSet
    {
        [DataMember]
        [ITGResultSetColumn(ColumnName = "Agent_ID")]
        public long Agent_id { get; set; }

        [DataMember]
        [ITGResultSetColumn(ColumnName = "Agent_NO")]
        public string Agent_no { get; set; }

        [DataMember]
        [ITGResultSetColumn(ColumnName = "ORGANIZATION_NAME")]
        public string organization_name { get; set; }

        [DataMember]
        [ITGResultSetColumn(ColumnName = "ORGANIZATION_TYPE_DESCRIPTION")]
        public string organization_type_description { get; set; }

        [DataMember]
        [ITGResultSetColumn(ColumnName = "INDUSTRY_TYPE_DESCRIPTION")]
        public string industry_type_description { get; set; }

        [DataMember]
        [ITGResultSetColumn(ColumnName = "EMAIL_ID")]
        public string email_id { get; set; }

        [DataMember]
        [ITGResultSetColumn(ColumnName = "CONTACT_NUMBER")]
        public string contact_number { get; set; }

        [DataMember]
        [ITGResultSetColumn(ColumnName = "APPLIED_APPLICATION_COUNT")]
        public int applied_application_count { get; set; }

        [DataMember]
        [ITGResultSetColumn(ColumnName = "STATUS_DESCRIPTION")]
        public string status_description { get; set; }

        [DataMember]
        [ITGResultSetColumn(ColumnName = "STATUS_VALUE")]
        public string status_value { get; set; }

    }
}
