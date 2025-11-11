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
    [ITGTable(TableName = "APP_WORK_PERMIT_APPLICATION_DOCUMENT_DETAIL")]
    public class doWorkPermitApplicationDocumentsDetail : doBase
    {
        [DataMember]
        [ITGColumn(ColumnName = "WORK_PERMIT_APPLICATION_DOCUMENT_DETAIL_ID", IsPrimary = true, IsIdentity = true)]
        public long work_permit_application_document_detail_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "WORK_PERMIT_APPLICATION_DOCUMENT_ID")]
        public long work_permit_application_document_id { get; set; }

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
        [ITGColumn(ColumnName = "DOCUMENT_STATUS_ID")]
        public int document_status_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "DOCUMENT_STATUS_VALUE")]
        public string document_status_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "OLD_VALUE")]
        public string old_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "REFERENCE_ID")]
        public long reference_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "COMMENTS")]
        public string comments { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "CHANGED_BY")]
        public string changed_by { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "IS_DOCUMENT_UPLOADED")]
        public string is_document_uploaded { get; set; }

    }
}
