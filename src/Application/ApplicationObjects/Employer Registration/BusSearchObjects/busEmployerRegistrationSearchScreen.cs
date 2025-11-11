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
    [ITGSearchBase(AliasName = "ER")]
    public partial class busEmployerRegistrationSearchScreen : busBaseSearch
    {
        private string _registration_ref_no;
        private string _organization_name;

        [DataMember]
        [ITGSearchColumn(ColumnName = "ER.REGISTRATION_REF_NO", Operator = "LIKE")]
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
        [ITGSearchColumn(ColumnName = "ER.ORGANIZATION_NAME", Operator = "LIKE")]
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
        [ITGSearchColumn(ColumnName = "ER.ORGANIZATION_TYPE_VALUE", Operator = "=")]
        public string organization_type_value { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "ER.INDUSTRY_TYPE_VALUE", Operator = "=")]
        public string industry_type_value { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "ER.EMAIL_ID", Operator = "LIKE")]
        public string email_id { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "ER.CONTACT_NUMBER", Operator = "LIKE")]
        public string contact_number { get; set; }



        [DataMember]
        [ITGSearchColumn(ColumnName = "ERC.CONTACT_FIRST_NAME", Operator = "LIKE")]
        public string contact_first_name { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "ERC.CONTACT_SUR_NAME", Operator = "LIKE")]
        public string contact_sur_name { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "ERC.CONTACT_MAIL_ID", Operator = "LIKE")]
        public string contact_mail_id { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "ER.STATUS_VALUE", Operator = "=")]
        public string status_value { get; set; }


        [DataMember]
        [ITGSearchColumn(ColumnName = "ER.APPROVED_DATE", Operator = ">=")]
        public string approved_date_from { get; set; }
        [DataMember]
        [ITGSearchColumn(ColumnName = "ER.APPROVED_DATE", Operator = "<=")]
        public string approved_date_to { get; set; }
        [DataMember]
        public string isortcolumn { get; set; }

        [DataMember]
        public bool isortorder { get; set; }

        public override string SearchQueryBase()
        {

            return @"SELECT ER.EMPLOYER_REGISTRATION_ID,ER.REGISTRATION_REF_NO,ER.ORGANIZATION_NAME,
dbo.GetConfigDescriptionValues(ER.ORGANIZATION_TYPE_ID,ER.ORGANIZATION_TYPE_VALUE)ORGANIZATION_TYPE_VALUE,
dbo.GetConfigDescriptionValues(ER.INDUSTRY_TYPE_ID,ER.INDUSTRY_TYPE_VALUE)INDUSTRY_TYPE_VALUE,
ER.EMAIL_ID,ER.CONTACT_NUMBER,
dbo.GetConfigDescriptionValues(ER.STATUS_ID,ER.STATUS_VALUE)STATUS_VALUE,
ER.APPROVED_DATE,
dbo.ITG_FN_CalculateTotalCompletedTATForWorkflow(ER.WORK_FLOW_ID) as COMPLETED_TAT_MINUTES,
dbo.ITG_FN_CalculateTotalConfiguredTATForWorkflow(ER.WORK_FLOW_ID) as TOTAL_TAT_MINUTES,
ERC.CONTACT_FIRST_NAME,ERC.CONTACT_SUR_NAME,ERC.CONTACT_MAIL_ID
from APP_EMPLOYER_REGISTRATION ER with(nolock)
left join APP_EMPLOYER_REGISTRATION_CONTACTS ERC with(nolock) on ERC.EMPLOYER_REGISTRATION_ID=ER.EMPLOYER_REGISTRATION_ID";

        }
    }

    [Serializable]
    [ITGResultSetBase]
    public partial class busEmployerRegistrationSearchScreenSet : busResultSet
    {
        [ITGResultSetColumn(ColumnName = "EMPLOYER_REGISTRATION_ID")]
        public long employer_registration_id { get; set; }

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
