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
    public partial class busEmbassyRegistrationNotes 
    {
        public void GetBus(entEmbassyRegistrationNotes aentEmbassyRegistrationNotes)
        {
            Mapper.GetBus(aentEmbassyRegistrationNotes, this.idoBase);
            if (aentEmbassyRegistrationNotes.PlstentEmbassyRegistrationNotesRejectionReason != null && aentEmbassyRegistrationNotes.PlstentEmbassyRegistrationNotesRejectionReason.Count > 0)
            {
                foreach (var lentEmbassyRegistrationNotesRejectionReason in aentEmbassyRegistrationNotes.PlstentEmbassyRegistrationNotesRejectionReason)
                {
                    busEmbassyRegistrationNotesRejectionReason lbusEmbassyRegistrationNotesRejectionReason = new busEmbassyRegistrationNotesRejectionReason();
                    lbusEmbassyRegistrationNotesRejectionReason.GetBus(lentEmbassyRegistrationNotesRejectionReason);
                    this.ilstbusEmbassyRegistrationNotesRejectionReason.Add(lbusEmbassyRegistrationNotesRejectionReason);
                }
            }
        }

        public entEmbassyRegistrationNotes GetProto()
        {
            entEmbassyRegistrationNotes lentEmbassyRegistrationNotes = new entEmbassyRegistrationNotes();
            Mapper.GetProto(this.idoBase, lentEmbassyRegistrationNotes);

            if (this.iDDLStatus != null && this.iDDLStatus.Count > 0)
            {
                lentEmbassyRegistrationNotes.PlstApplicationStatus.AddRange(this.iDDLStatus);
            }

            if (this.ilstbusEmbassyRegistrationNotesRejectionReason != null && this.ilstbusEmbassyRegistrationNotesRejectionReason.Count > 0)
            {
                foreach (busEmbassyRegistrationNotesRejectionReason obj in this.ilstbusEmbassyRegistrationNotesRejectionReason)
                {
                    lentEmbassyRegistrationNotes.PlstentEmbassyRegistrationNotesRejectionReason.Add(obj.GetProto());
                }
            }

            CommonMapper.SetMessages(this, lentEmbassyRegistrationNotes);
            return lentEmbassyRegistrationNotes;
        }
    }
}
