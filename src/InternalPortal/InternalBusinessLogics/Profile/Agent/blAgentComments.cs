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
    public class blAgentComments : blBase
    {
        public blAgentComments(busAgentComments abusAgentComments) : base(abusAgentComments)
        {
            ibusAgentComments = abusAgentComments;
            iDLBase = new dlBase(abusAgentComments.idoBase);
        }

        [DataMember]
        public busAgentComments ibusAgentComments { get; private set; }
    }
}
