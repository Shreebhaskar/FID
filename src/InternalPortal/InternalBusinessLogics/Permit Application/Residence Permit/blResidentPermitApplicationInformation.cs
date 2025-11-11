using ApplicationObjects;
using ApplicationUtility;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace InternalBusinessLogics
{
 

    public class blResidentPermitApplicationInformation : blBase
    {
        public busResidentPermitApplication ibusResidentPermitApplication { get; set; }
        public blResidentPermitApplicationInformation(busResidentPermitApplication abusResidentPermitApplication) : base(abusResidentPermitApplication)
        {
            ibusResidentPermitApplication = abusResidentPermitApplication;
            iDLBase = new dlBase(ibusResidentPermitApplication.idoBase);
        }
        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            iDLBase.UpdateConfigValueDescription();
            ibusResidentPermitApplication.idoBase.old_value = string.Empty;
            ibusResidentPermitApplication.idoBase.old_value = JsonUtility.SerializeObject(ibusResidentPermitApplication.idoBase);


            return base.BeforeSave();
        }

        internal void SaveResidentPermitApplicationApplication()
        {
            try
            {
                if (ibusResidentPermitApplication != null && ibusResidentPermitApplication.idoBase != null)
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
