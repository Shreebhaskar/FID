using ApplicationEntity;
using Galaxy.BaseObjects;
using Galaxy.Common;
using Master.Entity;
using System.Runtime.Serialization;

namespace ApplicationObjects
{
    public partial class busStudyPermitApplicationPrimaryApplicantInstitutionDetails 
    {
        public void GetBus(entStudyPermitApplicationPrimaryApplicantInstitutionDetails aentStudyPermitApplicationPrimaryApplicantInstitutionDetails)
        {
            Mapper.GetBus(aentStudyPermitApplicationPrimaryApplicantInstitutionDetails, this.idoBase);

            this.ientGuardianAddress = new entAddress();
            if (aentStudyPermitApplicationPrimaryApplicantInstitutionDetails.IentGuardianAddress != null)
            {
                this.ientGuardianAddress = aentStudyPermitApplicationPrimaryApplicantInstitutionDetails.IentGuardianAddress;
            }

            this.ibusStudyPermitApplicationPrimaryApplicantInstitutionCourseDetails = new busStudyPermitApplicationPrimaryApplicantInstitutionCourseDetails();
            if (aentStudyPermitApplicationPrimaryApplicantInstitutionDetails.PentStudyPermitApplicationPrimaryApplicantInstitutionCourseDetails != null)
            {
                this.ibusStudyPermitApplicationPrimaryApplicantInstitutionCourseDetails.GetBus(aentStudyPermitApplicationPrimaryApplicantInstitutionDetails.PentStudyPermitApplicationPrimaryApplicantInstitutionCourseDetails);
            }
        }

        public entStudyPermitApplicationPrimaryApplicantInstitutionDetails GetProto()
        {
            entStudyPermitApplicationPrimaryApplicantInstitutionDetails lentStudyPermitApplicationPrimaryApplicantInstitutionDetails = new entStudyPermitApplicationPrimaryApplicantInstitutionDetails();
            Mapper.GetProto(this.idoBase, lentStudyPermitApplicationPrimaryApplicantInstitutionDetails);


            lentStudyPermitApplicationPrimaryApplicantInstitutionDetails.IentGuardianAddress = new entAddress();
            if (this.ientGuardianAddress != null)
            {
                lentStudyPermitApplicationPrimaryApplicantInstitutionDetails.IentGuardianAddress = this.ientGuardianAddress;
            }

            lentStudyPermitApplicationPrimaryApplicantInstitutionDetails.PentStudyPermitApplicationPrimaryApplicantInstitutionCourseDetails = new entStudyPermitApplicationPrimaryApplicantInstitutionCourseDetails();
            if (this.ibusStudyPermitApplicationPrimaryApplicantInstitutionCourseDetails != null)
            {
                lentStudyPermitApplicationPrimaryApplicantInstitutionDetails.PentStudyPermitApplicationPrimaryApplicantInstitutionCourseDetails = this.ibusStudyPermitApplicationPrimaryApplicantInstitutionCourseDetails.GetProto();
            }

            CommonMapper.SetMessages(this, lentStudyPermitApplicationPrimaryApplicantInstitutionDetails);
            return lentStudyPermitApplicationPrimaryApplicantInstitutionDetails;
        }
    }
}
