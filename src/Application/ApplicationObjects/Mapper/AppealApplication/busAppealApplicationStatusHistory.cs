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
    public partial class busAppealApplicationStatusHistory
    {
        public void GetBus(entAppealApplicationStatusHistory aentAppealApplicationStatusHistory)
        {
            Mapper.GetBus(aentAppealApplicationStatusHistory, this.idoBase);
        }

        public entAppealApplicationStatusHistory GetProto()
        {
            entAppealApplicationStatusHistory lentAppealApplicationStatusHistory = new entAppealApplicationStatusHistory();
            Mapper.GetProto(this.idoBase, lentAppealApplicationStatusHistory);

            CommonMapper.SetMessages(this, lentAppealApplicationStatusHistory);
            return lentAppealApplicationStatusHistory;
        }
    }
}
