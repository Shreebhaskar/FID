using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace ApplicationObjects
{

    [DataContract]
    [Serializable]
    [ITGSearchBase(AliasName = "AR")]
    public partial class busAgentRegistrationSearchScreen : busBaseSearch
    {
        private string _registration_ref_no;
        private string _organization_name;

        [DataMember]
        [ITGSearchColumn(ColumnName = "AR.AGENT_REGISTRATION_REF_NO", Operator = "LIKE")]
        public string registration_ref_no
        {
            get
            {
                return this._registration_ref_no;
            }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    value = value.Replace("%", "");
                    this._registration_ref_no = "%" + value + "%";
                }
            }
        }
        [DataMember]
        [ITGSearchColumn(ColumnName = "AR.ORGANIZATION_NAME", Operator = "LIKE")]
        public string organization_name
        {
            get
            {
                return this._organization_name;
            }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    value = value.Replace("%", "");
                    this._organization_name = "%" + value + "%";
                }
            }
        }


        [DataMember]
        [ITGSearchColumn(ColumnName = "AR.ORGANIZATION_TYPE_VALUE", Operator = "=")]
        public string organization_type_value { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "AR.INDUSTRY_TYPE_VALUE", Operator = "=")]
        public string industry_type_value { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "AR.EMAIL_ID", Operator = "LIKE")]
        public string email_id { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "AR.CONTACT_NUMBER", Operator = "LIKE")]
        public string contact_number { get; set; }



        [DataMember]
        [ITGSearchColumn(ColumnName = "ARC.CONTACT_FIRST_NAME", Operator = "LIKE")]
        public string contact_first_name { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "ARC.CONTACT_SUR_NAME", Operator = "LIKE")]
        public string contact_sur_name { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "ARC.CONTACT_MAIL_ID", Operator = "LIKE")]
        public string contact_mail_id { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "AR.STATUS_VALUE", Operator = "=")]
        public string status_value { get; set; }


        [DataMember]
        [ITGSearchColumn(ColumnName = "AR.APPROVED_DATE", Operator = ">=")]
        public string approved_date_from { get; set; }
        [DataMember]
        [ITGSearchColumn(ColumnName = "AR.APPROVED_DATE", Operator = "<=")]
        public string approved_date_to { get; set; }
        [DataMember]
        public string isortcolumn { get; set; }

        [DataMember]
        public bool isortorder { get; set; }

        public override string SearchQueryBase()
        {

            return @"SELECT AR.AGENT_REGISTRATION_ID,AR.AGENT_REGISTRATION_REF_NO,AR.ORGANIZATION_NAME,
dbo.GetConfigDescriptionValues(AR.ORGANIZATION_TYPE_ID,AR.ORGANIZATION_TYPE_VALUE)ORGANIZATION_TYPE_VALUE,
dbo.GetConfigDescriptionValues(AR.INDUSTRY_TYPE_ID,AR.INDUSTRY_TYPE_VALUE)INDUSTRY_TYPE_VALUE,
AR.EMAIL_ID,AR.CONTACT_NUMBER,
dbo.GetConfigDescriptionValues(AR.STATUS_ID,AR.STATUS_VALUE)STATUS_VALUE,
AR.APPROVED_DATE,
dbo.ITG_FN_CalculateTotalCompletedTATForWorkflow(AR.WORK_FLOW_ID) as COMPLETED_TAT_MINUTES,
dbo.ITG_FN_CalculateTotalConfiguredTATForWorkflow(AR.WORK_FLOW_ID) as TOTAL_TAT_MINUTES,
ARC.CONTACT_FIRST_NAME,ARC.CONTACT_SUR_NAME,ARC.CONTACT_MAIL_ID
from APP_AGENT_REGISTRATION AR with(nolock)
left join APP_AGENT_REGISTRATION_CONTACT ARC with(nolock) on ARC.AGENT_REGISTRATION_ID=AR.AGENT_REGISTRATION_ID";

        }
    }

    [Serializable]
    [ITGResultSetBase]
    public partial class busAgentRegistrationSearchScreenSet : busResultSet
    {
        [ITGResultSetColumn(ColumnName = "AGENT_REGISTRATION_ID")]
        public long agent_registration_id { get; set; }

        [ITGResultSetColumn(ColumnName = "AGENT_REGISTRATION_REF_NO")]
        public string agent_registration_ref_no { get; set; }

        [ITGResultSetColumn(ColumnName = "ORGANIZATION_NAME")]
        public string organization_name { get; set; }

        [ITGResultSetColumn(ColumnName = "ORGANIZATION_TYPE_VALUE")]
        public string organization_type_value { get; set; }

        [ITGResultSetColumn(ColumnName = "INDUSTRY_TYPE_VALUE")]
        public string industry_type_value { get; set; }

        [ITGResultSetColumn(ColumnName = "EMAIL_ID")]
        public string email_id { get; set; }

        [ITGResultSetColumn(ColumnName = "CONTACT_NUMBER")]
        public string contact_number { get; set; }

        [ITGResultSetColumn(ColumnName = "STATUS_VALUE")]
        public string status_value { get; set; }

        [ITGResultSetColumn(ColumnName = "APPROVED_DATE")]
        public DateTime? approved_date { get; set; }


        //Primary Contact

        [ITGResultSetColumn(ColumnName = "CONTACT_FIRST_NAME")]
        public string contact_first_name { get; set; }

        [ITGResultSetColumn(ColumnName = "CONTACT_SUR_NAME")]
        public string contact_sur_name { get; set; }

        [ITGResultSetColumn(ColumnName = "CONTACT_MAIL_ID")]
        public string contact_mail_id { get; set; }

        [DataMember]
        [ITGResultSetColumn(ColumnName = "COMPLETED_TAT_MINUTES")]
        public int completed_tat_minutes { get; set; }

        [DataMember]
        [ITGResultSetColumn(ColumnName = "TOTAL_TAT_MINUTES")]
        public int total_tat_minutes { get; set; }

        [DataMember]
        public string color_code { get; set; }
    }
}
