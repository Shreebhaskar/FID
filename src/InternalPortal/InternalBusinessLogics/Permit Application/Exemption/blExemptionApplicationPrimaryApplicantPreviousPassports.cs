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

    public class blExemptionApplicationPrimaryApplicantPreviousPassports : blBase
    {
        public busExemptionApplicationPrimaryApplicantPreviousPassports ibusExemptionApplicationPrimaryApplicantPreviousPassports { get; set; }
        public blExemptionApplicationPrimaryApplicantPreviousPassports(busExemptionApplicationPrimaryApplicantPreviousPassports abusExemptionApplicationPrimaryApplicantPreviousPassports) : base(abusExemptionApplicationPrimaryApplicantPreviousPassports)
        {
            ibusExemptionApplicationPrimaryApplicantPreviousPassports = abusExemptionApplicationPrimaryApplicantPreviousPassports;
            iDLBase = new dlBase(ibusExemptionApplicationPrimaryApplicantPreviousPassports.idoBase);
        }
        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }
    }
}
