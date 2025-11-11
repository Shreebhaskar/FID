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
    public class blCitizenshipApplicationInformation : blBase
    {
        public blCitizenshipApplicationInformation(busCitizenshipApplication abusCitizenshipApplication) : base(abusCitizenshipApplication)
        {
            ibusCitizenshipApplication = abusCitizenshipApplication;
            iDLBase = new dlBase(abusCitizenshipApplication.idoBase);
        }

        [DataMember]
        public busCitizenshipApplication ibusCitizenshipApplication { get; private set; }

        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            ibusCitizenshipApplication.idoBase.old_value = string.Empty;
            ibusCitizenshipApplication.idoBase.old_value = JsonUtility.SerializeObject(ibusCitizenshipApplication.idoBase);
            return base.BeforeSave();
        }

        internal void SaveCitizenshipApplication()
        {
            try
            {
                if (ibusCitizenshipApplication != null && ibusCitizenshipApplication.idoBase != null)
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
