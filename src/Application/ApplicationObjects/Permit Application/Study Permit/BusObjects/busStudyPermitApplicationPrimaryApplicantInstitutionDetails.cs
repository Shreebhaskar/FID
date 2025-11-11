using Galaxy.BaseObjects;
using Master.Entity;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    [DataContract(IsReference = true)]
    [Serializable]
    public partial class busStudyPermitApplicationPrimaryApplicantInstitutionDetails : busBase
    {
        public busStudyPermitApplicationPrimaryApplicantInstitutionDetails()
        {
            idoBase = new cdoStudyPermitApplicationPrimaryApplicantInstitutionDetails();
            ientGuardianAddress = new entAddress();
            ibusStudyPermitApplicationPrimaryApplicantInstitutionCourseDetails = new busStudyPermitApplicationPrimaryApplicantInstitutionCourseDetails();
        }

        [DataMember]

        public cdoStudyPermitApplicationPrimaryApplicantInstitutionDetails idoBase { get; set; }

        [DataMember]
        public entAddress ientGuardianAddress { get; set; }

        [DataMember]
        public busStudyPermitApplicationPrimaryApplicantInstitutionCourseDetails ibusStudyPermitApplicationPrimaryApplicantInstitutionCourseDetails { get; set; }
    }
}
