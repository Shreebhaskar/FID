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
    public partial class busEmbassyRegistrationNotesRejectionReason
    {
        public void GetBus(entEmbassyRegistrationNotesRejectionReason aentEmbassyRegistrationNotesRejectionReason)
        {
            Mapper.GetBus(aentEmbassyRegistrationNotesRejectionReason, this.idoBase);
        }

        public entEmbassyRegistrationNotesRejectionReason GetProto()
        {
            entEmbassyRegistrationNotesRejectionReason lentEmbassyRegistrationNotesRejectionReason = new entEmbassyRegistrationNotesRejectionReason();
            Mapper.GetProto(this.idoBase, lentEmbassyRegistrationNotesRejectionReason);

            CommonMapper.SetMessages(this, lentEmbassyRegistrationNotesRejectionReason);
            return lentEmbassyRegistrationNotesRejectionReason;
        }
    }
}
