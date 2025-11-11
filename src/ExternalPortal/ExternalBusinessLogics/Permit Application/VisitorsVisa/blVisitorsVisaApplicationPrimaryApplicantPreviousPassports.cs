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

namespace ExternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blVisitorsVisaApplicationPrimaryApplicantPreviousPassports : blBase
    {
        public blVisitorsVisaApplicationPrimaryApplicantPreviousPassports(busVisitorsVisaApplicationPrimaryApplicantPreviousPassports abusVisitorsVisaApplicationPrimaryApplicantPreviousPassports) : base(abusVisitorsVisaApplicationPrimaryApplicantPreviousPassports)
        {
            ibusVisitorsVisaApplicationPrimaryApplicantPreviousPassports = abusVisitorsVisaApplicationPrimaryApplicantPreviousPassports;
            iDLBase = new dlBase(abusVisitorsVisaApplicationPrimaryApplicantPreviousPassports.idoBase);
        }

        public busVisitorsVisaApplicationPrimaryApplicantPreviousPassports ibusVisitorsVisaApplicationPrimaryApplicantPreviousPassports { get; private set; }

        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }

        internal void SavePreviouspassport()
        {
            try
            {
                Save();
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
    }
}
