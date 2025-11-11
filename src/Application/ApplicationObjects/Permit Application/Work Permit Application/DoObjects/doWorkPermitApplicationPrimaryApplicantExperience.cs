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
    [ITGTable(TableName = "APP_WORK_PERMIT_APPLICATION_PRIMARY_APPLICANT_EXPERIENCE")]
    public class doWorkPermitApplicationPrimaryApplicantExperience : doBase
    {
        [DataMember]
        [ITGColumn(ColumnName = "WORK_PERMIT_APPLICATION_PRIMARY_APPLICANT_EXPERIENCE_ID", IsPrimary = true, IsIdentity = true)]
        public long work_permit_application_primary_applicant_experience_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "WORK_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID")]
        public long work_permit_application_primary_applicant_detail_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "EXPERIENCE_ID")]
        public int experience_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "EXPERIENCE_VALUE")]
        public string experience_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "OTHER_EXPERIENCE")]
        public string other_experience { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "COMMENT_BOX")]
        public string comment_box { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "POSITION")]
        public string position { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "EXPERIENCE_TYPE_ID")]
        public int experience_type_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "EXPERIENCE_TYPE_VALUE")]
        public string experience_type_value { get; set; }

    }
}
