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
    [ITGTable(TableName = "APP_INSTITUTION_REGISTRATION_CHECKLIST")]
    public class doInstitutionRegistrationChecklist : doBase
    {
        [DataMember]
        [ITGColumn(ColumnName = "INSTITUTION_REGISTRATION_CHECKLIST_ID", IsPrimary = true, IsIdentity = true)]
        public long institution_registration_checklist_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "INSTITUTION_REGISTRATION_ID")]
        public long institution_registration_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "CHECKLIST_TYPE_ID")]
        public int checklist_type_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "CHECKLIST_TYPE_VALUE")]
        public string checklist_type_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "COMMENTS")]
        public string comments { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "IS_CHECKED")]
        public string is_checked { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "CHECKED_BY")]
        public string checked_by { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "CHECKED_DATE")]
        public DateTime? checked_date { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "REFERENCE_ID")]
        public long reference_id { get; set; }

    }
}
