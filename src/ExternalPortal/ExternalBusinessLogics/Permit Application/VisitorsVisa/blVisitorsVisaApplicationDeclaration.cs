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
    public class blVisitorsVisaApplicationDeclaration : blBase
    {
        public busVisitorsVisaApplicationDeclaration ibusVisitorsVisaApplicationDeclaration { get; set; }
        public blVisitorsVisaApplicationDeclaration(busVisitorsVisaApplicationDeclaration abusVisitorsVisaApplicationDeclaration) : base(abusVisitorsVisaApplicationDeclaration)
        {
            ibusVisitorsVisaApplicationDeclaration = abusVisitorsVisaApplicationDeclaration;
            iDLBase = new dlBase(abusVisitorsVisaApplicationDeclaration.idoBase);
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
