using Galaxy.BaseObjects;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract(IsReference = true)]
    [Serializable]
    public partial class busStudyPermitApplicationPrimaryApplicantDetailsForInternshipStudies : busBase
    {
        public busStudyPermitApplicationPrimaryApplicantDetailsForInternshipStudies()
        {
            idoBase = new cdoStudyPermitApplicationPrimaryApplicantDetailsForInternshipStudies();
        }

        [DataMember]

        public cdoStudyPermitApplicationPrimaryApplicantDetailsForInternshipStudies idoBase { get; set; }
    }
}
