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
    public partial class busEmployerRegistrationAssignedOfficerHistory
    {
        public void GetBus(entEmployerRegistrationAssignedOfficerHistory aentEmployerRegistrationAssignedOfficerHistory)
        {
            Mapper.GetBus(aentEmployerRegistrationAssignedOfficerHistory, this.idoBase);

            if (aentEmployerRegistrationAssignedOfficerHistory.Plstuserlist != null)
            {
                this.ilstentUserList = new entUserList();
                this.ilstentUserList = aentEmployerRegistrationAssignedOfficerHistory.Plstuserlist;
            }
        }

        public entEmployerRegistrationAssignedOfficerHistory GetProto()
        {
            entEmployerRegistrationAssignedOfficerHistory lentEmployerRegistrationAssignedOfficerHistory = new entEmployerRegistrationAssignedOfficerHistory();
            Mapper.GetProto(this.idoBase, lentEmployerRegistrationAssignedOfficerHistory);

            if (this.ilstentUserList != null)
            {
                lentEmployerRegistrationAssignedOfficerHistory.Plstuserlist = new entUserList();
                lentEmployerRegistrationAssignedOfficerHistory.Plstuserlist = this.ilstentUserList;
            }
            else
            {
                lentEmployerRegistrationAssignedOfficerHistory.Plstuserlist = new entUserList();
            }

            CommonMapper.SetMessages(this, lentEmployerRegistrationAssignedOfficerHistory);
            return lentEmployerRegistrationAssignedOfficerHistory;
        }
    }
}
