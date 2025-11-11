using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    [ITGTable(TableName = "APP_INVESTOR_PERMIT_APPLICATION_EMPLOYEE_DECLARATION")]
    public class doInvestorPermitApplicationEmployeeDeclaration : doBase
    {
        [DataMember]
        [ITGColumn(ColumnName = "INVESTOR_PERMIT_APPLICATION_EMPLOYEE_DECLARATION_ID", IsPrimary = true, IsIdentity = true)]
        public long investor_permit_application_employee_declaration_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "INVESTOR_PERMIT_APPLICATION_EMPLOYEE_DECLARATION_SUMMARY_ID")]
        public long investor_permit_application_employee_declaration_summary_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "EMPLOYEE_DECLARATION_ID")]
        public int employee_declaration_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "EMPLOYEE_DECLARATION_VALUE")]
        public string employee_declaration_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "IS_CHECKED")]
        public string is_checked { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "OLD_VALUE")]
        public string old_value { get; set; }

    }
}
