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

    public class blExemptionApplicationAuthorizedPersonDetail : blBase
    {
        public busExemptionApplicationAuthorizedPersonDetail ibusExemptionApplicationAuthorizedPersonDetail { get; set; }
        public blExemptionApplicationAuthorizedPersonDetail(busExemptionApplicationAuthorizedPersonDetail abusExemptionApplicationAuthorizedPersonDetail) : base(abusExemptionApplicationAuthorizedPersonDetail)
        {
            ibusExemptionApplicationAuthorizedPersonDetail = abusExemptionApplicationAuthorizedPersonDetail;
            iDLBase = new dlBase(ibusExemptionApplicationAuthorizedPersonDetail.idoBase);
        }
        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }
    }
}
