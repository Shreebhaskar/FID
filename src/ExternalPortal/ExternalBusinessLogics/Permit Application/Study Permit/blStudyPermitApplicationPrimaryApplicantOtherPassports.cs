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
    public class blStudyPermitApplicationPrimaryApplicantOtherPassports : blBase
    {
        public blStudyPermitApplicationPrimaryApplicantOtherPassports(busStudyPermitApplicationPrimaryApplicantOtherPassports abusStudyPermitApplicationPrimaryApplicantOtherPassports) : base(abusStudyPermitApplicationPrimaryApplicantOtherPassports)
        {
            ibusStudyPermitApplicationPrimaryApplicantOtherPassports = abusStudyPermitApplicationPrimaryApplicantOtherPassports;
            iDLBase = new dlBase(abusStudyPermitApplicationPrimaryApplicantOtherPassports.idoBase);
        }

        [DataMember]
        public busStudyPermitApplicationPrimaryApplicantOtherPassports ibusStudyPermitApplicationPrimaryApplicantOtherPassports { get; private set; }


        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }

        public void SaveStudyPermitApplicationPrimaryApplicantOtherPassports()
        {
            try
            {
                if(ibusStudyPermitApplicationPrimaryApplicantOtherPassports != null && ibusStudyPermitApplicationPrimaryApplicantOtherPassports.idoBase != null)
                {
                    Save();
                }
            }
            catch (Exception EX)
            {
                ErrorLog.Instance.WriteErrorLog(EX.ToString());
                throw;
            }
        }


    }
}
