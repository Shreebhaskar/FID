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
    public partial class busInstitutionRegistrationAssignedOfficerHistory
    {
        public void GetBus(entInstitutionRegistrationAssignedOfficerHistory aentInstitutionRegistrationAssignedOfficerHistory)
        {
            Mapper.GetBus(aentInstitutionRegistrationAssignedOfficerHistory, this.idoBase);

            if (aentInstitutionRegistrationAssignedOfficerHistory.Plstuserlist != null)
            {
                this.ilstentUserList = new entUserList();
                this.ilstentUserList = aentInstitutionRegistrationAssignedOfficerHistory.Plstuserlist;
            }
        }

        public entInstitutionRegistrationAssignedOfficerHistory GetProto()
        {
            entInstitutionRegistrationAssignedOfficerHistory lentInstitutionRegistrationAssignedOfficerHistory = new entInstitutionRegistrationAssignedOfficerHistory();
            Mapper.GetProto(this.idoBase, lentInstitutionRegistrationAssignedOfficerHistory);

            if (this.ilstentUserList != null)
            {
                lentInstitutionRegistrationAssignedOfficerHistory.Plstuserlist = new entUserList();
                lentInstitutionRegistrationAssignedOfficerHistory.Plstuserlist = this.ilstentUserList;
            }
            else
            {
                lentInstitutionRegistrationAssignedOfficerHistory.Plstuserlist = new entUserList();
            }

            CommonMapper.SetMessages(this, lentInstitutionRegistrationAssignedOfficerHistory);
            return lentInstitutionRegistrationAssignedOfficerHistory;
        }
    }
}
