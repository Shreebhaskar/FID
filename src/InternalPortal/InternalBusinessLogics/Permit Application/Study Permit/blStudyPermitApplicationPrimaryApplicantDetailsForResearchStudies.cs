using ApplicationObjects;
using Galaxy.BaseObjectLogics;
using System.Runtime.Serialization;

namespace InternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blStudyPermitApplicationPrimaryApplicantDetailsForResearchStudies : blBase
    {
        public blStudyPermitApplicationPrimaryApplicantDetailsForResearchStudies(busStudyPermitApplicationPrimaryApplicantDetailsForResearchStudies abusStudyPermitApplicationPrimaryApplicantDetailsForResearchStudies) : base(abusStudyPermitApplicationPrimaryApplicantDetailsForResearchStudies)
        {
            ibusStudyPermitApplicationPrimaryApplicantDetailsForResearchStudies = abusStudyPermitApplicationPrimaryApplicantDetailsForResearchStudies;
            iDLBase = new dlBase(abusStudyPermitApplicationPrimaryApplicantDetailsForResearchStudies.idoBase);
        }

        [DataMember]
        public busStudyPermitApplicationPrimaryApplicantDetailsForResearchStudies ibusStudyPermitApplicationPrimaryApplicantDetailsForResearchStudies { get; private set; }
    }
}
