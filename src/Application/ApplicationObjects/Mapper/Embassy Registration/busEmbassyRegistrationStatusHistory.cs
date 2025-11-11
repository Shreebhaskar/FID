using ApplicationEntity;
using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busEmbassyRegistrationStatusHistory
    {
        public void GetBus(entEmbassyRegistrationStatusHistory aentEmbassyRegistrationStatusHistory)
        {
            Mapper.GetBus(aentEmbassyRegistrationStatusHistory, this.idoBase);
        }

        public entEmbassyRegistrationStatusHistory GetProto()
        {
            entEmbassyRegistrationStatusHistory lentEmbassyRegistrationStatusHistory = new entEmbassyRegistrationStatusHistory();
            Mapper.GetProto(this.idoBase, lentEmbassyRegistrationStatusHistory);
            CommonMapper.SetMessages(this, lentEmbassyRegistrationStatusHistory);
            return lentEmbassyRegistrationStatusHistory;
        }
    }
}
