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
public class cdoAgentRegistrationDocument : doAgentRegistrationDocument 
   {
        public cdoAgentRegistrationDocument()
        {
            document_type_id = AgentRegistrationConstants.AgentRegistration.document_type_id;
            document_status_id = PermitApplicationConstants.PermitApplication.document_status_id;
        }

        [DataMember]
        public long DMSFolderID { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string document_type_description { get; set; }

        [DataMember]
        [ITGConfigValueDescription]
        public string document_status_description { get; set; }

        [DataMember]
        public string str_expiry_comment { get; set; }

        [DataMember]
        public string verified_by_full_name { get; set; }
    } 
} 
