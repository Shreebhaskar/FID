using ApplicationEntity;
using Galaxy.BaseObjects;
using Galaxy.Common;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    public partial class busStudyPermitApplicationPrimaryApplicantDetailsForInternshipStudies 
    {
        public void GetBus(entStudyPermitApplicationPrimaryApplicantDetailsForInternshipStudies aentStudyPermitApplicationPrimaryApplicantDetailsForInternshipStudies)
        {
            Mapper.GetBus(aentStudyPermitApplicationPrimaryApplicantDetailsForInternshipStudies, this.idoBase);
        }

        public entStudyPermitApplicationPrimaryApplicantDetailsForInternshipStudies GetProto()
        {
            entStudyPermitApplicationPrimaryApplicantDetailsForInternshipStudies lentStudyPermitApplicationPrimaryApplicantDetailsForInternshipStudies = new entStudyPermitApplicationPrimaryApplicantDetailsForInternshipStudies();
            Mapper.GetProto(this.idoBase, lentStudyPermitApplicationPrimaryApplicantDetailsForInternshipStudies);

            CommonMapper.SetMessages(this, lentStudyPermitApplicationPrimaryApplicantDetailsForInternshipStudies);
            return lentStudyPermitApplicationPrimaryApplicantDetailsForInternshipStudies;
        }
    }
}
