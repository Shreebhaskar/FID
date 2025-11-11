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
    public partial class busEmployerRegistrationStatusHistory
    {
        public void GetBus(entEmployerRegistrationStatusHistory aentEmployerRegistrationStatusHistory)
        {
            Mapper.GetBus(aentEmployerRegistrationStatusHistory, this.idoBase);
        }

        public entEmployerRegistrationStatusHistory GetProto()
        {
            entEmployerRegistrationStatusHistory lentEmployerRegistrationStatusHistory = new entEmployerRegistrationStatusHistory();
            Mapper.GetProto(this.idoBase, lentEmployerRegistrationStatusHistory);
            CommonMapper.SetMessages(this, lentEmployerRegistrationStatusHistory);
            return lentEmployerRegistrationStatusHistory;
        }
    }
}
