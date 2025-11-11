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
    [ITGTable(TableName = "APP_AGENT_LOGO")]
    public class doAgentLogo : doBase
    {
        [DataMember]
        [ITGColumn(ColumnName = "AGENT_LOGO_ID", IsPrimary = true, IsIdentity = true)]
        public long agent_logo_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "AGENT_ID")]
        public long agent_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "LOGO")]
        public string logo { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "REFERENCE_ID")]
        public long reference_id { get; set; }

    }
}
