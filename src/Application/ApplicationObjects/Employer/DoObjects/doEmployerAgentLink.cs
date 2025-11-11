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
    [ITGTable(TableName = "APP_EMPLOYER_AGENT_LINK")]
    public class doEmployerAgentLink : doBase
    {
        [DataMember]
        [ITGColumn(ColumnName = "EMPLOYER_AGENT_LINK_ID", IsPrimary = true, IsIdentity = true)]
        public long employer_agent_link_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "EMPLOYER_ID")]
        public long employer_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "AGENT_ID")]
        public long agent_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "AGENT_REF_NO")]
        public string agent_ref_no { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "LINKED_DATE")]
        public DateTime? linked_date { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "START_DATE")]
        public DateTime? start_date { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "END_DATE")]
        public DateTime? end_date { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "LINKED_BY")]
        public long linked_by { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "STATUS_ID")]
        public int status_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "STATUS_VALUE")]
        public string status_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "REFERENCE_ID")]
        public long reference_id { get; set; }

    }
}
