using Galaxy.BaseObjects;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract(IsReference = true)]
    [Serializable]
    public partial class busStudyPermitApplicationPrimaryApplicantInstitutionCourseDetails : busBase
    {
        public busStudyPermitApplicationPrimaryApplicantInstitutionCourseDetails()
        {
            idoBase = new cdoStudyPermitApplicationPrimaryApplicantInstitutionCourseDetails();
        }

        [DataMember]

        public cdoStudyPermitApplicationPrimaryApplicantInstitutionCourseDetails idoBase { get; set; }
    }
}
