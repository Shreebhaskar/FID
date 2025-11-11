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
    public partial class busInstitutionContactPermitType
    {
        public void GetBus(entInstitutionContactPermitType aentInstitutionContactPermitType)
        {
            Mapper.GetBus(aentInstitutionContactPermitType, this.idoBase);
            
        }

        public entInstitutionContactPermitType GetProto()
              {
            entInstitutionContactPermitType lentInstitutionContactPermitType = new entInstitutionContactPermitType();

           

            Mapper.GetProto(this.idoBase, lentInstitutionContactPermitType);
            

            CommonMapper.SetMessages(this, lentInstitutionContactPermitType);
            return lentInstitutionContactPermitType;
        }
    }   
}
