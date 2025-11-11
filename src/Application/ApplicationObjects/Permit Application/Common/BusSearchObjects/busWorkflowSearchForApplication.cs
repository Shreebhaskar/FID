using ApplicationConstants;
using Galaxy.BaseObjects;
using Galaxy.Common;
using ITGAdminServiceContract;
using SearchUtility;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    [ITGSearchBase(AliasName = "IW")]
    public partial class busWorkflowSearchForApplication : busBaseSearch
    {
        private string _workflow_name;
        private string _sourceName;
        private string _source_ref_no;
        private string _step_name;

        [DataMember]
        [ITGSearchColumn(ColumnName = "IW.WORKFLOW_NAME", Operator = "LIKE")]
        public string workflow_name
        {
            get
            {
                return this._workflow_name;
            }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    value = value.Replace("%", "");
                    this._workflow_name = "%" + value + "%";
                }
            }
        }
        [DataMember]
        [ITGSearchColumn(ColumnName = "IW.STATUS_VALUE", Operator = "=")]
        public string status_value { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "IW.SOURCE_REF_VALUE", Operator = "LIKE")]
        public string source_ref_value { get; set; }
        [DataMember]
        [ITGSearchColumn(ColumnName = "IW.SOURCE_REF_NO", Operator = "LIKE")]
        public string source_ref_no
        {
            get
            {
                return this._source_ref_no;
            }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    value = value.Replace("%", "");
                    this._source_ref_no = "%" + value + "%";
                }
            }
        }

        [DataMember]
        [ITGSearchColumn(ColumnName = "IWS.STEP_NAME", Operator = "LIKE")]
        public string step_name
        {
            get
            {
                return this._step_name;
            }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    value = value.Replace("%", "");
                    this._step_name = "%" + value + "%";
                }
            }
        }
        [DataMember]
        [ITGSearchColumn(ColumnName = "IWS.STEP_STATUS_VALUE", Operator = "=")]
        public string step_status_value { get; set; }
        [DataMember]
        [ITGSearchColumn(ColumnName = "IWS.ASSIGNED_TO", Operator = "=")]
        public string assigned_to { get; set; }

        [DataMember]
        public string istrSortColumn { get; set; }

        [DataMember]
        public bool istrSortOrder { get; set; }


        public override string SearchQueryBase()
        {
            string query = string.Empty;

                query = @"SELECT IW.WORKFLOW_ID,IW.WORKFLOW_TEMPLATE_ID,IW.WORKFLOW_REF_NO,IW.WORKFLOW_NAME,DBO.GETCONFIGDESCRIPTIONVALUES(IW.STATUS_ID,IW.STATUS_VALUE) WORKFLOW_STATUS_DESCRIPTION,
                DBO.GETCONFIGDESCRIPTIONVALUES(IW.SOURCE_REF_ID,IW.SOURCE_REF_VALUE) SOURCE_NAME,
                IW.SOURCE_REF_VALUE,IW.SOURCE_REF_NO,IW.SOURCE_PRIMARY_KEY,				
               dbo.FN_CHECK_IF_QUALIFIED_EMPLOYER_OR_NOT_FOR_COLORCODE(IW.SOURCE_REF_NO) AS IS_QUALIFIED_EMPLOYER,
				IWS.*
                FROM ITG_WORKFLOW IW WITH(NOLOCK)
                OUTER APPLY 
                (
                	SELECT TOP 1 IWS.WORKFLOW_ELEMENT_STEP_ID,IWS.STEP_NAME,
                    DBO.GETCONFIGDESCRIPTIONVALUES(IWS.STEP_STATUS_ID,IWS.STEP_STATUS_VALUE)STEP_STATUS_DESCRIPTION,IWS.WORKFLOW_TEMPLATE_ELEMENT_ID,
                     IWS.ACTUAL_TAT_IN_MINUTES,IWS.ASSIGNED_TO,IWS.ASSIGNED_DATE_TIME,IWS.SLA_DAY,IWS.SLA_HOUR,IWS.SLA_MIN,
                	 DBO.GETUSERFULLNAMEBYUSERLOGINID(IWS.ASSIGNED_TO) ASSIGNED_TO_FULL_NAME,IWS.STEP_STATUS_VALUE
                    FROM ITG_WORKFLOW_ELEMENT_STEP IWS  WITH(NOLOCK) WHERE IWS.WORKFLOW_ID = IW.WORKFLOW_ID 
                    ORDER BY IWS.WORKFLOW_ELEMENT_STEP_ID DESC
                ) IWS";
            return query;


        }
    }

    [Serializable]
    [ITGResultSetBase]
    public partial class busWorkflowSearchSetForApplication : busResultSet
    {
        [ITGResultSetColumn(ColumnName = "WORKFLOW_ID")]
        public long workflow_id { get; set; }
        [ITGResultSetColumn(ColumnName = "WORKFLOW_TEMPLATE_ID")]
        public long workflow_template_id { get; set; }
        [ITGResultSetColumn(ColumnName = "WORKFLOW_REF_NO")]
        public string workflow_ref_no { get; set; }
        [ITGResultSetColumn(ColumnName = "WORKFLOW_NAME")]
        public string workflow_name { get; set; }
        [ITGResultSetColumn(ColumnName = "WORKFLOW_STATUS_DESCRIPTION")]
        public string workflow_status_description { get; set; }
        [ITGResultSetColumn(ColumnName = "SOURCE_NAME")]
        public string source_name { get; set; }

        [ITGResultSetColumn(ColumnName = "SOURCE_REF_VALUE")]
        public string source_ref_value { get; set; }
        [ITGResultSetColumn(ColumnName = "SOURCE_REF_NO")]
        public string source_ref_no { get; set; }
        [ITGResultSetColumn(ColumnName = "SOURCE_PRIMARY_KEY")]
        public long source_primary_key { get; set; }
        [ITGResultSetColumn(ColumnName = "WORKFLOW_ELEMENT_STEP_ID")]
        public long workflow_element_step_id { get; set; }
        [ITGResultSetColumn(ColumnName = "STEP_NAME")]
        public string step_name { get; set; }
        [ITGResultSetColumn(ColumnName = "STEP_STATUS_DESCRIPTION")]
        public string step_status_description { get; set; }

        [ITGResultSetColumn(ColumnName = "WORKFLOW_TEMPLATE_ELEMENT_ID")]
        public long workflow_template_element_id { get; set; }
        [ITGResultSetColumn(ColumnName = "ACTUAL_TAT_IN_MINUTES")]
        public decimal actual_tat_in_minutes { get; set; }
        [ITGResultSetColumn(ColumnName = "ASSIGNED_TO")]
        public string assigned_to { get; set; }

        [ITGResultSetColumn(ColumnName = "ASSIGNED_DATE_TIME")]
        public DateTime? assigned_date_time { get; set; }
        [ITGResultSetColumn(ColumnName = "ASSIGNED_TO_FULL_NAME")]
        public string assigned_to_full_name { get; set; }

        [ITGResultSetColumn(ColumnName = "SLA_DAY")]
        public int sla_day { get; set; }

        [ITGResultSetColumn(ColumnName = "SLA_HOUR")]
        public int sla_hour { get; set; }

        [ITGResultSetColumn(ColumnName = "SLA_MIN")]
        public int sla_min { get; set; }

        public int escalation_level { get; set; }
        public decimal total_tat_in_minutes { get; set; }
        public decimal completed_tat_in_minutes { get; set; }
        public decimal remaining_tat_in_minutes { get; set; }
        public decimal tat_completed_percentage { get; set; }
        [DataMember]
        public string total_tat_in_words { get; set; }
        [DataMember]
        public string completed_tat_in_words { get; set; }
        [DataMember]
        public string remaining_tat_in_words { get; set; }
        public DateTime expectedCompletionDateTime { get; set; }
        [DataMember]
        public string colorForTAT { get; set; }

        [DataMember]
        [ITGResultSetColumn(ColumnName = "IS_QUALIFIED_EMPLOYER")]
        public string is_qualified_employer { get; set; }

        [DataMember]
        public string is_qualified_employer_color { get; set; }
    }
}

