using Galaxy.BaseObjects;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract(IsReference = true)]
    [Serializable]
    public partial class busStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails : busBase
    {
        public busStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails()
        {
            idoBase = new cdoStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails();
        }

        [DataMember]

        public cdoStudyPermitApplicationPrimaryApplicantCriminalOffenceDetails idoBase { get; set; }
    }
}
