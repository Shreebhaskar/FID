using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;

namespace ExternalBusinessObjects
{
    [DataContract]
    [Serializable]
    [ITGTable(TableName = "APP_EMPLOYER_REGISTRATION_DOCUMENT")]
    public class doEmployerRegistrationDocument : doBase
    {
        [DataMember]
        [ITGColumn(ColumnName = "EMPLOYER_REGISTRATION_DOCUMENT_ID", IsPrimary = true, IsIdentity = true)]
        public long employer_registration_document_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "EMPLOYER_REGISTRATION_ID")]
        public long employer_registration_id { get; set; }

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
        [ITGColumn(ColumnName = "REFERENCE_ID")]
        public long reference_id { get; set; }

    }
}
