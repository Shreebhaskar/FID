using ApplicationObjects;
using Galaxy.BaseObjectLogics;
using System.Runtime.Serialization;

namespace InternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blStudyPermitApplicationPrimaryApplicantInstitutionDetails : blBase
    {
        public blStudyPermitApplicationPrimaryApplicantInstitutionDetails(busStudyPermitApplicationPrimaryApplicantInstitutionDetails abusStudyPermitApplicationPrimaryApplicantInstitutionDetails) : base(abusStudyPermitApplicationPrimaryApplicantInstitutionDetails)
        {
            ibusStudyPermitApplicationPrimaryApplicantInstitutionDetails = abusStudyPermitApplicationPrimaryApplicantInstitutionDetails;
            iDLBase = new dlBase(abusStudyPermitApplicationPrimaryApplicantInstitutionDetails.idoBase);
        }

        [DataMember]
        public busStudyPermitApplicationPrimaryApplicantInstitutionDetails ibusStudyPermitApplicationPrimaryApplicantInstitutionDetails { get; private set; }
    }
}
