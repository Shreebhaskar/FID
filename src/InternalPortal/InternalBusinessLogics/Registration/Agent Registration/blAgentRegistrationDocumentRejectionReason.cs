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
    public class blAgentRegistrationDocumentRejectionReason : blBase
    {
        public blAgentRegistrationDocumentRejectionReason(busAgentRegistrationDocumentRejectionReason abusAgentRegistrationDocumentRejectionReason) : base(abusAgentRegistrationDocumentRejectionReason)
        {
            ibusAgentRegistrationDocumentRejectionReason = abusAgentRegistrationDocumentRejectionReason;
            iDLBase = new dlBase(abusAgentRegistrationDocumentRejectionReason.idoBase);
        }

        [DataMember]
        public busAgentRegistrationDocumentRejectionReason ibusAgentRegistrationDocumentRejectionReason { get; private set; }
    }
}
