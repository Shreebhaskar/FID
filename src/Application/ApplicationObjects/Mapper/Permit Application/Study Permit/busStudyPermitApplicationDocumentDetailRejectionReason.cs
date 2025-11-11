using ApplicationEntity;
using Galaxy.BaseObjects;
using Galaxy.Common;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    public partial class busStudyPermitApplicationDocumentDetailRejectionReason : busBase
    {
        public void GetBus(entStudyPermitApplicationDocumentDetailRejectionReason aentStudyPermitApplicationDocumentDetailRejectionReason)
        {
            Mapper.GetBus(aentStudyPermitApplicationDocumentDetailRejectionReason, this.idoBase);
        }

        public entStudyPermitApplicationDocumentDetailRejectionReason GetProto()
        {
            entStudyPermitApplicationDocumentDetailRejectionReason lentStudyPermitApplicationDocumentDetailRejectionReason = new entStudyPermitApplicationDocumentDetailRejectionReason();
            Mapper.GetProto(this.idoBase, lentStudyPermitApplicationDocumentDetailRejectionReason);

            CommonMapper.SetMessages(this, lentStudyPermitApplicationDocumentDetailRejectionReason);
            return lentStudyPermitApplicationDocumentDetailRejectionReason;
        }
    }
}
