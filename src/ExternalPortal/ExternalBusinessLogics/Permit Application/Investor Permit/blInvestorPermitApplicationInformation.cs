using ApplicationObjects;
using ApplicationUtility;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExternalBusinessLogics
{

    public class blInvestorPermitApplicationInformation : blBase
    {
        public busInvestorPermitApplication ibusInvestorPermitApplication { get; set; }
        public blInvestorPermitApplicationInformation(busInvestorPermitApplication abusInvestorPermitApplication) : base(abusInvestorPermitApplication)
        {
            ibusInvestorPermitApplication = abusInvestorPermitApplication;
            iDLBase = new dlBase(ibusInvestorPermitApplication.idoBase);
        }
        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            ibusInvestorPermitApplication.idoBase.old_value = string.Empty;
            ibusInvestorPermitApplication.idoBase.old_value = JsonUtility.SerializeObject(ibusInvestorPermitApplication.idoBase);
            return base.BeforeSave();
        }
        internal void SaveInvestorPermitApplication()
        {
            try
            {
                if (ibusInvestorPermitApplication != null && ibusInvestorPermitApplication.idoBase != null)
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
    }
}
