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
    public partial class busEmployerRegistrationNotes 
    {
        public void GetBus(entEmployerRegistrationNotes aentEmployerRegistrationNotes)
        {
            Mapper.GetBus(aentEmployerRegistrationNotes, this.idoBase);
            if (aentEmployerRegistrationNotes.PlstentEmployerRegistrationNotesRejectionReason != null && aentEmployerRegistrationNotes.PlstentEmployerRegistrationNotesRejectionReason.Count > 0)
            {
                foreach (var lentEmployerRegistrationNotesRejectionReason in aentEmployerRegistrationNotes.PlstentEmployerRegistrationNotesRejectionReason)
                {
                    busEmployerRegistrationNotesRejectionReason lbusEmployerRegistrationNotesRejectionReason = new busEmployerRegistrationNotesRejectionReason();
                    lbusEmployerRegistrationNotesRejectionReason.GetBus(lentEmployerRegistrationNotesRejectionReason);
                    this.ilstbusEmployerRegistrationNotesRejectionReason.Add(lbusEmployerRegistrationNotesRejectionReason);
                }
            }
        }

        public entEmployerRegistrationNotes GetProto()
        {
            entEmployerRegistrationNotes lentEmployerRegistrationNotes = new entEmployerRegistrationNotes();
            Mapper.GetProto(this.idoBase, lentEmployerRegistrationNotes);

            if (this.iDDLStatus != null && this.iDDLStatus.Count > 0)
            {
                lentEmployerRegistrationNotes.PlstApplicationStatus.AddRange(this.iDDLStatus);
            }

            if (this.ilstbusEmployerRegistrationNotesRejectionReason != null && this.ilstbusEmployerRegistrationNotesRejectionReason.Count > 0)
            {
                foreach (busEmployerRegistrationNotesRejectionReason obj in this.ilstbusEmployerRegistrationNotesRejectionReason)
                {
                    lentEmployerRegistrationNotes.PlstentEmployerRegistrationNotesRejectionReason.Add(obj.GetProto());
                }
            }

            CommonMapper.SetMessages(this, lentEmployerRegistrationNotes);
            return lentEmployerRegistrationNotes;
        }
    }
}
