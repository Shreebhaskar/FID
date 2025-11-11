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
    public partial class busEmbassyRegistrationEmailHistory
    {
        public void GetBus(entEmbassyRegistrationEmailHistory aentEmbassyRegistrationEmailHistory)
        {
            Mapper.GetBus(aentEmbassyRegistrationEmailHistory, this.idoBase);
        }

        public entEmbassyRegistrationEmailHistory GetProto()
        {
            entEmbassyRegistrationEmailHistory lentEmbassyRegistrationEmailHistory = new entEmbassyRegistrationEmailHistory();
            Mapper.GetProto(this.idoBase, lentEmbassyRegistrationEmailHistory);

            if (this.ientCommunicationTracking != null)
            {
                lentEmbassyRegistrationEmailHistory.PentCommunicationTracking = new entCommunicationTracking();
                lentEmbassyRegistrationEmailHistory.PentCommunicationTracking = this.ientCommunicationTracking;
            }
            else
            {
                lentEmbassyRegistrationEmailHistory.PentCommunicationTracking = new entCommunicationTracking();
            }

            CommonMapper.SetMessages(this, lentEmbassyRegistrationEmailHistory);
            return lentEmbassyRegistrationEmailHistory;
        }
    }
}
