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
    public partial class busEmployerRegistrationSearch
    {
        public void GetBus(entEmployerRegistrationSearch aentEmployerRegistrationSearch)
        {
            Mapper.GetBus(aentEmployerRegistrationSearch, this.idoBase);
        }

        public entEmployerRegistrationSearch GetProto()
        {
            entEmployerRegistrationSearch lentEmployerRegistrationSearch = new entEmployerRegistrationSearch();
            Mapper.GetProto(this.idoBase, lentEmployerRegistrationSearch);
            CommonMapper.SetMessages(this, lentEmployerRegistrationSearch);
            return lentEmployerRegistrationSearch;
        }
    }
}
