using ApplicationObjects;
using ApplicationUtility;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;

namespace ExternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blEmbassyRegistrationStatusHistory : blBase
    {
        public blEmbassyRegistrationStatusHistory(busEmbassyRegistrationStatusHistory abusEmbassyRegistrationStatusHistory) : base(abusEmbassyRegistrationStatusHistory)
        {
            ibusEmbassyRegistrationStatusHistory = abusEmbassyRegistrationStatusHistory;
            iDLBase = new dlBase(abusEmbassyRegistrationStatusHistory.idoBase);
        }

        [DataMember]
        public busEmbassyRegistrationStatusHistory ibusEmbassyRegistrationStatusHistory { get; private set; }
        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }
        internal void SaveStatusHistory()
        {
            try
            {
                Save();
            }
            catch (Exception ex)
            {
                ErrorLog.Instance.WriteErrorLog(ex);
                throw ex;
            }
        }
    }
}
