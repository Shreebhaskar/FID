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
    public partial class busInstitutionRegistrationSearch
    {
        public void GetBus(entInstitutionRegistrationSearch aentInstitutionRegistrationSearch)
        {
            Mapper.GetBus(aentInstitutionRegistrationSearch, this.idoBase);
        }

        public entInstitutionRegistrationSearch GetProto()
        {
            entInstitutionRegistrationSearch lentInstitutionRegistrationSearch = new entInstitutionRegistrationSearch();
            Mapper.GetProto(this.idoBase, lentInstitutionRegistrationSearch);
            CommonMapper.SetMessages(this, lentInstitutionRegistrationSearch);
            return lentInstitutionRegistrationSearch;
        }
    }
}
