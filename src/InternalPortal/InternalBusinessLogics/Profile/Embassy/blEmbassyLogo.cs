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
    public class blEmbassyLogo : blBase
    {
        public blEmbassyLogo(busEmbassyLogo abusEmbassyLogo) : base(abusEmbassyLogo)
        {
            ibusEmbassyLogo = abusEmbassyLogo;
            iDLBase = new dlBase(abusEmbassyLogo.idoBase);
        }

        [DataMember]
        public busEmbassyLogo ibusEmbassyLogo { get; private set; }
    }
}
