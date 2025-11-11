using ApplicationObjects;
using Galaxy.BaseObjectLogics;
using System.Runtime.Serialization;

namespace InternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji : blBase
    {
        public blStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji(busStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji abusStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji) : base(abusStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji)
        {
            ibusStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji = abusStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji;
            iDLBase = new dlBase(abusStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji.idoBase);
        }

        [DataMember]
        public busStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji ibusStudyPermitApplicationPrimaryApplicantPreviousVisitToFiji { get; private set; }
    }
}
