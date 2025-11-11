using ApplicationObjects;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;

namespace ExternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blAgentLogo : blBase
    {
        public blAgentLogo(busAgentLogo abusAgentLogo) : base(abusAgentLogo)
        {
            ibusAgentLogo = abusAgentLogo;
            iDLBase = new dlBase(abusAgentLogo.idoBase);
        }

        [DataMember]
        public busAgentLogo ibusAgentLogo { get; private set; }
    }
}
