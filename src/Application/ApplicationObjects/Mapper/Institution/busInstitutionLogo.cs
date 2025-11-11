using Galaxy.BaseObjects;
using Galaxy.Common;
using ApplicationEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;

namespace ApplicationObjects
{
    public partial class busInstitutionLogo
    {
        public void GetBus(entInstitutionLogo aentInstitutionLogo)
        {
            Mapper.GetBus(aentInstitutionLogo, this.idoBase);
        }

        public entInstitutionLogo GetProto()
        {
            entInstitutionLogo lentInstitutionLogo = new entInstitutionLogo();
            Mapper.GetProto(this.idoBase, lentInstitutionLogo);
            CommonMapper.SetMessages(this, lentInstitutionLogo);
            return lentInstitutionLogo;
        }
    }
}
