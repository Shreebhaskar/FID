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
    [DataContract]
    [Serializable]
    public partial class busInstitutionRegistrationAssignedOfficerHistory : busBase
    {
        public busInstitutionRegistrationAssignedOfficerHistory()
        {
            idoBase = new cdoInstitutionRegistrationAssignedOfficerHistory();
        }


        [DataMember]
        public cdoInstitutionRegistrationAssignedOfficerHistory idoBase { get; set; }


        [DataMember]
        public entUserList ilstentUserList { get; set; }
    }
}
