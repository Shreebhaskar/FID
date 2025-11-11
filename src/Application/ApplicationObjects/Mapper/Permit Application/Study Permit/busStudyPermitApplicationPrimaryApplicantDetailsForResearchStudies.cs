using ApplicationEntity;
using Galaxy.BaseObjects;
using Galaxy.Common;
using Master.Entity;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    public partial class busStudyPermitApplicationPrimaryApplicantDetailsForResearchStudies 
    {
        public void GetBus(entStudyPermitApplicationPrimaryApplicantDetailsForResearchStudies aentStudyPermitApplicationPrimaryApplicantDetailsForResearchStudies)
        {
            Mapper.GetBus(aentStudyPermitApplicationPrimaryApplicantDetailsForResearchStudies, this.idoBase);

            this.ientResearchConductedAddress = new entAddress();
            if (aentStudyPermitApplicationPrimaryApplicantDetailsForResearchStudies.IentResearchConductedAddress != null)
            {
                this.ientResearchConductedAddress = aentStudyPermitApplicationPrimaryApplicantDetailsForResearchStudies.IentResearchConductedAddress;
            }
        }

        public entStudyPermitApplicationPrimaryApplicantDetailsForResearchStudies GetProto()
        {
            entStudyPermitApplicationPrimaryApplicantDetailsForResearchStudies lentStudyPermitApplicationPrimaryApplicantDetailsForResearchStudies = new entStudyPermitApplicationPrimaryApplicantDetailsForResearchStudies();
            Mapper.GetProto(this.idoBase, lentStudyPermitApplicationPrimaryApplicantDetailsForResearchStudies);


            lentStudyPermitApplicationPrimaryApplicantDetailsForResearchStudies.IentResearchConductedAddress = new entAddress();
            if (this.ientResearchConductedAddress != null)
            {
                lentStudyPermitApplicationPrimaryApplicantDetailsForResearchStudies.IentResearchConductedAddress = this.ientResearchConductedAddress;
            }

            CommonMapper.SetMessages(this, lentStudyPermitApplicationPrimaryApplicantDetailsForResearchStudies);
            return lentStudyPermitApplicationPrimaryApplicantDetailsForResearchStudies;
        }
    }
}
