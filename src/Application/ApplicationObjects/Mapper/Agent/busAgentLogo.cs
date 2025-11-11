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
    public partial class busAgentLogo
    {
        public void GetBus(entAgentLogo aentAgentLogo)
        {
            Mapper.GetBus(aentAgentLogo, this.idoBase);
        }

        public entAgentLogo GetProto()
        {
            entAgentLogo lentAgentLogo = new entAgentLogo();
            Mapper.GetProto(this.idoBase, lentAgentLogo);
            CommonMapper.SetMessages(this, lentAgentLogo);
            return lentAgentLogo;
        }
    }
}
