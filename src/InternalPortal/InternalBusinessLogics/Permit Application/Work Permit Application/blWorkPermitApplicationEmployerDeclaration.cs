using ApplicationObjects;
using Galaxy.BaseObjectLogics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace InternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blWorkPermitApplicationEmployerDeclaration : blBase
    {
        public blWorkPermitApplicationEmployerDeclaration(busWorkPermitApplicationEmployerDeclaration abusWorkPermitApplicationEmployerDeclaration) : base(abusWorkPermitApplicationEmployerDeclaration)
        {
            ibusWorkPermitApplicationEmployerDeclaration = abusWorkPermitApplicationEmployerDeclaration;
            iDLBase = new dlBase(abusWorkPermitApplicationEmployerDeclaration.idoBase);
        }

        [DataMember]
        public busWorkPermitApplicationEmployerDeclaration ibusWorkPermitApplicationEmployerDeclaration { get; private set; }
    }
}
