using ApplicationObjects;
using Galaxy.BaseObjectLogics;
using System.Runtime.Serialization;

namespace InternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade : blBase
    {
        public blStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade(busStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade abusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade) : base(abusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade)
        {
            ibusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade = abusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade;
            iDLBase = new dlBase(abusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade.idoBase);
        }

        [DataMember]
        public busStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade ibusStudyPermitApplicationPrimaryApplicantResidentialAddressOfDecade { get; private set; }
    }
}
