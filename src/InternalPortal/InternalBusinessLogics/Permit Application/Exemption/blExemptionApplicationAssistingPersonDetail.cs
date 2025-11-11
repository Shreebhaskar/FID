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

    public class blExemptionApplicationAssistingPersonDetail : blBase
    {
        public busExemptionApplicationAssistingPersonDetail ibusExemptionApplicationAssistingPersonDetail { get; set; }
        public blExemptionApplicationAssistingPersonDetail(busExemptionApplicationAssistingPersonDetail abusExemptionApplicationAssistingPersonDetail) : base(abusExemptionApplicationAssistingPersonDetail)
        {
            ibusExemptionApplicationAssistingPersonDetail = abusExemptionApplicationAssistingPersonDetail;
            iDLBase = new dlBase(ibusExemptionApplicationAssistingPersonDetail.idoBase);
        }
        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }
    }
}
