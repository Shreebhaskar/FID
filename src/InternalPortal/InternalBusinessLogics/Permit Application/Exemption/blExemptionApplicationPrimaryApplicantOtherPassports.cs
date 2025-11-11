using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ApplicationObjects;
using ApplicationUtility;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;

namespace InternalBusinessLogics
{

    public class blExemptionApplicationPrimaryApplicantOtherPassports : blBase
    {
        public busExemptionApplicationPrimaryApplicantOtherPassports ibusExemptionApplicationPrimaryApplicantOtherPassports { get; set; }
        public blExemptionApplicationPrimaryApplicantOtherPassports(busExemptionApplicationPrimaryApplicantOtherPassports abusExemptionApplicationPrimaryApplicantOtherPassports) : base(abusExemptionApplicationPrimaryApplicantOtherPassports)
        {
            ibusExemptionApplicationPrimaryApplicantOtherPassports = abusExemptionApplicationPrimaryApplicantOtherPassports;
            iDLBase = new dlBase(ibusExemptionApplicationPrimaryApplicantOtherPassports.idoBase);
        }
        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }
    }
}
