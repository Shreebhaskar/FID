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
    public partial class busEmbassyRegistrationDocumentRejectionReason
    {
        public void GetBus(entEmbassyRegistrationDocumentRejectionReason aentEmbassyRegistrationDocumentRejectionReason)
        {
            Mapper.GetBus(aentEmbassyRegistrationDocumentRejectionReason, this.idoBase);
        }

        public entEmbassyRegistrationDocumentRejectionReason GetProto()
        {
            entEmbassyRegistrationDocumentRejectionReason lentEmbassyRegistrationDocumentRejectionReason = new entEmbassyRegistrationDocumentRejectionReason();
            Mapper.GetProto(this.idoBase, lentEmbassyRegistrationDocumentRejectionReason);

            CommonMapper.SetMessages(this, lentEmbassyRegistrationDocumentRejectionReason);
            return lentEmbassyRegistrationDocumentRejectionReason;
        }
    }
}
