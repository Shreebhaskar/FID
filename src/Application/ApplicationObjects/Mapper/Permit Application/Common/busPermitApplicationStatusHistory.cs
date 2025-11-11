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
    public partial class busPermitApplicationStatusHistory
    {
        public void GetBus(entPermitApplicationStatusHistory aentPermitApplicationStatusHistory)
        {
            Mapper.GetBus(aentPermitApplicationStatusHistory, this.idoBase);
        }

        public entPermitApplicationStatusHistory GetProto()
        {
            entPermitApplicationStatusHistory lentPermitApplicationStatusHistory = new entPermitApplicationStatusHistory();
            Mapper.GetProto(this.idoBase, lentPermitApplicationStatusHistory);

            CommonMapper.SetMessages(this, lentPermitApplicationStatusHistory);
            return lentPermitApplicationStatusHistory;
        }
    }
}
