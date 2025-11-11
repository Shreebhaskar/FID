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
    [ITGTable(TableName = "APP_EMPLOYER_REGISTRATION_EMAIL_HISTORY")]
    public class doEmployerRegistrationEmailHistory : doBase
    {
        [DataMember]
        [ITGColumn(ColumnName = "EMPLOYER_REGISTRATION_EMAIL_HISTORY_ID", IsPrimary = true, IsIdentity = true)]
        public long employer_registration_email_history_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "EMPLOYER_REGISTRATION_ID")]
        public long employer_registration_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "EMAIL_TRACKING_ID")]
        public long email_tracking_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "STATUS_ID")]
        public int status_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "STATUS_VALUE")]
        public string status_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "REFERENCE_ID")]
        public long reference_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "SENT_BY")]
        public string sent_by { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "SENT_DATE")]
        public DateTime? sent_date { get; set; }

    }
}
