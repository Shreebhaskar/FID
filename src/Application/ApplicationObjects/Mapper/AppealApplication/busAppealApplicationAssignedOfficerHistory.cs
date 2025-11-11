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
    public partial class busAppealApplicationAssignedOfficerHistory
    {
        public void GetBus(entAppealApplicationAssignedOfficerHistory aentAppealApplicationAssignedOfficerHistory)
        {
            Mapper.GetBus(aentAppealApplicationAssignedOfficerHistory, this.idoBase);
        }

        public entAppealApplicationAssignedOfficerHistory GetProto()
        {
            entAppealApplicationAssignedOfficerHistory lentAppealApplicationAssignedOfficerHistory = new entAppealApplicationAssignedOfficerHistory();
            Mapper.GetProto(this.idoBase, lentAppealApplicationAssignedOfficerHistory);

            CommonMapper.SetMessages(this, lentAppealApplicationAssignedOfficerHistory);
            return lentAppealApplicationAssignedOfficerHistory;
        }
    }
}
