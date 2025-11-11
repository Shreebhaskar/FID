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
    public class blEmployerLogo : blBase
    {
        public blEmployerLogo(busEmployerLogo abusEmployerLogo) : base(abusEmployerLogo)
        {
            ibusEmployerLogo = abusEmployerLogo;
            iDLBase = new dlBase(abusEmployerLogo.idoBase);
        }

        [DataMember]
        public busEmployerLogo ibusEmployerLogo { get; private set; }
    }
}
