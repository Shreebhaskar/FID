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
    public class blResidentPermitApplicationCharactorDeclarationComments : blBase
    {
        public blResidentPermitApplicationCharactorDeclarationComments(busResidentPermitApplicationCharactorDeclarationComments abusResidentPermitApplicationCharactorDeclarationComments) : base(abusResidentPermitApplicationCharactorDeclarationComments)
        {
            ibusResidentPermitApplicationCharactorDeclarationComments = abusResidentPermitApplicationCharactorDeclarationComments;
            iDLBase = new dlBase(abusResidentPermitApplicationCharactorDeclarationComments.idoBase);
        }

        [DataMember]
        public busResidentPermitApplicationCharactorDeclarationComments ibusResidentPermitApplicationCharactorDeclarationComments { get; private set; }

    }
}
