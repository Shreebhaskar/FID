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
    public partial class busEmployerRegistrationNotesRejectionReason
    {
        public void GetBus(entEmployerRegistrationNotesRejectionReason aentEmployerRegistrationNotesRejectionReason)
        {
            Mapper.GetBus(aentEmployerRegistrationNotesRejectionReason, this.idoBase);
        }

        public entEmployerRegistrationNotesRejectionReason GetProto()
        {
            entEmployerRegistrationNotesRejectionReason lentEmployerRegistrationNotesRejectionReason = new entEmployerRegistrationNotesRejectionReason();
            Mapper.GetProto(this.idoBase, lentEmployerRegistrationNotesRejectionReason);

            CommonMapper.SetMessages(this, lentEmployerRegistrationNotesRejectionReason);
            return lentEmployerRegistrationNotesRejectionReason;
        }
    }
}
