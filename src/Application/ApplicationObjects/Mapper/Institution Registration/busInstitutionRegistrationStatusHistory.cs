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
    public partial class busInstitutionRegistrationStatusHistory
    {
        public void GetBus(entInstitutionRegistrationStatusHistory aentInstitutionRegistrationStatusHistory)
        {
            Mapper.GetBus(aentInstitutionRegistrationStatusHistory, this.idoBase);
        }

        public entInstitutionRegistrationStatusHistory GetProto()
        {
            entInstitutionRegistrationStatusHistory lentInstitutionRegistrationStatusHistory = new entInstitutionRegistrationStatusHistory();
            Mapper.GetProto(this.idoBase, lentInstitutionRegistrationStatusHistory);
            CommonMapper.SetMessages(this, lentInstitutionRegistrationStatusHistory);
            return lentInstitutionRegistrationStatusHistory;
        }
    }
}
