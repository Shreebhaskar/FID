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
    public partial class busEmbassyLogo
    {
        public void GetBus(entEmbassyLogo aentEmbassyLogo)
        {
            Mapper.GetBus(aentEmbassyLogo, this.idoBase);
        }

        public entEmbassyLogo GetProto()
        {
            entEmbassyLogo lentEmbassyLogo = new entEmbassyLogo();
            Mapper.GetProto(this.idoBase, lentEmbassyLogo);
            CommonMapper.SetMessages(this, lentEmbassyLogo);
            return lentEmbassyLogo;
        }
    }
}
