using ApplicationObjects;
using Galaxy.BaseObjectLogics;
using System.Runtime.Serialization;

namespace InternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails : blBase
    {
        public blStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails(busStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails abusStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails) : base(abusStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails)
        {
            ibusStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails = abusStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails;
            iDLBase = new dlBase(abusStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails.idoBase);
        }

        [DataMember]
        public busStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails ibusStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails { get; private set; }
    }
}
