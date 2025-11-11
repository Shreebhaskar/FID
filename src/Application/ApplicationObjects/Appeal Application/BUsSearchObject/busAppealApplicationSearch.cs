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
    [ITGSearchBase(AliasName = "APL")]
    public partial class busAppealApplicationSearch : busBaseSearch
    {
        private string _registration_ref_no;
        private string _organization_name;

        [DataMember]
        [ITGSearchColumn(ColumnName = "APL.APPEAL_APPLICATION_REF_NO", Operator = "LIKE")]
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
        [ITGSearchColumn(ColumnName = "APL.APPLIED_BY_VALUE", Operator = "=")]
        public string applied_by_value { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "APL.APPLICATION_STATUS_VALUE", Operator = "=")]
        public string application_status_value { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "per.APPLICATION_TYPE_VALUE", Operator = "=")]
        public string application_type_value { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "per.PERMIT_TYPE_VALUE", Operator = "=")]
        public string permit_type_value { get; set; }

        [DataMember]
        [ITGSearchColumn(ColumnName = "APL.APPLIED_DATE", Operator = ">=")]
        public string applied_date_from { get; set; }
        [DataMember]
        [ITGSearchColumn(ColumnName = "APL.APPLIED_DATE", Operator = "<=")]
        public string applied_date_to { get; set; }
        [DataMember]
        public string isortcolumn { get; set; }

        [DataMember]
        public bool isortorder { get; set; }

        public override string SearchQueryBase()
        {

            return @"SELECT APL.APPEAL_APPLICATION_ID,APL.APPEAL_APPLICATION_REF_NO,
dbo.GetConfigDescriptionValues(APL.APPLIED_BY_ID,APL.APPLIED_BY_VALUE)APPLIED_BY_VALUE,
dbo.GetConfigDescriptionValues(APL.APPLICATION_STATUS_ID,APL.APPLICATION_STATUS_VALUE)APPLICATION_STATUS_VALUE,
APL.APPLIED_DATE,
dbo.GetConfigDescriptionValues(per.APPLICATION_TYPE_ID,per.APPLICATION_TYPE_VALUE)APPLICATION_TYPE_VALUE,
dbo.GetConfigDescriptionValues(per.PERMIT_TYPE_ID,per.PERMIT_TYPE_VALUE)PERMIT_TYPE_VALUE
from APP_APPEAL_APPLICATION APL with(nolock)
left join APP_PERMIT_APPLICATION per with(nolock) on per.PERMIT_APPLICATION_ID=APL.PEREMIT_APPLICATION_ID";

        }
    }

    [Serializable]
    [ITGResultSetBase]
    public partial class busAppealApplicationSearchSet : busResultSet
    {
        [ITGResultSetColumn(ColumnName = "APPEAL_APPLICATION_ID")]
        public long appeal_application_id { get; set; }

        [ITGResultSetColumn(ColumnName = "APPEAL_APPLICATION_REF_NO")]
        public string appeal_application_ref_no { get; set; }

        [ITGResultSetColumn(ColumnName = "APPLIED_BY_VALUE")]
        public string applied_by_value { get; set; }

        [ITGResultSetColumn(ColumnName = "APPLICATION_STATUS_VALUE")]
        public string application_status_value { get; set; }

        [ITGResultSetColumn(ColumnName = "APPLICATION_TYPE_VALUE")]
        public string application_type_value { get; set; }

        [ITGResultSetColumn(ColumnName = "PERMIT_TYPE_VALUE")]
        public string permit_type_value { get; set; }

        [ITGResultSetColumn(ColumnName = "APPLIED_DATE")]
        public DateTime? applied_date { get; set; }

    }
}
