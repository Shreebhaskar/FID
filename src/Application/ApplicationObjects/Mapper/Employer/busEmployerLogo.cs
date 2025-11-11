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
    public partial class busEmployerLogo
    {
        public void GetBus(entEmployerLogo aentEmployerLogo)
        {
            Mapper.GetBus(aentEmployerLogo, this.idoBase);
        }

        public entEmployerLogo GetProto()
        {
            entEmployerLogo lentEmployerLogo = new entEmployerLogo();
            Mapper.GetProto(this.idoBase, lentEmployerLogo);
            CommonMapper.SetMessages(this, lentEmployerLogo);
            return lentEmployerLogo;
        }
    }
}
