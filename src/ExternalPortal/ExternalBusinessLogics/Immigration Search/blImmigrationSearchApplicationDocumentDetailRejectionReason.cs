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

namespace ExternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blImmigrationSearchApplicationDocumentDetailRejectionReason : blBase
    {
        public blImmigrationSearchApplicationDocumentDetailRejectionReason(busImmigrationSearchApplicationDocumentDetailRejectionReason abusImmigrationSearchApplicationDocumentDetailRejectionReason) : base(abusImmigrationSearchApplicationDocumentDetailRejectionReason)
        {
            ibusImmigrationSearchApplicationDocumentDetailRejectionReason = abusImmigrationSearchApplicationDocumentDetailRejectionReason;
            iDLBase = new dlBase(abusImmigrationSearchApplicationDocumentDetailRejectionReason.idoBase);
        }
        [DataMember]
        public busImmigrationSearchApplicationDocumentDetailRejectionReason ibusImmigrationSearchApplicationDocumentDetailRejectionReason { get; private set; }

        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }
    }
}
