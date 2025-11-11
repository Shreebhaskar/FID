using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Runtime.Serialization;

namespace PolicePortal.BusinessObject
{
    [DataContract]
    [Serializable]
    [ITGTable(TableName = "APP_POLICE_PORTAL_URGENT_REQUEST\t")]
    public class doPolicePortalUrgentRequest : doBase
    {
        [DataMember]
        [ITGColumn(ColumnName = "APP_POLICE_PORTAL_URGENT_REQUEST_ID", IsPrimary = true, IsIdentity = true)]
        public long app_police_portal_urgent_request_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "APPLICATION_NUMBER")]
        public string application_number { get; set; }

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
        [ITGColumn(ColumnName = "DOCUMENT_FILE_ID")]
        public int document_file_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "DMS_REF_NO")]
        public string dms_ref_no { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "DOCUMENT_REF_NO")]
        public string document_ref_no { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "EXPIRY_DATE")]
        public DateTime? expiry_date { get; set; }

    }
}
