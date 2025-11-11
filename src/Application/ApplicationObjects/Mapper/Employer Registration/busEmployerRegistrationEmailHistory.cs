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
    public partial class busEmployerRegistrationEmailHistory
    {
        public void GetBus(entEmployerRegistrationEmailHistory aentEmployerRegistrationEmailHistory)
        {
            Mapper.GetBus(aentEmployerRegistrationEmailHistory, this.idoBase);
        }

        public entEmployerRegistrationEmailHistory GetProto()
        {
            entEmployerRegistrationEmailHistory lentEmployerRegistrationEmailHistory = new entEmployerRegistrationEmailHistory();
            Mapper.GetProto(this.idoBase, lentEmployerRegistrationEmailHistory);

            if (this.ientCommunicationTracking != null)
            {
                lentEmployerRegistrationEmailHistory.PentCommunicationTracking = new entCommunicationTracking();
                lentEmployerRegistrationEmailHistory.PentCommunicationTracking = this.ientCommunicationTracking;
            }
            else
            {
                lentEmployerRegistrationEmailHistory.PentCommunicationTracking = new entCommunicationTracking();
            }

            CommonMapper.SetMessages(this, lentEmployerRegistrationEmailHistory);
            return lentEmployerRegistrationEmailHistory;
        }
    }
}
