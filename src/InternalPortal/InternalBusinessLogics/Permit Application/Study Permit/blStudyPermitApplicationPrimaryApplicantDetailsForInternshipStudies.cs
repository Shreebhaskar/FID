using ApplicationObjects;
using Galaxy.BaseObjectLogics;
using System.Runtime.Serialization;

namespace InternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blStudyPermitApplicationPrimaryApplicantDetailsForInternshipStudies : blBase
    {
        public blStudyPermitApplicationPrimaryApplicantDetailsForInternshipStudies(busStudyPermitApplicationPrimaryApplicantDetailsForInternshipStudies abusStudyPermitApplicationPrimaryApplicantDetailsForInternshipStudies) : base(abusStudyPermitApplicationPrimaryApplicantDetailsForInternshipStudies)
        {
            ibusStudyPermitApplicationPrimaryApplicantDetailsForInternshipStudies = abusStudyPermitApplicationPrimaryApplicantDetailsForInternshipStudies;
            iDLBase = new dlBase(abusStudyPermitApplicationPrimaryApplicantDetailsForInternshipStudies.idoBase);
        }

        [DataMember]
        public busStudyPermitApplicationPrimaryApplicantDetailsForInternshipStudies ibusStudyPermitApplicationPrimaryApplicantDetailsForInternshipStudies { get; private set; }
    }
}
