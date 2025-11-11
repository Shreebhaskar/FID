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
    public partial class busAgentRegistrationSearch
    {
        public void GetBus(entAgentRegistrationSearch aentAgentRegistrationSearch)
        {
            Mapper.GetBus(aentAgentRegistrationSearch, this.idoBase);
        }

        public entAgentRegistrationSearch GetProto()
        {
            entAgentRegistrationSearch lentAgentRegistrationSearch = new entAgentRegistrationSearch();
            Mapper.GetProto(this.idoBase, lentAgentRegistrationSearch);
            CommonMapper.SetMessages(this, lentAgentRegistrationSearch);
            return lentAgentRegistrationSearch;
        }
    }
}
