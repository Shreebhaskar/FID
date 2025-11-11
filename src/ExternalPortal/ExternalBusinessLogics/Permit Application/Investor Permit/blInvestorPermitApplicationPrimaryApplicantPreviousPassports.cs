using ApplicationObjects;
using ApplicationUtility;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExternalBusinessLogics
{

    public class blInvestorPermitApplicationPrimaryApplicantPreviousPassports : blBase
    {
        public busInvestorPermitApplicationPrimaryApplicantPreviousPassports ibusInvestorPermitApplicationPrimaryApplicantPreviousPassports { get; set; }
        public blInvestorPermitApplicationPrimaryApplicantPreviousPassports(busInvestorPermitApplicationPrimaryApplicantPreviousPassports abusInvestorPermitApplicationPrimaryApplicantPreviousPassports) : base(abusInvestorPermitApplicationPrimaryApplicantPreviousPassports)
        {
            ibusInvestorPermitApplicationPrimaryApplicantPreviousPassports = abusInvestorPermitApplicationPrimaryApplicantPreviousPassports;
            iDLBase = new dlBase(ibusInvestorPermitApplicationPrimaryApplicantPreviousPassports.idoBase);
        }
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
