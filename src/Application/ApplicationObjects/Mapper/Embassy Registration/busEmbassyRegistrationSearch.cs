using ApplicationEntity;
using Galaxy.BaseObjects;
using Galaxy.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busEmbassyRegistrationSearch
    {
        public void GetBus(entEmbassyRegistrationSearch aentEmbassyRegistrationSearch)
        {
            Mapper.GetBus(aentEmbassyRegistrationSearch, this.idoBase);
        }

        public entEmbassyRegistrationSearch GetProto()
        {
            entEmbassyRegistrationSearch lentEmbassyRegistrationSearch = new entEmbassyRegistrationSearch();
            Mapper.GetProto(this.idoBase, lentEmbassyRegistrationSearch);
            CommonMapper.SetMessages(this, lentEmbassyRegistrationSearch);
            return lentEmbassyRegistrationSearch;
        }
    }
}
