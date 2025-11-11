using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using ApplicationEntity;
using Galaxy.BaseObjects;
using Galaxy.Common;

namespace ApplicationObjects
{
    public partial class busExemptionApplicationCharactorDeclaration
    {
        public void GetBus(entExemptionApplicationCharactorDeclaration aentExemptionApplicationCharactorDeclaration)
        {
            Mapper.GetBus(aentExemptionApplicationCharactorDeclaration, this.idoBase);
        }
        public entExemptionApplicationCharactorDeclaration GetProto()
        {
            entExemptionApplicationCharactorDeclaration lentExemptionApplicationCharactorDeclaration = new entExemptionApplicationCharactorDeclaration();
            Mapper.GetProto(this.idoBase, lentExemptionApplicationCharactorDeclaration);
            CommonMapper.SetMessages(this, lentExemptionApplicationCharactorDeclaration);
            return lentExemptionApplicationCharactorDeclaration;
        }
    }
}
