using Galaxy.BaseObjects;
using Galaxy.Common;
using ApplicationEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busAppealApplicationEmailHistory
    {
        public void GetBus(entAppealApplicationEmailHistory aentAppealApplicationEmailHistory)
        {
            Mapper.GetBus(aentAppealApplicationEmailHistory, this.idoBase);
        }

        public entAppealApplicationEmailHistory GetProto()
        {
            entAppealApplicationEmailHistory lentAppealApplicationEmailHistory = new entAppealApplicationEmailHistory();
            Mapper.GetProto(this.idoBase, lentAppealApplicationEmailHistory);

            CommonMapper.SetMessages(this, lentAppealApplicationEmailHistory);
            return lentAppealApplicationEmailHistory;
        }
    }
}
