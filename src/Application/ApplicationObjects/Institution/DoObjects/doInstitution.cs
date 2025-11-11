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
    [ITGTable(TableName = "APP_INSTITUTION")]
    public class doInstitution : doBase
    {
        private long? _photo_file_id;

        [DataMember]
        [ITGColumn(ColumnName = "INSTITUTION_ID", IsPrimary = true, IsIdentity = true)]
        public long institution_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "INSTITUTION_REGISTRATION_ID")]
        public long institution_registration_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "ORGANIZATION_NAME")]
        public string organization_name { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "ORGANIZATION_TYPE_ID")]
        public int organization_type_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "ORGANIZATION_TYPE_VALUE")]
        public string organization_type_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "INDUSTRY_TYPE_ID")]
        public int industry_type_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "INDUSTRY_TYPE_VALUE")]
        public string industry_type_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "EMAIL_ID")]
        public string email_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "CONTACT_NUMBER")]
        public string contact_number { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "ADDRESS_ID")]
        public long address_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "HAS_FOREIGN_SHAREHOLDER")]
        public string has_foreign_shareholder { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "WEBSITE")]
        public string website { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "REFERENCE_ID")]
        public long reference_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "INSTITUTION_NO")]
        public string institution_no { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "OTHER_INDUSTRY_TYPE")]
        public string other_industry_type { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "DMS_FOLDER_ID")]
        public long Folder_Id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "REGISTRATION_DATE")]
        public DateTime registration_date { get; set; }

        [ITGIgnoreProto]
        [DataMember]
        [ITGColumn(ColumnName = "PHOTO_FILE_ID")]
        public long? photo_file_id
        {
            get { return _photo_file_id; }
            set
            {
                if (value == 0)
                {
                    _photo_file_id = null;
                }
                else
                {
                    _photo_file_id = value;
                }
            }
        }
        [DataMember]
        [ITGColumn(ColumnName = "STATUS_ID")]
        public int status_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "STATUS_VALUE")]
        public string status_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "INSTITUTION_TYPE_ID")]
        public int institution_type_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "INSTITUTION_TYPE_VALUE")]
        public string institution_type_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "OTHER_INSTITUTION_TYPE")]
        public string other_institution_type { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "IS_LISTED_INSTITUTION")]
        public string is_listed_institution { get; set; }

    }
}
