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
    public partial class busAgentRegistrationSearch : busBase
    {
        public busAgentRegistrationSearch()
        {
            idoBase = new cdoAgentRegistrationSearch();
        }


        [DataMember]
        public cdoAgentRegistrationSearch idoBase { get; set; }
    }
}
