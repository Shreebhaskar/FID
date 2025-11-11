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
    public class blInvestorPermitApplicationDocumentDetailRejectionReason : blBase
    {
        public blInvestorPermitApplicationDocumentDetailRejectionReason(busInvestorPermitApplicationDocumentDetailRejectionReason abusInvestorPermitApplicationDocumentDetailRejectionReason) : base(abusInvestorPermitApplicationDocumentDetailRejectionReason)
        {
            ibusInvestorPermitApplicationDocumentDetailRejectionReason = abusInvestorPermitApplicationDocumentDetailRejectionReason;
            iDLBase = new dlBase(abusInvestorPermitApplicationDocumentDetailRejectionReason.idoBase);
        }

        [DataMember]
        public busInvestorPermitApplicationDocumentDetailRejectionReason ibusInvestorPermitApplicationDocumentDetailRejectionReason { get; private set; }
    }
}
