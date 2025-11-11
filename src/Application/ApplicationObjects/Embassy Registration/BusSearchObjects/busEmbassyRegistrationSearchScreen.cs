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
    [ITGSearchBase(AliasName = "EB")]
    public partial class busEmbassyRegistrationSearchScreen : busBaseSearch
    {
        private string _registration_ref_no;
        private string _organization_name;

        [DataMember]
        [ITGSearchColumn(ColumnName = "EB.REGISTRATION_REF_NO", Operator = "LIKE")]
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
        [ITGSearchColumn(ColumnName = "EB.ORGANIZATION_NAME", Operator = "LIKE")]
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
        [ITGSearchColumn(ColumnName = "EB.ORGANIZATION_TYPE_VALUE", Operator = "=")]
        public string organization_type_value { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "EB.INDUSTRY_TYPE_VALUE", Operator = "=")]
        public string industry_type_value { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "EB.EMAIL_ID", Operator = "LIKE")]
        public string email_id { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "EBC.CONTACT_PHONE_NUMBER", Operator = "LIKE")]
        public string contact_number { get; set; }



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
        [ITGSearchColumn(ColumnName = "EB.STATUS_VALUE", Operator = "=")]
        public string status_value { get; set; }


        [DataMember]
        [ITGSearchColumn(ColumnName = "EB.APPROVED_DATE", Operator = ">=")]
        public string approved_date_from { get; set; }
        [DataMember]
        [ITGSearchColumn(ColumnName = "EB.APPROVED_DATE", Operator = "<=")]
        public string approved_date_to { get; set; }
        [DataMember]
        public string isortcolumn { get; set; }

        [DataMember]
        public bool isortorder { get; set; }

        public override string SearchQueryBase()
        {

            return @"SELECT EB.EMBASSY_REGISTRATION_ID,EB.REGISTRATION_REF_NO,EB.ORGANIZATION_NAME,
dbo.GetConfigDescriptionValues(EB.ORGANIZATION_TYPE_ID,EB.ORGANIZATION_TYPE_VALUE)ORGANIZATION_TYPE_VALUE,
dbo.GetConfigDescriptionValues(EB.INDUSTRY_TYPE_ID,EB.INDUSTRY_TYPE_VALUE)INDUSTRY_TYPE_VALUE,
EB.EMAIL_ID,EBC.CONTACT_PHONE_NUMBER,
dbo.GetConfigDescriptionValues(EB.STATUS_ID,EB.STATUS_VALUE)STATUS_VALUE,
EB.APPROVED_DATE,
dbo.ITG_FN_CalculateTotalCompletedTATForWorkflow(EB.WORK_FLOW_ID) as COMPLETED_TAT_MINUTES,
dbo.ITG_FN_CalculateTotalConfiguredTATForWorkflow(EB.WORK_FLOW_ID) as TOTAL_TAT_MINUTES,
EBC.CONTACT_FIRST_NAME,EBC.CONTACT_SUR_NAME,EBC.CONTACT_MAIL_ID
from APP_EMBASSY_REGISTRATION EB with(nolock)
left join APP_EMBASSY_REGISTRATION_CONTACTS EBC with(nolock) on EBC.EMBASSY_REGISTRATION_ID=EB.EMBASSY_REGISTRATION_ID";

        }
    }

    [Serializable]
    [ITGResultSetBase]
    public partial class busEmbassyRegistrationSearchScreenSet : busResultSet
    {
        [ITGResultSetColumn(ColumnName = "EMBASSY_REGISTRATION_ID")]
        public long embassy_registration_id { get; set; }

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

        [ITGResultSetColumn(ColumnName = "CONTACT_PHONE_NUMBER")]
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
