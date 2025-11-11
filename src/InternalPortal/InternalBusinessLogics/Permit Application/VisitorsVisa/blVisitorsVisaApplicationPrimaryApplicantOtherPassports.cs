using ApplicationObjects;
using ApplicationUtility;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace InternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blVisitorsVisaApplicationPrimaryApplicantOtherPassports : blBase
    {
        public blVisitorsVisaApplicationPrimaryApplicantOtherPassports(busVisitorsVisaApplicationPrimaryApplicantOtherPassports abusVisitorsVisaApplicationPrimaryApplicantOtherPassports) : base(abusVisitorsVisaApplicationPrimaryApplicantOtherPassports)
        {
            ibusVisitorsVisaApplicationPrimaryApplicantOtherPassports = abusVisitorsVisaApplicationPrimaryApplicantOtherPassports;
            iDLBase = new dlBase(abusVisitorsVisaApplicationPrimaryApplicantOtherPassports.idoBase);
        }

        public busVisitorsVisaApplicationPrimaryApplicantOtherPassports ibusVisitorsVisaApplicationPrimaryApplicantOtherPassports { get; private set; }

        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }

        public void SaveVisitorsVisaApplicationPrimaryApplicantOtherPassports()
        {
            try
            {
                if (ibusVisitorsVisaApplicationPrimaryApplicantOtherPassports != null && ibusVisitorsVisaApplicationPrimaryApplicantOtherPassports.idoBase != null)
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
