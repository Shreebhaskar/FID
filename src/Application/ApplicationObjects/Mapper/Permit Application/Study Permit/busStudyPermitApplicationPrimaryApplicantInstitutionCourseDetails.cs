using ApplicationEntity;
using Galaxy.BaseObjects;
using Galaxy.Common;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    public partial class busStudyPermitApplicationPrimaryApplicantInstitutionCourseDetails 
    {
        public void GetBus(entStudyPermitApplicationPrimaryApplicantInstitutionCourseDetails aentStudyPermitApplicationPrimaryApplicantInstitutionCourseDetails)
        {
            Mapper.GetBus(aentStudyPermitApplicationPrimaryApplicantInstitutionCourseDetails, this.idoBase);
        }

        public entStudyPermitApplicationPrimaryApplicantInstitutionCourseDetails GetProto()
        {
            entStudyPermitApplicationPrimaryApplicantInstitutionCourseDetails lentStudyPermitApplicationPrimaryApplicantInstitutionCourseDetails = new entStudyPermitApplicationPrimaryApplicantInstitutionCourseDetails();
            Mapper.GetProto(this.idoBase, lentStudyPermitApplicationPrimaryApplicantInstitutionCourseDetails);

            CommonMapper.SetMessages(this, lentStudyPermitApplicationPrimaryApplicantInstitutionCourseDetails);
            return lentStudyPermitApplicationPrimaryApplicantInstitutionCourseDetails;
        }
    }
}
