using ApplicationObjects;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;

namespace InternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blAgentRegistrationSearch : blBase
    {
        public blAgentRegistrationSearch(busAgentRegistrationSearch abusAgentRegistrationSearch) : base(abusAgentRegistrationSearch)
        {
            ibusAgentRegistrationSearch = abusAgentRegistrationSearch;
            iDLBase = new dlBase(abusAgentRegistrationSearch.idoBase);
        }

        [DataMember]
        public busAgentRegistrationSearch ibusAgentRegistrationSearch { get; private set; }
    }
}
