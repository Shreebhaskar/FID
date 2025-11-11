using Galaxy.BaseObjects;
using Galaxy.Common;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    [ITGTable(TableName = "APP_WORK_PERMIT_APPLICATION_GROUP")]
    public class doWorkPermitApplicationGroup : doBase
    {
        [DataMember]
        [ITGColumn(ColumnName = "WORK_PERMIT_APPLICATION_GROUP_ID", IsPrimary = true, IsIdentity = true)]
        public long WORK_PERMIT_application_group_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "GROUP_REF_NO")]
        public string group_ref_no { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "GROUP_NAME")]
        public string group_name { get; set; }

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
