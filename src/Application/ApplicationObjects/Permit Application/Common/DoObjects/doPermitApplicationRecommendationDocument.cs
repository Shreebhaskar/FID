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
    [ITGTable(TableName = "APP_PERMIT_APPLICATION_RECOMMENDATION_DOCUMENT")]
    public class doPermitApplicationRecommendationDocument : doBase
    {
        [DataMember]
        [ITGColumn(ColumnName = "PERMIT_APPLICATION_RECOMMENDATION_DOCUMENT_ID", IsPrimary = true, IsIdentity = true)]
        public long permit_application_recommendation_document_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PERMIT_APPLICATION_RECOMMENDATION_ID")]
        public long permit_application_recommendation_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "DOCUMENT_FILE_ID")]
        public long document_file_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "DMS_REF_NO")]
        public string dms_ref_no { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "REFERENCE_ID")]
        public long reference_id { get; set; }

    }
}
