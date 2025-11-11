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
    [ITGTable(TableName = "APP_PERMIT_APPLICATION_RECOMMENDATION_CUSTOMER_RESPONSE_DOCUMENT_DETAIL")]
    public class doPermitApplicationRecommendationCustomerResponseDocumentDetail : doBase
    {
        [DataMember]
        [ITGColumn(ColumnName = "PERMIT_APPLICATION_RECOMMENDATION_CUSTOMER_RESPONSE_DOCUMENT_DETAIL_ID", IsPrimary = true, IsIdentity = true)]
        public long permit_application_recommendation_customer_response_document_detail_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PERMIT_APPLICATION_RECOMMENDATION_CUSTOMER_RESPONSE_DOCUMENT_ID")]
        public long permit_application_recommendation_customer_response_document_id { get; set; }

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
        [ITGColumn(ColumnName = "COMMENT")]
        public string comment { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "REFERENCE_ID")]
        public long reference_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "CHANGED_BY")]
        public string changed_by { get; set; }

    }
}
