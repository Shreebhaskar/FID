using ApplicationObjects;
using Galaxy.BaseObjectLogics;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;

namespace InternalBusinessLogics
{
    [DataContract]
    [Serializable]
    public class blEmployerRegistrationSearch : blBase
    {
        public blEmployerRegistrationSearch(busEmployerRegistrationSearch abusEmployerRegistrationSearch) : base(abusEmployerRegistrationSearch)
        {
            ibusEmployerRegistrationSearch = abusEmployerRegistrationSearch;
            iDLBase = new dlBase(abusEmployerRegistrationSearch.idoBase);
        }

        [DataMember]
        public busEmployerRegistrationSearch ibusEmployerRegistrationSearch { get; private set; }
    }
}
