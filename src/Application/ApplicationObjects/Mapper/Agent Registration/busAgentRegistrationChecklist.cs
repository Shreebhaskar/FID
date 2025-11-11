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
    public partial class busAgentRegistrationChecklist
    {
        public void GetBus(entAgentRegistrationChecklist aentAgentRegistrationChecklist)
        {
            Mapper.GetBus(aentAgentRegistrationChecklist, this.idoBase);
        }

        public entAgentRegistrationChecklist GetProto()
        {
            entAgentRegistrationChecklist lentAgentRegistrationChecklist = new entAgentRegistrationChecklist();
            Mapper.GetProto(this.idoBase, lentAgentRegistrationChecklist);
            CommonMapper.SetMessages(this, lentAgentRegistrationChecklist);
            return lentAgentRegistrationChecklist;
        }
    }
}
