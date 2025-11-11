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
    public partial class busAgentRegistrationNotesRejectionReason
    {
        public void GetBus(entAgentRegistrationNotesRejectionReason aentAgentRegistrationNotesRejectionReason)
        {
            Mapper.GetBus(aentAgentRegistrationNotesRejectionReason, this.idoBase);
        }

        public entAgentRegistrationNotesRejectionReason GetProto()
        {
            entAgentRegistrationNotesRejectionReason lentAgentRegistrationNotesRejectionReason = new entAgentRegistrationNotesRejectionReason();
            Mapper.GetProto(this.idoBase, lentAgentRegistrationNotesRejectionReason);

            CommonMapper.SetMessages(this, lentAgentRegistrationNotesRejectionReason);
            return lentAgentRegistrationNotesRejectionReason;
        }
    }
}
