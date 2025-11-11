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
    [ITGTable(TableName = "APP_INSTITUTION_REGISTRATION_NOTES")]
    public class doInstitutionRegistrationNotes : doBase
    {
        [DataMember]
        [ITGColumn(ColumnName = "INSTITUTION_REGISTRATION_NOTES_ID", IsPrimary = true, IsIdentity = true)]
        public long institution_registration_notes_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "INSTITUTION_REGISTRATION_ID")]
        public long institution_registration_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "NOTES")]
        public string notes { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "STATUS_ID")]
        public int status_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "STATUS_VALUE")]
        public string status_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "ENTERED_BY")]
        public string entered_by { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "ENTERED_DATE")]
        public DateTime? entered_date { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "REFERENCE_ID")]
        public long reference_id { get; set; }

    }
}
