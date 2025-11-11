using ApplicationEntity;
using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busAgentRegistrationStatusHistory
    {
        public void GetBus(entAgentRegistrationStatusHistory aentAgentRegistrationStatusHistory)
        {
            Mapper.GetBus(aentAgentRegistrationStatusHistory, this.idoBase);
        }

        public entAgentRegistrationStatusHistory GetProto()
        {
            entAgentRegistrationStatusHistory lentAgentRegistrationStatusHistory = new entAgentRegistrationStatusHistory();
            Mapper.GetProto(this.idoBase, lentAgentRegistrationStatusHistory);
            CommonMapper.SetMessages(this, lentAgentRegistrationStatusHistory);
            return lentAgentRegistrationStatusHistory;
        }
    }
}
