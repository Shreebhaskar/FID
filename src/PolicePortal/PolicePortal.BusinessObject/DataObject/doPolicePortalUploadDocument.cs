using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;

namespace PolicePortal.BusinessObject
{
    [DataContract]
    [Serializable]
    [ITGTable(TableName = "APP_POLICE_PORTAL_UPLOAD_DOCUMENT")]
    public class doPolicePortalUploadDocument : doBase
    {
        [DataMember]
        [ITGColumn(ColumnName = "POLICE_PORTAL_UPLOAD_DOCUMENT_ID", IsPrimary = true, IsIdentity = true)]
        public long police_portal_upload_document_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "POLICE_DOCUMENT_UPLOAD_REF_NO")]
        public string police_document_upload_ref_no { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "APPLICANT_NAME")]
        public string applicant_name { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "APPLICANT_PASSPORT_NO")]
        public string applicant_passport_no { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "APPLICANT_DATE_OF_BIRTH")]
        public DateTime? applicant_date_of_birth { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "RECEIPT_NUMBER")]
        public string receipt_number { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "DATE_OF_POLICE_REPORT")]
        public DateTime? date_of_police_report { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "DOCUMENT_FILE_ID")]
        public long document_file_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "DMS_REF_NO")]
        public string dms_ref_no { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "CERTIFICATE_REF_NO")]
        public string certificate_ref_no { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "UPLOADED_BY")]
        public string uploaded_by { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "UPLOADED_DATE")]
        public DateTime? uploaded_date { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "REPORT_TYPE_ID")]
        public int report_type_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "REPORT_TYPE_VALUE")]
        public string report_type_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "UPLOADED_DOCUMENT_STATUS_ID")]
        public int uploaded_document_status_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "UPLOADED_DOCUMENT_STATUS_VALUE")]
        public string uploaded_document_status_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PERMIT_CATEGORY")]
        public string permit_category { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "REQUESTED_BY")]
        public string requested_by { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "REQUESTED_DATE")]
        public DateTime? requested_date { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "REFERENCE_ID")]
        public long reference_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "NATIONALITY_ID")]
        public int nationality_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "NATIONALITY_VALUE")]
        public string nationality_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "IS_DOCUMENT_UPLOADED")]
        public string is_document_uploaded { get; set; }

    }
}
