using ApplicationObjects;
using Galaxy.BaseObjectLogics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace InternalBusinessLogics
{

    [DataContract]
    [Serializable]
    public class blResidentPermitApplicationDocumentDetailRejectionReason : blBase
    {
        public blResidentPermitApplicationDocumentDetailRejectionReason(busResidentPermitApplicationDocumentDetailRejectionReason abusResidentPermitApplicationDocumentDetailRejectionReason) : base(abusResidentPermitApplicationDocumentDetailRejectionReason)
        {
            ibusResidentPermitApplicationDocumentDetailRejectionReason = abusResidentPermitApplicationDocumentDetailRejectionReason;
            iDLBase = new dlBase(abusResidentPermitApplicationDocumentDetailRejectionReason.idoBase);
        }

        [DataMember]
        public busResidentPermitApplicationDocumentDetailRejectionReason ibusResidentPermitApplicationDocumentDetailRejectionReason { get; private set; }
    }
}
