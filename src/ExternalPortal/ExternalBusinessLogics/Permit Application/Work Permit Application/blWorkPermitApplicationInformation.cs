using ApplicationEntity;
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

namespace ExternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blWorkPermitApplicationInformation : blBase
    {
        public blWorkPermitApplicationInformation(busWorkPermitApplication abusWorkPermitApplication) : base(abusWorkPermitApplication)
        {
            ibusWorkPermitApplication = abusWorkPermitApplication;
            iDLBase = new dlBase(abusWorkPermitApplication.idoBase);
        }

        [DataMember]
        public busWorkPermitApplication ibusWorkPermitApplication { get; private set; }


        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            ibusWorkPermitApplication.idoBase.old_value = string.Empty;
            ibusWorkPermitApplication.idoBase.old_value = JsonUtility.SerializeObject(ibusWorkPermitApplication.idoBase);
            return base.BeforeSave();
        }       

        internal void SaveWorkPermitApplication()
        {
            try
            {
                if (ibusWorkPermitApplication != null && ibusWorkPermitApplication.idoBase != null)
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
