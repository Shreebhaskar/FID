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
    public class blWorkPermitApplicationDocumentDetailRejectionReason : blBase
    {
        public blWorkPermitApplicationDocumentDetailRejectionReason(busWorkPermitApplicationDocumentDetailRejectionReason abusWorkPermitApplicationDocumentDetailRejectionReason) : base(abusWorkPermitApplicationDocumentDetailRejectionReason)
        {
            ibusWorkPermitApplicationDocumentDetailRejectionReason = abusWorkPermitApplicationDocumentDetailRejectionReason;
            iDLBase = new dlBase(abusWorkPermitApplicationDocumentDetailRejectionReason.idoBase);
        }

        [DataMember]
        public busWorkPermitApplicationDocumentDetailRejectionReason ibusWorkPermitApplicationDocumentDetailRejectionReason { get; private set; }
    }
}
