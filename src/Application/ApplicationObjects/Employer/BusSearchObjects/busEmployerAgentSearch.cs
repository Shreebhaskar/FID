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
    [ITGSearchBase(AliasName = "eal")]
    public partial class busEmployerAgentSearch : busBaseSearch
    {
        [DataMember]
        [ITGSearchColumn(ColumnName = "ag.AGENT_ID", Operator = "=")]
        public long agent_id { get; set; }

        //[DataMember]
        //[ITGSearchColumn(ColumnName = "ag.AGENT_NO", Operator = "LIKE")]
        //public string agent_no { get; set; }

        //[DataMember]
        //[ITGSearchColumn(ColumnName = "ag.AGENT_CONTACT_ID", Operator = "LIKE")]
        //public string applied_by_source_id { get; set; }
        [DataMember]
        [ITGSearchColumn(ColumnName = "emp.ORGANIZATION_NAME", Operator = "LIKE")]
        public string employer_name { get; set; }
        [DataMember]
        [ITGSearchColumn(ColumnName = "AED.DOCUMENT_REF_NO", Operator = "LIKE")]
        public string BRN { get; set; }
        [DataMember]
        public string isortcolumn { get; set; }

        [DataMember]
        public bool isortorder { get; set; }

        public override string SearchQueryBase()
        {
            string query = string.Empty;
            query= @"SELECT DISTINCT
    emp.EMPLOYER_ID,
	emp.ORGANIZATION_NAME,
    AED.DOCUMENT_REF_NO AS BRN,
    eal.START_DATE AS START_DATE,
   ISNULL(SUM(acount.TOTAL_APPLIED) OVER (PARTITION BY emp.EMPLOYER_ID), 0) AS Total_Applied,
    ISNULL(SUM(acount.TOTAL_PENDING) OVER (PARTITION BY emp.EMPLOYER_ID), 0) AS Total_Pending,
    ISNULL(SUM(acount.TOTAL_APPROVED) OVER (PARTITION BY emp.EMPLOYER_ID), 0) AS Total_Approved,
    ISNULL(SUM(acount.TOTAL_REJECTED) OVER (PARTITION BY emp.EMPLOYER_ID), 0) AS Total_Rejected
FROM 
    APP_AGENT ag with(nolock)
JOIN 
    APP_EMPLOYER_AGENT_LINK eal WITH (NOLOCK) 
    ON eal.AGENT_ID = ag.AGENT_ID
JOIN 
    APP_AGENT_CONTACT ac WITH (NOLOCK) 
    ON ac.AGENT_ID = ag.AGENT_ID
RIGHT JOIN 
    APP_EMPLOYER emp WITH (NOLOCK) 
    ON emp.EMPLOYER_ID = eal.EMPLOYER_ID
JOIN 
    APP_EMPLOYER_DOCUMENTS AED WITH (NOLOCK) 
    ON AED.EMPLOYER_ID = emp.EMPLOYER_ID 
    AND AED.DOCUMENT_TYPE_VALUE = 'BURGN'
outer  APPLY 
    (select APPLIED_FOR_EMPLOYER_ID,isnull(COUNT(*),0) AS TOTAL_APPLIED,
            SUM(CASE WHEN STATUS_VALUE NOT IN ('REJEC', 'APPRV') THEN 1 ELSE 0 END) AS TOTAL_PENDING,
            SUM(CASE WHEN STATUS_VALUE = 'REJEC' THEN 1 ELSE 0 END) AS TOTAL_REJECTED,
            SUM(CASE WHEN STATUS_VALUE = 'APPRV' THEN 1 ELSE 0 END) AS TOTAL_APPROVED  FROM  
        APP_PERMIT_APPLICATION WITH (NOLOCK)
        WHERE APPLIED_BY_VALUE = 'AGENT' and
     APPLIED_FOR_EMPLOYER_ID in (emp.EMPLOYER_ID)	
and APPLIED_BY_SOURCE_ID in  (ac.AGENT_CONTACT_ID)
group by APPLIED_FOR_EMPLOYER_ID) acount";

            return query;

        }
    }
    [Serializable]
    [DataContract]
    [ITGResultSetBase]
    public partial class busEmployerAgentSearchResultSet : busResultSet
    {
        //[DataMember]
        //[ITGResultSetColumn(ColumnName = "APPLIED_BY_SOURCE_ID")]
        //public long applied_by_source_id { get; set; }
        //[DataMember]
        //[ITGResultSetColumn(ColumnName = "EMPLOYER_ID")]
        //public long employer_id { get; set; }
        [DataMember]
        [ITGResultSetColumn(ColumnName = "BRN")]
        public string brn_number { get; set; }

        [DataMember]
        [ITGResultSetColumn(ColumnName = "ORGANIZATION_NAME")]
        public string employer_name { get; set; }

        [DataMember]
        [ITGResultSetColumn(ColumnName = "START_DATE")]
        public DateTime start_date { get; set; }

        [DataMember]
        [ITGResultSetColumn(ColumnName = "TOTAL_PENDING")]
        public long total_pending { get; set; }

        [DataMember]
        [ITGResultSetColumn(ColumnName = "TOTAL_APPROVED")]
        public long total_approved { get; set; }

        [DataMember]
        [ITGResultSetColumn(ColumnName = "TOTAL_APPLIED")]
        public long total_applied { get; set; }

        [DataMember]
        [ITGResultSetColumn(ColumnName = "TOTAL_REJECTED")]
        public long total_rejected { get; set; }

    }
}
