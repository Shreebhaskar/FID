using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ApplicationObjects;
using Galaxy.BaseObjectLogics;

namespace ExternalBusinessLogics
{

    public class blExemptionApplicationDocumentDetailRejectionReason : blBase
    {
        public busExemptionApplicationDocumentDetailRejectionReason ibusExemptionApplicationDocumentDetailRejectionReason { get; set; }
        public blExemptionApplicationDocumentDetailRejectionReason(busExemptionApplicationDocumentDetailRejectionReason abusExemptionApplicationDocumentDetailRejectionReason) : base(abusExemptionApplicationDocumentDetailRejectionReason)
        {
            ibusExemptionApplicationDocumentDetailRejectionReason = abusExemptionApplicationDocumentDetailRejectionReason;
            iDLBase = new dlBase(ibusExemptionApplicationDocumentDetailRejectionReason.idoBase);
        }
    }
}
