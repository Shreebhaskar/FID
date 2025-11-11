using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;

using System.Threading.Tasks;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    [ITGTable(TableName = "APP_WORK_PERMIT_APPLICATION_EMPLOYER_DECLARATION_SUMMARY")]
    public class doWorkPermitApplicationEmployerDeclarationSummary : doBase
    {
        [DataMember]
        [ITGColumn(ColumnName = "WORK_PERMIT_APPLICATION_EMPLOYER_DECLARATION_SUMMARY_ID", IsPrimary = true, IsIdentity = true)]
        public long work_permit_application_employer_declaration_summary_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "WORK_PERMIT_APPLICATION_EMPLOYER_DETAIL_ID")]
        public long work_permit_application_employer_detail_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "SIGNATURE")]
        public string signature { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "DATE")]
        public DateTime? date { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "OLD_VALUE")]
        public string old_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "OLD_VALUE")]
        public string name_of_person { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "OLD_VALUE")]
        public string position_in_organization { get; set; }

    }
}
