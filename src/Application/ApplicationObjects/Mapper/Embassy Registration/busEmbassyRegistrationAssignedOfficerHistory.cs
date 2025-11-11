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
    public partial class busEmbassyRegistrationAssignedOfficerHistory
    {
        public void GetBus(entEmbassyRegistrationAssignedOfficerHistory aentEmbassyRegistrationAssignedOfficerHistory)
        {
            Mapper.GetBus(aentEmbassyRegistrationAssignedOfficerHistory, this.idoBase);

            if (aentEmbassyRegistrationAssignedOfficerHistory.Plstuserlist != null)
            {
                this.ilstentUserList = new entUserList();
                this.ilstentUserList = aentEmbassyRegistrationAssignedOfficerHistory.Plstuserlist;
            }
        }

        public entEmbassyRegistrationAssignedOfficerHistory GetProto()
        {
            entEmbassyRegistrationAssignedOfficerHistory lentEmbassyRegistrationAssignedOfficerHistory = new entEmbassyRegistrationAssignedOfficerHistory();
            Mapper.GetProto(this.idoBase, lentEmbassyRegistrationAssignedOfficerHistory);

            if (this.ilstentUserList != null)
            {
                lentEmbassyRegistrationAssignedOfficerHistory.Plstuserlist = new entUserList();
                lentEmbassyRegistrationAssignedOfficerHistory.Plstuserlist = this.ilstentUserList;
            }
            else
            {
                lentEmbassyRegistrationAssignedOfficerHistory.Plstuserlist = new entUserList();
            }

            CommonMapper.SetMessages(this, lentEmbassyRegistrationAssignedOfficerHistory);
            return lentEmbassyRegistrationAssignedOfficerHistory;
        }
    }
}
