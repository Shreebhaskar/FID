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
    [ITGTable(TableName = "APP_APPEAL_APPLICATION_EMAIL_HISTORY")]
    public class doAppealApplicationEmailHistory : doBase
    {
        [DataMember]
        [ITGColumn(ColumnName = "APPEAL_APPLICATION_EMAIL_HISTORY_ID", IsPrimary = true, IsIdentity = true)]
        public long appeal_application_email_history_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "APPEAL_APPLICATION_ID")]
        public long appeal_application_id { get; set; }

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

    }
}
