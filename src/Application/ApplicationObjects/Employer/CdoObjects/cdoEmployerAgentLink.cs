using ApplicationConstants;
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
    public class cdoEmployerAgentLink : doEmployerAgentLink
    {
        public cdoEmployerAgentLink()
        {
            status_id = EmployerConstants.Employer.active_inactive_status_id;
        }

        [DataMember]
        [ITGConfigValueDescription]
        public string status_description { get; set; }

        [DataMember]
        public string linked_by_full_name { get; set; }
    }
}
