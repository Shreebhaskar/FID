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
    public class blImmigrationSearchApplicationInformation : blBase
    {
        public blImmigrationSearchApplicationInformation(busImmigrationSearchApplication abusImmigrationSearchApplication) : base(abusImmigrationSearchApplication)
        {
            ibusImmigrationSearchApplication = abusImmigrationSearchApplication;
            iDLBase = new dlBase(ibusImmigrationSearchApplication.idoBase);
        }
        public busImmigrationSearchApplication ibusImmigrationSearchApplication { get; set; }


        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            iDLBase.UpdateConfigValueDescription();
            ibusImmigrationSearchApplication.idoBase.old_value = string.Empty;
            ibusImmigrationSearchApplication.idoBase.old_value = JsonUtility.SerializeObject(ibusImmigrationSearchApplication.idoBase);


            return base.BeforeSave();
        }

        public void SaveImmigrationSearchApplication()
        {
            try
            {
                if (ibusImmigrationSearchApplication != null && ibusImmigrationSearchApplication.idoBase != null)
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
