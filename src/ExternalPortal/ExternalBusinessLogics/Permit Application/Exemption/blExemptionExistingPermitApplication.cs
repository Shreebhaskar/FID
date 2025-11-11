using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ApplicationObjects;
using ApplicationUtility;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;

namespace ExternalBusinessLogics
{

    public class blExemptionExistingPermitApplication : blBase
    {
        public busExemptionExistingPermitApplication ibusExemptionExistingPermitApplication { get; set; }
        public blExemptionExistingPermitApplication(busExemptionExistingPermitApplication abusExemptionExistingPermitApplication) : base(abusExemptionExistingPermitApplication)
        {
            ibusExemptionExistingPermitApplication = abusExemptionExistingPermitApplication;
            iDLBase = new dlBase(ibusExemptionExistingPermitApplication.idoBase);
        }
        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }
        public void SavebusExemptionExistingPermitApplication()
        {
            try
            {
                if (ibusExemptionExistingPermitApplication != null && ibusExemptionExistingPermitApplication.idoBase != null)
                {
                    Save();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
     
        public void OpenExemptionExistingPermitApplication()
        {
            try
            {
                if (ibusExemptionExistingPermitApplication != null && ibusExemptionExistingPermitApplication.idoBase != null)
                {
                    Open();
                }
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }

    }
}
