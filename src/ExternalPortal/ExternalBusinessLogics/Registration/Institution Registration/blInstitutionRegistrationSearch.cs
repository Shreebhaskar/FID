using ApplicationObjects;
using Galaxy.BaseObjectLogics;
using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;

namespace ExternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blInstitutionRegistrationSearch : blBase
    {
        public blInstitutionRegistrationSearch(busInstitutionRegistrationSearch abusInstitutionRegistrationSearch) : base(abusInstitutionRegistrationSearch)
        {
            ibusInstitutionRegistrationSearch = abusInstitutionRegistrationSearch;
            iDLBase = new dlBase(abusInstitutionRegistrationSearch.idoBase);
        }

        [DataMember]
        public busInstitutionRegistrationSearch ibusInstitutionRegistrationSearch { get; private set; }
    }
}
