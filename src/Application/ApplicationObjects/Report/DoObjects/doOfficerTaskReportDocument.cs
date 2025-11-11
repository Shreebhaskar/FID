using Galaxy.BaseObjects;
using Galaxy.Common;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    [ITGTable(TableName = "APP_OFFICER_TASK_REPORT_DOCUMENT")]
    public class doOfficerTaskReportDocument : doBase
    {
        [DataMember]
        [ITGColumn(ColumnName = "OFFICER_TASK_REPORT_DOCUMENT_ID", IsPrimary = true, IsIdentity = true)]
        public long officer_task_report_document_id { get; set; }
        [DataMember]
        [ITGColumn(ColumnName = "REPORT_DATE")]
        public DateTime? report_date { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "FILE_NAME")]
        public string file_name { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "RELATIVE_PATH")]
        public string relative_path { get; set; }
    }
}
