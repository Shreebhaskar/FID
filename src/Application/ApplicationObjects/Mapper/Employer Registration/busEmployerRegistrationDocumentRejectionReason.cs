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
    public partial class busEmployerRegistrationDocumentRejectionReason
    {
        public void GetBus(entEmployerRegistrationDocumentRejectionReason aentEmployerRegistrationDocumentRejectionReason)
        {
            Mapper.GetBus(aentEmployerRegistrationDocumentRejectionReason, this.idoBase);
        }

        public entEmployerRegistrationDocumentRejectionReason GetProto()
        {
            entEmployerRegistrationDocumentRejectionReason lentEmployerRegistrationDocumentRejectionReason = new entEmployerRegistrationDocumentRejectionReason();
            Mapper.GetProto(this.idoBase, lentEmployerRegistrationDocumentRejectionReason);

            CommonMapper.SetMessages(this, lentEmployerRegistrationDocumentRejectionReason);
            return lentEmployerRegistrationDocumentRejectionReason;
        }
    }
}
