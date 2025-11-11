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
    public class blEmbassyComments : blBase
    {
        public blEmbassyComments(busEmbassyComments abusEmbassyComments) : base(abusEmbassyComments)
        {
            ibusEmbassyComments = abusEmbassyComments;
            iDLBase = new dlBase(abusEmbassyComments.idoBase);
        }

        [DataMember]
        public busEmbassyComments ibusEmbassyComments { get; private set; }
    }
}
