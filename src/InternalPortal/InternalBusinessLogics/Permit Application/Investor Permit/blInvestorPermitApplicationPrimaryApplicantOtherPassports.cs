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

namespace InternalBusinessLogics
{
    public class blInvestorPermitApplicationPrimaryApplicantOtherPassports : blBase
    {
        public busInvestorPermitApplicationPrimaryApplicantOtherPassports ibusInvestorPermitApplicationPrimaryApplicantOtherPassports { get; set; }
        public blInvestorPermitApplicationPrimaryApplicantOtherPassports(busInvestorPermitApplicationPrimaryApplicantOtherPassports abusInvestorPermitApplicationPrimaryApplicantOtherPassports) : base(abusInvestorPermitApplicationPrimaryApplicantOtherPassports)
        {
            ibusInvestorPermitApplicationPrimaryApplicantOtherPassports = abusInvestorPermitApplicationPrimaryApplicantOtherPassports;
            iDLBase = new dlBase(ibusInvestorPermitApplicationPrimaryApplicantOtherPassports.idoBase);
        }
        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }
        public void SaveInvestorPermitApplicationPrimaryApplicantOtherPassports()
        {
            try
            {
                if (ibusInvestorPermitApplicationPrimaryApplicantOtherPassports != null && ibusInvestorPermitApplicationPrimaryApplicantOtherPassports.idoBase != null)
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
