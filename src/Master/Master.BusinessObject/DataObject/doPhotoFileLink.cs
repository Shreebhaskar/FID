using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Runtime.Serialization;

namespace Master.BusinessObject
{
    [DataContract]
    [Serializable]
    [ITGTable(TableName = "app_photo_file_link")]
    public class doPhotoFileLink : doBase
    {
        [DataMember]
        [ITGColumn(ColumnName = "PHOTO_FILE_LINK_ID", IsPrimary = true, IsIdentity = true)]
        public long photo_file_link_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PHOTO_FILE_ID")]
        public long photo_file_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "LINKED_TABLE_NAME")]
        public string linked_table_name { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "LINKED_REFERENCE_ID")]
        public long linked_reference_id { get; set; }

    }
}
