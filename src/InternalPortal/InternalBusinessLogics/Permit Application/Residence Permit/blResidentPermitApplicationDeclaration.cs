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
    public class blResidentPermitApplicationDeclaration : blBase
    {
        public blResidentPermitApplicationDeclaration(busResidentPermitApplicationDeclaration abusResidentPermitApplicationDeclaration) : base(abusResidentPermitApplicationDeclaration)
        {
            ibusResidentPermitApplicationDeclaration = abusResidentPermitApplicationDeclaration;
            iDLBase = new dlBase(abusResidentPermitApplicationDeclaration.idoBase);
        }

        [DataMember]
        public busResidentPermitApplicationDeclaration ibusResidentPermitApplicationDeclaration { get; private set; }

    }
}
