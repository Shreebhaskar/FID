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
    [ITGTable(TableName = "APP_WORK_PERMIT_APPLICATION_PERSON_PREVIOUS_EMPLOYMENT")]
    public class doWorkPermitApplicationPersonPreviousEmployment : doBase
    {
        [DataMember]
        [ITGColumn(ColumnName = "WORK_PERMIT_APPLICATION_PERSON_PREVIOUS_EMPLOYMENT_ID", IsPrimary = true, IsIdentity = true)]
        public long work_permit_application_person_previous_employment_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "WORK_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID")]
        public long work_permit_application_primary_applicant_detail_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "BUSINESS_OR_ORGANIZATION_NAME")]
        public string business_or_organization_name { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "POSITION_HELD")]
        public string position_held { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "START_DATE")]
        public DateTime? start_date { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "END_DATE")]
        public DateTime? end_date { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "OLD_VALUE")]
        public string old_value { get; set; }

    }
}
