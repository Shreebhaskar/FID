using AdminUtility;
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
    public class blAgentRegistrationEmailHistory : blBase
    {
        public blAgentRegistrationEmailHistory(busAgentRegistrationEmailHistory abusAgentRegistrationEmailHistory) : base(abusAgentRegistrationEmailHistory)
        {
            ibusAgentRegistrationEmailHistory = abusAgentRegistrationEmailHistory;
            iDLBase = new dlBase(abusAgentRegistrationEmailHistory.idoBase);
        }

        [DataMember]
        public busAgentRegistrationEmailHistory ibusAgentRegistrationEmailHistory { get; private set; }

        public void OpenAgentRegistrationEmailHistory()
        {
            try
            {
                Open();

                if (ibusAgentRegistrationEmailHistory.idoBase.email_tracking_id > 0)
                {
                    ibusAgentRegistrationEmailHistory.ientCommunicationTracking = AdminWrapper.OpenCommunicationTracking(ibusAgentRegistrationEmailHistory.idoBase.email_tracking_id);
                }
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
