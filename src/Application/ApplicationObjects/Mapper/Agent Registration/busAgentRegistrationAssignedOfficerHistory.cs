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
    public partial class busAgentRegistrationAssignedOfficerHistory
    {
        public void GetBus(entAgentRegistrationAssignedOfficerHistory aentAgentRegistrationAssignedOfficerHistory)
        {
            Mapper.GetBus(aentAgentRegistrationAssignedOfficerHistory, this.idoBase);

            if (aentAgentRegistrationAssignedOfficerHistory.Plstuserlist != null)
            {
                this.ilstentUserList = new entUserList();
                this.ilstentUserList = aentAgentRegistrationAssignedOfficerHistory.Plstuserlist;
            }
        }

        public entAgentRegistrationAssignedOfficerHistory GetProto()
        {
            entAgentRegistrationAssignedOfficerHistory lentAgentRegistrationAssignedOfficerHistory = new entAgentRegistrationAssignedOfficerHistory();
            Mapper.GetProto(this.idoBase, lentAgentRegistrationAssignedOfficerHistory);

            if (this.ilstentUserList != null)
            {
                lentAgentRegistrationAssignedOfficerHistory.Plstuserlist = new entUserList();
                lentAgentRegistrationAssignedOfficerHistory.Plstuserlist = this.ilstentUserList;
            }
            else
            {
                lentAgentRegistrationAssignedOfficerHistory.Plstuserlist = new entUserList();
            }

            CommonMapper.SetMessages(this, lentAgentRegistrationAssignedOfficerHistory);
            return lentAgentRegistrationAssignedOfficerHistory;
        }
    }
}
