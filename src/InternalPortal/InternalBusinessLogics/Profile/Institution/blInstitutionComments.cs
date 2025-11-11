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
    public class blInstitutionComments : blBase
    {
        public blInstitutionComments(busInstitutionComments abusInstitutionComments) : base(abusInstitutionComments)
        {
            ibusInstitutionComments = abusInstitutionComments;
            iDLBase = new dlBase(abusInstitutionComments.idoBase);
        }

        [DataMember]
        public busInstitutionComments ibusInstitutionComments { get; private set; }
    }
}
