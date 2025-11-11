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
    public partial class busPermitApplicationAssignedOfficerHistory
    {
        public void GetBus(entPermitApplicationAssignedOfficerHistory aentPermitApplicationAssignedOfficerHistory)
        {
            Mapper.GetBus(aentPermitApplicationAssignedOfficerHistory, this.idoBase);

            if (aentPermitApplicationAssignedOfficerHistory.Plstuserlist != null)
            {
                this.ilstentUserList = new entUserList();
                this.ilstentUserList = aentPermitApplicationAssignedOfficerHistory.Plstuserlist;
            }
        }

        public entPermitApplicationAssignedOfficerHistory GetProto()
        {
            entPermitApplicationAssignedOfficerHistory lentPermitApplicationAssignedOfficerHistory = new entPermitApplicationAssignedOfficerHistory();
            Mapper.GetProto(this.idoBase, lentPermitApplicationAssignedOfficerHistory);

            if (this.ilstentUserList != null)
            {
                lentPermitApplicationAssignedOfficerHistory.Plstuserlist = new entUserList();
                lentPermitApplicationAssignedOfficerHistory.Plstuserlist = this.ilstentUserList;
            }
            else
            {
                lentPermitApplicationAssignedOfficerHistory.Plstuserlist = new entUserList();
            }
            CommonMapper.SetMessages(this, lentPermitApplicationAssignedOfficerHistory);
            return lentPermitApplicationAssignedOfficerHistory;
        }
    }
}
