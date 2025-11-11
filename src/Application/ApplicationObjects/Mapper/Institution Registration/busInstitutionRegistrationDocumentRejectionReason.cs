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
    public partial class busInstitutionRegistrationDocumentRejectionReason
    {
        public void GetBus(entInstitutionRegistrationDocumentRejectionReason aentInstitutionRegistrationDocumentRejectionReason)
        {
            Mapper.GetBus(aentInstitutionRegistrationDocumentRejectionReason, this.idoBase);
        }

        public entInstitutionRegistrationDocumentRejectionReason GetProto()
        {
            entInstitutionRegistrationDocumentRejectionReason lentInstitutionRegistrationDocumentRejectionReason = new entInstitutionRegistrationDocumentRejectionReason();
            Mapper.GetProto(this.idoBase, lentInstitutionRegistrationDocumentRejectionReason);

            CommonMapper.SetMessages(this, lentInstitutionRegistrationDocumentRejectionReason);
            return lentInstitutionRegistrationDocumentRejectionReason;
        }
    }
}
