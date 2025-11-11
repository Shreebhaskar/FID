using Galaxy.BaseObjects;
using Galaxy.Common;
using ITGCommonServiceContract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public partial class busAgentRegistrationNotes : busBase
    {
        public busAgentRegistrationNotes()
        {
            idoBase = new cdoAgentRegistrationNotes();
            ilstbusAgentRegistrationNotesRejectionReason = new List<busAgentRegistrationNotesRejectionReason>();
        }


        [DataMember]
        public cdoAgentRegistrationNotes idoBase { get; set; }

        [DataMember]
        public List<entDDLClass> iDDLStatus { get; set; }

        [DataMember]
        public List<busAgentRegistrationNotesRejectionReason> ilstbusAgentRegistrationNotesRejectionReason { get; set; }
    }
}
