using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    [ITGSearchBase(AliasName = "OTR")]
    public partial class busOfficerTaskReportDocumentSearch : busBaseSearch
    {
        private string _file_name;

        [DataMember]
        [ITGSearchColumn(ColumnName = "OTR.FILE_NAME", Operator = ">=")]
        public string file_name
        {
            get { return _file_name; }
            set
            {
                if(!string.IsNullOrEmpty(value))
                {
                    _file_name = _file_name.Replace("%", "");
                    value = "%" + _file_name + "%";
                }
            }
        }
        [DataMember]
        [ITGSearchColumn(ColumnName = "OTR.REPORT_DATE", Operator = ">=")]
        public string report_date_from { get; set; }
        [DataMember]
        [ITGSearchColumn(ColumnName = "OTR.REPORT_DATE", Operator = "<=")]
        public string report_date_to { get; set; }

        [DataMember]
        public string isortcolumn { get; set; }

        [DataMember]
        public bool isortorder { get; set; }
        public override string SearchQueryBase()
        {
            return "SELECT * FROM APP_OFFICER_TASK_REPORT_DOCUMENT OTR WITH(NOLOCK) ";
        }
    }
    public partial class busOfficerTaskReportDocumentSearchResultSet : busResultSet
    {
        [ITGResultSetColumn(ColumnName = "OFFICER_TASK_REPORT_DOCUMENT_ID")]
        public long officer_task_report_document_id { get; set; }
        [ITGResultSetColumn(ColumnName = "FILE_NAME")]
        public string file_name { get; set; }

        [ITGResultSetColumn(ColumnName = "REPORT_DATE")]
        public DateTime? report_date { get; set; }

    }
}
