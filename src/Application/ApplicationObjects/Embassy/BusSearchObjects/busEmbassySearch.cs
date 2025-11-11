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
    [ITGSearchBase(AliasName = "EMB")]
    public partial class busEmbassySearch : busBaseSearch
    {
        [DataMember]
        [ITGSearchColumn(ColumnName = "EMB.EMBASSY_NO", Operator = "LIKE")]
        public string embassy_no { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "EMB.ORGANIZATION_NAME", Operator = "LIKE")]
        public string organization_name { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "EMB.ORGANIZATION_TYPE_VALUE", Operator = "=")]
        public string organization_type_value { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "EMB.INDUSTRY_TYPE_VALUE", Operator = "=")]
        public string industry_type_value { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "EMB.EMAIL_ID", Operator = "LIKE")]
        public string email_id { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "EMB.CONTACT_NUMBER", Operator = "LIKE")]
        public string contact_number { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "EMB.STATUS_VALUE", Operator = "=")]
        public string status_value { get; set; }

        [DataMember]
        public string isortcolumn { get; set; }

        [DataMember]
        public bool isortorder { get; set; }

        public override string SearchQueryBase()
        {

            return @"select distinct
EMB.EMBASSY_ID,
EMB.EMBASSY_NO,
EMB.ORGANIZATION_NAME,
EMB.ORGANIZATION_TYPE_VALUE,
dbo.GetConfigDescriptionValues(EMB.ORGANIZATION_TYPE_ID,EMB.ORGANIZATION_TYPE_VALUE) ORGANIZATION_TYPE_DESCRIPTION, 
dbo.GetConfigDescriptionValues(EMB.INDUSTRY_TYPE_ID, EMB.INDUSTRY_TYPE_VALUE) INDUSTRY_TYPE_DESCRIPTION,
dbo.GetConfigDescriptionValues(EMB.STATUS_ID, EMB.STATUS_VALUE) STATUS_DESCRIPTION,
EMB.EMAIL_ID,EMB.STATUS_VALUE,
EMB.CONTACT_NUMBER,
PA.TOTAL_APPLIED as APPLIED_APPLICATION_COUNT
from APP_EMBASSY EMB with(nolock)

LEFT OUTER JOIN
    (SELECT COUNT(*) AS TOTAL_APPLIED,
       isnull( SUM(CASE WHEN PA.STATUS_VALUE not in  ('REJEC','APPRV') THEN 1 ELSE 0 END),0) AS TOTAL_PENDING,
       isnull( SUM(CASE WHEN PA.STATUS_VALUE = 'REJEC' THEN 1 ELSE 0 END),0) AS TOTAL_REJECTED,
       isnull( SUM(CASE WHEN PA.STATUS_VALUE = 'APPRV' THEN 1 ELSE 0 END),0) AS TOTAL_APPROVED,
		APPLIED_FOR_EMBASSY_ID
    FROM  APP_PERMIT_APPLICATION PA  with(nolock)
    GROUP BY APPLIED_FOR_EMBASSY_ID) pa on pa.APPLIED_FOR_EMBASSY_ID=EMB.EMBASSY_ID";

        }
    }

    [Serializable]
    [DataContract]
    [ITGResultSetBase]
    public partial class busEmbassySearchSet : busResultSet
    {
        [DataMember]
        [ITGResultSetColumn(ColumnName = "EMBASSY_ID")]
        public long embassy_id { get; set; }

        [DataMember]
        [ITGResultSetColumn(ColumnName = "EMBASSY_NO")]
        public string embassy_no { get; set; }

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
