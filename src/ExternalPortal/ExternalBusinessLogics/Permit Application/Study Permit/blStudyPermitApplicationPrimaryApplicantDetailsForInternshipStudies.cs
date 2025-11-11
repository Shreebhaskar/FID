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
    public class blStudyPermitApplicationPrimaryApplicantDetailsForInternshipStudies : blBase
    {
        public blStudyPermitApplicationPrimaryApplicantDetailsForInternshipStudies(busStudyPermitApplicationPrimaryApplicantDetailsForInternshipStudies abusStudyPermitApplicationPrimaryApplicantDetailsForInternshipStudies) : base(abusStudyPermitApplicationPrimaryApplicantDetailsForInternshipStudies)
        {
            ibusStudyPermitApplicationPrimaryApplicantDetailsForInternshipStudies = abusStudyPermitApplicationPrimaryApplicantDetailsForInternshipStudies;
            iDLBase = new dlBase(abusStudyPermitApplicationPrimaryApplicantDetailsForInternshipStudies.idoBase);
        }

        [DataMember]
        public busStudyPermitApplicationPrimaryApplicantDetailsForInternshipStudies ibusStudyPermitApplicationPrimaryApplicantDetailsForInternshipStudies { get; private set; }


        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }

        public void SaveStudyPermitApplicationPrimaryApplicantDetailsForInternshipStudies()
        {
            try
            {
                if (ibusStudyPermitApplicationPrimaryApplicantDetailsForInternshipStudies != null && ibusStudyPermitApplicationPrimaryApplicantDetailsForInternshipStudies.idoBase != null)
                {
                    DBInfo.iDBInfo.iUserInfo = ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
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
