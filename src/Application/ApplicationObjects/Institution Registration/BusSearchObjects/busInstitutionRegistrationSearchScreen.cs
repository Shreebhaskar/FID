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
    [ITGSearchBase(AliasName = "IR")]
    public partial class busInstitutionRegistrationSearchScreen : busBaseSearch
    {
        private string _registration_ref_no;
        private string _organization_name;

        [DataMember]
        [ITGSearchColumn(ColumnName = "IR.REGISTRATION_REF_NO", Operator = "LIKE")]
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
        [ITGSearchColumn(ColumnName = "IR.ORGANIZATION_NAME", Operator = "LIKE")]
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
        [ITGSearchColumn(ColumnName = "IR.ORGANIZATION_TYPE_VALUE", Operator = "=")]
        public string organization_type_value { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "IR.INDUSTRY_TYPE_VALUE", Operator = "=")]
        public string industry_type_value { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "IR.EMAIL_ID", Operator = "LIKE")]
        public string email_id { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "IR.CONTACT_NUMBER", Operator = "LIKE")]
        public string contact_number { get; set; }



        [DataMember]
        [ITGSearchColumn(ColumnName = "IRC.CONTACT_FIRST_NAME", Operator = "LIKE")]
        public string contact_first_name { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "IRC.CONTACT_SUR_NAME", Operator = "LIKE")]
        public string contact_sur_name { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "IRC.CONTACT_MAIL_ID", Operator = "LIKE")]
        public string contact_mail_id { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "IR.STATUS_VALUE", Operator = "=")]
        public string status_value { get; set; }


        [DataMember]
        [ITGSearchColumn(ColumnName = "IR.APPROVED_DATE", Operator = ">=")]
        public string approved_date_from { get; set; }
        [DataMember]
        [ITGSearchColumn(ColumnName = "IR.APPROVED_DATE", Operator = "<=")]
        public string approved_date_to { get; set; }
        [DataMember]
        public string isortcolumn { get; set; }

        [DataMember]
        public bool isortorder { get; set; }

        public override string SearchQueryBase()
        {

            return @"SELECT IR.INSTITUTION_REGISTRATION_ID,IR.REGISTRATION_REF_NO,IR.ORGANIZATION_NAME,
dbo.GetConfigDescriptionValues(IR.ORGANIZATION_TYPE_ID,IR.ORGANIZATION_TYPE_VALUE)ORGANIZATION_TYPE_VALUE,
dbo.GetConfigDescriptionValues(IR.INDUSTRY_TYPE_ID,IR.INDUSTRY_TYPE_VALUE)INDUSTRY_TYPE_VALUE,
IR.EMAIL_ID,IR.CONTACT_NUMBER,
dbo.GetConfigDescriptionValues(IR.STATUS_ID,IR.STATUS_VALUE)STATUS_VALUE,
IR.APPROVED_DATE,
dbo.ITG_FN_CalculateTotalCompletedTATForWorkflow(IR.WORK_FLOW_ID) as COMPLETED_TAT_MINUTES,
dbo.ITG_FN_CalculateTotalConfiguredTATForWorkflow(IR.WORK_FLOW_ID) as TOTAL_TAT_MINUTES,
IRC.CONTACT_FIRST_NAME,IRC.CONTACT_SUR_NAME,IRC.CONTACT_MAIL_ID
from APP_INSTITUTION_REGISTRATION IR with(nolock)
left join APP_INSTITUTION_REGISTRATION_CONTACTS IRC with(nolock) on IRC.INSTITUTION_REGISTRATION_ID=IR.INSTITUTION_REGISTRATION_ID";

        }
    }

    [Serializable]
    [ITGResultSetBase]
    public partial class busInstitutionRegistrationSearchScreenSet : busResultSet
    {
        [ITGResultSetColumn(ColumnName = "INSTITUTION_REGISTRATION_ID")]
        public long institution_registration_id { get; set; }

        [ITGResultSetColumn(ColumnName = "REGISTRATION_REF_NO")]
        public string registration_ref_no { get; set; }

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
