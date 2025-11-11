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
    [ITGTable(TableName = "APP_STUDENT_PERMIT_STATUS")]
    public class dostudentpermitstatus : doBase
    {
        [DataMember]
        [ITGColumn(ColumnName = "STUDENT_PERMIT_STATUS_ID", IsPrimary = true, IsIdentity = true)]
        public long student_permit_status_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PERMIT_NO")]
        public string permit_no { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "STATUS_ID")]
        public int status_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "STATUS_VALUE")]
        public string status_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "COMMENTS")]
        public string comments { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "REFERENCE_ID")]
        public long reference_id { get; set; }

    }
}
