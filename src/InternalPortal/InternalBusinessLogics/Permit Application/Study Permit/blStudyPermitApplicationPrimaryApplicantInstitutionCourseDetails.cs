using ApplicationObjects;
using Galaxy.BaseObjectLogics;
using System.Runtime.Serialization;

namespace InternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blStudyPermitApplicationPrimaryApplicantInstitutionCourseDetails : blBase
    {
        public blStudyPermitApplicationPrimaryApplicantInstitutionCourseDetails(busStudyPermitApplicationPrimaryApplicantInstitutionCourseDetails abusStudyPermitApplicationPrimaryApplicantInstitutionCourseDetails) : base(abusStudyPermitApplicationPrimaryApplicantInstitutionCourseDetails)
        {
            ibusStudyPermitApplicationPrimaryApplicantInstitutionCourseDetails = abusStudyPermitApplicationPrimaryApplicantInstitutionCourseDetails;
            iDLBase = new dlBase(abusStudyPermitApplicationPrimaryApplicantInstitutionCourseDetails.idoBase);
        }

        [DataMember]
        public busStudyPermitApplicationPrimaryApplicantInstitutionCourseDetails ibusStudyPermitApplicationPrimaryApplicantInstitutionCourseDetails { get; private set; }
    }
}
