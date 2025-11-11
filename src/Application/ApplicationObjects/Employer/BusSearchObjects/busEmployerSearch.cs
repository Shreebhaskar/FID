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
    [ITGSearchBase(AliasName = "EMP")]
    public partial class busEmployerSearch : busBaseSearch
    {
        [DataMember]
        [ITGSearchColumn(ColumnName = "EMP.EMPLOYER_NO", Operator = "LIKE")]
        public string employer_no { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "EMP.ORGANIZATION_NAME", Operator = "LIKE")]
        public string organization_name { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "EMP.ORGANIZATION_TYPE_VALUE", Operator = "=")]
        public string organization_type_value { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "EMP.INDUSTRY_TYPE_VALUE", Operator = "=")]
        public string industry_type_value { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "EMP.EMAIL_ID", Operator = "LIKE")]
        public string email_id { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "EMP.CONTACT_NUMBER", Operator = "LIKE")]
        public string contact_number { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "EMP.STATUS_VALUE", Operator = "=")]
        public string status_value { get; set; }

        [DataMember]
        public string isortcolumn { get; set; }

        [DataMember]
        public bool isortorder { get; set; }

        public override string SearchQueryBase()
        {

            return @"select 
EMP.EMPLOYER_ID,
EMP.EMPLOYER_NO,
EMP.ORGANIZATION_NAME,
dbo.GetConfigDescriptionValues(EMP.ORGANIZATION_TYPE_ID,EMP.ORGANIZATION_TYPE_VALUE) ORGANIZATION_TYPE_DESCRIPTION, 
dbo.GetConfigDescriptionValues(EMP.INDUSTRY_TYPE_ID, EMP.INDUSTRY_TYPE_VALUE) INDUSTRY_TYPE_DESCRIPTION,
dbo.GetConfigDescriptionValues(EMP.STATUS_ID, EMP.STATUS_VALUE) STATUS_DESCRIPTION,
EMP.EMAIL_ID,EMP.STATUS_VALUE,
EMP.CONTACT_NUMBER,
PA.TOTAL_APPLIED as APPLIED_APPLICATION_COUNT
from APP_EMPLOYER EMP with(nolock)
LEFT OUTER JOIN 
    (SELECT COUNT(*) AS TOTAL_APPLIED,
        SUM(CASE WHEN PA.STATUS_VALUE not in  ('REJEC','APPRV') THEN 1 ELSE 0 END) AS TOTAL_PENDING,
        SUM(CASE WHEN PA.STATUS_VALUE = 'REJEC' THEN 1 ELSE 0 END) AS TOTAL_REJECTED,
        SUM(CASE WHEN PA.STATUS_VALUE = 'APPRV' THEN 1 ELSE 0 END) AS TOTAL_APPROVED,
		APPLIED_FOR_EMPLOYER_ID
    FROM  APP_PERMIT_APPLICATION PA  with(nolock)
    GROUP BY APPLIED_FOR_EMPLOYER_ID) pa on pa.APPLIED_FOR_EMPLOYER_ID=EMP.EMPLOYER_ID";

        }
    }

    [Serializable]
    [DataContract]
    [ITGResultSetBase]
    public partial class busEmployerSearchSet : busResultSet
    {
        [DataMember]
        [ITGResultSetColumn(ColumnName = "EMPLOYER_ID")]
        public long employer_id { get; set; }

        [DataMember]
        [ITGResultSetColumn(ColumnName = "EMPLOYER_NO")]
        public string employer_no { get; set; }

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
