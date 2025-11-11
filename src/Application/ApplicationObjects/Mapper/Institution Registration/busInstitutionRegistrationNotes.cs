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
    public partial class busInstitutionRegistrationNotes 
    {
        public void GetBus(entInstitutionRegistrationNotes aentInstitutionRegistrationNotes)
        {
            Mapper.GetBus(aentInstitutionRegistrationNotes, this.idoBase);
            if (aentInstitutionRegistrationNotes.PlstentInstitutionRegistrationNotesRejectionReason != null && aentInstitutionRegistrationNotes.PlstentInstitutionRegistrationNotesRejectionReason.Count > 0)
            {
                foreach (var lentInstitutionRegistrationNotesRejectionReason in aentInstitutionRegistrationNotes.PlstentInstitutionRegistrationNotesRejectionReason)
                {
                    busInstitutionRegistrationNotesRejectionReason lbusInstitutionRegistrationNotesRejectionReason = new busInstitutionRegistrationNotesRejectionReason();
                    lbusInstitutionRegistrationNotesRejectionReason.GetBus(lentInstitutionRegistrationNotesRejectionReason);
                    this.ilstbusInstitutionRegistrationNotesRejectionReason.Add(lbusInstitutionRegistrationNotesRejectionReason);
                }
            }
        }

        public entInstitutionRegistrationNotes GetProto()
        {
            entInstitutionRegistrationNotes lentInstitutionRegistrationNotes = new entInstitutionRegistrationNotes();
            Mapper.GetProto(this.idoBase, lentInstitutionRegistrationNotes);

            if (this.iDDLStatus != null && this.iDDLStatus.Count > 0)
            {
                lentInstitutionRegistrationNotes.PlstApplicationStatus.AddRange(this.iDDLStatus);
            }

            if (this.ilstbusInstitutionRegistrationNotesRejectionReason != null && this.ilstbusInstitutionRegistrationNotesRejectionReason.Count > 0)
            {
                foreach (busInstitutionRegistrationNotesRejectionReason obj in this.ilstbusInstitutionRegistrationNotesRejectionReason)
                {
                    lentInstitutionRegistrationNotes.PlstentInstitutionRegistrationNotesRejectionReason.Add(obj.GetProto());
                }
            }

            CommonMapper.SetMessages(this, lentInstitutionRegistrationNotes);
            return lentInstitutionRegistrationNotes;
        }
    }
}
