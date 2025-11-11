using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;

namespace ExternalBusinessObjects
{
    [DataContract]
    [Serializable]
    public partial class busPermitApplicationAssignedOfficerHistory : busBase
    {
        public busPermitApplicationAssignedOfficerHistory()
        {
            idoBase = new cdoPermitApplicationAssignedOfficerHistory();
        }


        [DataMember]
        public cdoPermitApplicationAssignedOfficerHistory idoBase { get; set; }
    }
}
