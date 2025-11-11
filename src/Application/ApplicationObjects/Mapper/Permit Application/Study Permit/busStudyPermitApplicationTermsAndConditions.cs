using ApplicationEntity;
using Galaxy.BaseObjects;
using Galaxy.Common;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    public partial class busStudyPermitApplicationTermsAndConditions : busBase
    {
        public void GetBus(entStudyPermitApplicationTermsAndConditions aentStudyPermitApplicationTermsAndConditions)
        {
            Mapper.GetBus(aentStudyPermitApplicationTermsAndConditions, this.idoBase);
        }

        public entStudyPermitApplicationTermsAndConditions GetProto()
        {
            entStudyPermitApplicationTermsAndConditions lentStudyPermitApplicationTermsAndConditions = new entStudyPermitApplicationTermsAndConditions();
            Mapper.GetProto(this.idoBase, lentStudyPermitApplicationTermsAndConditions);         

            CommonMapper.SetMessages(this, lentStudyPermitApplicationTermsAndConditions);
            return lentStudyPermitApplicationTermsAndConditions;
        }
    }
}
