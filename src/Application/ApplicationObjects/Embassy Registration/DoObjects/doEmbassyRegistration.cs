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
    [ITGTable(TableName = "APP_EMBASSY_REGISTRATION")]
    public class doEmbassyRegistration : doBase
    {
        [DataMember]
        [ITGColumn(ColumnName = "EMBASSY_REGISTRATION_ID", IsPrimary = true, IsIdentity = true)]
        public long embassy_registration_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "REGISTRATION_REF_NO")]
        public string registration_ref_no { get; set; }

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
        [ITGColumn(ColumnName = "STATUS_ID")]
        public int status_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "STATUS_VALUE")]
        public string status_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "ADDRESS_ID")]
        public long address_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "APPROVED_DATE")]
        public DateTime? approved_date { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "WORK_FLOW_ID")]
        public long work_flow_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "HAS_FOREIGN_SHAREHOLDER")]
        public string has_foreign_shareholder { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "REGISTRATION_PRINTED")]
        public string registration_printed { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "REFERENCE_ID")]
        public long reference_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "OTHER_INDUSTRY_TYPE")]
        public string other_industry_type { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "DMS_FOLDER_ID")]
        public long Folder_Id  { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "Employer_No")]
        public string embassy_no { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "REGISTRATION_DATE")]
        public DateTime registration_date { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "IS_DOCUMENT_UPLOADED")]
        public string is_document_uploaded { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "NATIONALITY_ID")]
        public int nationality_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "NATIONALITY_VALUE")]
        public string nationality_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "EMBASSY_TYPE_ID")]
        public int embassy_type_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "EMBASSY_TYPE_VALUE")]
        public string embassy_type_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "OTHER_EMBASSY_TYPE")]
        public string other_embassy_type { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "IS_LISTED_EMBASSY")]
        public string is_listed_embassy { get; set; }
    }
}
