using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;
using ApplicationConstants;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public class cdoAgent : doAgent
    {
        public cdoAgent()
        {
            organization_type_id = AgentConstants.Agent.organization_type_id;
            industry_type_id = AgentConstants.Agent.industry_type_id;
            status_id = MasterConstants.common.ActiveStatusId;
        }

        [DataMember]
        [ITGConfigValueDescription]
        public string organization_type_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string industry_type_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string status_description { get; set; }
        [DataMember]
        public string token { get; set; }

        [DataMember]
        public long total_application_count { get; set; }

        [DataMember]
        public long total_approved_count { get; set; }

        [DataMember]
        public long total_rejected_count { get; set; }

        [DataMember]
        public long approved_Percentage { get; set; }

        [DataMember]
        public long reject_Percentage { get; set; }
        [DataMember]
        public long pending_Percentage { get; set; }
    }
}
