using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]

    public partial class busAgentRegistrationNotesRejectionReason : busBase
    {
        public busAgentRegistrationNotesRejectionReason()
        {
            idoBase = new cdoAgentRegistrationNotesRejectionReason();
        }

        [DataMember]
        public cdoAgentRegistrationNotesRejectionReason idoBase { get; set; }
    }
}
