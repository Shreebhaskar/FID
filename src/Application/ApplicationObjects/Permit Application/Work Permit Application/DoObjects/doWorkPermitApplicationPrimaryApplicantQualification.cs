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
    [ITGTable(TableName = "APP_WORK_PERMIT_APPLICATION_PRIMARY_APPLICANT_QUALIFICATION")]
    public class doWorkPermitApplicationPrimaryApplicantQualification : doBase
    {
        [DataMember]
        [ITGColumn(ColumnName = "WORK_PERMIT_APPLICATION_PRIMARY_APPLICANT_QUALIFICATION_ID", IsPrimary = true, IsIdentity = true)]
        public long work_permit_application_primary_applicant_qualification_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "WORK_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID")]
        public long work_permit_application_primary_applicant_detail_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "QUALIFICATION_ID")]
        public int qualification_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "QUALIFICATION_VALUE")]
        public string qualification_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "OTHER_QUALIFICATION")]
        public string other_qualification { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "AREA_OF_SPECIALIZATION")]
        public string area_of_specialization { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "YEAR_OF_COMPLITION")]
        public string year_of_complition { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "COMMENT_BOX")]
        public string comment_box { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "QUALIFICATION_TYPE_ID")]
        public int qualification_type_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "QUALIFICATION_TYPE_VALUE")]
        public string qualification_type_value { get; set; }

    }
}
