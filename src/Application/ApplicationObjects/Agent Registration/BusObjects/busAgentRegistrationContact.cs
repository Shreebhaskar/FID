using Galaxy.BaseObjects;
using Galaxy.Common;
using Master.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    [DataContract]
    [Serializable]
    public partial class busAgentRegistrationContact : busBase
    {
        public busAgentRegistrationContact()
        {
            idoBase = new cdoAgentRegistrationContact();
        }


        [DataMember]
        public cdoAgentRegistrationContact idoBase { get; set; }

        [DataMember]
        public entAddress ientAddress { get; set; }
    }
}
