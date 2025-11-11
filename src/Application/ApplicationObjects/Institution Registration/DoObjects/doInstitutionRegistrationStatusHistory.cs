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
    [ITGTable(TableName = "APP_INSTITUTION_REGISTRATION_STATUS_HISTORY")]
    public class doInstitutionRegistrationStatusHistory : doBase
    {
        [DataMember]
        [ITGColumn(ColumnName = "INSTITUTION_REGISTRATION_STATUS_HISTORY_ID", IsPrimary = true, IsIdentity = true)]
        public long institution_registration_status_history_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "INSTITUTION_REGISTRATION_ID")]
        public long institution_registration_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "STATUS_ID")]
        public int status_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "STATUS_VALUE")]
        public string status_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "CHANGED_BY")]
        public string changed_by { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "CHANGED_DATE")]
        public DateTime? changed_date { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "TAT_IN_HOURS", Precision = 8, Scale = 2)]
        public decimal tat_in_hours { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "REFERENCE_ID")]
        public long reference_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "WORKED_TAT_IN_DAYS")]
        public int worked_tat_in_days { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "WORKED_TAT_IN_HOURS")]
        public int worked_tat_in_hours { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "WORKED_TAT_IN_MINUTES")]
        public int worked_tat_in_minutes { get; set; }

    }
}
