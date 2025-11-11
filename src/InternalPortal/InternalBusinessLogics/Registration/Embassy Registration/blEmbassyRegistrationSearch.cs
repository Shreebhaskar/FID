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
    public class blEmbassyRegistrationSearch : blBase
    {
        public blEmbassyRegistrationSearch(busEmbassyRegistrationSearch abusEmbassyRegistrationSearch) : base(abusEmbassyRegistrationSearch)
        {
            ibusEmbassyRegistrationSearch = abusEmbassyRegistrationSearch;
            iDLBase = new dlBase(abusEmbassyRegistrationSearch.idoBase);
        }

        [DataMember]
        public busEmbassyRegistrationSearch ibusEmbassyRegistrationSearch { get; private set; }
    }
}
