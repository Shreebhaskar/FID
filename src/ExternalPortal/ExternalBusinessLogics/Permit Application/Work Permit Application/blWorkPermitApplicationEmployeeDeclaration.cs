using ApplicationObjects;
using Galaxy.BaseObjectLogics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace ExternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blWorkPermitApplicationEmployeeDeclaration : blBase
    {
        public blWorkPermitApplicationEmployeeDeclaration(busWorkPermitApplicationEmployeeDeclaration abusWorkPermitApplicationEmployeeDeclaration) : base(abusWorkPermitApplicationEmployeeDeclaration)
        {
            ibusWorkPermitApplicationEmployeeDeclaration = abusWorkPermitApplicationEmployeeDeclaration;
            iDLBase = new dlBase(abusWorkPermitApplicationEmployeeDeclaration.idoBase);
        }

        [DataMember]
        public busWorkPermitApplicationEmployeeDeclaration ibusWorkPermitApplicationEmployeeDeclaration { get; private set; }
    }
}
