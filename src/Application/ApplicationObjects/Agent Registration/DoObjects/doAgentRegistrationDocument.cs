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
    [ITGTable(TableName = "APP_AGENT_REGISTRATION_DOCUMENT")]
    public class doAgentRegistrationDocument : doBase
    {
        [DataMember]
        [ITGColumn(ColumnName = "AGENT_REGISTRATION_DOCUMENT_ID", IsPrimary = true, IsIdentity = true)]
        public long agent_registration_document_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "AGENT_REGISTRATION_ID")]
        public long agent_registration_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "DOCUMENT_TYPE_ID")]
        public int document_type_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "DOCUMENT_TYPE_VALUE")]
        public string document_type_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "IS_MANDATORY")]
        public string is_mandatory { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "DOCUMENT_FILE_ID")]
        public long document_file_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "DMS_REF_NO")]
        public string dms_ref_no { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "DOCUMENT_REF_NO")]
        public string document_ref_no { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "EXPIRY_DATE")]
        public DateTime? expiry_date { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "IS_VERIFIED")]
        public string is_verified { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "COMMENT")]
        public string comment { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "OLD_VALUE")]
        public string old_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "REFERENCE_ID")]
        public long reference_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "UPLOADED_DATE")]
        public DateTime? uploaded_date { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "DOCUMENT_STATUS_ID")]
        public int document_status_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "DOCUMENT_STATUS_VALUE")]
        public string document_status_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "VERIFIED_BY")]
        public string verified_by { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "VERIFIED_DATE")]
        public DateTime? verified_date { get; set; }

    }

}
