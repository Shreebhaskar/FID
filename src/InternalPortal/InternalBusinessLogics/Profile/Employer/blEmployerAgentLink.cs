using ApplicationObjects;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;

namespace InternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blEmployerAgentLink : blBase
    {
        public blEmployerAgentLink(busEmployerAgentLink abusEmployerAgentLink) : base(abusEmployerAgentLink)
        {
            ibusEmployerAgentLink = abusEmployerAgentLink;
            iDLBase = new dlBase(abusEmployerAgentLink.idoBase);
        }

        [DataMember]
        public busEmployerAgentLink ibusEmployerAgentLink { get; private set; }
    }
}
