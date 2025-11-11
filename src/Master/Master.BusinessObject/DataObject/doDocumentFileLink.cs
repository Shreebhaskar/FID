using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Runtime.Serialization;

namespace Master.BusinessObject
{
    [DataContract]
    [Serializable]
    [ITGTable(TableName = "app_document_file_link")]
    public class doDocumentFileLink : doBase
    {
        [DataMember]
        [ITGColumn(ColumnName = "DOCUMENT_FILE_LINK_ID", IsPrimary = true, IsIdentity = true)]
        public long document_file_link_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "DOCUMENT_FILE_ID")]
        public long document_file_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "LINKED_TABLE_NAME")]
        public string linked_table_name { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "LINKED_REFERENCE_ID")]
        public long linked_reference_id { get; set; }

    }
}
