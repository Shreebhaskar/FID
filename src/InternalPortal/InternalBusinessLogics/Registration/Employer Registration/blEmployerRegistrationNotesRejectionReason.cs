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
    public class blEmployerRegistrationNotesRejectionReason : blBase
    {
        public blEmployerRegistrationNotesRejectionReason(busEmployerRegistrationNotesRejectionReason abusEmployerRegistrationNotesRejectionReason) : base(abusEmployerRegistrationNotesRejectionReason)
        {
            ibusEmployerRegistrationNotesRejectionReason = abusEmployerRegistrationNotesRejectionReason;
            iDLBase = new dlBase(abusEmployerRegistrationNotesRejectionReason.idoBase);
        }

        [DataMember]
        public busEmployerRegistrationNotesRejectionReason ibusEmployerRegistrationNotesRejectionReason { get; private set; }
    }
}
