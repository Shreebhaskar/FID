using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using ApplicationObjects;
using ApplicationUtility;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;

namespace InternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blPiUpliftApplicationDocumentDetailRejectionReason : blBase
    {
        public blPiUpliftApplicationDocumentDetailRejectionReason(busPiUpliftApplicationDocumentDetailRejectionReason abusPiUpliftApplicationDocumentDetailRejectionReason) : base(abusPiUpliftApplicationDocumentDetailRejectionReason)
        {
            ibusPiUpliftApplicationDocumentDetailRejectionReason = abusPiUpliftApplicationDocumentDetailRejectionReason;
            iDLBase = new dlBase(abusPiUpliftApplicationDocumentDetailRejectionReason.idoBase);
        }
        [DataMember]
        public busPiUpliftApplicationDocumentDetailRejectionReason ibusPiUpliftApplicationDocumentDetailRejectionReason { get; private set; }

        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }
    }
}
