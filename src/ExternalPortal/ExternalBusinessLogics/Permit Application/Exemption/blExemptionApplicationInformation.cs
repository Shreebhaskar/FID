using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using ApplicationObjects;
using ApplicationUtility;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;

namespace ExternalBusinessLogics
{

    [DataContract]
    [Serializable]
    public class blExemptionApplicationInformation : blBase
    {
        public blExemptionApplicationInformation(busExemptionApplication abusExemptionApplication) : base(abusExemptionApplication)
        {
            ibusExemptionApplication = abusExemptionApplication;
            iDLBase = new dlBase(abusExemptionApplication.idoBase);
        }

        [DataMember]
        public busExemptionApplication ibusExemptionApplication { get; private set; }

        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            ibusExemptionApplication.idoBase.old_value = string.Empty;
            ibusExemptionApplication.idoBase.old_value = JsonUtility.SerializeObject(ibusExemptionApplication.idoBase);
            return base.BeforeSave();
        }

        internal void SaveExemptionApplication()
        {
            try
            {
                if (ibusExemptionApplication != null && ibusExemptionApplication.idoBase != null)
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
