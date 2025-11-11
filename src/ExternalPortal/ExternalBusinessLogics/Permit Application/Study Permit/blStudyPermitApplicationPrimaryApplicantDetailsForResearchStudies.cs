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
    public class blStudyPermitApplicationPrimaryApplicantDetailsForResearchStudies : blBase
    {
        public blStudyPermitApplicationPrimaryApplicantDetailsForResearchStudies(busStudyPermitApplicationPrimaryApplicantDetailsForResearchStudies abusStudyPermitApplicationPrimaryApplicantDetailsForResearchStudies) : base(abusStudyPermitApplicationPrimaryApplicantDetailsForResearchStudies)
        {
            ibusStudyPermitApplicationPrimaryApplicantDetailsForResearchStudies = abusStudyPermitApplicationPrimaryApplicantDetailsForResearchStudies;
            iDLBase = new dlBase(abusStudyPermitApplicationPrimaryApplicantDetailsForResearchStudies.idoBase);
        }

        [DataMember]
        public busStudyPermitApplicationPrimaryApplicantDetailsForResearchStudies ibusStudyPermitApplicationPrimaryApplicantDetailsForResearchStudies { get; private set; }


        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }

        public void SaveStudyPermitApplicationPrimaryApplicantDetailsForResearchStudies()
        {
            try
            {
                if (ibusStudyPermitApplicationPrimaryApplicantDetailsForResearchStudies != null && ibusStudyPermitApplicationPrimaryApplicantDetailsForResearchStudies.idoBase != null)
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
