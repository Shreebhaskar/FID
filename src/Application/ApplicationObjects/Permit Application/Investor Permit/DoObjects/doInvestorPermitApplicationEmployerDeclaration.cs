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
    [ITGTable(TableName = "APP_INVESTOR_PERMIT_APPLICATION_EMPLOYER_DECLARATION")]
    public class doInvestorPermitApplicationEmployerDeclaration : doBase
    {
        [DataMember]
        [ITGColumn(ColumnName = "INVESTOR_PERMIT_APPLICATION_EMPLOYER_DECLARATION_ID", IsPrimary = true, IsIdentity = true)]
        public long investor_permit_application_employer_declaration_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "INVESTOR_PERMIT_APPLICATION_EMPLOYER_DECLARATION_SUMMARY_ID")]
        public long investor_permit_application_employer_declaration_summary_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "EMPLOYER_DECLARATION_ID")]
        public int employer_declaration_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "EMPLOYER_DECLARATION_VALUE")]
        public string employer_declaration_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "IS_CHECKED")]
        public string is_checked { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "OLD_VALUE")]
        public string old_value { get; set; }

    }
}
