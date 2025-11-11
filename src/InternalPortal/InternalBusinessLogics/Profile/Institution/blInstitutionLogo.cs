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
    public class blInstitutionLogo : blBase
    {
        public blInstitutionLogo(busInstitutionLogo abusInstitutionLogo) : base(abusInstitutionLogo)
        {
            ibusInstitutionLogo = abusInstitutionLogo;
            iDLBase = new dlBase(abusInstitutionLogo.idoBase);
        }

        [DataMember]
        public busInstitutionLogo ibusInstitutionLogo { get; private set; }
    }
}
