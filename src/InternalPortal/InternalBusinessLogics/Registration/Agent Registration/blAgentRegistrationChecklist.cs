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
    public class blAgentRegistrationChecklist : blBase
    {
        public blAgentRegistrationChecklist(busAgentRegistrationChecklist abusAgentRegistrationChecklist) : base(abusAgentRegistrationChecklist)
        {
            ibusAgentRegistrationChecklist = abusAgentRegistrationChecklist;
            iDLBase = new dlBase(abusAgentRegistrationChecklist.idoBase);
        }

        [DataMember]
        public busAgentRegistrationChecklist ibusAgentRegistrationChecklist { get; private set; }
    }
}
