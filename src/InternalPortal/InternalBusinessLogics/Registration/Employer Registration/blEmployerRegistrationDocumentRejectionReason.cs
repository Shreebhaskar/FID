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
    public class blEmployerRegistrationDocumentRejectionReason : blBase
    {
        public blEmployerRegistrationDocumentRejectionReason(busEmployerRegistrationDocumentRejectionReason abusEmployerRegistrationDocumentRejectionReason) : base(abusEmployerRegistrationDocumentRejectionReason)
        {
            ibusEmployerRegistrationDocumentRejectionReason = abusEmployerRegistrationDocumentRejectionReason;
            iDLBase = new dlBase(abusEmployerRegistrationDocumentRejectionReason.idoBase);
        }

        [DataMember]
        public busEmployerRegistrationDocumentRejectionReason ibusEmployerRegistrationDocumentRejectionReason { get; private set; }
    }
}
