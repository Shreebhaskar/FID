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
    [ITGTable(TableName = "APP_PERMIT_APPLICATION_ASSIGNED_OFFICER_HISTORY")]
    public class doPermitApplicationAssignedOfficerHistory : doBase
    {
        [DataMember]
        [ITGColumn(ColumnName = "PERMIT_APPLICATION_ASSIGNED_OFFICER_HISTORY_ID", IsPrimary = true, IsIdentity = true)]
        public long permit_application_assigned_officer_history_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PERMIT_APPLICATION_ID")]
        public long permit_application_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "ASSIGNED_BY")]
        public string assigned_by { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "ASSIGNED_DATE")]
        public DateTime? assigned_date { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "ASSIGNED_TO")]
        public string assigned_to { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "STATUS_ID")]
        public int status_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "STATUS_VALUE")]
        public string status_value { get; set; }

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
