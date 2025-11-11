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

    public class blInvestorPermitApplicationDeclaration : blBase
    {
        public busInvestorPermitApplicationDeclaration ibusInvestorPermitApplicationDeclaration { get; set; }
        public blInvestorPermitApplicationDeclaration(busInvestorPermitApplicationDeclaration abusInvestorPermitApplicationDeclaration) : base(abusInvestorPermitApplicationDeclaration)
        {
            ibusInvestorPermitApplicationDeclaration = abusInvestorPermitApplicationDeclaration;
            iDLBase = new dlBase(ibusInvestorPermitApplicationDeclaration.idoBase);
        }

        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }
        internal void SaveApplicationDeclaration()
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
