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
    [ITGTable(TableName = "APP_APPEAL_APPLICATION")]
    public class doAppealApplication : doBase
    {
        [DataMember]
        [ITGColumn(ColumnName = "APPEAL_APPLICATION_ID", IsPrimary = true, IsIdentity = true)]
        public long appeal_application_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "APPEAL_APPLICATION_REF_NO")]
        public string appeal_application_ref_no { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "APPLIED_BY_ID")]
        public int applied_by_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "APPLIED_BY_VALUE")]
        public string applied_by_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "APPLIED_BY_SOURCE_ID")]
        public long applied_by_source_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "PEREMIT_APPLICATION_ID")]
        public long peremit_application_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "APPLICATION_STATUS_ID")]
        public int application_status_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "APPLICATION_STATUS_VALUE")]
        public string application_status_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "APPLIED_DATE")]
        public DateTime? applied_date { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "REFERENCE_ID")]
        public long reference_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "WORK_FLOW_ID")]
        public long work_flow_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "DMS_FOLDER_ID")]
        public long Folder_Id { get; set; }

    }
} 
