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
    public class blAgentRegistrationEmailHistory : blBase
    {
        public blAgentRegistrationEmailHistory(busAgentRegistrationEmailHistory abusAgentRegistrationEmailHistory) : base(abusAgentRegistrationEmailHistory)
        {
            ibusAgentRegistrationEmailHistory = abusAgentRegistrationEmailHistory;
            iDLBase = new dlBase(abusAgentRegistrationEmailHistory.idoBase);
        }

        public override busBase BeforeSave()
        {
            ApplicationWrapper.SetDefalutPortalRegistrationUserInfo();
            return base.BeforeSave();
        }
        [DataMember]
        public busAgentRegistrationEmailHistory ibusAgentRegistrationEmailHistory { get; private set; }

        public void OpenAgentRegistrationEmailHistory()
        {
            try
            {
                Open();
            }
            catch (Exception ex)
            {
                throw ex;

            }
        }

        internal void SaveAgentRegistrationEmailHistory()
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
