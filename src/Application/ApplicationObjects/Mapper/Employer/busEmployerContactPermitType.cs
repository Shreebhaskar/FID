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
    public partial class busEmployerContactPermitType
    {
        public void GetBus(entEmployerContactPermitType aentEmployerContactPermitType)
        {
            Mapper.GetBus(aentEmployerContactPermitType, this.idoBase);
            
        }

        public entEmployerContactPermitType GetProto()
              {
            entEmployerContactPermitType lentEmployerContactPermitType = new entEmployerContactPermitType();

           

            Mapper.GetProto(this.idoBase, lentEmployerContactPermitType);
            

            CommonMapper.SetMessages(this, lentEmployerContactPermitType);
            return lentEmployerContactPermitType;
        }
    }   
}
