using Galaxy.BaseObjects;
using Galaxy.Common;
using ITGCommonServiceContract;
using Master.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public partial class busAgentRegistrationDocument : busBase
    {
        public busAgentRegistrationDocument()
        {
            idoBase = new cdoAgentRegistrationDocument();
            ientDocumentFile = new entDocumentFile();
            ilstbusAgentRegistrationDocumentRejectionReason = new List<busAgentRegistrationDocumentRejectionReason>();
        }


        [DataMember]
        public cdoAgentRegistrationDocument idoBase { get; set; }

        [DataMember]
        public entDocumentFile ientDocumentFile { get; set; }

        [DataMember]
        public List<busAgentRegistrationDocumentRejectionReason> ilstbusAgentRegistrationDocumentRejectionReason { get; set; }


        [DataMember]
        public entDDLClass ientDDLClass { get; set; }
    }
}
