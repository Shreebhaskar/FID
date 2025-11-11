using ApplicationObjects;
using Galaxy.BaseObjectLogics;
using System.Runtime.Serialization;

namespace InternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blStudyPermitApplicationPrimaryApplicantOtherPassports : blBase
    {
        public blStudyPermitApplicationPrimaryApplicantOtherPassports(busStudyPermitApplicationPrimaryApplicantOtherPassports abusStudyPermitApplicationPrimaryApplicantOtherPassports) : base(abusStudyPermitApplicationPrimaryApplicantOtherPassports)
        {
            ibusStudyPermitApplicationPrimaryApplicantOtherPassports = abusStudyPermitApplicationPrimaryApplicantOtherPassports;
            iDLBase = new dlBase(abusStudyPermitApplicationPrimaryApplicantOtherPassports.idoBase);
        }

        [DataMember]
        public busStudyPermitApplicationPrimaryApplicantOtherPassports ibusStudyPermitApplicationPrimaryApplicantOtherPassports { get; private set; }
    }
}
