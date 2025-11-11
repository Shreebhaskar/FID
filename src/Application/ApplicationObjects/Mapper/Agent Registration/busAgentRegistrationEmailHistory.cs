using ApplicationEntity;
using Galaxy.BaseObjects;
using Galaxy.Common;
using ITGAdminServiceContract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busAgentRegistrationEmailHistory
    {
        public void GetBus(entAgentRegistrationEmailHistory aentAgentRegistrationEmailHistory)
        {
            Mapper.GetBus(aentAgentRegistrationEmailHistory, this.idoBase);
        }

        public entAgentRegistrationEmailHistory GetProto()
        {
            entAgentRegistrationEmailHistory lentAgentRegistrationEmailHistory = new entAgentRegistrationEmailHistory();
            Mapper.GetProto(this.idoBase, lentAgentRegistrationEmailHistory);

            if (this.ientCommunicationTracking != null)
            {
                lentAgentRegistrationEmailHistory.PentCommunicationTracking = new entCommunicationTracking();
                lentAgentRegistrationEmailHistory.PentCommunicationTracking = this.ientCommunicationTracking;
            }
            else
            {
                lentAgentRegistrationEmailHistory.PentCommunicationTracking = new entCommunicationTracking();
            }

            CommonMapper.SetMessages(this, lentAgentRegistrationEmailHistory);
            return lentAgentRegistrationEmailHistory;
        }
    }
}
