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
    public class blEmbassyRegistrationNotesRejectionReason : blBase
    {
        public blEmbassyRegistrationNotesRejectionReason(busEmbassyRegistrationNotesRejectionReason abusEmbassyRegistrationNotesRejectionReason) : base(abusEmbassyRegistrationNotesRejectionReason)
        {
            ibusEmbassyRegistrationNotesRejectionReason = abusEmbassyRegistrationNotesRejectionReason;
            iDLBase = new dlBase(abusEmbassyRegistrationNotesRejectionReason.idoBase);
        }

        [DataMember]
        public busEmbassyRegistrationNotesRejectionReason ibusEmbassyRegistrationNotesRejectionReason { get; private set; }
    }
}
