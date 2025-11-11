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
    public partial class busInstitutionRegistrationEmailHistory
    {
        public void GetBus(entInstitutionRegistrationEmailHistory aentInstitutionRegistrationEmailHistory)
        {
            Mapper.GetBus(aentInstitutionRegistrationEmailHistory, this.idoBase);
        }

        public entInstitutionRegistrationEmailHistory GetProto()
        {
            entInstitutionRegistrationEmailHistory lentInstitutionRegistrationEmailHistory = new entInstitutionRegistrationEmailHistory();
            Mapper.GetProto(this.idoBase, lentInstitutionRegistrationEmailHistory);

            if (this.ientCommunicationTracking != null)
            {
                lentInstitutionRegistrationEmailHistory.PentCommunicationTracking = new entCommunicationTracking();
                lentInstitutionRegistrationEmailHistory.PentCommunicationTracking = this.ientCommunicationTracking;
            }
            else
            {
                lentInstitutionRegistrationEmailHistory.PentCommunicationTracking = new entCommunicationTracking();
            }

            CommonMapper.SetMessages(this, lentInstitutionRegistrationEmailHistory);
            return lentInstitutionRegistrationEmailHistory;
        }
    }
}
