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
    public partial class busInstitutionRegistrationNotesRejectionReason
    {
        public void GetBus(entInstitutionRegistrationNotesRejectionReason aentInstitutionRegistrationNotesRejectionReason)
        {
            Mapper.GetBus(aentInstitutionRegistrationNotesRejectionReason, this.idoBase);
        }

        public entInstitutionRegistrationNotesRejectionReason GetProto()
        {
            entInstitutionRegistrationNotesRejectionReason lentInstitutionRegistrationNotesRejectionReason = new entInstitutionRegistrationNotesRejectionReason();
            Mapper.GetProto(this.idoBase, lentInstitutionRegistrationNotesRejectionReason);

            CommonMapper.SetMessages(this, lentInstitutionRegistrationNotesRejectionReason);
            return lentInstitutionRegistrationNotesRejectionReason;
        }
    }
}
