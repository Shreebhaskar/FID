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
    public class blEmbassyRegistrationDocumentRejectionReason : blBase
    {
        public blEmbassyRegistrationDocumentRejectionReason(busEmbassyRegistrationDocumentRejectionReason abusEmbassyRegistrationDocumentRejectionReason) : base(abusEmbassyRegistrationDocumentRejectionReason)
        {
            ibusEmbassyRegistrationDocumentRejectionReason = abusEmbassyRegistrationDocumentRejectionReason;
            iDLBase = new dlBase(abusEmbassyRegistrationDocumentRejectionReason.idoBase);
        }

        [DataMember]
        public busEmbassyRegistrationDocumentRejectionReason ibusEmbassyRegistrationDocumentRejectionReason { get; private set; }
    }
}
