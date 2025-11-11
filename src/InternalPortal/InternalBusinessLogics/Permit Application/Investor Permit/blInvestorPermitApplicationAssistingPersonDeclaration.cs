using ApplicationObjects;
using ApplicationUtility;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InternalBusinessLogics
{

    public class blInvestorPermitApplicationAssistingPersonDeclaration : blBase
    {
        public busInvestorPermitApplicationAssistingPersonDeclaration ibusInvestorPermitApplicationAssistingPersonDeclaration { get; set; }
        public blInvestorPermitApplicationAssistingPersonDeclaration(busInvestorPermitApplicationAssistingPersonDeclaration abusInvestorPermitApplicationAssistingPersonDeclaration) : base(abusInvestorPermitApplicationAssistingPersonDeclaration)
        {
            ibusInvestorPermitApplicationAssistingPersonDeclaration = abusInvestorPermitApplicationAssistingPersonDeclaration;
            iDLBase = new dlBase(ibusInvestorPermitApplicationAssistingPersonDeclaration.idoBase);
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
