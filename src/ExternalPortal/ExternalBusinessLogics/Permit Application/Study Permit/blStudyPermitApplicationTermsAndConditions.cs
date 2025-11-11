using ApplicationObjects;
using ApplicationUtility;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using System.Runtime.Serialization;

namespace ExternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blStudyPermitApplicationTermsAndConditions : blBase
    {
        public blStudyPermitApplicationTermsAndConditions(busStudyPermitApplicationTermsAndConditions abusStudyPermitApplicationTermsAndConditions) : base(abusStudyPermitApplicationTermsAndConditions)
        {
            ibusStudyPermitApplicationTermsAndConditions = abusStudyPermitApplicationTermsAndConditions;
            iDLBase = new dlBase(ibusStudyPermitApplicationTermsAndConditions.idoBase);
        }

        [DataMember]
        public busStudyPermitApplicationTermsAndConditions ibusStudyPermitApplicationTermsAndConditions { get; private set; }

        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }
        public void SaveApplicationTermsAndConditions()
        {
            try
            {
                Save();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
