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
    public class blInstitutionRegistrationDocumentRejectionReason : blBase
    {
        public blInstitutionRegistrationDocumentRejectionReason(busInstitutionRegistrationDocumentRejectionReason abusInstitutionRegistrationDocumentRejectionReason) : base(abusInstitutionRegistrationDocumentRejectionReason)
        {
            ibusInstitutionRegistrationDocumentRejectionReason = abusInstitutionRegistrationDocumentRejectionReason;
            iDLBase = new dlBase(abusInstitutionRegistrationDocumentRejectionReason.idoBase);
        }

        [DataMember]
        public busInstitutionRegistrationDocumentRejectionReason ibusInstitutionRegistrationDocumentRejectionReason { get; private set; }
    }
}
