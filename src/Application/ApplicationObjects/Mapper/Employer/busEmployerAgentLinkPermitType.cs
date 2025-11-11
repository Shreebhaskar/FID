using Galaxy.BaseObjects;
using Galaxy.Common;
using ApplicationEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;
using Master.Entity;
using Microsoft.Extensions.Logging;

namespace ApplicationObjects
{
    public partial class busEmployerAgentLinkPermitType
    {
        public void GetBus(entEmployerAgentLinkPermitType aentEmployerAgentLinkPermitType)
        {
            Mapper.GetBus(aentEmployerAgentLinkPermitType, this.idoBase);
            
        }

        public entEmployerAgentLinkPermitType GetProto()
              {
            entEmployerAgentLinkPermitType lentEmployerAgentLinkPermitType = new entEmployerAgentLinkPermitType();

           

            Mapper.GetProto(this.idoBase, lentEmployerAgentLinkPermitType);
            

            CommonMapper.SetMessages(this, lentEmployerAgentLinkPermitType);
            return lentEmployerAgentLinkPermitType;
        }
    }   
}
