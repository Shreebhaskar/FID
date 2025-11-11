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

    public class blExemptionApplicationCharactorDeclaration : blBase
    {
        public busExemptionApplicationCharactorDeclaration ibusExemptionApplicationCharactorDeclaration { get; set; }
        public blExemptionApplicationCharactorDeclaration(busExemptionApplicationCharactorDeclaration abusExemptionApplicationCharactorDeclaration) : base(abusExemptionApplicationCharactorDeclaration)
        {
            ibusExemptionApplicationCharactorDeclaration = abusExemptionApplicationCharactorDeclaration;
            iDLBase = new dlBase(ibusExemptionApplicationCharactorDeclaration.idoBase);
        }
        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }
    }
}
