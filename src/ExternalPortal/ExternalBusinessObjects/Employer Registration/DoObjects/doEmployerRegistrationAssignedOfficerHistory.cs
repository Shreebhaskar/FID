using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;

namespace ExternalBusinessObjects
{
    [DataContract]
    [Serializable]
    [ITGTable(TableName = "APP_EMPLOYER_REGISTRATION_ASSIGNED_OFFICER_HISTORY")]
    public class doEmployerRegistrationAssignedOfficerHistory : doBase
    {
        [DataMember]
        [ITGColumn(ColumnName = "EMPLOYER_REGISTRATION_ASSIGNED_OFFICER_HISTORY_ID", IsPrimary = true, IsIdentity = true)]
        public long employer_registration_assigned_officer_history_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "EMPLOYER_REGISTRATION_ID")]
        public long employer_registration_id { get; set; }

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
        [ITGColumn(ColumnName = "REFERENCE_ID")]
        public long reference_id { get; set; }

    }
}
