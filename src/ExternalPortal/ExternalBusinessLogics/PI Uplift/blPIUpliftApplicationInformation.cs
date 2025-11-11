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
    public class blPIUpliftApplicationInformation : blBase
    {
        public blPIUpliftApplicationInformation(busPiUpliftApplication abusPiUpliftApplication) : base(abusPiUpliftApplication)
        {
            ibusPiUpliftApplication = abusPiUpliftApplication;
            iDLBase = new dlBase(ibusPiUpliftApplication.idoBase);
        }
        public busPiUpliftApplication ibusPiUpliftApplication { get; set; }


        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            iDLBase.UpdateConfigValueDescription();
            ibusPiUpliftApplication.idoBase.old_value = string.Empty;
            ibusPiUpliftApplication.idoBase.old_value = JsonUtility.SerializeObject(ibusPiUpliftApplication.idoBase);


            return base.BeforeSave();
        }

        public void SavePIUpliftApplication()
        {
            try
            {
                if (ibusPiUpliftApplication != null && ibusPiUpliftApplication.idoBase != null)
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

