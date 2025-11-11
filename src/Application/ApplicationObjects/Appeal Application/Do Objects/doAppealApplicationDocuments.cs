using Galaxy.BaseObjects;
using Galaxy.Common;
 using System; 
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System;
using System.Threading.Tasks; 

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    [ITGTable(TableName = "APP_APPEAL_APPLICATION_DOCUMENTS")]
    public class doAppealApplicationDocuments : doBase
    {
        [DataMember]
        [ITGColumn(ColumnName = "APP_APPEAL_APPLICATION_DOCUMENTS_ID", IsPrimary = true, IsIdentity = true)]
        public long app_appeal_application_documents_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "APPEAL_APPLICATION_ID")]
        public long appeal_application_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "DOCUMENT_FOR_ID")]
        public int document_for_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "DOCUMENT_FOR_VALUE")]
        public string document_for_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "DOCUMENT_FOR_SOURCE_ID")]
        public long document_for_source_id { get; set; }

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
        [ITGColumn(ColumnName = "DOCUMENT_DATE")]
        public DateTime? document_date { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "ISSUED_DATE")]
        public DateTime? issued_date { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "OLD_VALUE")]
        public string old_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "DOCUMENT_STATUS_ID")]
        public int document_status_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "DOCUMENT_STATUS_VALUE")]
        public string document_status_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "REFERENCE_ID")]
        public long reference_id { get; set; }

    }
} 
