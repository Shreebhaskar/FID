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
    [ITGTable(TableName = "APP_WORK_PERMIT_APPLICATION_PERSON_EDUCATION_DETAILS")]
    public class doWorkPermitApplicationPersonEducationDetails : doBase
    {
        [DataMember]
        [ITGColumn(ColumnName = "WORK_PERMIT_APPLICATION_PERSON_EDUCATION_DETAIL_ID", IsPrimary = true, IsIdentity = true)]
        public long work_permit_application_person_education_detail_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "WORK_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID")]
        public long work_permit_application_primary_applicant_detail_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "EDUCATIONAL_INSTITUTE_NAME")]
        public string educational_institute_name { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "QUALIFICATION_ATTAINED")]
        public string qualification_attained { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "ATTAINED_DATE")]
        public DateTime? attained_date { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "OLD_VALUE")]
        public string old_value { get; set; }

    }
}
