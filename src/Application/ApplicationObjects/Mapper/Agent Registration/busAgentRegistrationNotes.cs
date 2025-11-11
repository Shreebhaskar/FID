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
    public partial class busAgentRegistrationNotes
    {
        public void GetBus(entAgentRegistrationNotes aentAgentRegistrationNotes)
        {
            Mapper.GetBus(aentAgentRegistrationNotes, this.idoBase);

            if (aentAgentRegistrationNotes.PlstentAgentRegistrationNotesRejectionReason != null && aentAgentRegistrationNotes.PlstentAgentRegistrationNotesRejectionReason.Count > 0)
            {
                foreach (var lentAgentRegistrationNotesRejectionReason in aentAgentRegistrationNotes.PlstentAgentRegistrationNotesRejectionReason)
                {
                    busAgentRegistrationNotesRejectionReason lbusAgentRegistrationNotesRejectionReason = new busAgentRegistrationNotesRejectionReason();
                    lbusAgentRegistrationNotesRejectionReason.GetBus(lentAgentRegistrationNotesRejectionReason);
                    this.ilstbusAgentRegistrationNotesRejectionReason.Add(lbusAgentRegistrationNotesRejectionReason);
                }
            }
        }

        public entAgentRegistrationNotes GetProto()
        {
            entAgentRegistrationNotes lentAgentRegistrationNotes = new entAgentRegistrationNotes();
            Mapper.GetProto(this.idoBase, lentAgentRegistrationNotes);

            if (this.iDDLStatus != null && this.iDDLStatus.Count > 0)
            {
                lentAgentRegistrationNotes.PlstApplicationStatus.AddRange(this.iDDLStatus);
            }

            if (this.ilstbusAgentRegistrationNotesRejectionReason != null && this.ilstbusAgentRegistrationNotesRejectionReason.Count > 0)
            {
                foreach (busAgentRegistrationNotesRejectionReason obj in this.ilstbusAgentRegistrationNotesRejectionReason)
                {
                    lentAgentRegistrationNotes.PlstentAgentRegistrationNotesRejectionReason.Add(obj.GetProto());
                }
            }

            CommonMapper.SetMessages(this, lentAgentRegistrationNotes);
            return lentAgentRegistrationNotes;
        }
    }
}
