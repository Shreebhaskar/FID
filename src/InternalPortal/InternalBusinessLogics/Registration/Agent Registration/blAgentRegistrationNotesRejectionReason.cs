using ApplicationObjects;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;

namespace InternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blAgentRegistrationNotesRejectionReason : blBase
    {
        public blAgentRegistrationNotesRejectionReason(busAgentRegistrationNotesRejectionReason abusAgentRegistrationNotesRejectionReason) : base(abusAgentRegistrationNotesRejectionReason)
        {
            ibusAgentRegistrationNotesRejectionReason = abusAgentRegistrationNotesRejectionReason;
            iDLBase = new dlBase(abusAgentRegistrationNotesRejectionReason.idoBase);
        }

        [DataMember]
        public busAgentRegistrationNotesRejectionReason ibusAgentRegistrationNotesRejectionReason { get; private set; }
    }
}
