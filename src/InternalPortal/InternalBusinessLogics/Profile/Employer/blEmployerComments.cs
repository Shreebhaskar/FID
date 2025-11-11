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
    public class blEmployerComments : blBase
    {
        public blEmployerComments(busEmployerComments abusEmployerComments) : base(abusEmployerComments)
        {
            ibusEmployerComments = abusEmployerComments;
            iDLBase = new dlBase(abusEmployerComments.idoBase);
        }

        [DataMember]
        public busEmployerComments ibusEmployerComments { get; private set; }
    }
}
