using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Runtime.Serialization;

namespace Master.BusinessObject
{
    [DataContract]
    [Serializable]
    [ITGTable(TableName = "app_photo_file")]
    public class doPhotoFile : doBase
    {
        [DataMember]
        [ITGColumn(ColumnName = "PHOTO_FILE_ID", IsPrimary = true, IsIdentity = true)]
        public long photo_file_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "FILE_TYPE")]
        public string file_type { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "FILE_SIZE", Precision = 12, Scale = 2)]
        public decimal file_size { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "RELATIVE_PATH")]
        public string relative_path { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "FILE_NAME")]
        public string file_name { get; set; }

    }
}
