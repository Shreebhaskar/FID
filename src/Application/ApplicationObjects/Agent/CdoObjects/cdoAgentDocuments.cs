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
    public class cdoAgentDocuments : doAgentDocuments
    {
        

        public cdoAgentDocuments()
        {
            document_type_id = AgentConstants.Agent.document_type_id;
        }

        [DataMember]
        [ITGConfigValueDescription]
        public string document_type_description { get; set; }

        [DataMember]
        public string verified_by_full_name { get; set; }

        public string str_expiry_comment;
    }
}
