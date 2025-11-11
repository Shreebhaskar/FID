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
    public partial class busAgentRegistrationStatusHistory : busBase
    {
        public busAgentRegistrationStatusHistory()
        {
            idoBase = new cdoAgentRegistrationStatusHistory();
        }


        [DataMember]
        public cdoAgentRegistrationStatusHistory idoBase { get; set; }
    }
}
