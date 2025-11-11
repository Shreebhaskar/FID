using ApplicationObjects;
using ApplicationUtility;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExternalBusinessLogics
{

    public class blInvestorPermitApplicationCharacterDeclaration : blBase
    {
        public busInvestorPermitApplicationCharacterDeclaration ibusInvestorPermitApplicationCharacterDeclaration { get; set; }
        public blInvestorPermitApplicationCharacterDeclaration(busInvestorPermitApplicationCharacterDeclaration abusInvestorPermitApplicationCharacterDeclaration) : base(abusInvestorPermitApplicationCharacterDeclaration)
        {
            ibusInvestorPermitApplicationCharacterDeclaration = abusInvestorPermitApplicationCharacterDeclaration;
            iDLBase = new dlBase(ibusInvestorPermitApplicationCharacterDeclaration.idoBase);
        }

        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }

        internal void SaveCharacterDeclaration()
        {
            try
            {
                Save();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        internal void SaveDependentCharacterDeclaration()
        {
            try
            {
                Save();
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
