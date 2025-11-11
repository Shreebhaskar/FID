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
    public partial class busAgentRegistrationDocumentRejectionReason
    {
        public void GetBus(entAgentRegistrationDocumentRejectionReason aentAgentRegistrationDocumentRejectionReason)
        {
            Mapper.GetBus(aentAgentRegistrationDocumentRejectionReason, this.idoBase);
        }

        public entAgentRegistrationDocumentRejectionReason GetProto()
        {
            entAgentRegistrationDocumentRejectionReason lentAgentRegistrationDocumentRejectionReason = new entAgentRegistrationDocumentRejectionReason();
            Mapper.GetProto(this.idoBase, lentAgentRegistrationDocumentRejectionReason);

            CommonMapper.SetMessages(this, lentAgentRegistrationDocumentRejectionReason);
            return lentAgentRegistrationDocumentRejectionReason;
        }
    }
}
