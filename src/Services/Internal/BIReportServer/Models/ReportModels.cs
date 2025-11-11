using ApplicationEntity;
using Galaxy.BaseObjects;
using System.Runtime.Serialization;

namespace ReportServerService
{
    public partial class busReportRequest : busBase
    {
        public busReportRequest()
        {
            errorMsgList = new List<Galaxy.Common.uMessage>();
            ilstbusReportParameters = new List<busReportParameters>();
        }
        [DataMember]
        public string report_server_url { get; set; }
        [DataMember]
        public string report_path { get; set; }
        [DataMember]
        public string file_format { get; set; }
        [DataMember]
        public bool write_file_flag { get; set; }
        [DataMember]
        public string file_path { get; set; }
        [DataMember]
        public List<busReportParameters> ilstbusReportParameters { get; set; }
    }
    public partial class busReportResponse : busBase
    {
        public busReportResponse()
        {
            errorMsgList = new List<Galaxy.Common.uMessage>();
        }
        [DataMember]
        public string file_name { get; set; }
        [DataMember]
        public string content_type { get; set; }
        [DataMember]
        public byte[] byteData { get; set; }

    }
    public partial class busReportParameters : busBase
    {
        public string Name { get; set; }
        [DataMember]
        public string Value { get; set; }
        [DataMember]
        public ReportDataType Type { get; set; }
    }
    public enum ReportDataType
    {
        DATA_TYPE_UNSPECIFIED, // Default value
        INTEGER,
        FLOAT,
        STRING,
        BOOLEAN,
        DOUBLE,
        DATE,
        TIME,
        TIMESTAMP,
        DATETIME,
        LONG
    }

}
