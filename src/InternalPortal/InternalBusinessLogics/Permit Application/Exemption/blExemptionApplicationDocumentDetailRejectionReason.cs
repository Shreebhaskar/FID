using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ApplicationObjects;
using ApplicationUtility;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;

namespace InternalBusinessLogics
{

    public class blExemptionApplicationDocumentDetailRejectionReason : blBase
    {
        public busExemptionApplicationDocumentDetailRejectionReason ibusExemptionApplicationDocumentDetailRejectionReason { get; set; }
        public blExemptionApplicationDocumentDetailRejectionReason(busExemptionApplicationDocumentDetailRejectionReason abusExemptionApplicationDocumentDetailRejectionReason) : base(abusExemptionApplicationDocumentDetailRejectionReason)
        {
            ibusExemptionApplicationDocumentDetailRejectionReason = abusExemptionApplicationDocumentDetailRejectionReason;
            iDLBase = new dlBase(ibusExemptionApplicationDocumentDetailRejectionReason.idoBase);
        }
        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }
    }
}
