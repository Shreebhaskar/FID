using Galaxy.BaseObjects;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract(IsReference = true)]
    [Serializable]
    public partial class busStudyPermitApplicationDocumentDetailRejectionReason : busBase
    {
        public busStudyPermitApplicationDocumentDetailRejectionReason()
        {
            idoBase = new cdoStudyPermitApplicationDocumentDetailRejectionReason();
        }

        [DataMember]

        public cdoStudyPermitApplicationDocumentDetailRejectionReason idoBase { get; set; }
    }
}
