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
    public partial class busAppealApplicationAssignedOfficerHistory : busBase
    {
        public busAppealApplicationAssignedOfficerHistory()
        {
            idoBase = new cdoAppealApplicationAssignedOfficerHistory();
        }


        [DataMember]
        public cdoAppealApplicationAssignedOfficerHistory idoBase { get; set; }


        [DataMember]
        public entUserList ilstentUserList { get; set; }
    }
}
