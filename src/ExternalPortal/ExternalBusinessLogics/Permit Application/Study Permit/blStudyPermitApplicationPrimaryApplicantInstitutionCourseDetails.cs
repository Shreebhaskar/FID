using ApplicationObjects;
using ApplicationUtility;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using System.Runtime.Serialization;

namespace ExternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blStudyPermitApplicationPrimaryApplicantInstitutionCourseDetails : blBase
    {
        public blStudyPermitApplicationPrimaryApplicantInstitutionCourseDetails(busStudyPermitApplicationPrimaryApplicantInstitutionCourseDetails abusStudyPermitApplicationPrimaryApplicantInstitutionCourseDetails) : base(abusStudyPermitApplicationPrimaryApplicantInstitutionCourseDetails)
        {
            ibusStudyPermitApplicationPrimaryApplicantInstitutionCourseDetails = abusStudyPermitApplicationPrimaryApplicantInstitutionCourseDetails;
            iDLBase = new dlBase(abusStudyPermitApplicationPrimaryApplicantInstitutionCourseDetails.idoBase);
        }

        [DataMember]
        public busStudyPermitApplicationPrimaryApplicantInstitutionCourseDetails ibusStudyPermitApplicationPrimaryApplicantInstitutionCourseDetails { get; private set; }


        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }

        public void SaveStudyPermitApplicationPrimaryApplicantInstitutionCourseDetails()
        {
            try
            {
                if (ibusStudyPermitApplicationPrimaryApplicantInstitutionCourseDetails != null && ibusStudyPermitApplicationPrimaryApplicantInstitutionCourseDetails.idoBase != null)
                {
                    Save();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
    }
}
