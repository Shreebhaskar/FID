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
    public partial class busAgentRegistrationDocumentRejectionReason : busBase
    {
        public busAgentRegistrationDocumentRejectionReason()
        {
            idoBase = new cdoAgentRegistrationDocumentRejectionReason();
        }

        [DataMember]
        public cdoAgentRegistrationDocumentRejectionReason idoBase { get; set; }
    }
}
