using ApplicationObjects;
using ApplicationUtility;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using Galaxy.DBUtility;
using System.Runtime.Serialization;

namespace ExternalBusinessLogics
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


        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }

        public void SaveStudyPermitApplicationPrimaryApplicantInstitutionDetails()
        {
            try
            {
                if (ibusStudyPermitApplicationPrimaryApplicantInstitutionDetails != null && ibusStudyPermitApplicationPrimaryApplicantInstitutionDetails.idoBase != null)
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

