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
    public class blInstitutionRegistrationNotesRejectionReason : blBase
    {
        public blInstitutionRegistrationNotesRejectionReason(busInstitutionRegistrationNotesRejectionReason abusInstitutionRegistrationNotesRejectionReason) : base(abusInstitutionRegistrationNotesRejectionReason)
        {
            ibusInstitutionRegistrationNotesRejectionReason = abusInstitutionRegistrationNotesRejectionReason;
            iDLBase = new dlBase(abusInstitutionRegistrationNotesRejectionReason.idoBase);
        }

        [DataMember]
        public busInstitutionRegistrationNotesRejectionReason ibusInstitutionRegistrationNotesRejectionReason { get; private set; }
    }
}
