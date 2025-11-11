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
    public class blResidentPermitApplicationCharactorDeclaration : blBase
    {
        public blResidentPermitApplicationCharactorDeclaration(busResidentPermitApplicationCharactorDeclaration abusResidentPermitApplicationCharactorDeclaration) : base(abusResidentPermitApplicationCharactorDeclaration)
        {
            ibusResidentPermitApplicationCharactorDeclaration = abusResidentPermitApplicationCharactorDeclaration;
            iDLBase = new dlBase(abusResidentPermitApplicationCharactorDeclaration.idoBase);
        }

        [DataMember]
        public busResidentPermitApplicationCharactorDeclaration ibusResidentPermitApplicationCharactorDeclaration { get; private set; }

    }
}
