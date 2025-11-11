using ApplicationObjects;
using Galaxy.BaseObjectLogics;
using System.Runtime.Serialization;

namespace InternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blStudyPermitApplicationPrimaryApplicantContactDetailInFiji : blBase
    {
        public blStudyPermitApplicationPrimaryApplicantContactDetailInFiji(busStudyPermitApplicationPrimaryApplicantContactDetailInFiji abusStudyPermitApplicationPrimaryApplicantContactDetailInFiji) : base(abusStudyPermitApplicationPrimaryApplicantContactDetailInFiji)
        {
            ibusStudyPermitApplicationPrimaryApplicantContactDetailInFiji = abusStudyPermitApplicationPrimaryApplicantContactDetailInFiji;
            iDLBase = new dlBase(abusStudyPermitApplicationPrimaryApplicantContactDetailInFiji.idoBase);
        }

        [DataMember]
        public busStudyPermitApplicationPrimaryApplicantContactDetailInFiji ibusStudyPermitApplicationPrimaryApplicantContactDetailInFiji { get; private set; }
    }
}
