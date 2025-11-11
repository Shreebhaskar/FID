using ApplicationObjects;
using Galaxy.BaseObjectLogics;
using System.Runtime.Serialization;

namespace InternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blStudyPermitApplicationDocumentDetailRejectionReason : blBase
    {
        public blStudyPermitApplicationDocumentDetailRejectionReason(busStudyPermitApplicationDocumentDetailRejectionReason abusStudyPermitApplicationDocumentDetailRejectionReason) : base(abusStudyPermitApplicationDocumentDetailRejectionReason)
        {
            ibusStudyPermitApplicationDocumentDetailRejectionReason = abusStudyPermitApplicationDocumentDetailRejectionReason;
            iDLBase = new dlBase(abusStudyPermitApplicationDocumentDetailRejectionReason.idoBase);
        }

        [DataMember]
        public busStudyPermitApplicationDocumentDetailRejectionReason ibusStudyPermitApplicationDocumentDetailRejectionReason { get; private set; }
    }
}
