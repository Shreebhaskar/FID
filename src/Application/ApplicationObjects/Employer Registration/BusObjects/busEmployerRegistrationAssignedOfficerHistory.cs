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
    public partial class busEmployerRegistrationAssignedOfficerHistory : busBase
    {
        public busEmployerRegistrationAssignedOfficerHistory()
        {
            idoBase = new cdoEmployerRegistrationAssignedOfficerHistory();
        }


        [DataMember]
        public cdoEmployerRegistrationAssignedOfficerHistory idoBase { get; set; }


        [DataMember]
        public entUserList ilstentUserList { get; set; }
    }
}
