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
    [ITGTable(TableName = "APP_EMPLOYER_AGENT_LINK_PERMIT_TYPE")]
    public class doEmployerAgentLinkPermitType : doBase
    {
        [DataMember]
        [ITGColumn(ColumnName = "EMPLOYER_AGENT_LINK_PERMIT_TYPE_ID", IsPrimary = true, IsIdentity = true)]
        public long employer_agent_link_permit_type_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "EMPLOYER_AGENT_LINK_ID")]
        public long employer_agent_link_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "AGENT_ID")]
        public long agent_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "CONTACT_PERMIT_TYPE_ID")]
        public int contact_permit_type_id { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "CONTACT_PERMIT_TYPE_VALUE")]
        public string contact_permit_type_value { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "IS_CHECKED")]
        public string is_checked { get; set; }

        [DataMember]
        [ITGColumn(ColumnName = "REFERENCE_ID")]
        public long reference_id { get; set; }
    }
}
