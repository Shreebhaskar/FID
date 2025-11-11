using ApplicationObjects;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;

namespace InternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blAgentRegistrationStatusHistory : blBase
    {
        public blAgentRegistrationStatusHistory(busAgentRegistrationStatusHistory abusAgentRegistrationStatusHistory) : base(abusAgentRegistrationStatusHistory)
        {
            ibusAgentRegistrationStatusHistory = abusAgentRegistrationStatusHistory;
            iDLBase = new dlBase(abusAgentRegistrationStatusHistory.idoBase);
        }

        [DataMember]
        public busAgentRegistrationStatusHistory ibusAgentRegistrationStatusHistory { get; private set; }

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
