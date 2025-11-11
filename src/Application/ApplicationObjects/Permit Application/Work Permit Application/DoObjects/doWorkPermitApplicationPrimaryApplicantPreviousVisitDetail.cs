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
    [ITGTable(TableName = "APP_WORK_PERMIT_APPLICATION_PRIMARY_APPLICANT_PREVIOUS_VISIT_DETAIL")]
    public class doWorkPermitApplicationPrimaryApplicantPreviousVisitDetail : doBase
    {
        [DataMember]
        [ITGColumn(ColumnName = "WORK_PERMIT_APPLICATION_PRIMARY_APPLICANT_PREVIOUS_VISIT_DETAIL_ID", IsPrimary = true, IsIdentity = true)]
        public long work_permit_application_primary_applicant_previous_visit_detail_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "WORK_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID")]
        public long work_permit_application_primary_applicant_detail_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "FROM_DATE")]
        public DateTime? from_date { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "TO_DATE")]
        public DateTime? to_date { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "TYPE_OF_PERMIT_ID")]
        public int type_of_permit_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "TYPE_OF_PERMIT_VALUE")]
        public string type_of_permit_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "OLD_VALUE")]
        public string old_value { get; set; }

    }
}
