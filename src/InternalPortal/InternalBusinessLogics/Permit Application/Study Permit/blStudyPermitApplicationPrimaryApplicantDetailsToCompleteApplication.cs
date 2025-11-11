using ApplicationObjects;
using Galaxy.BaseObjectLogics;
using System.Runtime.Serialization;

namespace InternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication : blBase
    {
        public blStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication(busStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication abusStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication) : base(abusStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication)
        {
            ibusStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication = abusStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication;
            iDLBase = new dlBase(abusStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication.idoBase);
        }

        [DataMember]
        public busStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication ibusStudyPermitApplicationPrimaryApplicantDetailsToCompleteApplication { get; private set; }
    }
}
