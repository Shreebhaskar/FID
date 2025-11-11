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
    public partial class busEmbassyContactPermitType
    {
        public void GetBus(entEmbassyContactPermitType aentEmbassyContactPermitType)
        {
            Mapper.GetBus(aentEmbassyContactPermitType, this.idoBase);
            
        }

        public entEmbassyContactPermitType GetProto()
              {
            entEmbassyContactPermitType lentEmbassyContactPermitType = new entEmbassyContactPermitType();

           

            Mapper.GetProto(this.idoBase, lentEmbassyContactPermitType);
            

            CommonMapper.SetMessages(this, lentEmbassyContactPermitType);
            return lentEmbassyContactPermitType;
        }
    }   
}
