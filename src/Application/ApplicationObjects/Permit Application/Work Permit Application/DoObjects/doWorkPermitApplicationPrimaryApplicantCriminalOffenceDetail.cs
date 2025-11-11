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
    [ITGTable(TableName = "APP_WORK_PERMIT_APPLICATION_PRIMARY_APPLICANT_CRIMINAL_OFFENCE_DETAIL")]
    public class doWorkPermitApplicationPrimaryApplicantCriminalOffenceDetail : doBase
    {
        [DataMember]
        [ITGColumn(ColumnName = "WORK_PERMIT_APPLICATION_PRIMARY_APPLICANT_CRIMINAL_OFFENCE_DETAIL_ID", IsPrimary = true, IsIdentity = true)]
        public long work_permit_application_primary_applicant_criminal_offence_detail_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "WORK_PERMIT_APPLICATION_PRIMARY_APPLICANT_DETAIL_ID")]
        public long work_permit_application_primary_applicant_detail_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "DATE_OF_CRIMINAL_OFFENCE")]
        public DateTime? date_of_criminal_offence { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "OFFENCE")]
        public string offence { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "SENTENCE")]
        public string sentence { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "OLD_VALUE")]
        public string old_value { get; set; }

    }
}
