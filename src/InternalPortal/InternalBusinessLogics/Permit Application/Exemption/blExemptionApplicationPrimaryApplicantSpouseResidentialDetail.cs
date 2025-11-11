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

    public class blExemptionApplicationPrimaryApplicantSpouseResidentialDetail : blBase
    {
        public busExemptionApplicationPrimaryApplicantSpouseResidentialDetail ibusExemptionApplicationPrimaryApplicantSpouseResidentialDetail { get; set; }
        public blExemptionApplicationPrimaryApplicantSpouseResidentialDetail(busExemptionApplicationPrimaryApplicantSpouseResidentialDetail abusExemptionApplicationPrimaryApplicantSpouseResidentialDetail) : base(abusExemptionApplicationPrimaryApplicantSpouseResidentialDetail)
        {
            ibusExemptionApplicationPrimaryApplicantSpouseResidentialDetail = abusExemptionApplicationPrimaryApplicantSpouseResidentialDetail;
            iDLBase = new dlBase(ibusExemptionApplicationPrimaryApplicantSpouseResidentialDetail.idoBase);
        }
        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }
    }
}
