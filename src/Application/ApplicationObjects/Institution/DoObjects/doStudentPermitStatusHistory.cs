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
    [ITGTable(TableName = "APP_STUDENT_PERMIT_STATUS_HISTORY")]
    public class doStudentPermitStatusHistory : doBase
    {
        [DataMember]
        [ITGColumn(ColumnName = "STUDENT_PERMIT_STATUS_HISTORY_ID", IsPrimary = true, IsIdentity = true)]
        public long student_permit_status_history_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "STUDENT_PERMIT_STATUS_ID")]
        public long student_permit_status_id { get; set; }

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
        [ITGColumn(ColumnName = "REFERENCE_ID")]
        public long reference_id { get; set; }

    }
}
