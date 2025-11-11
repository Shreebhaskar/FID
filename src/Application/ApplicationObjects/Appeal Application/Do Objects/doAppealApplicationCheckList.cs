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
    [ITGTable(TableName = "APP_APPEAL_APPLICATION_CHECKLIST")]
    public class doAppealApplicationChecklist : doBase
    {
        [DataMember]
        [ITGColumn(ColumnName = "APPEAL_APPLICATION_CHECKLIST_ID", IsPrimary = true, IsIdentity = true)]
        public long appeal_application_checklist_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "APPEAL_APPLICATION_ID")]
        public long appeal_application_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "CHECKLIST_FOR_ID")]
        public int checklist_for_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "CHECKLIST_FOR_VALUE")]
        public string checklist_for_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "CHECKLIST_FOR_SOURCE_ID")]
        public long checklist_for_source_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "CHECKLIST_TYPE_ID")]
        public int checklist_type_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "CHECKLIST_TYPE_VALUE")]
        public string checklist_type_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "IS_MANDATORY")]
        public string is_mandatory { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "CHECKED_TIME")]
        public DateTime? checked_time { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "IS_CHECKED")]
        public string is_checked { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "REFERENCE_ID")]
        public long reference_id { get; set; }

    }
} 
