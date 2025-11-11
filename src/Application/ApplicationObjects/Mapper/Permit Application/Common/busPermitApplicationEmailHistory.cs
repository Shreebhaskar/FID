using Galaxy.BaseObjects;
using Galaxy.Common;
using ApplicationEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;
using ITGAdminServiceContract;

namespace ApplicationObjects
{
    public partial class busPermitApplicationEmailHistory
    {
        public void GetBus(entPermitApplicationEmailHistory aentPermitApplicationEmailHistory)
        {
            Mapper.GetBus(aentPermitApplicationEmailHistory, this.idoBase);
            this.ientCommunicationTracking = new entCommunicationTracking();
            if (aentPermitApplicationEmailHistory.PentCommunicationTracking != null)
            {
                this.ientCommunicationTracking = aentPermitApplicationEmailHistory.PentCommunicationTracking;
            }
        }

        public entPermitApplicationEmailHistory GetProto()
        {
            entPermitApplicationEmailHistory lentPermitApplicationEmailHistory = new entPermitApplicationEmailHistory();
            Mapper.GetProto(this.idoBase, lentPermitApplicationEmailHistory);

            lentPermitApplicationEmailHistory.PentCommunicationTracking = new entCommunicationTracking();
            if (this.ientCommunicationTracking != null)
            {
                lentPermitApplicationEmailHistory.PentCommunicationTracking = this.ientCommunicationTracking;
            }

            CommonMapper.SetMessages(this, lentPermitApplicationEmailHistory);
            return lentPermitApplicationEmailHistory;
        }
    }
}
